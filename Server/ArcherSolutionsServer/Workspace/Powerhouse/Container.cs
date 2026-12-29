using ArcherSolutionsServer.Connection.SignalR;
using Microsoft.AspNetCore.SignalR;
using System.ComponentModel;
using System.Text.Json;
using ZenithObjects.Attributes;

namespace ArcherSolutionsServer.Workspace.Powerhouse
{
    public class Container : INotifyPropertyChanged
    {
        [ServerOnly]
        private int Id { get; set; } = ContainerManager.GetNextContainerId();

        public int GetId()
        {
            return Id;
        }
        public int SetId(int id)
        {
            Id = id;
            return Id;
        }

        private string _receipt = string.Empty;
        private string _owner = string.Empty;
        private List<Release> _releases = [];
        private float _progress = 0f;
        private DateTime _createdAt = DateTime.UtcNow;
        private DateTime _updatedAt = DateTime.UtcNow;
        private string _createdBy = "Unknown";
        private string _taskedBy = "None";

        private readonly IHubContext<ZenithHub>? hubContext;

        private bool _pendingChanges = false;
        public bool SuppressPendingChangesNotification { get; set; } = false;
        public bool SuppressHubNotification { get; set; } = false;
        public bool PendingChanges
        {
            get => _pendingChanges;
            private set
            {
                if (_pendingChanges != value)
                {
                    _pendingChanges = value;
                    // Notice: No OnPropertyChanged here, this stays internal
                }
            }
        }

        public string Receipt
        {
            get => _receipt;
            set
            {
                if (_receipt != value)
                {
                    _receipt = value;
                    OnPropertyChanged(nameof(Receipt));
                }
            }
        }

        public string Owner
        {
            get => _owner;
            set
            {
                if (_owner != value)
                {
                    _owner = value;
                    OnPropertyChanged(nameof(Owner));
                }
            }
        }

        public List<Release> Releases
        {
            get => _releases;
            set
            {
                if (_releases != value)
                {
                    _releases = value;
                    OnPropertyChanged(nameof(Releases));
                }
            }
        }

        [ServerOnly]
        public float Progress
        {
            get => _progress;
            set
            {
                if (_progress != value)
                {
                    _progress = value;
                    OnPropertyChanged(nameof(Progress));
                }
            }
        }

        [ServerOnly]
        public DateTime CreatedAt
        {
            get => _createdAt;
            set
            {
                if (_createdAt != value)
                {
                    _createdAt = value;
                    OnPropertyChanged(nameof(CreatedAt));
                }
            }
        }
        [ServerOnly]
        public DateTime UpdatedAt
        {
            get => _updatedAt;
            set
            {
                if (_updatedAt != value)
                {
                    _updatedAt = value;
                    OnPropertyChanged(nameof(UpdatedAt));
                }
            }
        }

        [ServerOnly]
        public string CreatedBy
        {
            get => _createdBy;
            set
            {
                if (_createdBy != value)
                {
                    _createdBy = value;
                    OnPropertyChanged(nameof(CreatedBy));
                }
            }
        }

        [ServerOnly]
        public string TaskedBy
        {
            get => _taskedBy;
            set
            {
                if (_taskedBy != value)
                {
                    _taskedBy = value;
                    OnPropertyChanged(nameof(TaskedBy));
                }
            }
        }

        public Container()
        {
            SuppressPendingChangesNotification = true;
            CreatedAt = DateTime.UtcNow;
            SuppressPendingChangesNotification = false;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            if (!SuppressPendingChangesNotification)
                PendingChanges = true;

            var updatedProperty = this.GetType().GetProperty(propertyName);

            if (updatedProperty?.GetCustomAttributes(typeof(ServerOnly), true).Length > 0)
                return;

            var value = updatedProperty?.GetValue(this);

            if (!SuppressHubNotification)
                hubContext?.Clients.All.SendAsync("ContainerUpdated", Id, propertyName, value);
        }

        public override string ToString()
        {
            return Receipt;
        }

        public class ReceiptType
        {
            public string Name { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
        }

        public override bool Equals(object? obj)
        {
            return obj is Container ctr && ctr.Receipt == Receipt && Releases == ctr.Releases;

        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Receipt, Releases);
        }

