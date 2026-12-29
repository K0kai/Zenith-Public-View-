using System.Diagnostics;

namespace Scout.Shared.Handlers
{


    internal class ProcessHandler
    {

        public static int GetProcessId(string process_name)
        {
            var processes = Process.GetProcessesByName(process_name);

            if (processes.Length > 0)
            {
                return processes[0].Id;
            }

            return 0;
        }

    }
}
