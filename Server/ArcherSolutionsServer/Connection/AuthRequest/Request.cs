using ArcherSolutionsServer.Connection.Discord;
using ArcherSolutionsServer.Connection.Sessions;

namespace ArcherSolutionsServer.Connection.AuthRequest
{
    public class Request
    {
        public string RequestId { get; private set; } = Guid.NewGuid().ToString().Substring(0, 10);
        public string PcName { get; set; }
        public string IpAddress { get; set; }
        public string HWID { get; set; }
        public bool Approved { get; set; } = false;
        public DateTime RequestTime { get; private set; } = DateTime.UtcNow;
        public Request(string pcName, string ipAddress, string hwid)
        {
            PcName = pcName;
            IpAddress = ipAddress;
            HWID = hwid;
        }

        public static async Task<Session?> CreateShortlivedRequest(string pcName, string ipAddress, string hwid, bool sendDiscordMessage = false)
        {
            var existingSession = SessionManager.Instance.SessionExists(ipAddress, hwid);

            if (existingSession != null && (existingSession?.IsBlacklisted ?? false))
            {
                Console.WriteLine("Session is blacklisted");
                return null;
            }
            Console.WriteLine(existingSession?.ToString());
            if (existingSession != null && (existingSession?.IsWhitelisted ?? false) && Bot.BotInstance?.Config.AuthAllowance == Bot.AuthAllowance.Whitelisted)
            {
                SessionManager.Instance.AddSession(existingSession);

                return existingSession;
            }

            Request authRequest = new Request(pcName, ipAddress, hwid);
            RequestManager.Instance.AddRequest(authRequest);
            var stopWatch = System.Diagnostics.Stopwatch.StartNew();

            if (sendDiscordMessage)
            {
                _ = Bot.BotInstance?.SendRequestMessage($"📢 New request of Id: {authRequest.RequestId} received:\nFrom: {pcName}\nIp Address: {ipAddress}\nHWID: {hwid}");
            }

            while (!authRequest.Approved && stopWatch.ElapsedMilliseconds < TimeSpan.FromSeconds(Bot.BotInstance?.Config.AuthRequestTimeout ?? 60).TotalMilliseconds)
            {
                await Task.Delay(1000);
            }
            if (authRequest.Approved)
            {
                if (existingSession != null)
                {
                    return existingSession;
                }
                var newSession = SessionManager.Instance.GetSessionByProperty("HWID", hwid) as Session;
                if (newSession == null)
                    throw new NullReferenceException("Session cannot be null");
                RequestManager.Instance.RemoveRequest(authRequest);
                return newSession;
            }
            Console.WriteLine("Stopped waiting");
            RequestManager.Instance.RemoveRequest(authRequest);
            return null;
        }
    }
}
