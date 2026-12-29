using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ArcherTools_0._0._1.forms.auxiliary;
using Emgu.CV.CvEnum;
using MimeMapping;
using Timer = System.Threading.Timer;

namespace ArcherTools_0._0._1.connection
{
    public static class HttpClientHolder
    {
        private static readonly HttpClient httpClient = new HttpClient();
        private static string? SessionToken = string.Empty;
        private static string? DNS = Environment.GetEnvironmentVariable("ZENITH_SERVER_HOST") ?? "localhost";
        private static ProtocolType Protocol = ProtocolType.HTTPS;
        private static int? Port = int.TryParse(Environment.GetEnvironmentVariable("ZENITH_SERVER_PORT"), out var p) ? p : 5001;
        private static int HeartbeatFrequency = 300000; // Default to 5 minutes
        private static Timer? HeartbeatTimer { get; set; } = new Timer(SendHeartbeat, null, Timeout.Infinite, HeartbeatFrequency);

        private enum ProtocolType
        {
            HTTP,
            HTTPS
        }

        private static string? GetServerAddress(ProtocolType Protocol)
        {
            if (Protocol == ProtocolType.HTTP)
            {
                return $"http://{DNS}:{Port - 1}";
            }
            else if (Protocol == ProtocolType.HTTPS)
            {
                return $"https://{DNS}:{Port}";
            }
            return null;
        }

        public static async Task<string> GetStatus()
        {
            async Task<string> TryConnect()
            {
                var response = await httpClient.GetAsync(GetServerAddress(Protocol) + "/general/status");
                var status = await response.Content.ReadAsStringAsync();
                Debug.WriteLine(status);
                var jsonResponse = JsonSerializer.Deserialize<dynamic>(status);
                var serverStatus = jsonResponse?.GetProperty("serverStatus").GetString();
                return serverStatus ?? "UNKNOWN";
            }

            try
            {
                Protocol = ProtocolType.HTTPS;
                return await TryConnect();
            }
            catch (HttpRequestException)
            {
                Protocol = ProtocolType.HTTP;
                return await TryConnect();
            }
        }

