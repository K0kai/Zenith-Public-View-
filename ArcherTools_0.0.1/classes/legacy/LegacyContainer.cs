namespace ArcherTools_0._0._1.classes.legacy
{
    public class LegacyContainer
    {
        public string? ContainerId { get; set; }
        public string? Owner { get; set; }
        public Dictionary<int, Dictionary<int, LegacyItem>>? ReleasesAndItems { get; set; }
        public Dictionary<int, Dictionary<int, string>>? AttachedConfigurations { get; set; }

        public LegacyContainer(string containerId, string owner, Dictionary<int, Dictionary<int, LegacyItem>> releasesAndItems)
        {
            this.ContainerId = containerId;
            this.Owner = owner.ToUpper();
            this.ReleasesAndItems = releasesAndItems;

        }
        public LegacyContainer()
        {
        }
        public LegacyContainer(string containerId, string owner)
        {
            this.ContainerId = containerId;
            this.Owner = owner.ToUpper();

        }
    }
}
