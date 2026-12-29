using ArcherSolutionsServer.Connection.AuthRequest;
using ArcherSolutionsServer.Connection.Discord;
using ArcherSolutionsServer.Connection.Sessions;
using Microsoft.Extensions.Caching.Memory;
using System.Text;

namespace ArcherSolutionsServer.Connection.Endpoints
{
    public static class GeneralAuthenticationEndpoints
    {
        private static int HeartbeatInterval = 5;
        private static MemoryCache? LastHeartbeats { get; set; }

        public static void InitializeHeartbeatCache()
        {
            Bot.BotInstance!.Config.PropertyChangedEvent += BotConfig_PropertyChanged;
            ConfigHeartbeatCache();
        }

        private static void ConfigHeartbeatCache()
        {
            var htbtFrequency = Bot.BotInstance?.Config.HeartbeatFrequency ?? 300;
            var htbtFraction = (int)Math.Round(htbtFrequency * 0.25f);
            LastHeartbeats = new MemoryCache(new MemoryCacheOptions() { SizeLimit = 512, ExpirationScanFrequency = TimeSpan.FromSeconds(htbtFrequency - htbtFraction) });
        }

        private static void BotConfig_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Bot.BotInstance.Config.HeartbeatFrequency))
            {
                ConfigHeartbeatCache();
            }
        }

        public static void MapGeneralAuthenticationEndpoints(this WebApplication app)
        {
            app.MapGet("/auth/ping", () => "Pong from Auth Endpoint");
            app.MapGet("/auth/status", () => new { status = "Auth Endpoint is running", timestamp = DateTime.UtcNow });
            app.MapPost("/auth/heartbeat", async (HttpRequest request) =>
            {
                var form = await request.ReadFormAsync();
                var token = form["sessionToken"].ToString();
                if (string.IsNullOrWhiteSpace(token))
                {
                    return Results.BadRequest(new { error = "sessionToken is required." });
                }

                var heartbeatRegistered = LastHeartbeats?.TryGetValue(token, out _) ?? false;
                if (heartbeatRegistered)
                {
                    return Results.Ok(new { message = "Heartbeat already registered.", timestamp = DateTime.UtcNow });
                }

                var sess = SessionManager.Instance.GetSessionByToken(token);
                if (sess == null)
                {
                    return Results.BadRequest(new { error = "session expired" });
                }
                if (sess.IsBlacklisted)
                {
                    return Results.Unauthorized();
                }
                if (SessionManager.Instance.IsSessionDead(sess.SessionId))
                    return Results.BadRequest(new { error = "session expired" });

                SessionManager.Instance.AddSession(sess);
                SessionManager.Instance.UpdateSessionLastSeen(token);
                Console.WriteLine($"[{ServerProperties.GetServerTime()}] Heartbeat from {sess?.SessionId} - {sess?.PcName}, received");
                var heartbeatRegisterOptions = new MemoryCacheEntryOptions() { AbsoluteExpiration = DateTimeOffset.Now.AddSeconds(30), Size = Encoding.UTF8.GetByteCount(sess?.LastSeenAt.ToString() ?? string.Empty) };
                LastHeartbeats?.Set(token, sess?.LastSeenAt, heartbeatRegisterOptions);
                return Results.Ok(new { message = "Heartbeat received.", timestamp = DateTime.UtcNow });
            }).RequireRateLimiting("UserCooldown");
            app.MapPost("/auth/request_access", async (HttpContext context, HttpRequest request) =>
            {
                try
                {
                    var form = await request.ReadFormAsync();
                    var pcName = form["pcName"].ToString();
                    var ip = form["ip"].ToString();
                    var hwid = form["hwid"].ToString();

                    if (string.IsNullOrWhiteSpace(pcName) || string.IsNullOrWhiteSpace(ip) || string.IsNullOrWhiteSpace(hwid))
                    {
                        return Results.BadRequest(new { error = "pcName, hwid and ip are required." });
                    }

                    var blacklisted = SessionManager.Instance.IsSessionBlacklisted(ip, hwid);
                    if (blacklisted)
                    {
                        return Results.Unauthorized();
                    }
                    var session = await Request.CreateShortlivedRequest(pcName, ip, hwid, sendDiscordMessage: true);
                    if (session == null)
                    {
                        return Results.StatusCode(500);
                    }

                    session.UpdateLastSeen();
                    context.Items.TryAdd("SessionToken", session.SessionToken);
                    return Results.Ok(new
                    {
                        message = "Auth request approved.",
                        sessionToken = session.SessionToken,
                        timestamp = session.CreatedAt
                    });
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing auth request: {ex.Message}");
                    return Results.StatusCode(500);
                }
            });
            app.MapPost("/auth/validate_access", async (HttpRequest request) =>
            {
                var form = await request.ReadFormAsync();
                var ip = form["ip"].ToString();
                var hwid = form["hwid"].ToString();
                var token = form["sessionToken"].ToString();

                if (string.IsNullOrWhiteSpace(ip) || string.IsNullOrWhiteSpace(hwid) || string.IsNullOrWhiteSpace(token))
                {
                    return Results.BadRequest(new { error = "ip, hwid and sessionToken are required." });
                }

                var blacklisted = SessionManager.Instance.IsSessionBlacklisted(ip, hwid);
                if (blacklisted)
                {
                    return Results.Unauthorized();
                }

                var isValid = SessionManager.Instance.ValidateSession(ip, hwid, token);
                if (isValid)
                {
                    Session? session = SessionManager.Instance.GetSessionByToken(token) ?? SessionManager.Instance.GetSessionByProperty("HWID", hwid) as Session;
                    if (session == null)
                    {
                        return Results.BadRequest();
                    }
                    SessionManager.Instance.UpdateSessionLastSeen(session.SessionId);
                    return Results.Ok(new { message = "Session is valid." });
                }
                return Results.Unauthorized();
            }).RequireRateLimiting("UserCooldown");
        }
    }
}
