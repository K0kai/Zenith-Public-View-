namespace ArcherSolutionsServer.Connection.Discord
{
    public static class DiscordWebhook
    {
        /*private static readonly HttpClient client = new HttpClient();
        private static readonly string webhookUrl = Environment.GetEnvironmentVariable("DISCORD_WEBHOOK_URL") ?? string.Empty; // ⬅️ paste yours here
        internal static int ApprovedAuthentication { get; set; } = 0;

        internal static async Task<AuthRequest?> SendAuthRequest(string pcName, string ip, string token = "")
        {
            var CurrentDateTime = DateTime.Now;
            AuthRequest authRequest = new AuthRequest(pcName, ip, token, CurrentDateTime);
            AuthRequestHandler.HandlerInstance.PendingAuthRequests.Add(authRequest);
            var payload = new
            {
                username = "ZenithClient",
                content = $"<@<ADMIN_USER_ID>>\n🔐 Auth request from **{pcName}** at 🕒`{CurrentDateTime:HH:mm:ss}`\nRequest Id: {authRequest.SessionToken}",
                allowed_mentions = new
                {
                    users = new[] { "<ADMIN_USER_ID>" }
                },
            };
            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            if (!AuthRequestHandler.ContinuousHandling)
            {
                try
                {
                    var response = await client.PostAsync(webhookUrl, content);
                    response.EnsureSuccessStatusCode();
                    Console.WriteLine("✅ Auth request sent to Discord!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Failed to send webhook: {ex.Message}");
                    return null;
                }
            }
            return authRequest;
        }*/
    }
}
