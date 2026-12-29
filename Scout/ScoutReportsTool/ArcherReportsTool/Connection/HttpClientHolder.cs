using System.Diagnostics;
using System.Net;
using System.Text.Json;
using Scout.FolderControl;
using Scout.Shared.Helpers;
using ScoutProfiles.User;
using Timer = System.Threading.Timer;

namespace Scout.Connection
{
    public static class HttpClientHolder
    {
        private static readonly HttpClient httpClient = new();
        private static string? SessionToken = string.Empty;
        private static readonly string? DNS = Environment.GetEnvironmentVariable("ARCHER_SERVER_HOST") ?? "localhost";
        private static ProtocolType Protocol = ProtocolType.HTTPS;
        private static readonly int? Port = 5001;
        public static int HeartbeatFrequency { get; set; } = 300000; // Default to 5 minutes
        private static Timer? HeartbeatTimer { get; set; }

        private enum ProtocolType
        {
            HTTP,
            HTTPS
        }

        public static void GetDNSAndPort(out string dns, out int port)
        {
            dns = DNS ?? string.Empty;
            port = Port ?? 5001;
        }

        public static async void RequestReport(UserReport report)
        {
            var OPD = new OpenFileDialog
            {
                Filter = "Excel Files|*.xlsx;*.csv|All Files|*.*"
            };
            if (OPD.ShowDialog() == DialogResult.OK)
            {
                var form = new MultipartFormDataContent();
                var filePath = OPD.FileName;
                if (Path.GetExtension(filePath).Contains("csv", StringComparison.OrdinalIgnoreCase))
                {
                    _ = await ExcelHelpers.ConvertCsvToXlsx(filePath);
                }
                form.Add(new StringContent(JsonSerializer.Serialize(report), encoding: System.Text.Encoding.UTF8, "application/json"), "userReport");
                filePath = Path.ChangeExtension(OPD.FileName, ".xlsx");

                using var fileStream = File.OpenRead(filePath);
                var streamContent = new StreamContent(fileStream);
                form.Add(streamContent, "file", Path.GetFileName(filePath));

                var response = await httpClient.PostAsync($"{GetServerAddress(Protocol)}/scout/reports/user_report", form);
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var doc = JsonDocument.Parse(json);
                    var base64 = doc.RootElement.GetProperty("fileBytes").GetString();
                    if (base64 == null)
                    {
                        MessageBox.Show("File sent by the server is null or corrupted", "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    MessageBox.Show("Report successfully processed by the server.", "Message", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                    var reportBytes = Convert.FromBase64String(base64);

                    // Save locally
                    File.WriteAllBytes(Path.Combine(DirectoryControl.ReportsFolder, $"SCOUT_{Path.GetFileName(filePath)}"), reportBytes);


                }
                else
                {
                    MessageBox.Show($"Failed to send report. Status code: {((int)response.StatusCode)}", "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                }
            }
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
            static async Task<string> TryConnect()
            {
                var response = await httpClient.GetAsync(GetServerAddress(Protocol) + "/general/status");
                var status = await response.Content.ReadAsStringAsync();
                Debug.WriteLine(status);
                var jsonResponse = JsonSerializer.Deserialize<dynamic>(status);
                var serverStatus = jsonResponse?.GetProperty("serverStatus").GetString();
                return serverStatus ?? "Offline";
            }

            try
            {
                return await TryConnect();
            }
            catch (HttpRequestException)
            {
                Protocol = ProtocolType.HTTP;
                return await TryConnect();
            }
        }

        private static async void SendHeartbeat(object? state)
        {
            void KillProcess(string message)
            {
                HeartbeatTimer?.Change(Timeout.Infinite, Timeout.Infinite);
                MessageBox.Show(message, "Session Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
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
                    Debug.WriteLine(response.Content);
                    if (response.StatusCode == HttpStatusCode.BadRequest)
                    {
                        KillProcess("Session expired or invalid. The application will now close.");
                    }
                    if (response.StatusCode == HttpStatusCode.Unauthorized)
                    {
                        KillProcess("The server has blocked your request.");
                    }
                }
                Debug.WriteLine($"Heartbeat response: {response.StatusCode}");
                //Debug.WriteLine(jsonResponse);
            }
            try
            {
                await TrySendHeartbeat();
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

        public static void ResetHeartbeatTimer()
        {
            if (HeartbeatTimer != null)
            {
                HeartbeatTimer.Change(0, HeartbeatFrequency);
            }
            else
            {
                HeartbeatTimer?.Dispose();
                HeartbeatTimer = new Timer(SendHeartbeat, null, 0, HeartbeatFrequency);
            }
        }

        public static async Task ConfigurateHttpClient()
        {
            static async Task TryConfigurate()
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
                ServerProperties.Instance.UpdateStatus();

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
            static async Task<HttpStatusCode> Request()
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
                // Debug.WriteLine(jsonResponse);

                var obj = JsonSerializer.Deserialize<dynamic>(jsonResponse);

                SessionToken = obj?.GetProperty("sessionToken").GetString();

                return response.StatusCode;
            }
            try
            {
                return await Request();
            }
            catch (HttpRequestException)
            {
                Protocol = ProtocolType.HTTP;
                return await Request();
            }
        }

        public static async Task<HttpStatusCode> ValidateAccess(bool ControlAccess = false)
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

                if (!ControlAccess)
                    ResetHeartbeatTimer();

                return response.StatusCode;
            }
            try
            {
                return await Validate();
            }
            catch (HttpRequestException)
            {
                Protocol = ProtocolType.HTTP;
                return await Validate();
            }
        }

        public static HttpClient GetHttpClient()
        {
            return httpClient;
        }
    }
}
