using System.Diagnostics;
using ArcherTools_0._0._1.attributes;
using ArcherTools_0._0._1.classes;
using ArcherTools_0._0._1.commands;
using ArcherTools_0._0._1.office;
using ArcherTools_0._0._1.utilities.strings;
using Microsoft.Office.Interop.Outlook;
using static ArcherTools_0._0._1.DirectoryControl;
using Exception = System.Exception;

namespace ArcherTools_0._0._1.logging
{
    [UserAccessible]
    public class ContainerReport
    {
        internal static string ReportFilePath = Path.Combine(AppContainersFolder, "Logging");
        internal static string ReportWithDatePath = Path.Combine(ReportFilePath, DateTime.Today.ToString("dd-MM-yyyy"));
        internal Container? _Container { get; set; }

        internal int _ContainerRelease;

        public Release? Release { get; set; }

        internal DateTime ReportTime { get; set; }

        internal string? Body { get; set; }

        public ContainerReport(Container? container, int ContainerRelease = 0)
        {
            _Container = container;
            _ContainerRelease = ContainerRelease == 0 ? SelectedContainer.SelectedRelease!.GetReleaseId() : ContainerRelease;
            Release = _Container?.GetSpecifiedRelease(ContainerRelease);
        }

        private static void CreateDirectory()
        {
            if (Directory.Exists(ReportFilePath))
            {
                return;
            }
            else
            {
                Directory.CreateDirectory(ReportFilePath);
            }
        }

        private static void CreateDatedDirectory()
        {
            CreateDirectory();
            if (Directory.Exists(ReportWithDatePath))
            {
                return;
            }
            else
            {
                Directory.CreateDirectory(ReportWithDatePath);
            }
        }

        public static async Task<string?> FindReportInFolders(string container_with_release)
        {
            var Files = Directory.GetFiles(ReportFilePath);
            var FindFile = Directory.GetFiles(ReportFilePath, "*.txt", SearchOption.AllDirectories)
                .Select(x => x)
                .Where(x => Path.GetFileName(x).Equals(container_with_release));
            return FindFile.FirstOrDefault();
        }
        public static async Task<string?> FindReportInSubfolders(string container_with_release)
        {
            var Directories = Directory.GetDirectories(ReportFilePath);

            if (Directories.Length > 0)
            {
                foreach (var _directory in Directories)
                {
                    var files_in_dir = Directory.GetFiles(_directory);
                    if (files_in_dir.Length > 0)
                    {
                        foreach (var _file in files_in_dir)
                        {
                            if (Path.GetFileName(_file).Equals($"{container_with_release}", StringComparison.OrdinalIgnoreCase))
                            {
                                return (_file);
                            }
                        }
                    }
                }
            }
            return string.Empty;
        }
        [UserAccessible]
        public Task GenerateReport()
        {
            if (!Directory.Exists(ReportWithDatePath))
            {
                CreateDatedDirectory();
            }
            try
            {
                this.ReportTime = DateTime.Now;
                _Container.GetSpecifiedRelease(_ContainerRelease).GetTotalSize();
                _Container.CalculateStatus();

                this.Body = $"Ctr#{this._Container.GetContainerId()}-{_Container.GetSpecifiedRelease(_ContainerRelease).ReleaseToString()}";

                if (_Container.GetSpecifiedRelease(_ContainerRelease).GetReceivingProgress() != 1)
                {
                    if (_Container.GetSpecifiedRelease(_ContainerRelease).GetReceivingProgress() < 1 && _Container.GetSpecifiedRelease(_ContainerRelease).GetReceivingProgress() > 0)
                    {
                        var ListOfUnreceivedLines = _Container.GetSpecifiedRelease(_ContainerRelease).GetUnreceivedItems(true).Result.Select(x => x.Line).ToList();
                        var GetSequencedLines = MathExtension.ReturnListOfSequences(ListOfUnreceivedLines, AllowLoneItems: true);
                        this.Body += $" is incomplete and missing configurations at lines: ";
                        if (GetSequencedLines?.Count > 0)
                        {
                            foreach (var item in GetSequencedLines!)
                            {
                                if (item.First() != item.Last())
                                    this.Body += $"{item.First().ToString()}-{item.Last().ToString()}, ";
                                else
                                    this.Body += $"{item.First()}, ";
                            }

                        }
                        else
                        {
                            foreach (var item in ListOfUnreceivedLines)
                            {
                                this.Body += $"{item.ToString()}, ";
                            }
                        }
                        this.Body = this.Body.Substring(0, Body.Length - 2) + ".";
                    }
                    else
                    {
                        this.Body += " is empty and waiting to be done.";
                    }
                }
                else
                {
                    this.Body += $" is complete, all configurations are done.";
                }
                this.Body += $"\n\nReport Generated at: {ReportTime.ToString()} via Zenith";
                File.WriteAllLinesAsync(Path.Combine(ReportWithDatePath, $"{_Container.GetContainerId()}-{_ContainerRelease}.txt"), Body.Split('\n'));
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex + "\n While generating report.");
                return Task.FromException(ex);
            }
        }

