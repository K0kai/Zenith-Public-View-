using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using ArcherTools_0._0._1.attributes;
using ArcherTools_0._0._1.classes;
using ArcherTools_0._0._1.interfaces;
using ArcherTools_0._0._1.utilities.handlers;
using Microsoft.Office.Interop.Outlook;
using static ArcherTools_0._0._1.DirectoryControl;
using static ArcherTools_0._0._1.office.OutlookHandler;
using Exception = System.Exception;
namespace ArcherTools_0._0._1.office
{
    public enum AssociatedTask
    {
        None,
        Receiving,
        Report,
    }
    public class EmailProfile : ISerializableObject, ICloneable
    {
        public static List<Regex> CommandSyntaxes = new List<Regex>() { new Regex(@"<require:\s*(\w+)\s*/>", RegexOptions.IgnoreCase), new Regex(@"<selectEmail:\s*(\w+)\s*/>", RegexOptions.IgnoreCase), new Regex(@"<selectContainer:\s*(\w+)\s*/>", RegexOptions.IgnoreCase) };
        [CloneIgnore]
        public static BindingList<EmailProfile> Profiles { get; set; } = new BindingList<EmailProfile>(); // List of email profiles
        [CloneIgnore]
        public static bool InitDeserialized { get; set; } = false;
        public string ProfileName { get; set; } = string.Empty; // Name of the email profile
        public string? ProfileNickname { get; set; } = string.Empty; // Optional nickname for the profile
        public string To { get; set; } = string.Empty; // Recipient email address
        public string Subject { get; set; } = string.Empty; // Email subject line
        public string Body { get; set; } = string.Empty; // Email body content
        public string Cc { get; set; } = string.Empty; // Carbon copy recipients
        public string Bcc { get; set; } = string.Empty; // Blind carbon copy recipients
        public List<string>? Attachments { get; set; } = new List<string>();// Attachments to include in the email
        [CloneIgnore]
        [JsonIgnore]
        public MailItem? ForwardEmail { get; set; }
        public OlImportance Importance { get; set; } = OlImportance.olImportanceNormal; // Email importance level (e.g., Low, Normal, High)
        [CloneIgnore]
        [JsonIgnore]
        public string FileName { get => $"{ProfileName}{(!string.IsNullOrEmpty(ProfileNickname) ? "-" : "")}{ProfileNickname}"; set => throw new NotImplementedException(); }
        [CloneIgnore]
        [JsonIgnore]
        public string FilePath { get => Path.Combine(AppEmailProfilesFolder, FileName); set => throw new NotImplementedException(); }
        public AssociatedTask? AssociatedTask { get; set; } = office.AssociatedTask.None;// Associated task for the email profile        

        public EmailProfile() { }

        public EmailProfile(string profileName, string profileNickname, string to, string subject, string body, string cc = "", string bcc = "", List<string>? attachments = null, OlImportance importance = OlImportance.olImportanceNormal, AssociatedTask Task = office.AssociatedTask.None)
        {
            ProfileName = profileName;
            ProfileNickname = profileNickname;
            To = to;
            Subject = subject;
            Body = body;
            Cc = cc;
            Bcc = bcc;
            Attachments = attachments;
            Importance = importance;
            AssociatedTask = Task; // Initialize the associated task
        }

        public static void AddProfile(EmailProfile profile)
        {
            Profiles.Add(profile); // Add a new email profile to the list
        }

        public static void RemoveProfile(EmailProfile profile)
        {
            Profiles.Remove(profile); // Remove an email profile from the list
        }

        public static EmailProfile? GetProfileByName(string profileName)
        {
            return Profiles.FirstOrDefault(p => p.ProfileName.Equals(profileName, StringComparison.OrdinalIgnoreCase)); // Retrieve an email profile by its name
        }

        public static void ClearProfiles()
        {
            Profiles.Clear(); // Clear all email profiles from the list
        }

        public override string ToString()
        {
            return $"{ProfileName} - {ProfileNickname}"; // String representation of the email profile
        }

        public void SaveProfile()
        {
            SerializationHandler.AddToQueue(this); // Serialize and save the email profile to a file
        }