        private static void SendHeartbeat(object? state)
        {
            void KillProcess(string message)
            {
                HeartbeatTimer?.Change(Timeout.Infinite, Timeout.Infinite);
                DisplayMessageBox.Show(message, "Session Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                Process.GetCurrentProcess().Kill();
            }
            async Task TrySendHeartbeat()
            {
                if (string.IsNullOrEmpty(SessionToken))
                {
                    Debug.WriteLine("Session token is not set. Cannot send heartbeat.");
                    return;
                }
                var formData = new Dictionary<string, string>
                {
                    { "sessionToken", SessionToken }
                };
                var content = new FormUrlEncodedContent(formData);
                var response = await httpClient.PostAsync(GetServerAddress(Protocol) + "/auth/heartbeat", content);
                var jsonResponse = await response.Content.ReadAsStringAsync();

                if (response.StatusCode != HttpStatusCode.OK)
                {                   
                    KillProcess("Session expired or invalid. The application will now close.");
                }
                Debug.WriteLine($"Heartbeat response: {response.StatusCode}");
                Debug.WriteLine(jsonResponse);
            }
            try
            {
                TrySendHeartbeat().Wait();
            }
            catch (Exception ex)
            {
                try
                {
                    if (ex is HttpRequestException)
                    {
                        Protocol = ProtocolType.HTTP;
                        TrySendHeartbeat().Wait();
                    }
                    if (ex is AggregateException)
                    {
                        KillProcess("Failed to send heartbeat to server. The application will now close.");
                    }
                }
                catch
                {
                    KillProcess("Failed to send heartbeat to server. The application will now close.");
                }
            }
        }

        public static async Task ResetHeartbeatTimer()
        {
            if (HeartbeatTimer != null)
            {
                HeartbeatTimer.Change(0, HeartbeatFrequency);
            }
            else
            {
                HeartbeatTimer = new Timer(SendHeartbeat, null, 0, HeartbeatFrequency);
            }
        }

        public static async Task ConfigurateHttpClient()
        {
            async Task TryConfigurate()
            {
                var timeoutResponse = await httpClient.GetAsync(GetServerAddress(Protocol) + "/general/timeout_tolerance");
                var heartbeatResponse = await httpClient.GetAsync(GetServerAddress(Protocol) + "/general/heartbeat_frequency");

                var heartbeatJson = await heartbeatResponse.Content.ReadAsStringAsync();
                var timeoutJson = await timeoutResponse.Content.ReadAsStringAsync();
                Debug.WriteLine(timeoutJson);
                var timeoutObj = JsonSerializer.Deserialize<dynamic>(timeoutJson);
                var heartbeatObj = JsonSerializer.Deserialize<dynamic>(heartbeatJson);
                var timeoutTolerance = timeoutObj?.GetProperty("timeoutTolerance").GetInt32() ?? 60000;
                var heartbeatFrequency = heartbeatObj?.GetProperty("heartbeatFrequency").GetInt32() ?? 300000;
                var timeoutUnit = timeoutObj?.GetProperty("unit").GetString() ?? "milliseconds";
                var heartbeatUnit = heartbeatObj?.GetProperty("unit").GetString() ?? "milliseconds";

                if (timeoutUnit == "seconds")
                {
                    timeoutTolerance *= 1000;
                }
                else if (timeoutUnit == "minutes")
                {
                    timeoutTolerance *= 60000;
                }
                if (heartbeatUnit == "seconds")
                {
                    heartbeatFrequency *= 1000;
                }
                else if (heartbeatUnit == "minutes")
                {
                    heartbeatFrequency *= 60000;
                }                
                HeartbeatFrequency = heartbeatFrequency;
                HeartbeatTimer = new Timer(SendHeartbeat, null, 0, HeartbeatFrequency);
                httpClient.Timeout = TimeSpan.FromMilliseconds(timeoutTolerance);
            }

            try
            {
                Protocol = ProtocolType.HTTPS;
                await TryConfigurate();
            }
            catch (HttpRequestException)
            {
                Protocol = ProtocolType.HTTP;
                await TryConfigurate();
            }

        }
        public static async Task<HttpStatusCode> RequestAccess()
        {
            async Task<HttpStatusCode> Request()
            {
                var pcName = Environment.MachineName;
                var ipAddress = httpClient.GetStringAsync("https://api.ipify.org").Result;
                var hwid = System.Security.Principal.WindowsIdentity.GetCurrent().User?.Value;
                var formData = new Dictionary<string, string>
{
    { "pcName", pcName },
    { "ip", ipAddress },
    { "hwid", hwid ?? string.Empty }
};

                var content = new FormUrlEncodedContent(formData);

                var response = await httpClient.PostAsync(
                    GetServerAddress(Protocol) + "/auth/request_access",
                    content
                );
                var jsonResponse = await response.Content.ReadAsStringAsync();

                Debug.WriteLine(response.StatusCode);
                Debug.WriteLine(jsonResponse);

                var obj = JsonSerializer.Deserialize<dynamic>(jsonResponse);

                SessionToken = obj?.GetProperty("sessionToken").GetString();

                // The server requires the session token in this header on zenith/* endpoints.
                httpClient.DefaultRequestHeaders.Remove("X-Session-Token");
                if (!string.IsNullOrEmpty(SessionToken))
                    httpClient.DefaultRequestHeaders.Add("X-Session-Token", SessionToken);

                return response.StatusCode;
            }
            try
            {
                Protocol = ProtocolType.HTTPS;
                return await Request();
            }
            catch (HttpRequestException)
            {
                Protocol = ProtocolType.HTTP;
                return await Request();
            }
        }

        public static async Task<HttpStatusCode> ValidateAccess()
        {
            async Task<HttpStatusCode> Validate()
            {
                var ip = httpClient.GetStringAsync("https://api.ipify.org").Result;
                var hwid = System.Security.Principal.WindowsIdentity.GetCurrent().User?.Value;

                if (string.IsNullOrEmpty(SessionToken))
                {
                    throw new InvalidOperationException("Session token is not set. Please request access first.");
                }

                if (string.IsNullOrEmpty(ip) || string.IsNullOrEmpty(hwid))
                {
                    throw new InvalidOperationException("IP address or HWID is not available.");
                }
                var formData = new Dictionary<string, string>
                {
                    { "sessionToken", SessionToken },
                    { "ip", ip },
                    { "hwid", hwid ?? string.Empty }
                };

                var content = new FormUrlEncodedContent(formData);


                var response = await httpClient.PostAsync(GetServerAddress(Protocol) + "/auth/validate_access", content);

                Debug.WriteLine(response.StatusCode);

                response.EnsureSuccessStatusCode();

                var jsonResponse = await response.Content.ReadAsStringAsync();

                var obj = JsonSerializer.Deserialize<dynamic>(jsonResponse);

                var message = obj?.GetProperty("message").GetString();              

                return response.StatusCode;
            }
            try
            {
                Protocol = ProtocolType.HTTPS;
                return await Validate();
            }
            catch (HttpRequestException)
            {
                Protocol = ProtocolType.HTTP;
                return await Validate();
            }
        }

        private record FileContent(byte[] stream, string contentType, string fileName, string category);
        public static async Task RequestUploadFile(string FilePath, string category, string? overrideFileName = null)
        {
            var fileBytes = File.ReadAllBytes(FilePath);
            var fileName = Path.GetFileNameWithoutExtension(FilePath);
            var contentType = MimeUtility.GetMimeMapping(FilePath);
            var fileContent = new FileContent(fileBytes, contentType, overrideFileName ?? fileName, category);

            FileContent[] file = new FileContent[] { fileContent };

            var post = await httpClient.PostAsJsonAsync(GetServerAddress(Protocol) + "/zenith/upload-files", file);
            post.EnsureSuccessStatusCode();
            

        }

        public static HttpClient GetHttpClient()
        {
            return httpClient;
        }
    }
}
