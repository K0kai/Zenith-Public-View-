namespace ScoutProfiles.User
{
    public static class EmployeeTopLevel
    {

        public static bool ContainsUsername(this IEnumerable<Employee> enumerable, string Input)
        {
            return enumerable.Select(x => x.Username).Any(x => x == Input);
        }

        public static bool TryGetFullName(this IEnumerable<Employee> enumerable, string Input, out string? FullName)
        {
            Input = Input.Trim();
            FullName = enumerable.FirstOrDefault(x => x.Username == Input)?.GetFullName() ?? Input;
            return enumerable.FirstOrDefault(x => x.Username == Input) != null;
        }

        public class Employee
        {
            public string? Username { get; set; }
            public string? Shift { get; set; }
            public string? FirstName { get; set; }
            public string? LastName { get; set; }


            public Employee() { }

            public Employee(string username, string firstName, string lastName, string shift) : this()
            {
                Username = username;
                FirstName = firstName;
                LastName = lastName;
                Shift = shift;
            }

            public string GetFullName()
            {
                if (!string.IsNullOrEmpty(FirstName) && string.IsNullOrEmpty(LastName))
                    return FirstName;
                else if (string.IsNullOrEmpty(FirstName) && !string.IsNullOrEmpty(LastName))
                    return LastName;
                else if (!string.IsNullOrEmpty(FirstName) && !string.IsNullOrEmpty(LastName))
                    return $"{FirstName} {LastName}";
                else
                    return Username ?? "no_user";
            }

            public override string ToString()
            {
                return Username ?? "no_user";
            }
        }

    }
}
