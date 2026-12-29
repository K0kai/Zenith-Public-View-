using System.Diagnostics;
using System.Net.Sockets;
using System.Text;

namespace ArcherTools_0._0._1.utilities.auth
{
    internal class TcpRequestSender
    {
        private readonly string ServerDNS = Environment.GetEnvironmentVariable("ZENITH_SERVER_HOST") ?? "localhost";
        private readonly int ServerPort = int.TryParse(Environment.GetEnvironmentVariable("ZENITH_AUTH_PORT"), out var p) ? p : 59123;

        public TcpRequestSender() { }

        public string SendAuthRequest(string token)
        {
            string content = Environment.MachineName + "|" + token + "|" + "AUTH";            
            using TcpClient client = new TcpClient();
            try
            {
                client.Connect(ServerDNS, ServerPort);
            }
            catch (SocketException ex)
            {
                Debug.WriteLine($"Error connecting to server: {ex.Message}");
                //AuthTokenManager.SetSessionToken(string.Empty);
                return "SERVER_OFFLINE";
            }
            using NetworkStream stream = client.GetStream();

            byte[] data = Encoding.UTF8.GetBytes(content);
            stream.Write(data, 0, data.Length);

            byte[] buffer = new byte[1024];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);
            string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);

            return response;
        }

        public string SendServerRequest(string token, string method)
        {
            string content = Environment.MachineName + "|" + token + "|" + method;
            using TcpClient client = new TcpClient();
            try
            {
                client.Connect(ServerDNS, ServerPort);
            }
            catch (SocketException ex)
            {
                Debug.WriteLine($"Error connecting to server: {ex.Message}");
                return "Connection failed";
            }

            using NetworkStream stream = client.GetStream();

            byte[] data = Encoding.UTF8.GetBytes(content);
            stream.Write(data, 0, data.Length);

            byte[] buffer = new byte[1024];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);
            string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);

            return response;

        }


        public Task<string> TryLogin()
        {
            try
            {
                AuthTokenManager tokenManager = new AuthTokenManager();
                var response = SendAuthRequest(tokenManager.Token);
                return Task.FromResult(response);
            }
            catch (Exception)
            {
                return Task.FromResult(string.Empty);
            }
        }

        public async Task<string> TryPing()
        {
            try
            {
                AuthTokenManager tokenManager = new AuthTokenManager();
                var response = SendServerRequest(tokenManager.Token, "ping|zenith_tool");
                if (!response.Equals("ONLINE", StringComparison.OrdinalIgnoreCase))
                {
                    response = "OFFLINE";
                }
                return response;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                Debug.WriteLine(ex.StackTrace);
                return "PING_ERROR";
            }
        }

        public Task<string> TryCheckUpdate(string version)
        {
            try
            {
                AuthTokenManager tokenManager = new AuthTokenManager();
                var response = SendServerRequest(tokenManager.Token, "UPDATE?" + version);
                return Task.FromResult(response);
            }
            catch (Exception)
            {
                return Task.FromResult("SERVER_OFFLINE");
            }
        }


        public Task<string> TryReauth()
        {
            try
            {
                AuthTokenManager tokenManager = new AuthTokenManager();
                var response = SendServerRequest(tokenManager.Token, "REAUTH");
                return Task.FromResult(response);
            }
            catch (Exception)
            {
                return Task.FromResult("AUTH_FAILED");
            }
        }
    }
}
