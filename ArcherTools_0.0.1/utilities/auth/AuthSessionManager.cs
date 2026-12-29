using System.Diagnostics;

namespace ArcherTools_0._0._1.utilities.auth
{
    internal static class AuthSessionManager
    {
        internal static async Task CheckValidityTask(TcpRequestSender auth)
        {
            Stopwatch Clock = new();
            Clock.Start();
            while (true)
            {
                if (Clock.Elapsed.Minutes >= 15)
                {
                    var resp = await auth.TryReauth();
                    if (!resp.Equals("AUTH_SUCCESS", StringComparison.OrdinalIgnoreCase))
                    {
                        Process.GetCurrentProcess().Kill();
                    }
                    Clock.Restart();
                }

                await Task.Delay(300000);
            }
        }
    }
}
