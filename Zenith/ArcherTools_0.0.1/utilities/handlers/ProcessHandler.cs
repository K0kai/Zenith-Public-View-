using System.Diagnostics;

namespace ArcherTools_0._0._1.utilities.handlers
{

    internal class ProcessHandler
    {
        public static int RDPConnectionProcessId { get; set; }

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
