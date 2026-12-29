using System.ComponentModel;
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using ArcherTools_0._0._1.attributes;
using ArcherTools_0._0._1.classes.legacy;
using ArcherTools_0._0._1.forms;
using ArcherTools_0._0._1.interfaces;
using ArcherTools_0._0._1.logging;
using ArcherTools_0._0._1.utilities;
using ArcherTools_0._0._1.utilities.strings;
using static ArcherTools_0._0._1.DirectoryControl;
using static ArcherTools_0._0._1.utilities.handlers.SerializationHandler;
using static ArcherTools_0._0._1.utilities.strings.Strings;
using Exception = System.Exception;

namespace ArcherTools_0._0._1.classes
{
    [UserAccessible]
    public class Container : ISerializableObject
    {
        [JsonIgnore]
        public bool AllowSerialization = true;
        [UserAccessible]
        [JsonInclude]
        public string? ContainerId { get; private set; }

        [UserAccessible]
        [JsonInclude]
        public string? Owner { get; private set; }
        private List<Release> _releases = new();
        [JsonInclude]
        public List<Release> Releases { get => _releases; set { _releases = value; foreach (var rls in _releases) { rls.SubscribeAllItemsToEvent(); SubscribeReleaseToEvent(rls); }; } }

        private ReceiptType? _receiptType;
        [UserAccessible]
        public ReceiptType? TypeOfReceipt
        {
            get => _receiptType; set
            {
                if (!_receiptType?.Equals(value) ?? false)
                    return;
                _receiptType = value;
                OnPropertyChanged(nameof(TypeOfReceipt));
            }
        }

        [UserAccessible]
        public string? Status { get; private set; }
        private string? _sealNumber;
        [UserAccessible]
        public string? SealNumber
        {
            get => _sealNumber; set
            {
                if (value?.Length > 21)
                {
                    throw new ArgumentException($"Seal cannot be above 21 characters. {value}");
                }
                if (_sealNumber != value)
                {
                    _sealNumber = value;
                    OnPropertyChanged(nameof(SealNumber));
                }
            }
        }

        [JsonIgnore]
        public string FileName { get => $"{ContainerId}-{Owner}"; set => throw new NotImplementedException(); }
        [JsonIgnore]
        public string FilePath { get => Path.Combine(AppContainersFolder, FileName); set => throw new NotImplementedException(); }
        public Dictionary<string, bool> Flags { get; set; } = new Dictionary<string, bool>() { { "is_hot", false } };


        public class ReceiptType
        {
            public string? Name { get; set; }
            public string? Description { get; set; }

            public override bool Equals(object? obj)
            {
                return obj is ReceiptType rcpt && rcpt.Name != Name && rcpt.Description != Description;
            }

            public override int GetHashCode()
            {
                return base.GetHashCode();
            }
        }

        public class PDFContainerResult()
        {
            public Container? Container { get; set; }
            public string? Source { get; set; }
            public bool AlreadyExists { get; set; }

        }