        [UserAccessible]
        public string ReturnListOfUnfinishedLines()
        {

            var ListOfUnreceivedLines = _Container?.GetSpecifiedRelease(_ContainerRelease).GetUnreceivedItems(true).Result.Select(x => x.Line).ToList();
            var GetSequencedLines = MathExtension.ReturnListOfSequences(ListOfUnreceivedLines, AllowLoneItems: true);
            var body = string.Empty;
            if (GetSequencedLines?.Count > 0)
            {
                foreach (var item in GetSequencedLines!)
                {
                    if (item.First() != item.Last())
                        body += $"{item.First().ToString()}-{item.Last().ToString()}, ";
                    else
                        body += $"{item.First()}, ";
                }

            }
            else
            {
                foreach (var item in ListOfUnreceivedLines)
                {
                    body += $"{item.ToString()}, ";
                }
            }
            body = body.Substring(0, body.Length - 2) + ".";
            return body;

        }

        [UserAccessible]
        public async Task<MailItem?> GetEmailFromProfile()
        {
            MailItem mailitem = (MailItem)OutlookHandler.GetOutlookApp().CreateItem(OlItemType.olMailItem);
            var DefaultCompleteReport = $"Hello team\nCtr#<Container.ContainerId/>-<Release/> is complete, all configurations done.";
            var DefaultIncompleteReport = $"Hello team\nCtr#<Container.ContainerId/>-<Release/> is incomplete and missing configurations at lines: <ContainerReport.ReturnListOfUnfinishedLines()/>" +
                $"\n\nHowever if this is intended, you can safely ignore this warning, the rest of the container is already done and the blank items were skipped";
            var DefaultEmptyReport = $"Hello team\nCtr#<Container.ContainerId/>-<Release/> is waiting to be worked on";
            var DefaultSubject = $"<Container.Owner/>-<Container.ContainerId/>-<SelectedContainer.SelectedRelease/>";
            var DefaultCc = string.Empty;
            var DefaultTo = "\"Receiving Reports\" <receiving.reports@example.com>"; // placeholder: real recipients were configured per team
            object[]? Objects = null;
            var Subject = DefaultSubject;
            var Cc = DefaultCc;
            var To = DefaultTo;
            var Body = string.Empty;
            mailitem.BodyFormat = OlBodyFormat.olFormatHTML;

            if (Release?.GetReceivingProgress() > 0 && Release.GetReceivingProgress() < 1)
            {
                var Profile = EmailProfile.Profiles.FirstOrDefault(x => x.ProfileName == "Container Incomplete");
                Objects = new object[3];
                Objects[0] = _Container!;
                Objects[1] = Release;
                Objects[2] = this;
                Subject = CommandParser.ProcessTemplate(Profile?.Subject ?? DefaultSubject, Objects);
                Cc = Profile?.Cc ?? DefaultCc;
                To = Profile?.To ?? DefaultTo;
                Body = CommandParser.ProcessTemplate(Profile?.Body ?? DefaultIncompleteReport, Objects);
            }
            else if (Release?.GetReceivingProgress() == 1)
            {
                var Profile = EmailProfile.Profiles.FirstOrDefault(x => x.ProfileName == "Container Done");
                Objects = new object[2];
                Objects[0] = _Container!;
                Objects[1] = Release;
                Subject = CommandParser.ProcessTemplate(Profile?.Subject ?? DefaultSubject, Objects);
                Cc = Profile?.Cc ?? DefaultCc;
                To = Profile?.To ?? DefaultTo;
                Body = CommandParser.ProcessTemplate(Profile?.Body ?? DefaultCompleteReport, Objects);
            }
            else
            {
                var Profile = EmailProfile.Profiles.FirstOrDefault(x => x.ProfileName == "Container Empty");
                Objects = new object[2];
                Objects[0] = _Container!;
                Objects[1] = Release;
                Subject = CommandParser.ProcessTemplate(Profile?.Subject ?? DefaultSubject, Objects);
                Cc = Profile?.Cc ?? DefaultCc;
                To = Profile?.To ?? DefaultTo;
                Body = CommandParser.ProcessTemplate(Profile?.Body ?? DefaultEmptyReport, Objects);
            }
            mailitem.To = To;
            mailitem.CC = Cc;
            mailitem.Subject = Subject;
            mailitem.Body = Body;
            return mailitem;
        }

        public async Task<string> GenerateEmailMessage()
        {
            var file_report = await FindReportInFolders($"{this._Container?.GetContainerId()}-{_ContainerRelease}.txt");


            if (!File.Exists(file_report))
            {
                Debug.WriteLine(file_report);
                return string.Empty;
            }
            else
            {
                string[] Message = File.ReadAllLines(file_report);
                var _message = string.Empty;

                _message += $"Hello team,\n\n";
                var getSplitMessage = Message[0].Split(' ');
                var ctrLine = $"{getSplitMessage[0]} ";
                _message += ctrLine;
                for (int i = 1; getSplitMessage.Length > i; i++)
                {
                    _message += getSplitMessage[i] + " ";
                }
                if (_message.Contains("incomplete"))
                {
                    _message += $"\n\nHowever if this is intended, you can safely ignore this warning, the rest of the container is already done and the blank items were skipped.";
                    _message = _message.Replace("incomplete", "partially complete");
                }
                try
                {
                    Clipboard.SetText(_message);
                }
                catch { }
                Debug.WriteLine(_message);
                return _message;
            }
        }
    }


}
