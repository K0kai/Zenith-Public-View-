namespace ArcherTools_0._0._1
{
    /// <summary>
    /// The main static class to deal with anything related to directories in the program.
    /// </summary>
    public static class DirectoryControl
    {
        public static string MainDirectoryLocation => _mainDirectoryLocation;

        private static readonly string _mainDirectoryLocation = FindMainDirectory().Result;

        private static string _imgDirectoryLocation = MainDirectoryLocation + "\\img";

        private static string audioDirectoryLocation = MainDirectoryLocation + "\\audio";

        public static string ImgDirectoryLocation => _imgDirectoryLocation;
        public static string AudioDirectoryLocation => audioDirectoryLocation;

        private static string DocumentsFolder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        private static string AppCfgMainFolder = Path.Combine(DocumentsFolder, "Archer Tools");
        private static string AppCfgInnerFolder = Path.Combine(AppCfgMainFolder, "Zenith");
        public static string AppItemFolder = Path.Combine(AppCfgInnerFolder, "ObservableItems");
        public static string AppContainersFolder = Path.Combine(AppCfgInnerFolder, "Containers");
        public static string AppReceivingRulesFolder = Path.Combine(AppCfgInnerFolder, "ReceivingRules");
        public static string AppEmailProfilesFolder = Path.Combine(AppCfgInnerFolder, "EmailProfiles");
        public static string AppReportsFolder = Path.Combine(AppCfgInnerFolder, "Reports");
        public static string AppColorProfilesFolder = Path.Combine(AppCfgInnerFolder, "Presets");
        public static string AppDataFolder = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        public static string EmailCacheFolder = Path.Combine(AppDataFolder, "ZenithEmails");

        public static List<string> folders = new List<string>
        {
            AppCfgMainFolder,
            AppCfgInnerFolder,
            AppContainersFolder,
            AppItemFolder,
            AppEmailProfilesFolder,
            AppReportsFolder,
            AppColorProfilesFolder,
            EmailCacheFolder,
            AppReceivingRulesFolder
        };

        public static string DirectoryPath = AppCfgInnerFolder;
        public static string CfgFilepath = Path.Combine(AppCfgInnerFolder, "Config.xml");

        internal static Task<string> FindMainDirectory()
        {
            var currentPath = System.IO.Directory.GetCurrentDirectory();
            if (!System.IO.Directory.Exists(Path.Combine(currentPath?.ToString(), "img")))
            {
                var parentOfCurrentPath = System.IO.Directory.GetParent(currentPath);
                while (!System.IO.Directory.Exists(Path.Combine(currentPath?.ToString(), "img")))
                {
                    parentOfCurrentPath = parentOfCurrentPath?.Parent;
                }
            }
            return Task.FromResult(currentPath.ToString());
        }

        public static void EnsureFolderExists()
        {
            foreach (var folder in folders)
            {
                if (!System.IO.Directory.Exists(folder))
                {
                    System.IO.Directory.CreateDirectory(folder);
                }
            }
        }
    }
}