        public static HashSet<PDFContainerResult> CreateContainersFromPdf(string pdfFilePath)
        {
            var Containers = new HashSet<PDFContainerResult>();
            var bitmaps = PdfUtilities.ConvertPdfToBitmap(pdfFilePath);
            var OcrClicker = new OcrClicker();
            Debug.WriteLine($"Attempting to create new container from pdf: {pdfFilePath}");
            static Task<string?> ExtractEntity(string input, string pattern, string entityName, bool ReturnFirst = true)
            {
                var matches = Regex.Matches(input, pattern, RegexOptions.IgnoreCase);
                if (ReturnFirst)
                {
                    foreach (Match match in matches)
                    {
                        return Task.FromResult<string?>(match.Groups[1].Value);
                    }
                }
                else
                {
                    var captureGroups = matches
    .Cast<Match>()
    .Select(m =>
        m.Groups
         .Cast<Group>()
         .Skip(1)
         .Select(g => g.Value.Trim())
         .ToList()
    )
    .ToList();
                    var result = string.Join(";",
    captureGroups.Select(group => string.Join(",", group))
);
                    return Task.FromResult<string?>(result);

                }
                return Task.FromResult<string?>(null);
            }

            void SortAddContainer(Container ctn)
            {

                var existCtn = SelectedContainer.AllContainers.FirstOrDefault(x => x.ContainerId == ctn.ContainerId);

                if (existCtn != null)
                {
                    var existingCtn = Containers.FirstOrDefault(x => x.Container?.ContainerId == existCtn?.ContainerId)?.Container;
#if DEBUG
                    Debug.WriteLine($"{existCtn.ContainerId} already exists in the main list");
#endif
                    if (existingCtn?.Releases.FirstOrDefault(x => x.ReleaseId == ctn.Releases?.FirstOrDefault(y => y.ReleaseId == x.ReleaseId)?.ReleaseId) == null)
                    {
                        var rls = ctn.Releases.FirstOrDefault();
#if DEBUG

                        Debug.WriteLine($"The release: {rls?.ReleaseId} does not exist, adding");
#endif
                        existingCtn?.Releases.Add(rls);
                    }
                }

                if (Containers.Select(x => x.Container).Contains(ctn))
                {
                    var existingCtn = Containers.FirstOrDefault(x => x.Container?.ContainerId == ctn.ContainerId)?.Container;
                    if (existingCtn?.Releases.FirstOrDefault(x => x.ReleaseId == ctn.Releases?.FirstOrDefault(y => y.ReleaseId == x.ReleaseId)?.ReleaseId) == null)
                    {
                        var ctnRelease = ctn.Releases.FirstOrDefault();

                        if (ctnRelease != null)
                            ctnRelease.ScanFilePath = pdfFilePath;

                        existingCtn?.Releases.Add(ctnRelease);
                    }
                    return;
                }

                var PDFCtn = new PDFContainerResult() { Container = ctn, Source = "OCR Pdf", AlreadyExists = existCtn != null };
                Containers.Add(PDFCtn);
            }

            async void InterpretPdf(string parsedPdf, bool InterpretAll = false)
            {
                try
                {
                    if (InterpretAll)
                    {
                        var rcptTypeTask = ExtractEntity(parsedPdf, @"Receipt\s+Type\s+([A-Za-z0-9]+)", "Receipt Type", false);
                        var receiptIdTask = ExtractEntity(parsedPdf, @"Receipt\s+(?!Types?\b)([A-Za-z0-9]+)", "Receipt", false);
                        var releaseTask = ExtractEntity(parsedPdf, @"Release\s+([A-Za-z0-9]+)", "Release", false);
                        var ownerTask = ExtractEntity(parsedPdf, @"Owner\s+([A-Za-z0-9]+)", "Owner", false);
                        await Task.WhenAll(rcptTypeTask, receiptIdTask, releaseTask, ownerTask);

                        // TASKS

                        var rcptType = (await rcptTypeTask)?.Trim();
                        var receiptId = (await receiptIdTask)?.Trim();
                        var release = (await releaseTask)?.Trim();
                        var owner = (await ownerTask)?.Trim();

                        // SPLIT

                        var splitRcptType = rcptType?.Split(';');
                        var splitRcptId = receiptId?.Split(';');
                        var splitRelease = release?.Split(';');
                        var splitOwner = owner?.Split(';');

                        Debug.WriteLine($"receipt: {receiptId}\nrelease: {release}\nowner{owner}\nreceipttype: {rcptType}");

                        if (splitRcptId?.Length > 1)
                        {
                            var counts = splitRcptId.GroupBy(s => s).ToDictionary(s => s.Key, s => s.Count());

                            var lastIterate = string.Empty;
                            foreach (var kvp in counts)
                            {
                                if (string.IsNullOrWhiteSpace(lastIterate))
                                {
                                    lastIterate = kvp.Key;
                                    continue;
                                }

                                var result = LevenshteinCompare(kvp.Key, lastIterate);
#if DEBUG
                                Debug.WriteLine($"Levenshtein container id result: {result}");
#endif
                                if (result > 0.89)
                                {
                                    receiptId = receiptId?.Replace(counts.FirstOrDefault(x => counts.Values.Min() == x.Value).Key, "");
                                    splitRcptId = receiptId?.Split(';', StringSplitOptions.RemoveEmptyEntries);
                                    Debug.WriteLine($"after receipt: {receiptId}");

                                    break;
                                }
                            }
                        }

                        for (int it = 0; it < splitRcptId?.Length; it++)
                        {
                            var currentRcptType = splitRcptType?[splitRcptType.Length <= it + 1 ? splitRcptType.Length - 1 : it];
                            var currentRcptId = splitRcptId[it];
                            var currentRelease = splitRelease?[splitRelease.Length <= it + 1 ? splitRelease.Length - 1 : it];
                            var currentOwner = splitOwner?[splitOwner.Length <= it + 1 ? splitOwner.Length - 1 : it];

                            if (string.IsNullOrWhiteSpace(currentRcptId) || string.IsNullOrWhiteSpace(currentRelease) || string.IsNullOrWhiteSpace(currentOwner))
                                return;

                            var Container = new Container(currentRcptId, currentOwner, new List<Release>() { new Release(currentRelease) { ScanFilePath = pdfFilePath } }) { TypeOfReceipt = new ReceiptType() { Name = currentRcptType, Description = "Imported from PDF" }, AllowSerialization = false };
                            foreach (var rls in Container.Releases)
                            {
                                rls.SetContainerLinked(Container);
                            }

                            SortAddContainer(Container);
                        }

                    }
                    else
                    {
                        var rcptTypeTask = ExtractEntity(parsedPdf, @"Receipt\s+Type\s+([A-Za-z0-9]+)", "Receipt Type", false);
                        var receiptIdTask = ExtractEntity(parsedPdf, @"Receipt\s+(?!Types?\b)([A-Za-z0-9]+)", "Receipt", false);
                        var releaseTask = ExtractEntity(parsedPdf, @"Release\s+([A-Za-z0-9]+)", "Release", false);
                        var ownerTask = ExtractEntity(parsedPdf, @"Owner\s+([A-Za-z0-9]+)", "Owner", false);
                        await Task.WhenAll(rcptTypeTask, receiptIdTask, releaseTask, ownerTask);

                        // TASKS

                        var rcptType = (await rcptTypeTask)?.Trim();
                        var receiptId = (await receiptIdTask)?.Trim();
                        var release = (await releaseTask)?.Trim();
                        var owner = (await ownerTask)?.Trim();

                        Debug.WriteLine($"Release: {release}");
                        if (string.IsNullOrWhiteSpace(receiptId) || string.IsNullOrWhiteSpace(release) || string.IsNullOrWhiteSpace(owner))
                            return;

                        var Container = new Container(receiptId, owner, [new(release) { ScanFilePath = pdfFilePath }]) { TypeOfReceipt = new ReceiptType() { Name = rcptType, Description = "Imported from PDF" }, AllowSerialization = false };
                        foreach (var rls in Container.Releases)
                        {
                            rls.SetContainerLinked(Container);
                        }
#if DEBUG
                        Debug.WriteLine($"Container: {Container.ContainerId}, Releases: {Container.Releases.ProjectReleases()}, Owner: {Container.Owner}");
#endif
                        SortAddContainer(Container);
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Exception at interpreting pdf file as container. {ex.Message}");
                }
            }
            var ParsedPdf = OcrClicker.OcrImages(bitmaps);

            if (ParsedPdf == null)
                return Containers;

            foreach (var text in ParsedPdf)
            {
                InterpretPdf(text, true);
            }
            return Containers;
        }

        public Container()
        {
            AllowSerialization = false;
        }

        public Container(string container_id, string owner)
        {
            ContainerId = container_id;
            Status = "Uncalculated";
            Owner = owner;
        }

        public Container(string container_id, string owner, List<Release> releases)
        {
            ContainerId = container_id;
            Releases = [.. releases];
            Status = "Uncalculated";
            Owner = owner;
            AssignContainer();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            if (AllowSerialization)
                AddToQueue(this);
        }

        public void CalculateStatus()
        {
            float? invisibleBar = 0;
            var currentStatus = Status;
            if (Releases?.Count > 0)
            {
                foreach (var release in Releases)
                {
                    invisibleBar += release.GetReceivingProgress();
                }
            }
            if (invisibleBar != 0 && invisibleBar >= Releases?.Count)
            {
                Status = "Complete";
            }
            else if (invisibleBar != 0 && invisibleBar < Releases?.Count)
            {
                Status = "Incomplete";
            }
            else
            {
                Status = "Standby";
            }
            if (currentStatus != Status)
            {
                OnPropertyChanged(nameof(Status));
            }
        }

        public string? GetStatus()
        {
            return Status;
        }

        public void SetStatus(string status)
        {
            Status = status;
            OnPropertyChanged(nameof(Status));
        }

        public string? GetContainerId()
        {
            return ContainerId;
        }

        public void SetContainerId(string id)
        {
            ContainerId = id;
        }

        public string? GetOwner()
        {
            return Owner;
        }

        public void SetOwner(string owner)
        {
            Owner = owner;
            OnPropertyChanged(nameof(Owner));
        }

        public async Task<bool> RenameContainer(string new_ctn_id)
        {
            bool RenamedSuccessfully = false;

            AllowSerialization = false;
            DeleteContainerFile(this);
            try
            {
                var ReportsFolder = ContainerReport.ReportFilePath;
                foreach (var release in Releases!)
                {
                    release.SetContainerLinked(new_ctn_id);
                    var FindReport = await ContainerReport.FindReportInFolders($"{ContainerId}-{release}.txt");
                    if (File.Exists(FindReport))
                    {
                        File.Delete(FindReport);
                    }
                }
                if (ContainerListGUI.Instance != null)
                {
                    var instance = ContainerListGUI.Instance;
                    instance.ClearContainerList();
                    instance.Invalidate();
                }
                RenamedSuccessfully = true;

            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to delete report for {Path.GetFileName(AppContainersFolder + ContainerId)}\n{ex.StackTrace}\n{ex.Message}");
                RenamedSuccessfully = false;
            }

            ContainerId = new_ctn_id;
            AllowSerialization = true;
            OnPropertyChanged(nameof(ContainerId));
            if (ContainerListGUI.Instance != null)
            {
                var instance = ContainerListGUI.Instance;
                instance.ClearContainerList();
                instance.Invalidate();
            }
            Debug.WriteLine(RenamedSuccessfully);
            return RenamedSuccessfully;
        }

        public List<Release> GetReleases()
        {
            if (Releases == null)
            {
                Releases = new List<Release>();
            }
            return Releases;
        }

        private void SubscribeReleaseToEvent(Release release)
        {
            release.OnPropertyChangedEvent += Release_OnPropertyChangedEvent;
        }

        internal void SubscribeAllReleasesToEvent()
        {
            if (Releases?.Count > 0)
            {
                foreach (var release in Releases)
                {
                    release.OnPropertyChangedEvent += Release_OnPropertyChangedEvent;
                }
            }
        }

        private void Release_OnPropertyChangedEvent(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "ReceivingProgress")
            {
                CalculateStatus();
            }
            OnPropertyChanged(nameof(Releases));
        }

