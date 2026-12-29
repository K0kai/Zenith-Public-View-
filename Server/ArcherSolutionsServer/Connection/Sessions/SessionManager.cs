using ArcherSolutionsServer.Connection.Discord;
using ArcherSolutionsServer.DirectoriesControl;
using Microsoft.Extensions.Caching.Memory;
using System.Diagnostics;
using System.Reflection;
using static ArcherSolutionsServer.Connection.ServerProperties;

namespace ArcherSolutionsServer.Connection.Sessions
{
    public class SessionManager
    {
        public List<Session> ActiveSessions { get; private set; } = [];
        private static SessionManager _instance = new();
        public static SessionManager Instance => _instance;
        public Timer? CleanDeadSessionsTimer { get; set; }
        public MemoryCache RecentAccessCache { get; private set; } = new MemoryCache(new MemoryCacheOptions
        {
            SizeLimit = 2048,
        });

        private SessionManager()
        {
            CleanDeadSessionsTimer = new Timer(RemoveDeadSessions, null, TimeSpan.Zero, TimeSpan.FromMinutes(10));
            AppDomain.CurrentDomain.ProcessExit += OnProcessExit;
        }

        public Session? GetSessionById(string sessionId, bool CountSerialized = false)
        {
            var sess = ActiveSessions.FirstOrDefault(s => s.SessionId == sessionId);
            if (sess != null)
                return sess;

            if (CountSerialized)
            {
                var serSess = GetAllSerializedSessions().FirstOrDefault(sess => sess.SessionId == sessionId);
                return serSess;
            }
            else
                return sess;
        }

        public void AddSession(Session session)
        {
            lock (ActiveSessions)
            {
                if (GetSessionById(session.SessionId) == null)
                {
                    ActiveSessions.Add(session);
                }
            }
        }

        public List<Session> GetBlacklistedSessions()
        {
            var BlacklistedSessions = new List<Session>();
            var serSessions = GetAllSerializedSessions();
            foreach (var serSession in serSessions.Where(s => s.IsBlacklisted))
            {
                BlacklistedSessions.Add(serSession);
            }
            foreach (var session in ActiveSessions.Where(s => s.IsBlacklisted))
            {
                BlacklistedSessions.Add(session);
            }
            return BlacklistedSessions;
        }

        public bool IsSessionBlacklisted(Session sess)
        {
            var blacklistedSessions = GetBlacklistedSessions();

            return blacklistedSessions.FirstOrDefault(x => x.IpAddress == sess.IpAddress && x.HWID == sess.HWID) != null;
        }

        public bool IsSessionBlacklisted(string ip, string hwid)
        {
            var blacklistedSessions = GetBlacklistedSessions();

            return blacklistedSessions.FirstOrDefault(x => x.IpAddress == ip && x.HWID == hwid) != null;
        }

        public object? GetSessionByProperty(string PropertyName, string PropertyValue)
        {
            var SessType = new Session() { SessionId = string.Empty }.GetType();
            var PropInfo = SessType.GetProperty(PropertyName, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
            if (PropInfo == null) return null;
            return ActiveSessions.FirstOrDefault(s => PropInfo.GetValue(s)?.ToString() == PropertyValue);
        }

        public void RemoveSession(Session? session)
        {
            if (session == null)
                return;

            lock (ActiveSessions)
            {
                session.SerializeToFile(Path.Combine(FolderControl.SessionsDirectory, $"{session.PcName}_{session.SessionId}.json"));
                session.IsSocketConnected = false;
                ActiveSessions.Remove(session);
            }
        }

        public void RemoveSession(string? sessionId)
        {
            if (sessionId == null)
                return;

            lock (ActiveSessions)
            {
                var session = GetSessionById(sessionId);
                if (session != null)
                {
                    session.SerializeToFile(Path.Combine(FolderControl.SessionsDirectory, $"{session.PcName}_{session.SessionId}.json"));
                    session.IsSocketConnected = false;
                    ActiveSessions.Remove(session);
                }
            }
        }

        public void RemoveSessionByToken(string sessionToken)
        {
            lock (ActiveSessions)
            {
                var session = ActiveSessions.FirstOrDefault(x => x.SessionToken == sessionToken);
                if (session != null)
                {
                    session.SerializeToFile(Path.Combine(FolderControl.SessionsDirectory, $"{session.PcName}_{session.SessionId}.json"));
                    session.IsSocketConnected = false;
                    ActiveSessions.Remove(session);
                }
            }
        }

