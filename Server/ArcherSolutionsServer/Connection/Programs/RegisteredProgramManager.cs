namespace ArcherSolutionsServer.Connection.Programs
{
    public class RegisteredProgramManager
    {
        public static RegisteredProgramManager Instance { get; private set; } = new();

        public List<RegisteredProgram> RegisteredPrograms { get; private set; } = [];

        public int NextProgramID
        {
            get
            {
                if (RegisteredPrograms.Count == 0)
                    return 1;
                return RegisteredPrograms.Max(p => p.ProgramID) + 1;
            }
        }

        public void AddRegisteredProgram(RegisteredProgram program)
        {
            if (RegisteredPrograms.Any(p => p.ProgramID == program.ProgramID))
                throw new InvalidOperationException($"Program with ID {program.ProgramID} is already registered.");
            RegisteredPrograms.Add(program);
        }

        public void RemoveRegisteredProgram(int programID)
        {
            var program = RegisteredPrograms.FirstOrDefault(p => p.ProgramID == programID);
            if (program != null)
            {
                RegisteredPrograms.Remove(program);
            }
        }

        public RegisteredProgram? GetRegisteredProgram(int programID)
        {
            return RegisteredPrograms.FirstOrDefault(p => p.ProgramID == programID);
        }

        public RegisteredProgram? GetRegisteredProgramByKey(string? programKey)
        {
            return RegisteredPrograms.FirstOrDefault(p => p.ProgramKey == programKey);
        }


    }
        
}