        public bool ContainsRelease(object? release)
        {
            if (release is Release)
            {
                var release_to_find = Releases.Select(find_release => find_release.GetHashCode());
                if (release_to_find.GetHashCode() == release.GetHashCode())
                {
                    return true;
                }
            }
            return false;
        }

        public Release GetSpecifiedRelease(int release_id)
        {
            var selectedRelease = Releases.FirstOrDefault(release => release.GetReleaseId() == release_id);
            if (selectedRelease != null)
            {
                return selectedRelease;
            }
            else
            {
                throw new Exception($"Container does not have release {release_id}");
            }
        }

        public Release GetSpecifiedRelease(Release release)
        {
            var selectedRelease = Releases.FirstOrDefault(this_release => this_release.GetReleaseId() == release.GetReleaseId());
            if (selectedRelease != null)
            {
                return selectedRelease;
            }
            else
            {
                throw new Exception($"Container does not have release {release?.GetReleaseId()}");
            }
        }

        public void SetReleases(List<Release> releases)
        {
            Releases = [.. releases];
            AssignContainer();
            OnPropertyChanged(nameof(Releases));
            SubscribeAllReleasesToEvent();
        }

        public void AddRelease(Release release)
        {
            if (Releases == null)
            {
                Releases = new List<Release>();
            }
            var ContainsSimilarRelease = Releases.Any(x => x.ReleaseId == release.GetReleaseId());

            if (!ContainsSimilarRelease)
            {
                Releases?.Add(release);
                OnPropertyChanged(nameof(Releases));
                SubscribeReleaseToEvent(release);
                if (AllowSerialization)
                    AddToQueue(this);
            }
        }

