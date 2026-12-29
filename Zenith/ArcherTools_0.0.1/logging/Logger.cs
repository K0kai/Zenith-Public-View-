using System.Diagnostics;

namespace ArcherTools_0._0._1.logging
{
    internal class Logger
    {
        internal string? Body;
        internal string? FilePath;
        internal bool QueueActive = false;
        internal Queue<string> LogQueue = new Queue<string>();
        internal static Logger? ActiveLogger = null;


        public Logger(string filePath)
        {
            FilePath = filePath;
            Body = string.Empty;
        }

        public Logger()
        {

        }

        /// <summary>
        /// Logs a message to the log file and the debug console.
        /// </summary>
        /// <param name="message"></param>
        public void Log(string message)
        {
            LogQueue.Enqueue(message);
#if DEBUG
            Debug.WriteLine(message);
#endif

            if (!QueueActive)
            {
                _ = ProcessLogQueue();
            }
        }

        public async Task ProcessLogQueue()
        {
            QueueActive = true;
            while (LogQueue.Count > 0)
            {
                string message = LogQueue.Dequeue();
                Body += message + Environment.NewLine;
                await Task.Delay(15);
            }
            QueueActive = false;
        }

        public void SaveLog()
        {
            try
            {
                if (!Directory.Exists(Path.GetDirectoryName(FilePath)))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
                }
                if (File.Exists(FilePath))
                {
                    File.Delete(FilePath);
                }
                File.WriteAllText(FilePath, Body);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving log: {ex.Message}");
            }
        }

        public void ClearLog()
        {
            Body = string.Empty;
            LogQueue.Clear();
        }

        public void PrintLog()
        {
            Console.WriteLine(Body);
        }


    }
}
