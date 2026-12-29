using System.Diagnostics;

namespace ArcherSolutionsServer.DirectoriesControl
{
    public class FolderControl
    {
        public static string BaseDirectory { get; set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Archer Server");
        public static string APIMainDirectory { get; set; } = Path.Combine(BaseDirectory, "API");
        public static string APIStorageDirectory { get; set; } = Path.Combine(APIMainDirectory, "Storage");
        public static string ZenithStorageDirectory { get; set; } = Path.Combine(APIStorageDirectory, "Zenith");
        public static string ZenithContainersStorageDirectory { get; set; } = Path.Combine(ZenithStorageDirectory, "Containers");
        public static string ETReportsDirectory { get; set; } = Path.Combine(APIMainDirectory, "ETs");
        public static string TrashDirectory { get; set; } = Path.Combine(BaseDirectory, "Trash");
        public static string LogsDirectory { get; set; } = Path.Combine(BaseDirectory, "Logs");
        public static string SessionsDirectory { get; set; } = Path.Combine(BaseDirectory, "Sessions");
        public static string OldSessionsDirectory { get; set; } = Path.Combine(SessionsDirectory, "Old");
        public static string ConfigFilePath { get; set; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");

        public class DirectoryMoveResult
        {
            public bool AllFilesMoved { get; set; } = true;
            public string NewDirectory { get; set; } = string.Empty;
        }

        public static void EnsureDirectoriesExist()
        {
            var PropType = typeof(FolderControl);
            var Fields = PropType.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);

            foreach (var Field in Fields)
            {
                var path = Field.GetValue(null)?.ToString() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(path)) continue;

                // Skip file paths
                if (Path.HasExtension(path)) continue;

                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);
            }
        }

        public static DirectoryMoveResult? OverrideBaseDirectory(string newBaseDirectory, bool moveDirectory = false)
        {
            if (newBaseDirectory.Contains("Archer Server", StringComparison.OrdinalIgnoreCase))
            {
                var getArcherParentDir = Directory.GetParent(newBaseDirectory)?.FullName;
                if (getArcherParentDir == null)
                    return null;
                newBaseDirectory = getArcherParentDir;
            }
            var oldBaseDirectory = BaseDirectory;
            var RelativeDirectories = new Dictionary<string, string>();
            var Result = new DirectoryMoveResult();

            void AssignRelativeDirectories()
            {
                var PropType = typeof(FolderControl);
                var Fields = PropType.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);

                Debug.WriteLine($"Relative directories being assigned");

                foreach (var Field in Fields)
                {
                    var path = Field.GetValue(null)?.ToString() ?? string.Empty;
                    if (string.IsNullOrWhiteSpace(path)) continue;
                    if (!path.StartsWith(BaseDirectory)) continue;
                    var relativePath = path.Substring(BaseDirectory.Length).TrimStart(Path.DirectorySeparatorChar);
                    if (string.IsNullOrWhiteSpace(relativePath)) continue;
                    RelativeDirectories[Field.Name] = relativePath;
                    Debug.WriteLine($"Relative path: {relativePath}");
                }
            }

            var newArcherDirectory = Path.Combine(newBaseDirectory, "Archer Server");
            Result.NewDirectory = newArcherDirectory;
            void AssignNewDirectories()
            {
                var PropType = typeof(FolderControl);
                var Fields = PropType.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                foreach (var Field in Fields)
                {
                    var path = Field.GetValue(null)?.ToString() ?? string.Empty;
                    if (string.IsNullOrWhiteSpace(path))
                        continue;
                    Field.SetValue(null, Path.Combine(newArcherDirectory, RelativeDirectories.GetValueOrDefault(Field.Name, string.Empty).TrimStart(Path.DirectorySeparatorChar)));
                    Debug.WriteLine($"New directory: {Path.Combine(newArcherDirectory, RelativeDirectories.GetValueOrDefault(Field.Name, string.Empty).TrimStart(Path.DirectorySeparatorChar))}");
                }
            }



            void MoveFilesToVolume()
            {
                foreach (var relativeDir in RelativeDirectories)
                {
                    var oldPath = Path.Combine(oldBaseDirectory, relativeDir.Value);
                    if (Path.HasExtension(oldPath))
                        continue;
                    var files = Directory.GetFiles(oldPath);

                    foreach (var file in files)
                    {
                        try
                        {
                            Debug.WriteLine($"Attempting to move: {file} to {Path.Combine(newArcherDirectory, relativeDir.Value, Path.GetFileName(file))}");
                            File.Move(file, Path.Combine(newArcherDirectory, relativeDir.Value));
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine($"{ex.Message} while attempting to move file");
                            Result.AllFilesMoved = false;
                        }
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(newBaseDirectory))
                return Result;



            if (moveDirectory)
            {
                if (Directory.Exists(newArcherDirectory))
                    throw new IOException("The specified base directory already exists.");

                AssignRelativeDirectories();
                AssignNewDirectories();
                BaseDirectory = newArcherDirectory;
                EnsureDirectoriesExist();
                MoveFilesToVolume();

            }
            else
            {
                BaseDirectory = newArcherDirectory;
            }
            return Result;

        }

    }

}
