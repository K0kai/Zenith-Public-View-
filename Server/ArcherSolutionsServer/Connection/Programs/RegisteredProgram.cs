namespace ArcherSolutionsServer.Connection.Programs
{
    public class RegisteredProgram
    {
        public int ProgramID { get; set; } = 0;
        public string ProgramName { get; set; } = string.Empty;
        public string ProgramKey { get; private set; } = string.Empty;
        public List<string> OwnedFolders { get; set; } = [];
        public bool HasAPIAccess { get; private set; } = false;

        public RegisteredProgram()
        {
            ProgramID = RegisteredProgramManager.Instance.NextProgramID;
        }

        public override string ToString()
        {
            return $"{ProgramName} (ID: {ProgramID})";
        }
        public bool OwnsFolder(string folderPath)
        {
            return OwnedFolders.Contains(folderPath, StringComparer.OrdinalIgnoreCase);
        }
        public override bool Equals(object? obj)
        {
            return obj is RegisteredProgram program &&
                   ProgramID == program.ProgramID &&
                   ProgramName == program.ProgramName &&
                   OwnedFolders.SequenceEqual(program.OwnedFolders) &&
                   HasAPIAccess == program.HasAPIAccess;
        }

        public void GrantAccess()
        {
            if (HasAPIAccess)
                return;

            HasAPIAccess = true;
            ProgramKey = Guid.NewGuid().ToString()[..15];
        }

        public void RevokeAccess(bool ClearFolders = false)
        {
            if (!HasAPIAccess)
                return;
            HasAPIAccess = false;
            ProgramKey = string.Empty;

            if (ClearFolders)
                DeleteProgramStorageFolder();
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ProgramID, ProgramName, HasAPIAccess);
        }

        public string GetProgramAsFolder()
        {
            return $"{ProgramID}_{ProgramKey}";
        }

        public void RegisterFolderOwnership(string folderPath)
        {
            if (!HasAPIAccess)
                throw new UnauthorizedAccessException("Program does not have API access.");

            var splitPath = folderPath.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

            foreach (var folder in splitPath.Where(p => !Path.HasExtension(p)))
            {
                if (!OwnsFolder(folder))
                    OwnedFolders.Add(folder);
            }
        }

        public string GetProgramStorageFolder(params string[] paths)
        {
            if (!HasAPIAccess)
                throw new UnauthorizedAccessException("Program does not have API access.");

            var hasFile = paths.Any(p => Path.HasExtension(p));

            var mainFolder = Path.GetFullPath(Path.Combine(DirectoriesControl.FolderControl.APIStorageDirectory, GetProgramAsFolder()));

            // Each segment must be a plain folder or file name: no "..", no rooted paths, no separators.
            foreach (var segment in paths)
            {
                if (string.IsNullOrWhiteSpace(segment)
                    || segment == "." || segment == ".."
                    || Path.IsPathRooted(segment)
                    || segment.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                {
                    throw new UnauthorizedAccessException($"Invalid path segment: {segment}");
                }
            }

            var fullPath = Path.GetFullPath(Path.Combine([mainFolder, .. paths.Where(p => !Path.HasExtension(p))]));

            // Defense in depth: the final folder must still be inside this program's storage folder.
            if (!fullPath.StartsWith(mainFolder, StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("Path escapes the program storage folder.");

            if (!Directory.Exists(fullPath))
                Directory.CreateDirectory(fullPath);

            return hasFile ? Path.Combine(fullPath, paths.FirstOrDefault(p => Path.HasExtension(p))!) : fullPath;
        }

        public void DeleteProgramStorageFolder()
        {
            if (!HasAPIAccess)
                throw new UnauthorizedAccessException("Program does not have API access.");

            var mainFolder = Path.Combine(DirectoriesControl.FolderControl.APIStorageDirectory, GetProgramAsFolder());
            if (Directory.Exists(mainFolder))
                Directory.Delete(mainFolder, true);
            OwnedFolders.Clear();
        }

    }
}
