
namespace ArcherSolutionsServer.Workspace.Zenith
{
    public class PendingContainerManager
    {
        public List<PendingContainer> PendingContainers { get; set; } = [];

        public static PendingContainerManager Instance { get; private set; } = new();

        public void AddPendingContainer(PendingContainer container)
        {
            var existingCtn = PendingContainers.FirstOrDefault(x => x.Receipt == container.Receipt && x.GetIdentifier() == container.GetIdentifier());
            if (existingCtn != null)
            {

                foreach (var rls in container.Releases)
                {
                    if (!existingCtn?.Releases.Contains(rls) ?? true)
                    {
                        existingCtn?.Releases.Add(rls);
                    }
                }
                return;
            }

            PendingContainers.Add(container);
        }
        public void ClearPendingContainers()
        {
            PendingContainers.Clear();
        }
        public void RemovePendingContainer(PendingContainer container)
        {
            PendingContainers.Remove(container);
        }
        public PendingContainer? GetPendingContainerById(string containerId, string? identifier = null)
        {
            return identifier == null ? PendingContainers.FirstOrDefault(c => c.Receipt == containerId) : PendingContainers.FirstOrDefault(c => c.Receipt == containerId && c.GetIdentifier() == identifier);
        }


    }
}
