using ArcherSolutionsServer.Workspace.DataTransferObjects;
using System.Collections.Concurrent;
using System.Collections.Specialized;
using static ArcherSolutionsServer.Workspace.Powerhouse.Item;

namespace ArcherSolutionsServer.Workspace.Powerhouse
{
    public class ContainerManager : INotifyCollectionChanged
    {
        // Need to create dictionaries for container lookup and release lookup for performance in large datasets

        private readonly object _containersLock = new();
        public static ContainerManager Instance { get; private set; } = new();
        public List<Container> Containers { get; set; } = [];
        public ConcurrentDictionary<int, Release> ReleaseLookup { get; set; } = [];
        public ConcurrentDictionary<int, Container> ContainerLookup { get; set; } = [];
        public ConcurrentDictionary<int, Item> ItemLookup { get; set; } = [];

        public ContainerManager() { }

        public event NotifyCollectionChangedEventHandler? CollectionChanged;

        public void AddContainer(Container container)
        {
            lock (_containersLock)
            {
                if (Containers.Any(c => c.Receipt == container.Receipt))
                    return;

                if (VerifyIdClash(container.GetId()))
                {
                    container.SetId(GetNextContainerId());
                }

                ContainerLookup[container.GetId()] = container;
                foreach (var rls in container.Releases)
                {
                    ReleaseLookup[rls.GetId()] = rls;
                    foreach (var item in rls.Items)
                    {
                        ItemLookup[item.Id] = item;
                    }
                }
                Containers.Add(container);
            }

            CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, container));

        }

        public bool VerifyIdClash(int id)
        {
            RefreshContainerIds();
            return ContainerLookup.TryGetValue(id, out _);
        }

        private void RefreshContainerIds()
        {
            if (ContainerLookup.Count != Containers.Count)
            {
                lock (_containersLock)
                    ContainerLookup = new ConcurrentDictionary<int, Container>(Containers.ToDictionary(c => c.GetId(), c => c));
            }
        }

        public void RemoveContainer(Container container)
        {
            Containers.Remove(container);
            ContainerLookup.Remove(container.GetId(), out _);
            container.Releases.ForEach(r => ReleaseLookup.Remove(r.GetId(), out _));
            CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, container));
        }

        public Container? GetContainerByReceipt(string receiptId)
        {
            return Containers.FirstOrDefault(c => c.Receipt == receiptId);
        }

        public Container? GetContainerById(int id)
        {
            return Containers.FirstOrDefault(c => c.GetId() == id);
        }

        public void Clear()
        {
            Containers.Clear();
            ContainerLookup.Clear();
            ReleaseLookup.Clear();
            CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
        }

        public void InitializeTest()
        {
            var c1 = new Container() { Receipt = "teste321", SuppressHubNotification = true };
            var r1 = new Release("1") { ScanFilePath = "C:/test" };
            r1.AddItem();
            r1.AddItem();
            r1.Items[1].AddConfiguration(new Configuration("16/14"));
            r1.Items[0].AddConfiguration(new Configuration("12/13"));
            c1.AddRelease(r1);
            AddContainer(c1);
            var c2 = new Container() { Receipt = "teste123", SuppressHubNotification = true };
            c2.AddRelease(new Release() { ReleaseName = "BYD" });
            AddContainer(c2);
            c2.AddRelease(new Release() { ReleaseName = "1" });
            c1.SuppressHubNotification = false;
            c2.SuppressHubNotification = false;
        }

        public static int GetNextContainerId()
        {
            var id = 1;
            lock (Instance._containersLock)
            {
                // snapshot IDs into a hash set for O(1) lookups
                var existing = new HashSet<int>(Instance.Containers.Select(c => c.GetId()));
                while (existing.Contains(id))
                {
                    id++;
                }
            }
            return id;
        }

        public void CreateContainer(ContainerCreateRequestDTO dto)
        {
            var newContainer = new Container
            {
                Receipt = dto.ReceiptId,
                Owner = dto.Owner,
                SuppressHubNotification = true
            };
            dto.ReleaseIds.ForEach(releaseId =>
            {
                newContainer.AddRelease(new Release(releaseId));
            });
            newContainer.SuppressHubNotification = false;
            AddContainer(newContainer);
        }
    }
}
