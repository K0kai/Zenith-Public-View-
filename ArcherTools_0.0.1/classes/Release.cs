using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using ArcherTools_0._0._1.attributes;
using static ArcherTools_0._0._1.classes.Configuration;
using static ArcherTools_0._0._1.utilities.strings.Strings;

namespace ArcherTools_0._0._1.classes
{
    [UserAccessible]
    public class Release
    {
        public enum BaseReleaseCodes
        {
            BYD = 100,
            TEF = 200,
            ND = 300,
            IMA = 400,
            BIO = 500
        }
        [UserAccessible]
        [JsonInclude]
        public int ReleaseId { get; private set; }

        [JsonInclude]
        private string? LinkedContainerId { get; set; }
        [JsonIgnore]
        public Container? LinkedContainer
        {
            get
            {
                if (SelectedContainer.GetContainerById(LinkedContainerId) != null)
                {
                    return SelectedContainer.GetContainerById(LinkedContainerId);
                }
                else
                {
                    return null;
                }
            }
            set
            {
                LinkedContainerId = value?.GetContainerId();
            }
        }
        [JsonIgnore]
        public IReadOnlyList<Item> Items => ObservableItems.ToList();
        private ObservableCollection<Item>? _observableItems;
        [JsonPropertyName("Items")]
        [JsonInclude]
        public ObservableCollection<Item>? ObservableItems { get => _observableItems; set { _observableItems = value; _observableItems!.CollectionChanged += _observableItems_CollectionChanged; } }



        [UserAccessible]
        [JsonInclude]
        private float? ReceivingProgress { get; set; }

        private int LastItemLine { get => ObservableItems.Select(l => l.Line).ToList().Max() <= 0 ? 1 : ObservableItems.Select(l => l.Line).ToList().Max(); set => LastItemLine = value; }

        [JsonInclude]
        private int? TotalSize { get; set; }

        public event PropertyChangedEventHandler? OnPropertyChangedEvent;
        private string? _scanFilePath;
        public string? ScanFilePath { get => _scanFilePath; set { if (_scanFilePath != value) { _scanFilePath = value; OnPropertyChanged(nameof(ScanFilePath)); } } }
        public bool EmailSent { get; set; } = false;

        public Release()
        {
            ObservableItems = new();
        }
        public Release(object release_id)
        {
            if (release_id is string)
                SetReleaseId(release_id as string);
            if (release_id is int)
                SetReleaseId(int.Parse(release_id.ToString()));


            ObservableItems = new();
        }


        public Release(int release_id, List<Item> items)
        {
            SetReleaseId(release_id);
            ObservableItems = [.. items];
            TotalSize = ObservableItems.Count;
        }

        public void OnPropertyChanged(string propertyName)
        {
            OnPropertyChangedEvent?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            if (propertyName == nameof(ObservableItems))
            {
                CalculateTotalSize();
                CalculateReceivingProgress();
            }

        }
        public int GetReleaseId()
        {
            return ReleaseId;
        }

        private void _observableItems_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            OnPropertyChanged(nameof(ObservableItems));
        }

        internal void SubscribeAllItemsToEvent()
        {
            if (ObservableItems?.Count > 0)
            {
                foreach (var item in ObservableItems)
                {
                    item.PropertyChanged += Item_PropertyChanged;
                }
            }
        }

        private void SubscribeItemToEvent(Item item)
        {
            item.PropertyChanged += Item_PropertyChanged;
        }

