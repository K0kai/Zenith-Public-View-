using OfficeOpenXml.Table;
using ScoutProfiles.Json.Converter;
using ScoutProfiles.Tables;
using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using static ScoutProfiles.User.EmployeeTopLevel;

namespace ScoutProfiles.User
{
    public class UserReport : ICloneable
    {
        public static string MainReportDirectory { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Archer Tools", "Scout", "UserReport");

        public static string SavedReportProfilesDirectory { get; } = Path.Combine(MainReportDirectory, "Saved");

        public List<Employee> Employees { get; set; } = new List<Employee>();
        public string ReportId { get; set; } = string.Empty;
        public string ReportName { get; set; } = string.Empty;
        private CancellationTokenSource CancellationTokenSource { get; set; }
        private CancellationToken CancellationToken { get; set; }
        public UserReportSettings? Settings { get; set; }

        public class UserReportSettings : ICloneable
        {
            public Dictionary<string, string> Arguments { get; set; } = new Dictionary<string, string>();
            public bool RepeatProcess { get; set; } = false;
            public bool WarnBeforeRestarting { get; set; } = true;
            public bool IncludeUsersNotInList { get; set; } = false;
            public bool MergeDuplicatesAndSum { get; set; } = false;
            public List<ExcelColumn> Headers { get; set; } = new List<ExcelColumn>();
            public List<ICustomTable> CustomTables { get; set; } = new();
            public List<Filter> Filters { get; set; } = new();
            public TableStyles TableStyle { get; set; } = new();
            public PivotTableStyles PivotTableStyle { get; set; } = new();
            public int FrequencyInSeconds { get; set; } = 60;
            public DateOnly ReportTime { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
            [JsonIgnore]
            public TimeZoneInfo TimeZone { get; set; } = TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time");
            public string ActivityTime { get; set; } = DateTime.UtcNow.ToString("hh:00:00");
            public string[]? ActivityRange { get; set; } = null;
            public bool SyncTime { get; set; } = false;
            public UserReportSettings()
            {
                ActivityTime = TimeZoneInfo.ConvertTime(DateTime.UtcNow, TimeZone).ToString("hh:00:00");
            }
            public UserReportSettings(bool repeatProcess, List<Tables.ExcelColumn> tableHeadersToReport, int frequencyInSeconds) : this()
            {
                RepeatProcess = repeatProcess;
                Headers = tableHeadersToReport;
                FrequencyInSeconds = frequencyInSeconds;
            }

            public object Clone()
            {
                var objectType = this.GetType();
                var newInstance = Activator.CreateInstance(objectType) ?? new UserReportSettings();
                var properties = objectType.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance).Where(p => p.CanWrite && p.CanRead);

                foreach (var prop in properties)
                {
                    var value = prop.GetValue(this, null);

                    if (value is ICloneable cloneable)
                    {
                        prop.SetValue(newInstance, cloneable.Clone());
                    }
                    else
                    {
                        prop.SetValue(newInstance, value);
                    }
                }

                return newInstance;
            }
        }

        public UserReport()
        {
            CancellationTokenSource = new CancellationTokenSource();
            CancellationToken = CancellationTokenSource.Token;
            ReportId = $"{Guid.NewGuid().ToString().Substring(0, 5)}";
            ReportName = $"UserReport_";
            SplitActivityToRange();
        }

        public UserReport(string reportId, string reportName) : this()
        {
            ReportId = reportId;
            ReportName = reportName;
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
        public void CancelReport()
        {
            CancellationTokenSource.Cancel();
        }

        public PivotTableStyles ConvertTableStyleToPivotStyle(TableStyles tableStyles)
        {
            var pivotTableType = typeof(PivotTableStyles);

            var pivotStyle = pivotTableType.GetEnumValues().OfType<PivotTableStyles>().FirstOrDefault(x => x.ToString() == tableStyles.ToString());
            return pivotStyle;
        }

        public void SyncTime(bool ForceSync = false)
        {
            if (Settings?.SyncTime ?? false || ForceSync)
            {
                if (Settings != null)
                    Settings.ReportTime = DateOnly.Parse(DateTime.Today.ToString("d", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
            }
        }

        public void ApplyTimeZoneToTime(TimeZoneInfo Zone, DateTime UtcTime)
        {
            if (Settings != null)
                Settings.ActivityTime = TimeZoneInfo.ConvertTimeFromUtc(UtcTime, Zone).ToString("hh:mm:ss");
        }

        public async Task RepeatReport()
        {
            while (!CancellationToken.IsCancellationRequested)
            {
                await Task.Delay(Settings?.FrequencyInSeconds ?? 60);
            }
        }

        public void SplitActivityToRange()
        {
            if (Settings == null)
                return;


            Settings.ActivityRange = new string[2];

            var SplitRange = Settings.ActivityTime.Split('-');
            if (SplitRange?.Length == 2)
            {
                _ = DateTime.TryParse(SplitRange[0].Trim(), out var time);
                Settings.ActivityRange[0] = time.ToString("HH");
                _ = DateTime.TryParse(SplitRange[1].Trim(), out time);
                Settings.ActivityRange[1] = time.ToString("HH");
                Debug.WriteLine(string.Join(',', Settings.ActivityRange));
            }
            else
            {
                _ = DateTime.TryParse(Settings.ActivityTime.Trim(), out var time);
                Settings.ActivityRange[0] = time.ToString("HH");
                Settings.ActivityRange[1] = time.ToString("HH");
            }
        }

        public async Task SerializeToFileAsync()
        {
            JsonSerializerOptions jsonSerializerOptions = new() { WriteIndented = true, IgnoreReadOnlyFields = true, IgnoreReadOnlyProperties = true, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
            JsonSerializerOptions options = jsonSerializerOptions;
            options.Converters.Add(new ColorJsonConverter());

            if (!Directory.Exists(SavedReportProfilesDirectory))
                Directory.CreateDirectory(SavedReportProfilesDirectory);

            var FileName = $"{ReportName}_{ReportId}.json";
            try
            {
                var Json = JsonSerializer.Serialize(this, options);
                var FilePath = Path.Combine(SavedReportProfilesDirectory, FileName);
                await File.WriteAllTextAsync(FilePath, Json);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"{ex.Message} \n {ex.StackTrace}");
            }
        }

        public static UserReport? DeserializeFromFile(string filePath)
        {
            if (!Directory.Exists(MainReportDirectory))
                Directory.CreateDirectory(MainReportDirectory);
            try
            {
                JsonSerializerOptions jsonSerializerOptions = new() { WriteIndented = true, IgnoreReadOnlyFields = true, IgnoreReadOnlyProperties = true, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
                JsonSerializerOptions options = jsonSerializerOptions;
                var json = File.ReadAllText(filePath);
                var obj = JsonSerializer.Deserialize<UserReport>(json, options);
                return obj;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"{ex.Message} \n {ex.StackTrace}");
                return null;
            }
        }

        public object Clone()
        {
            var objectType = this.GetType();

            var newInstance = Activator.CreateInstance(objectType) ?? new UserReport();

            var objectProperties = objectType.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance).Where(x => x.CanRead && x.CanWrite);
            foreach (var property in objectProperties)
            {
                var value = property.GetValue(this);
                if (value is ICloneable cloneable)
                {
                    property.SetValue(newInstance, cloneable.Clone());
                }
                else
                {
                    property.SetValue(newInstance, value);
                }
            }

            return newInstance;

        }
    }
}
