using System.Diagnostics;
using ArcherTools_0._0._1.connection;
using static ArcherTools_0._0._1.DirectoryControl;

namespace ArcherTools_0._0._1.utilities.auth
{
    internal class AuthTokenManager
    {
        private static readonly string TokenFilePath = Path.Combine(DirectoryPath, "auth_token.txt");
        private static readonly TimeSpan TokenDuration = TimeSpan.FromHours(10);

        public string? Token { get; private set; }
        public DateTime Expiration { get; private set; }        

        public AuthTokenManager()
        {
            if (string.IsNullOrEmpty(Token))
            {
                if (!IsTokenValid())
                {
                    Token = Guid.NewGuid().ToString();
                    Expiration = DateTime.UtcNow + TokenDuration;
                    Debug.WriteLine("creating new token");
                    SaveToken(Token);
                }
            }

        }

        public static async Task<int> SendTokenValidationRequest()
        {
            try
            {
                var response = await HttpClientHolder.ValidateAccess();

                if (response == System.Net.HttpStatusCode.OK)
                    return 1;
            }
            catch
            {
                var response = await HttpClientHolder.RequestAccess();
                if (response != System.Net.HttpStatusCode.OK)
                    return -1;

                response = await HttpClientHolder.ValidateAccess();
                if (response == System.Net.HttpStatusCode.OK)
                    return 1;
                else if (response == System.Net.HttpStatusCode.Unauthorized)
                    return 0;

                return -1;
            }
            finally
            {
                _ = HttpClientHolder.ResetHeartbeatTimer();
            }
            return 0;
        }

        public bool IsTokenValid()
        {
            if (!File.Exists(TokenFilePath))
                return false;

            var lines = File.ReadAllLines(TokenFilePath);
            if (lines.Length < 2)
                return false;

            if (DateTime.TryParse(lines[1], out DateTime expiry))
            {
                Token = lines[0];
                Expiration = expiry;
                Debug.WriteLine(Token);
                return DateTime.UtcNow <= Expiration;
            }

            return false;
        }

        public void SaveToken(string token)
        {
            EnsureFolderExists();
            Token = token;
            Expiration = DateTime.UtcNow.Add(TokenDuration);
            File.WriteAllLines(TokenFilePath, new[] { Token, Expiration.ToString("o") });
        }

        public static void ClearToken()
        {
            if (File.Exists(TokenFilePath))
                File.Delete(TokenFilePath);
        }
    }
}