        private void Item_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "Flags")
            {
                CalculateReceivingProgress();
            }
            OnPropertyChanged(nameof(ObservableItems));
        }

        public List<Item> GetItemsFromCode(string ItemCode)
        {
            var list = ObservableItems.Select(item => item).Where(itemcode => itemcode.ItemCode == ItemCode).ToList();
            return list;
        }

        public int? GetTotalSize()
        {
            try
            {
                CalculateTotalSize();
            }
            catch (Exception e)
            {
                Debug.WriteLine($"Exception {e} when trying to get the release size");
            }
            return TotalSize;
        }

        public void SetReleaseId(int release_id)
        {
            this.ReleaseId = release_id;
            OnPropertyChanged(nameof(ReleaseId));
        }

        public void SetReleaseId(string release_id)
        {
            release_id = release_id.Trim().ToUpperInvariant();
            Dictionary<string, int> EnumAsDictionary = Enum.GetValues(typeof(BaseReleaseCodes))
                .Cast<BaseReleaseCodes>()
                .ToDictionary(e => e.ToString(), e => (int)e);
            foreach (var kvp in EnumAsDictionary)
            {
                if (release_id.StartsWith(kvp.Key))
                {
                    try
                    {
                        release_id = (kvp.Value + release_id.StripStringsFromNumber().ToString());
                    }
                    catch (FormatException e)
                    {
                        release_id = kvp.Value.ToString();
                        Debug.WriteLine($"Exception {e.Message} when trying to set the release_id from string: {release_id}. This usually means that there are no digits in the string");
                    }
                    var parseResult = int.TryParse(release_id, out int parsedId);
                    SetReleaseId(parsedId);
                    return;
                }
                else if (int.TryParse(release_id, out int int_id) && int_id > 0 && int_id <= 599)
                {
                    SetReleaseId(int.Parse(release_id));
                    return;
                }
            }
            throw new InvalidDataException($"{release_id} is an invalid type of release Id");
        }
        public string? ReleaseToString()
        {
            var values = Enum.GetValues(typeof(BaseReleaseCodes))
                     .Cast<BaseReleaseCodes>()
                     .OrderBy(v => (int)v)
                     .ToList();

            if (ReleaseId < (int)values.Min())
            {
                return ReleaseId.ToString();
            }
            for (int i = 0; i < values.Count; i++)
            {
                int current = (int)values[i];
                int next = (i + 1 < values.Count) ? (int)values[i + 1] : (int)values.Max() + 100;

                if (ReleaseId >= current && ReleaseId < next)
                {
                    int offset = ReleaseId - current;
                    return offset == 0 ? values[i].ToString() : $"{values[i]}{offset}";
                }
            }
            return string.Empty;

        }

        public void SetItems(List<Item> items)
        {
            this.ObservableItems = [.. items];
            CalculateTotalSize();
            SubscribeAllItemsToEvent();
            OnPropertyChanged(nameof(ObservableItems));
        }

        public void AddItem(Item item)
        {
            this.ObservableItems?.Add(item);
            CalculateTotalSize();
            SubscribeItemToEvent(item);
            OnPropertyChanged(nameof(ObservableItems));
        }

        public void CalculateReceivingProgress()
        {
            var currentProgress = ReceivingProgress;
            if (ObservableItems?.Count > 0)
            {
                try
                {
                    CalculateTotalSize();
                    var ReceivedItems = GetReceivedItems().Result;
                    ReceivingProgress = (ReceivedItems.Count == 0 || TotalSize == 0) ? 0 : ((float)ReceivedItems.Count / (float?)TotalSize);

                }
                catch (Exception)
                {
                    Debug.WriteLine("There has been an error calculating progress, changes have not been made.");
                    ReceivingProgress = currentProgress;
                }
            }
            else
            {
                ReceivingProgress = 0;
            }
            if (currentProgress != ReceivingProgress)
            {
                OnPropertyChanged(nameof(ReceivingProgress));
            }
        }

        [UserAccessible]
        public override string? ToString()
        {
            return ReleaseToString();
        }

        public List<Item> GetItemsWithConfigurations()
        {
            if (ObservableItems != null && ObservableItems.Count > 0)
            {
                List<Item> itemsWithConfigurations = new List<Item>();
                foreach (var item in ObservableItems)
                {
                    if (item.Configurations != null && item.Configurations.Count > 0)
                    {
                        itemsWithConfigurations.Add(item);
                    }
                }
                return itemsWithConfigurations;
            }
            else
            {
                return new List<Item>();
            }
        }


        public List<Item> GetItemsWithValidConfigurations()
        {
            if (ObservableItems != null && ObservableItems.Count > 0)
            {
                List<Item> itemsWithConfigurations = new List<Item>();
                foreach (var item in ObservableItems)
                {
                    if (item.GetFirstValidConfiguration().Pieces > 0)
                    {
                        itemsWithConfigurations.Add(item);
                    }
                }
                return itemsWithConfigurations;
            }
            else
            {
                return new List<Item>();
            }
        }
        private void CalculateTotalSize()
        {
            var currentTotalSize = TotalSize;
            var newTotalSize = ObservableItems?.Count ?? 0;
            if (currentTotalSize != newTotalSize)
            {
                TotalSize = newTotalSize;
                OnPropertyChanged(nameof(TotalSize));
            }
        }

        public float? GetReceivingProgress()
        {
            var currentReceivingProgress = ReceivingProgress;
            CalculateReceivingProgress();
            if (currentReceivingProgress != ReceivingProgress)
            {
                OnPropertyChanged(nameof(ReceivingProgress));
            }
            return ReceivingProgress;
        }

        public void AttachConfiguration(string config, int line = 0)
        {
            var CustomLine = line > 0 ? line : LastItemLine;

            var item = ObservableItems?.FirstOrDefault(itemLine => itemLine.Line == CustomLine);
            if (item != null)
            {
                item.AddConfiguration(int.Parse(config.Split('/')[0]), config);
                SubscribeItemToEvent(item);
            }
            else
            {
                Item newItem = new Item();
                newItem.Line = CustomLine;
                newItem.AddConfiguration(int.Parse(config.Split('/')[0]), config);
                SubscribeItemToEvent(newItem);
                ObservableItems?.Add(newItem);
            }
            CalculateTotalSize();
        }

        public void AttachConfiguration(ConcurrentDictionary<int, string> lineAndConfig, Origin origin)
        {
            var owner = SelectedContainer.GetContainerById(LinkedContainerId)?.GetOwner();
            foreach (var line_and_config in lineAndConfig)
            {
                var CustomLine = line_and_config.Key <= 0 ? LastItemLine : line_and_config.Key;

                var cfg = new Configuration(line_and_config.Value);
                cfg.CfgOrigin = origin;

                var item = ObservableItems?.FirstOrDefault(itemLine => itemLine.Line == CustomLine);
                if (item != null)
                {

                    item.AddConfiguration(cfg);
                    item.Owner = owner;
                    SubscribeItemToEvent(item);
                }
                else
                {
                    Item newItem = new Item();
                    newItem.Line = CustomLine;
                    newItem.AddConfiguration(cfg);
                    newItem.Owner = owner;
                    SubscribeItemToEvent(newItem);
                    ObservableItems?.Add(newItem);
                }
            }
            CalculateTotalSize();

        }

        public Task<List<Item>> GetUnreceivedItems(bool CountInvalidItems = false)
        {
            List<Item> UnreceivedItems = new List<Item>();
            if (ObservableItems?.Count > 0)
            {
                foreach (var item in ObservableItems)
                {
                    if (CountInvalidItems)
                    {
                        if (!item.GetFlag("was_received"))
                        {
                            UnreceivedItems.Add(item);
                        }
                    }
                    else
                    {
                        if (!item.GetFlag("was_received") && item.GetFlag("is_valid"))
                        {
                            UnreceivedItems.Add(item);
                        }
                    }

                }

            }
            return Task.FromResult(UnreceivedItems);
        }

        public Task<List<Item>> GetReceivedItems()
        {
            List<Item> ReceivedItems = new List<Item>();
            if (ObservableItems?.Count > 0)
            {
                foreach (var item in ObservableItems)
                {
                    if (item.GetFlag("was_received"))
                    {
                        ReceivedItems.Add(item);
                    }

                }

            }
            return Task.FromResult(ReceivedItems);
        }

        public void ClearAllItems()
        {
            var currentItemsCount = ObservableItems?.Count;
            ObservableItems?.Clear();
            if (currentItemsCount != ObservableItems?.Count)
            {
                OnPropertyChanged(nameof(ObservableItems));
            }
        }

        public void ClearAllConfigurations()
        {
            if (ObservableItems?.Count > 0)
            {
                foreach (var item in ObservableItems)
                {
                    item.ClearAllConfigurations();
                }
                OnPropertyChanged(nameof(ObservableItems));
            }
        }

        public string? GetContainerLinked()
        {
            return LinkedContainerId;
        }

        public void SetContainerLinked(object? obj)
        {
            if (obj is Container && LinkedContainerId != (obj as Container)?.GetContainerId())
            {
                LinkedContainerId = (obj as Container)?.GetContainerId();
                OnPropertyChanged(nameof(LinkedContainerId));
            }
            if (obj is string str)
            {
                LinkedContainerId = str;
                OnPropertyChanged(nameof(LinkedContainerId));
            }
        }

        public bool IsItemRepeating(Item item)
        {
            if (ObservableItems?.Count > 0)
            {
                var itemCodeToCompare = item.ItemCode?.Trim();

                var received_duplicates = ObservableItems.Count >= 30 ?
                    ObservableItems
                    .AsParallel()
                    .Where(existingItemCode =>
                        existingItemCode.ItemCode != null &&
                        existingItemCode.ItemCode.Trim().Equals(itemCodeToCompare, StringComparison.Ordinal) &&
                        existingItemCode.GetFlag("was_received"))
                    .ToList()
                    :
                    ObservableItems
                    .Where(existingItemCode =>
                        existingItemCode.ItemCode != null &&
                        existingItemCode.ItemCode.Trim().Equals(itemCodeToCompare, StringComparison.Ordinal) &&
                        existingItemCode.GetFlag("was_received"))
                    .ToList();

                if (received_duplicates.Count < 1)
                {
                    Debug.WriteLine("0 duplicates");
                    return false;
                }

                var unified_config_set = new HashSet<string>(StringComparer.Ordinal);

                // Merge all configs into the HashSet (faster lookup, no duplicates)
                foreach (var duplicate in received_duplicates)
                {
                    foreach (var config in duplicate.Configurations)
                    {
                        var configStr = config?.ToString()?.Trim();
                        if (configStr != null && !Regex.IsMatch(configStr, @"^\d+/0/0/0/0$", RegexOptions.CultureInvariant))
                        {
                            unified_config_set.Add(configStr);
                        }
                    }
                }

                // Check if all item.Configurations are in the unified set
                foreach (var config in item.Configurations)
                {
                    var configStr = config?.ToString()?.Trim();
                    if (!string.IsNullOrEmpty(configStr) && !unified_config_set.Contains(configStr))
                    {
                        // Found different config
                        return false;
                    }
                }

                // All configs matched
                return true;
            }

            return false;
        }


        public override bool Equals(object? obj)
        {
            return obj is Release release &&
                   ReleaseId == release.ReleaseId &&
                   LinkedContainerId == release.LinkedContainerId;
        }



        public override int GetHashCode()
        {
            return HashCode.Combine(LinkedContainerId, ReleaseId);
        }
    }
}
