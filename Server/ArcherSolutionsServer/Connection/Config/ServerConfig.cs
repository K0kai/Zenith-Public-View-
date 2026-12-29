using ArcherSolutionsServer.Connection.Discord;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using static ArcherSolutionsServer.Connection.Discord.Bot;

namespace ArcherSolutionsServer.Connection.Config
{
    public class ServerConfig : IConfig
    {
        public event PropertyChangedEventHandler? PropertyChangedEvent;

        public void PropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChangedEvent?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        [CommandProperty(CommandType = "Config")]
        public AuthAllowance AuthAllowance { get; set; } = AuthAllowance.Manual;
        [CommandProperty(CommandType = "Config")]
        public int AuthRequestTimeout { get; set; } = 60;
        private int _heartbeatFrequency { get; set; } = 300;
        [CommandProperty(CommandType = "Config")]
        public int HeartbeatFrequency { get => _heartbeatFrequency; set { _heartbeatFrequency = value; PropertyChanged(nameof(HeartbeatFrequency)); } }
        [CommandProperty(CommandType = "Move")]
        public string BaseDirectoryOverride { get; set; } = string.Empty;
        public OcrJobConfig OcrJob { get; set; } = new OcrJobConfig();
        public class OcrJobConfig : IConfig
        {
            [CommandProperty(CommandType = "Config")]
            public int MaxProcessPerLoop { get; set; } = 1;
            [CommandProperty(CommandType = "Config")]
            public int MaxThreads { get; set; } = Environment.ProcessorCount;
            [CommandProperty(CommandType = "Config")]
            public int QueueLimit { get; set; } = 3;
            [CommandProperty(CommandType = "Config")]
            public bool SplitJobInParts { get; set; } = false;
            [CommandProperty(CommandType = "Config")]
            public int MaxFilesPerParts { get; set; } = 5;

        }
    }
}
