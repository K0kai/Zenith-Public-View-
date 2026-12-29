using ArcherSolutionsServer.Connection.Discord;

namespace ArcherSolutionsServer.Connection.Endpoints
{
    public static class GeneralServerEndpoints
    {
        public static void MapGeneralEndpoints(this WebApplication app)
        {
            app.MapGet("/general/ping", () => "Pong from General Endpoint");
            app.MapGet("/general/status", () => ServerProperties.Instance);
            app.MapGet("/general/timeout_tolerance", () => new { timeoutTolerance = Bot.BotInstance?.Config.AuthRequestTimeout, unit = "seconds" });
            app.MapGet("/general/heartbeat_frequency", () => new { heartbeatFrequency = Bot.BotInstance?.Config.HeartbeatFrequency, unit = "seconds" });
        }
    }
}