        public bool CheckIfSessionIdCollides(string sessionId)
        {
            var SerializedSessions = GetAllSerializedSessions();
            return ActiveSessions.Any(s => s.SessionId == sessionId) || SerializedSessions.Any(s => s.SessionId == sessionId);
        }

        public bool CheckIfSessionTokenCollides(string token)
        {
            var SerializedSessions = GetAllSerializedSessions();
            return ActiveSessions.Any(s => s.SessionToken == token) || SerializedSessions.Any(s => s.SessionToken == token);
        }

        public string ResolveSessionIdCollision(string sessionId)
        {
            var SerializedSessions = GetAllSerializedSessions();
            var Sessions = ActiveSessions;

            lock (ActiveSessions)
            {
                while (Sessions.Any(x => x.SessionId == sessionId) && SerializedSessions.Any(x => x.SessionId == sessionId))
                {
                    sessionId = Guid.NewGuid().ToString().Substring(0, 15);
                }
            }

            return sessionId;
        }

        public string ResolveSessionTokenCollision(string token)
        {
            var SerializedSessions = GetAllSerializedSessions();
            var Sessions = ActiveSessions;

            lock (ActiveSessions)
            {
                while (Sessions.Any(x => x.SessionToken == token) && SerializedSessions.Any(x => x.SessionToken == token))
                {
                    token = Guid.NewGuid().ToString().Substring(0, 10);
                }
            }

            return token;
        }

        public void UpdateSessionLastSeen(string sessionId)
        {
            var session = GetSessionById(sessionId);

            if (session == null)
                session = ActiveSessions.FirstOrDefault(x => x.SessionToken == sessionId);

            session?.UpdateLastSeen();
        }

        public Session? GetSessionByToken(string? sessionToken)
        {
            if (sessionToken == null)
                return null;

            var session = ActiveSessions.FirstOrDefault(x => x.SessionToken == sessionToken);

            if (session != null) return session;

            var serializedSessions = GetAllSerializedSessions();

            return session = serializedSessions.FirstOrDefault(s => s.SessionToken == sessionToken);
        }

        public bool IsSessionDead(string sessionId)
        {
            // 1. Check active sessions first (fast)
            var sess = ActiveSessions.FirstOrDefault(s => s.SessionId == sessionId);

            // 2. If not active, check cached serialized sessions
            if (sess == null)
            {
                if (!RecentAccessCache.TryGetValue("SerializedSessions", out List<Session>? cachedSessions))
                {
                    // Only load from disk if cache is empty
                    cachedSessions = GetAllSerializedSessions();
                }
                sess = cachedSessions?.FirstOrDefault(s => s.SessionId == sessionId);
            }

            if (sess == null) return false;

            // 3. Calculate idle time
            const int graceSeconds = 120;
            double heartbeat = Bot.BotInstance?.Config.HeartbeatFrequency ?? 500;
            var maxIdleTime = TimeSpan.FromSeconds(heartbeat + graceSeconds);

            var now = DateTime.UtcNow;
            return ((now - sess.LastSeenAt.ToUniversalTime()) > maxIdleTime && ServerProperties.Instance.ServerStartTime < sess.LastSeenAt) && !sess.IsSocketConnected;
        }

        public void RemoveDeadSessions(object? state)
        {
            Queue<Session> FailedToRemoveSession = new();
            var CleanedCount = 0;
            Session? currentSess = null;
            try
            {
                lock (ActiveSessions)
                {
                    var DeadSessions = ActiveSessions.Where(s => IsSessionDead(s.SessionId)).ToList();
                    if (DeadSessions.Count == 0)
                    {
                        Console.WriteLine($"[{GetServerTime()}] No sessions to clean.");
                        return;
                    }

                    foreach (var session in DeadSessions)
                    {
                        currentSess = session;
                        Console.WriteLine($"[{GetServerTime()}] Removing dead session: {session.SessionId} - {session.PcName}, Last Seen: {session.LastSeenAt.ToLocalTime()}");
                        try
                        {
                            RemoveSession(session);
                            CleanedCount++;
                        }
                        catch
                        {
                            FailedToRemoveSession.Enqueue(session);
                        }
                    }
                    Console.WriteLine($"[{GetServerTime()}] Cleaned {CleanedCount} dead sessions.");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{GetServerTime()}] Error removing dead sessions: {ex.Message}");
                if (currentSess != null)
                    FailedToRemoveSession.Enqueue(currentSess);
            }
            if (FailedToRemoveSession.Count > 0)
            {
                CleanedCount = 0;
                var Tolerance = 10;
                while (FailedToRemoveSession.Count > 0 && Tolerance > 0)
                {
                    var sess = FailedToRemoveSession.Dequeue();
                    var Success = false;
                    var InnerTolerance = 5;
                    while (!Success && InnerTolerance > 0)
                    {
                        try
                        {
                            RemoveSession(sess);
                            Success = true;
                            CleanedCount++;

                        }
                        catch
                        {
                            Success = false;
                            InnerTolerance--;
                            Tolerance--;
                        }
                    }
                }
                Console.WriteLine($"[{GetServerTime()}] Post cleaned {CleanedCount} dead sessions.");
            }
        }

