namespace Scout.FolderControl
{
    public static class DirectoryControl
    {
        public static readonly string MainFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Archer Tools", "Scout");
        public static readonly string ReportsFolder = Path.Combine(MainFolder, "UserReport");
        public static readonly string ProfilesFolder = Path.Combine(ReportsFolder, "Saved");
    }
}
