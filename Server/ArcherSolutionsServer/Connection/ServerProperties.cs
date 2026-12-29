using System.Diagnostics;

namespace ArcherSolutionsServer.Connection
{
    public class ServerProperties
    {
        public static ServerProperties Instance { get; } = new ServerProperties();
        public string ServerStatus { get; set; } = "Online";
        public DateTime ServerStartTime { get; set; } = DateTime.UtcNow;
        private int ActiveConnections { get; set; } = 0;
        public Stopwatch TimeElapsed { get; } = Stopwatch.StartNew();

        public ServerProperties()
        {
            TimeElapsed.Restart();
        }

        public override string ToString()
        {
            return $"Status: {ServerStatus}, Active Connections: {ActiveConnections}, Uptime: {TimeElapsed}";
        }

        public static string GetServerTime()
        {
            return DateTime.UtcNow.ToLocalTime().ToString("HH:mm:ss");
        }

        public static string GetServerTimeUtc()
        {
            return DateTime.UtcNow.ToString("HH:mm:ss");
        }

    }
}