        public void Serialize(string filePath)
        {
            JsonSerializerOptions jsonSerializerOptions = new()
            {
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault,
            };
            var options = jsonSerializerOptions;

           var json = JsonSerializer.Serialize<Container>(this, options);

            File.WriteAllText(filePath, json);
        }

        public static Container? Deserialize(string filePath)
        {
            return JsonSerializer.Deserialize<Container>(filePath);
        }

        public void Update(Container container)
        {
            if (container.Receipt != Receipt)
                return;

            Owner = container.Owner;
            Releases.Clear();
            foreach (var rls in container.Releases)
                container.AddRelease(rls);
            Progress = container.Progress;
            CreatedAt = container.CreatedAt;
            CreatedBy = container.CreatedBy;
        }
    }

    public class Release
    {
        private static HashSet<int> UsedIds { get; } = [];
        [ServerOnly]
        private int Id { get; set; } = GetNextReleaseId();
        public int GetId()
        {
            return Id;
        }
        public int SetId(int id)
        {
            Id = id;
            return Id;
        }

        [ServerOnly]
        public int BoundContainer { get; set; } = 1;
        private string _releaseName = string.Empty;
        public string ReleaseName { get => _releaseName; set { if (!value.Equals(_releaseName)) { _releaseName = value; } } }
        public string? ScanFilePath { get; set; } = null;
        public DateTime? EmailSendTime { get; set; } = null;
        [ServerOnly]
        public DateTime? ConfigurationTime { get; set; } = null;
        public List<Item> Items { get; set; } = [];

        public Release()
        {
        }

        public Release(string releaseName)
        {
            ReleaseName = releaseName;
        }

        public override string ToString()
        {
            return ReleaseName;
        }

        public static int GetNextReleaseId()
        {
            var id = 1;
            while (UsedIds.Contains(id))
                id++;

            UsedIds.Add(id);
            return id;
        }
    }

    public static class ReleaseExtensions
    {        
        public static void AddItem(this Release release)
        {
            var item = new Item
            {
                BoundReleaseId = release.GetId(),
                ItemCode = $"ITEM-{release.ReleaseName}-{release.Items.Count + 1}",
                Line = release.Items.Count + 1
            };
            release.Items.Add(item);
        }
        public static void AddItem(this Release release, Item item)
        {
            if (release.Items.Any(i => i.Id == item.Id))
                return;
            item.Line = release.Items.Count + 1;
            item.BoundReleaseId = release.GetId();
            release.Items.Add(item);
        }
        public static void RemoveItem(this Release release, int itemId)
        {
            release.Items.RemoveAll(i => i.Id == itemId);
        }
    }

    public static class ContainerExtensions
    {
        public static void AddRelease(this Container container, Release release, IHubContext<ZenithHub>? hubContext = null)
        {
            if (container.Releases.Any(r => r.ReleaseName == release.ReleaseName))
                return;

            release.BoundContainer = container.GetId();
            container.Releases.Add(release);

            if (!container.SuppressHubNotification)
                hubContext?.Clients.All.SendAsync("ReleaseAdded", container.GetId(), release);
        }

        public static void AddRelease(this Container container, string releaseName, IHubContext<ZenithHub>? hubContext = null)
        {
            if (container.Releases.Any(r => r.ReleaseName == releaseName))
                return;
            var release = new Release(releaseName)
            {
                BoundContainer = container.GetId()
            };

            container.Releases.Add(release);
            if (!container.SuppressHubNotification)
                hubContext?.Clients.All.SendAsync("ReleaseAdded", container.GetId(), release);
        }

        public static void RemoveRelease(this Container container, Release release, IHubContext<ZenithHub>? hubContext = null)
        {
            container.Releases.Remove(release);

            if (!container.SuppressHubNotification)
                hubContext?.Clients.All.SendAsync("ReleaseRemoved", container.GetId(), release.ReleaseName);
        }

        public static void ClearReleases(this Container container)
        {
            container.Releases.Clear();
        }

        public static Release? GetRelease(this Container container, string releaseId)
        {
            return container.Releases.FirstOrDefault(r => r.ReleaseName == releaseId);
        }

        public static bool ContainsRelease(this Container container, string releaseId)
        {
            return container.Releases.Any(r => r.ReleaseName == releaseId);
        }
    }

}
