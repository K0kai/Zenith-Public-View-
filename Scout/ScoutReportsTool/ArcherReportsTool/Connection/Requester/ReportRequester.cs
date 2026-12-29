using System.Text.Json;
using Scout.FolderControl;
using Scout.Shared.Helpers;
using ScoutProfiles.User;

namespace Scout.Connection.Requester
{

    public class ReportRequester(HttpClient httpClient, string prefixUrl)
    {
        public HttpClient HttpClient = httpClient;
        public string? ServerDNS { get; set; }
        public int Port { get; set; } = 0;
        public string PrefixUrl = prefixUrl;

        public class UserReportRequest
        {
            public UserReport? ReportProfile { get; set; }
            public string? FileBase64 { get; set; }
            public string? FileName { get; set; }

            public UserReportRequest() { }

            public UserReportRequest(UserReport reportProfile, string file64Base, string? fileName)
            {
                ReportProfile = reportProfile;
                FileBase64 = file64Base;
                FileName = fileName;
            }
        }
        public async void RequestReport(UserReport report)
        {
            using var OPD = new OpenFileDialog();
            OPD.Filter = "Excel Files|*.xlsx;*.csv|All Files|*.*";
            if (OPD.ShowDialog() == DialogResult.OK)
            {
                var form = new MultipartFormDataContent();
                var filePath = OPD.FileName;
                if (Path.GetExtension(filePath).Contains("csv", StringComparison.OrdinalIgnoreCase))
                {
                    _ = await ExcelHelpers.ConvertCsvToXlsx(filePath);
                }
                form.Add(new StringContent(JsonSerializer.Serialize(report), encoding: System.Text.Encoding.UTF8, "application/json"), "reportProfile");
                filePath = Path.ChangeExtension(OPD.FileName, ".xlsx");

                using var fileStream = File.OpenRead(filePath);
                var streamContent = new StreamContent(fileStream);
                form.Add(streamContent, "file", Path.GetFileName(filePath));

                var response = await HttpClient.PostAsync($"http://{ServerDNS}:{Port}/{PrefixUrl}", form);
                if (response.IsSuccessStatusCode)
                {
                    var responseString = response.Content.ReadAsStringAsync().Result;
                    MessageBox.Show("Report successfully processed by the server.");
                    var reportBytes = await response.Content.ReadAsByteArrayAsync();

                    // Save locally
                    File.WriteAllBytes(Path.Combine(DirectoryControl.ReportsFolder, $"SCOUT_{Path.GetFileName(filePath)}"), reportBytes);


                }
                else
                {
                    MessageBox.Show($"Failed to send report. Status code: {response.StatusCode}");
                }

            }
        }
    }
    public enum ReportLocation
    {
        HistorySearch,
        ReportsPalletPutaway,
    }

    public class ReportExtractionResult
    {
        public bool IsSuccess { get; set; } = false;
        public Exception? Exception { get; set; }

    }




    /*public async Task<ReportExtractionResult> ExtractReportFromPowerhouse()
    {
        var result = new ReportExtractionResult();
        var PwhMovement = new PowerHouseMovement();
        var ips = PwhMovement.InputSimulator;
        var PowerhouseScreen = WindowHandler.GetScreenFromProcessName("mstsc");


        try
        {
            if (Settings == null)
            {
                result.IsSuccess = false;
                result.Exception = null;
                Debug.WriteLine($"Settings cannot be null");
                return result;
            }

            var TryGetOwner = Settings.Arguments.TryGetValue("Owner", out string? Owner);
            var TryGetLocation = Settings.Arguments.TryGetValue("Location", out string? Location);
            await Task.Delay(3000, CancellationToken);

            await PreInitAsync(CancellationToken);

            await PwhMovement.TravelTo(CommonPwhWindows.HistorySearch, new Point(125, 50), 0.8);
            await Task.Delay(1000);
            await PwhMovement.PWHClickAt(PwhImageCategory.PwhWindows, "HistorySearch_Header", new Point(125, 50), 0.8);

            var DateTimeNormalized = Settings.ReportTime.ToString("MM/dd/yy");
            var NormalizedDtNoSlash = DateTimeNormalized.Replace("/", "");
            await Delay(1000);
            ips.Keyboard.TextEntry(NormalizedDtNoSlash);
            await Delay();
            TabBetween(1);
            await Delay();
            ips.Keyboard.TextEntry(NormalizedDtNoSlash);
            TabBetween(6);
            await Delay();
            TabBetween(3);
            if (TryGetOwner)
                ips.Keyboard.TextEntry($"{Owner}");
            TabBetween(9);
            if (TryGetLocation)
                ips.Keyboard.TextEntry($"{Location}");
            await Delay();
            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
            await Task.Delay(10000);
            await Delay(2000);
            await Delay();
            await PwhMovement.TravelTo(CommonPwhWindows.FileExport);
            await Delay();
            await Task.Delay(3000);

            TabBetween(4);
            for (int i = 0; i < 2; i++)
            {
                await Delay();
                ips.Keyboard.TextEntry('D');
                await Task.Delay(250);
            }
            await Delay();
            TabBetween(6);
            var FileName = $"{ReportName}_{ReportId}";
            ips.Keyboard.TextEntry(FileName);
            await Delay();
            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);

            var FileSaveSuccessful = await FileExportedSuccessfully(CancellationToken, true);

            if (FileSaveSuccessful)
            {
                await Delay();
                ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
            }

            await PwhMovement.PWHClickAt(PwhImageCategory.WindowsOS, "Taskbar_Explorer", new Point(5, 2), 0.85);

            var inactiveClick = await PwhMovement.PWHClickAt(PwhImageCategory.WindowsOS, "Documents_Inactive", new Point(50, 2));
            if (!inactiveClick)
                await PwhMovement.PWHClickAt(PwhImageCategory.WindowsOS, "Documents_Active", new Point(50, 2));

            await Task.Delay(1500);
            TabBetween(8);
            ips.Keyboard.TextEntry(FileName);
            await Task.Delay(1500);
            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
            await Task.Delay(1000);
            for (int i = 0; i < 2; i++)
            {
                ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.DOWN);
                await Task.Delay(500);
            }
            for (int i = 0; i < 3; i++)
            {
                ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                await Task.Delay(250);
            }
            ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.MENU, InputSimulatorEx.Native.VirtualKeyCode.F4);
            await Task.Delay(5000);
            Process.Start("explorer.exe", $@"{MainReportDirectory}");
            await Task.Delay(1250);
            ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_V);
            await Task.Delay(7000);

            var ReportResult = await MakeReport(FileName);
            result.IsSuccess = false;
            result.Exception = new Exception($"Failed to make report, please check the logs");
            return result;

        }
        catch (Exception ex)
        {
            result.IsSuccess = false;
            result.Exception = ex;
            Debug.WriteLine(ex.StackTrace);
            return result;
        }


    }*/


}