        public override bool Equals(object? obj)
        {
            return obj is Container container &&
                   ContainerId == container.ContainerId &&
                   Owner == container.Owner;
        }

        public static void DeleteContainerFile(Container container)
        {
            string FilePath = AppContainersFolder;
            if (Directory.Exists(FilePath))
            {
                Debug.WriteLine(Path.Combine(FilePath, container.FileName + ".json"));
                if (container != null && File.Exists(Path.Combine(FilePath, container.FileName + ".json")))
                {
                    var fileToDelete = Path.Combine(FilePath, container.FileName + ".json");
                    Debug.WriteLine("deleting file");
                    File.Delete(fileToDelete);
                }
            }
        }

        public override string? ToString()
        {
            return this.ContainerId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ContainerId);
        }

        public static Container? ConvertFromLegacyToNew(LegacyContainer legacyCont)
        {
            var container_id = legacyCont.ContainerId;
            var owner = legacyCont.Owner;
            var release_ids = legacyCont.ReleasesAndItems.Select(key => key.Key).ToList();
            var releases_and_items = legacyCont.ReleasesAndItems;
            var newContainer = new Container(container_id, owner);
            var listOfReleases = new List<Release>();
            foreach (var release in release_ids)
            {
                var lines = releases_and_items[release].Keys.ToList();
                var newRelease = new Release(release);
                var newItems = new List<Item>();
                foreach (var line in lines)
                {
                    var newItem = new Item(releases_and_items[release][line].item_code);
                    newItem.Line = line;
                    newItem.AddConfiguration(int.Parse(legacyCont.AttachedConfigurations?[release][line].Split('/')[0]), legacyCont.AttachedConfigurations[release][line]);
                    newItem.SetFlag("was_received", releases_and_items[release][line].WasConfigurated);
                    newItems.Add(newItem);
                }
                newRelease.SetItems(newItems);
                listOfReleases.Add(newRelease);
            }
            newContainer.SetReleases(listOfReleases);
            AddToQueue(newContainer);
            return newContainer;
        }