        public static void SaveProfilesToFile(string filePath)
        {
            foreach (var profile in Profiles)
            {
                SerializationHandler.AddToQueue(profile); // Serialize and save the list of email profiles to a file
            }
        }

        public static object? DeserializeFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("The specified file does not exist.", filePath); // Ensure the file exists before deserializing
            }
            string json = File.ReadAllText(filePath); // Read the JSON content from the file
            return JsonSerializer.Deserialize<EmailProfile>(json); // Deserialize the JSON content into an EmailProfile object
        }

        public async Task SerializeToFileAsync(string FilePath, JsonSerializerOptions? OverrideOptions = null, bool overwrite = true)
        {
            if (File.Exists(FilePath) && !overwrite)
            {
                throw new InvalidOperationException("File already exists and overwrite was disabled for this action.");
            }

            var options = OverrideOptions == null ? new JsonSerializerOptions
            {
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull

            } : OverrideOptions;
            try
            {
                string json = JsonSerializer.Serialize(this, options);
                Debug.WriteLine($"Serializing {Path.GetFileName(FilePath)}");
                await File.WriteAllTextAsync(FilePath + ".json", json);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to serialize {Path.GetFileName(FilePath)}\n{ex.StackTrace}\n{ex.Message}");
            }
        }


#pragma warning disable CS1998 // Async method lacks 'await' operators and will run synchronously
        public static async Task DeserializeAllProfiles()