        public bool ValidateSession(string ip, string hwid, string token)
        {
            var session = ActiveSessions.FirstOrDefault(s => s.SessionToken == token && s.IpAddress == ip && s.HWID == hwid && !s.IsBlacklisted);
            var serSession = GetAllSerializedSessions().FirstOrDefault(s => s.SessionToken == token && s.IpAddress == ip && s.HWID == hwid && !s.IsBlacklisted);
            return session != null || serSession != null;
        }

        public Session? SessionExists(string ip, string hwid)
        {
            var SerializedSessions = GetAllSerializedSessions();
            var SerializedSession = SerializedSessions.FirstOrDefault(s => s.IpAddress == ip && s.HWID == hwid);
            var ActiveSession = ActiveSessions.FirstOrDefault(s => s.IpAddress == ip && s.HWID == hwid);
            return ActiveSession ?? SerializedSession;
        }

        public bool SessionExistsBool(string ip, string hwid)
        {
            return SessionExists(ip, hwid) != null;
        }

        public List<Session> GetSessionsByCreationDate(DateTime date)
        {
            return ActiveSessions.Where(s => s.CreatedAt.Date == date.Date).ToList();
        }

        public List<Session> GetSessionsByWhitelisted(bool status)
        {
            return ActiveSessions.Where(s => s.IsWhitelisted == status).ToList();
        }

        public List<Session> GetSessionsByBlacklisted(bool status)
        {
            return ActiveSessions.Where(s => s.IsBlacklisted == status).ToList();
        }

        private void OnProcessExit(object? sender, EventArgs e)
        {
            SerializeAllSessions();
        }

        public void SerializeAllSessions()
        {
            var SessionsFolder = FolderControl.SessionsDirectory;
            if (Directory.Exists(SessionsFolder))
            {
                foreach (var session in ActiveSessions.Where(p => p.PropertyChanged))
                {
                    session.SerializeToFile(Path.Combine(SessionsFolder, $"{session.PcName}_{session.SessionId}.json"));
                }
            }
            else
            {
                Directory.CreateDirectory(SessionsFolder);
            }
        }

        public List<Session> GetAllSerializedSessions()
        {
            var SessionsFolder = FolderControl.SessionsDirectory;

            Debug.WriteLine(SessionsFolder);

            if (string.IsNullOrWhiteSpace(SessionsFolder) || !Directory.Exists(SessionsFolder))
            {
                Console.WriteLine($"[Warning] Sessions directory not found: {SessionsFolder}");
                return new List<Session>();
            }

            var sessionFiles = Directory.GetFiles(SessionsFolder, "*.json");

            var SerializedSessions = new List<Session>();

            var CacheExists = RecentAccessCache.TryGetValue("SerializedSessions", out List<Session>? CachedSessions);

            if (CacheExists && sessionFiles.Length == (CachedSessions?.Count ?? 0))
            {
                return CachedSessions ?? new List<Session>();
            }

            foreach (var file in sessionFiles)
            {
                try
                {
                    var json = File.ReadAllText(file);
                    var session = System.Text.Json.JsonSerializer.Deserialize<Session>(json);
                    if (session != null && !ActiveSessions.Any(s => s.SessionId == session.SessionId))
                    {
                        var SessionExists = ActiveSessions.Any(s => s.SessionToken == session.SessionToken && s.IpAddress == session.IpAddress && s.HWID == session.HWID && !s.IsBlacklisted);
                        if (session != null && !SessionExists)
                            SerializedSessions.Add(session);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deserializing session from file {file}: {ex.Message}");
                }
            }

            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSize(SerializedSessions.Count)
                .SetSlidingExpiration(TimeSpan.FromMinutes(20));

            RecentAccessCache.Set("SerializedSessions", SerializedSessions, cacheEntryOptions);
            return SerializedSessions;
        }

        public override string ToString()
        {
            return $"ActiveSessions Count: {ActiveSessions.Count}";
        }

    }
}
