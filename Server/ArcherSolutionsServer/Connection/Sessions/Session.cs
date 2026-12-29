using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace ArcherSolutionsServer.Connection.Sessions
{
    public class Session
    {
        private string _sessionId = string.Empty;
        public string SessionId { get => _sessionId; set { _sessionId = value; OnPropertyChanged(nameof(SessionId)); } }

        private string _sessionToken = string.Empty;
        public string SessionToken { get => _sessionToken; set { _sessionToken = value; OnPropertyChanged(nameof(SessionToken)); } }

        private string? _pcName;
        public string? PcName { get => _pcName; set { _pcName = value; OnPropertyChanged(nameof(PcName)); } }

        private string? _ipAddress;
        public string? IpAddress { get => _ipAddress; set { _ipAddress = value; OnPropertyChanged(nameof(IpAddress)); } }

        private string? _hwid;
        public string? HWID { get => _hwid; set { _hwid = value; OnPropertyChanged(nameof(HWID)); } }

        private DateTime _createdAt = DateTime.UtcNow;
        public DateTime CreatedAt { get => _createdAt; set { _createdAt = value; OnPropertyChanged(nameof(CreatedAt)); } }

        private DateTime _lastSeenAt = DateTime.UtcNow;
        public DateTime LastSeenAt { get => _lastSeenAt; set { _lastSeenAt = value; OnPropertyChanged(nameof(LastSeenAt)); } }

        private bool _isWhitelisted = false;
        public bool IsWhitelisted { get => _isWhitelisted; set { _isWhitelisted = value; OnPropertyChanged(nameof(IsWhitelisted)); } }

        private bool _isBlacklisted = false;
        public bool IsBlacklisted { get => _isBlacklisted; set { _isBlacklisted = value; OnPropertyChanged(nameof(IsBlacklisted)); } }
        private bool _isActive = true;
        public bool IsActive { get => _isActive; set { _isActive = value; OnPropertyChanged(nameof(IsActive)); } }
        private bool _IsSocketConnected = false;
        public bool IsSocketConnected { get => _IsSocketConnected; set { _IsSocketConnected = value; OnPropertyChanged(); } }

        [JsonIgnore]
        public bool PropertyChanged { get; private set; } = false;
        public event PropertyChangedEventHandler? PropertyChangedEvent;
        public event EventHandler Closed;

        public void OnClosed()
        {
            Closed.Invoke(this, EventArgs.Empty);
        }

        public void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged = true;
            PropertyChangedEvent?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public Session(string? pcName = null, string? ipAddress = null, string? hwid = null) : this()
        {
            RandomizeSessionId();
            RandomizeSessionToken();
            PcName = pcName;
            IpAddress = ipAddress;
            HWID = hwid;
        }


        public Session()
        {
            SessionId = Guid.NewGuid().ToString().Substring(0, 15);
            SessionToken = Guid.NewGuid().ToString().Substring(0, 10);
        }

        public void UpdateLastSeen()
        {
            LastSeenAt = DateTime.UtcNow;
        }

        public void RandomizeSessionId()
        {
            SessionId = SessionManager.Instance.ResolveSessionIdCollision(Guid.NewGuid().ToString().Substring(0, 15));
        }

        public void RandomizeSessionToken()
        {
            SessionToken = SessionManager.Instance.ResolveSessionTokenCollision(Guid.NewGuid().ToString().Substring(0, 10));
        }

        public void SetWhitelistStatus(bool status)
        {
            IsWhitelisted = status;
            IsBlacklisted = !status;
        }

        public void SetBlacklistStatus(bool status)
        {
            IsBlacklisted = status;
            IsWhitelisted = !status;
        }

        public void UpdatePcName(string pcName)
        {
            PcName = pcName;
        }

        public void UpdateIpAddress(string ipAddress)
        {
            IpAddress = ipAddress;
        }

        public void UpdateHWID(string hwid)
        {
            HWID = hwid;
        }

        public override string ToString()
        {
            return $"SessionId: {SessionId}, PcName: {PcName}, IpAddress: {IpAddress}, HWID: {HWID}, CreatedAt: {CreatedAt}, LastSeenAt: {LastSeenAt}, IsWhitelisted: {IsWhitelisted}, IsBlacklisted: {IsBlacklisted}";
        }

        public void SerializeToFile(string filePath)
        {
            if (PropertyChanged)
            {
                var json = System.Text.Json.JsonSerializer.Serialize(this);
                File.WriteAllText(filePath, json);
            }
            PropertyChanged = false;
        }

        public static Session? DeserializeFromFile(string filePath)
        {
            if (!File.Exists(filePath))
                return null;
            var json = File.ReadAllText(filePath);
            return System.Text.Json.JsonSerializer.Deserialize<Session>(json);
        }



    }
}