        private void AssignContainer()
        {
            if (!string.IsNullOrEmpty(ContainerId))
            {
                if (Releases?.Count > 0)
                {
                    foreach (var release in Releases)
                    {
                        release.SetContainerLinked(this);
                    }
                }
            }
        }

        public static object? DeserializeFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("The specified file does not exist.", filePath);
            }
            string json = File.ReadAllText(filePath);
            var newCtn = JsonSerializer.Deserialize<Container>(json);
            return newCtn;
        }



        public async Task SerializeToFileAsync(string FilePath, JsonSerializerOptions? OverrideOptions = null, bool overwrite = true)
        {
            if (File.Exists(FilePath) && !overwrite)
            {
                throw new InvalidOperationException("File already exists and overwrite was disabled for this action.");
            }
            if (!AllowSerialization)
                return;

            var options = OverrideOptions == null ? new JsonSerializerOptions
            {
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull

            } : OverrideOptions;
            try
            {
                string json = JsonSerializer.Serialize(this, options);
                Debug.WriteLine($"Serializing {Path.GetFileName(FilePath)}");
                await File.WriteAllTextAsync(FilePath + ".json", json);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to serialize {Path.GetFileName(FilePath)}\n{ex.StackTrace}\n{ex.Message}");
            }
        }
    }
}
