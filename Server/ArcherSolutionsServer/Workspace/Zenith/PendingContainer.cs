using ArcherSolutionsServer.Workspace.Powerhouse;
using System.Reflection.Metadata.Ecma335;

namespace ArcherSolutionsServer.Workspace.Zenith
{
    public class PendingContainer
    {
        public string Receipt { get; set; } = string.Empty;
        public List<string> Releases { get; set; } = [];
        public string Owner { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public bool Approved { get; set; } = false;
        private string? Identifier { get; set; }

        public PendingContainer() { }

        public PendingContainer(string containerId, List<string> releaseIds, string owner, bool approved)
        {
            Receipt = containerId;
            Releases = releaseIds;
            Owner = owner;
            Approved = approved;
        }

        public string? GetIdentifier()
        {
            return Identifier;
        }

        public void SetIdentifier(string id)
        {
            Identifier = id;
        }
    }
    public static class PendingContainerExtensions
    {
        public static Container ToContainer(this PendingContainer pendingContainer)
        {
            List<Release> releases = [.. pendingContainer.Releases.Select(x => new Release(x))];
            var container = new Container
            {
                Receipt = pendingContainer.Receipt,
                Releases = releases,
                Owner = pendingContainer.Owner,                
            };
            return container;
        }

    }
}