#pragma warning restore CS1998 // Async method lacks 'await' operators and will run synchronously
        {
            lock (Profiles)
            {
                Profiles.Clear(); // Clear existing profiles before deserializing
                foreach (var file in System.IO.Directory.GetFiles(AppEmailProfilesFolder, "*.json"))
                {
                    try
                    {
                        Debug.WriteLine($"Deserializing profile from {file}"); // Log the deserialization process
                        var profile = DeserializeFromFile(file);
                        if (profile != null)
                        {
                            Debug.WriteLine($"Successfully deserialized profile: {((EmailProfile)profile).ProfileName}"); // Log successful deserialization
                            Profiles.Add(profile as EmailProfile); // Add the deserialized profile to the list
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error deserializing profile from {file}: {ex.Message}"); // Handle any deserialization errors
                    }
                }
                InitDeserialized = true;
            }
        }

        public bool RunCommands()
        {
            foreach (var syntax in CommandSyntaxes)
            {
                Match match;
                while ((match = syntax.Match(Body)).Success)
                {
                    var matches = syntax.Matches(Body);
                    string command = match.Groups[1].Value;
                    // Process the command as needed
                    if (Body.Contains("require", StringComparison.OrdinalIgnoreCase))
                    {

                        if (command.Equals("PutawayReport", StringComparison.OrdinalIgnoreCase))
                        {
                            OpenFileDialog OPD = new OpenFileDialog();
                            OPD.Filter = "Putaway Report Files (*.pdf)|*.pdf|Raw Putaway Report (*.csv)|*.csv|Processed PutawayReport(*.xlsx)|*.xlsx|All Files (*.*)|*.*";
                            OPD.Title = "Select a Putaway Report File";
                            OPD.DefaultExt = ".pdf";
                            OPD.Multiselect = false;
                            OPD.ShowDialog();
                            if (!string.IsNullOrWhiteSpace(OPD.FileName) && File.Exists(OPD.FileName))
                            {
                                Report report = new Report("ZENITH", "Putaway Report via Email", ReportType.PalletPutaway, OPD.FileName);
                                report.RunReport(".pdf");
                                Debug.WriteLine($"Putaway Report generated from file: {OPD.FileName}\nNew Path: {report.FilePath}");
                                Attachments?.Add(report.FilePath); // Add the selected file to the email attachments

                            }

                            Debug.WriteLine($"Command 'require: PutawayReport' found in profile {ProfileName}");
                        }
                        else if (command.Equals("ContainerReport", StringComparison.OrdinalIgnoreCase))
                        {
                            // Handle the 'require: PutawayContainer' command
                            Debug.WriteLine($"Command 'require: ContainerReport' found in profile {ProfileName}");
                            return true; // Indicate that the command was successfully processed
                        }
                        else
                        {
                            // Handle other 'require' commands as needed
                            Debug.WriteLine($"Command 'require: {command}' found in profile {ProfileName}");
                        }
                    }
                    if (Body.Contains("selectEmail", StringComparison.OrdinalIgnoreCase))
                    {
                        if (command.Equals("Forward", StringComparison.OrdinalIgnoreCase))
                        {
                            var outlookExplorer = GetOutlookExplorer();

                        }
                    }
                    else
                    {
                        // Handle other commands as needed
                        Debug.WriteLine($"Command '{command}' found in profile {ProfileName}");
                    }
                    Debug.WriteLine($"Found command: {command} in profile {ProfileName}");

                    Body = Body.Remove(match.Index, match.Length);


                }

            }
            Body = string.Join(Environment.NewLine, Body
    .Split(new[] { "\r\n", "\n" }, StringSplitOptions.None)
    .Where(line => !string.IsNullOrWhiteSpace(line)));
            return true;
        }

#pragma warning disable CS1998 // Async method lacks 'await' operators and will run synchronously
        public static async Task InitializeDefaultEmailProfiles()
#pragma warning restore CS1998 // Async method lacks 'await' operators and will run synchronously
        {
            var ContainerReportDone = Profiles.FirstOrDefault(x => x.ProfileName == "Container Done");
            var ContainerReportIncomplete = Profiles.FirstOrDefault(x => x.ProfileName == "Container Incomplete");
            var ContainerReportEmpty = Profiles.FirstOrDefault(x => x.ProfileName == "Container Empty");


            if (ContainerReportDone == null)
            {
                ContainerReportDone = new EmailProfile(profileName: "Container Done", profileNickname: "System", to: "\"Receiving Reports\" <receiving.reports@example.com>", subject: $"<Container.Owner/>-<Container.ContainerId/>-<SelectedContainer.SelectedRelease/>", body: $"Hello team\nCtr#<Container.ContainerId/>-<Release/> is complete, all configurations done.");
                ContainerReportDone.AssociatedTask = office.AssociatedTask.Receiving;
                Profiles.Add(ContainerReportDone);
            }
            if (ContainerReportIncomplete == null)
            {
                ContainerReportIncomplete = new EmailProfile(profileName: "Container Incomplete", profileNickname: "System", to: "\"Receiving Reports\" <receiving.reports@example.com>", subject: $"<Container.Owner/>-<Container.ContainerId/>-<Release/>", body: $"Hello team\nCtr#<Container.ContainerId/>-<Release/> is incomplete and missing configurations at lines: <ContainerReport.ReturnListOfUnfinishedLines()/>" +
                $"\n\nHowever if this is intended, you can safely ignore this warning, the rest of the container is already done and the blank items were skipped");
                ContainerReportIncomplete.AssociatedTask = office.AssociatedTask.Receiving;
                Profiles.Add(ContainerReportIncomplete);
            }
            if (ContainerReportEmpty == null)
            {
                ContainerReportEmpty = new EmailProfile(profileName: "Container Empty", profileNickname: "System", to: "\"Receiving Reports\" <receiving.reports@example.com>", subject: $"<Container.Owner/>-<Container.ContainerId/>-<Release/>", body: $"Hello team\nCtr#<Container.ContainerId/>-<Release/> is waiting to be worked on");
                ContainerReportEmpty.AssociatedTask = office.AssociatedTask.Receiving;
                Profiles.Add(ContainerReportEmpty);
            }

        }

        public object Clone()
        {
            var clonedObj = new EmailProfile();

            var properties = GetType()
     .GetProperties(BindingFlags.Public | BindingFlags.Instance)
     .Where(p => p.CanRead && p.CanWrite);

            foreach (var property in properties)
            {
                if (Attribute.IsDefined(property, typeof(CloneIgnoreAttribute)))
                    continue;

                var value = property.GetValue(this);

                if (value is ICloneable cloneable)
                {
                    Debug.WriteLine(property.Name);
                    property.SetValue(clonedObj, cloneable.Clone());
                }
                else
                {
                    property.SetValue(clonedObj, value);
                }
            }

            return clonedObj;
        }
    }
}

