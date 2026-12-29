using System.Diagnostics;
using System.Threading.Tasks;
using ArcherTools_0._0._1.attributes;
using ArcherTools_0._0._1.audio;
using ArcherTools_0._0._1.cfg;
using ArcherTools_0._0._1.classes;
using ArcherTools_0._0._1.classes.legacy;
using ArcherTools_0._0._1.classes.tasks;
using ArcherTools_0._0._1.connection;
using ArcherTools_0._0._1.controllers;
using ArcherTools_0._0._1.enums;
using ArcherTools_0._0._1.forms;
using ArcherTools_0._0._1.forms.auxiliary;
using ArcherTools_0._0._1.logging;
using ArcherTools_0._0._1.navigation;
using ArcherTools_0._0._1.navigation.powerhouse;
using ArcherTools_0._0._1.office;
using ArcherTools_0._0._1.Properties.audio;
using ArcherTools_0._0._1.utilities;
using ArcherTools_0._0._1.utilities.strings;
using InputSimulatorEx;
using Microsoft.Office.Interop.Outlook;
using static ArcherTools_0._0._1.navigation.powerhouse.PowerHouseNavigation;
using Exception = System.Exception;

namespace ArcherTools_0._0._1.methods.powerhouse
{
    public class Receiving : CancellableTask
    {

        public static bool IsRunning = false;

        private Container? container;
        public Container? Container
        {
            get { return container; }
            set { container = value; }
        }
        private Release? release;
        public Release? Release
        {
            get { return release; }
            set { release = value; }
        }

        private static int iteration = 0;

        public Receiving() : base()
        {
            TaskManager.AddToList(this);
        }

        public Receiving(Container container, Release release) : base()
        {
            this.Container = container;
            this.Release = release;
            TaskManager.AddToList(this);
        }

        public Dictionary<int, int> AverageItemTimes { get; set; } = [];

        [QueueableTask]
        [STAThread]
        public async Task<ReturnCodeEnum.ReturnCode> ConfigureContainer()
        {
            var CancelToken = CancellationToken;
            var ips = new InputSimulator();
            var BaseDelay = PowerHouseNavigation.BaseDelay;
            var RcvLogger = new Logger(ContainerReport.ReportFilePath + $"\\logs\\receiving_log_{DateTime.Today.ToString("dd-MM-yyyy")}.txt");
            if (Container == null && Release == null)
            {
                Container = SelectedContainer.Container;
                Release = SelectedContainer.SelectedRelease;
                if (SelectedContainer.ValidateSelectedContainerAndRelease() != 0)
                {
                    Debug.WriteLine("Receiving task failed at container and release validation.");
                    CompleteTask();
                    return ReturnCodeEnum.ReturnCode.UnknownError;
                }
                Logger.ActiveLogger = RcvLogger;
                RcvLogger.Log($"Starting configuration for container: {Container?.GetContainerId()} [{DateTime.Now}]");

            }


            Debug.Assert(Container != null);

            IsRunning = true;
            var CfgData = UserConfiguration.CurrentUserCfg;
            var items = Container.GetSpecifiedRelease(SelectedContainer.SelectedRelease).ObservableItems;
            bool OverwriteDefault = CfgData == null ? false : CfgData.OverwriteDefault;
            bool AutoCreateCfg = CfgData == null ? false : CfgData.AutomaticCreateConfig;

            if (items?.Count <= 0)
            {
                CompleteTask();
                return ReturnCodeEnum.ReturnCode.UnknownError;
            }
            ReceivingGUI? rcvGui = ReceivingGUI.GetInstance();
            rcvGui?.StartStopwatch();
            rcvGui?.UpdateStatusLabel("Starting configuration in a few seconds...");

            var MoveToReceipt = true;
            if (!IsQueued)
            {
                var GoToReceiptSearch = MessageBox.Show("Open receipt automatically?", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                if (GoToReceiptSearch == DialogResult.Yes)
                {
                    RcvLogger.Log($"User opted to open receipt search automatically. [{DateTime.Now}]");
                }
                else
                {
                    MoveToReceipt = false;
                    RcvLogger.Log($"User opted to open receipt search manually. [{DateTime.Now}]");
                }
            }


            Thread.Sleep(3000);
            var processes = Process.GetProcessesByName("mstsc");
            if (processes.Length > 0)
            {
                WindowHandler.WinToFocusByName(processes[0].ProcessName);
            }
            else
            {
                rcvGui?.UpdateStatusLabel("Receiving Interrupted: PowerHouse is not running.");
                RcvLogger.Log($"Error: PowerHouse is not running. [{DateTime.Now}]");
                CompleteTask();
                return ReturnCodeEnum.ReturnCode.PowerHouseNotRunning;
            }
            await DetectCursorStates(CancelToken);

            try
            {


                if (CancelToken.IsCancellationRequested)
                {
                    CompleteTask();
                    return ReturnCodeEnum.ReturnCode.TaskCancelled;
                }

                if (MoveToReceipt)
                {
                    rcvGui?.UpdateStatusLabel("Moving to receipt search");
                    PWHMoveTo(PWHLocationsOnScreen.ActivitiesDropdownButton, new Point(5, 2));
                    await Delay(BaseDelay);
                    MouseHandler.MouseClick();
                    await Delay(BaseDelay);
                    PWHMoveTo(PWHLocationsOnScreen.ReceiptProcessingDropdown, new Point(5, 2));
                    await Delay(BaseDelay);
                    PWHMoveTo(PWHLocationsOnScreen.ReceiptProcessingReceiptSearch, new Point(5, 2));
                    await Delay(BaseDelay);
                    MouseHandler.MouseClick();
                    await Delay(BaseDelay);

                    if ((bool)PWHMoveTo(PWHLocationsOnScreen.ReceiptSearchReceiptInputBox, new Point(110, 8), 0.6)!)
                    {
                        CancelToken.ThrowIfCancellationRequested();
                        MouseHandler.MouseClick();
                        ips.Keyboard.TextEntry(Container.GetOwner());
                        await Delay(BaseDelay, 0.5f);
                        TabBetween(1);
                        await Delay(BaseDelay, 0.5f);
                        ips.Keyboard.TextEntry(Container.GetContainerId());
                        await Delay(BaseDelay, 0.5f);
                        TabBetween(1);
                        await Delay(BaseDelay, 0.5f);
                        ips.Keyboard.TextEntry(Container.GetSpecifiedRelease(SelectedContainer.SelectedRelease).ReleaseToString());
                        await Delay(BaseDelay, 0.5f);
                        ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                        await Delay(BaseDelay, 0.5f);
                        TabBetween(1);
                        await Delay(BaseDelay, 2.0f);
                    }

                    CancelToken.ThrowIfCancellationRequested();

                    CancelToken.ThrowIfCancellationRequested();
                    rcvGui?.UpdateStatusLabel("Opening receipt now...");
                    Debug.WriteLine("Correct container.");
                    PWHMoveTo(PWHLocationsOnScreen.ItemMaintenanceIcon, new Point(5, 2));
                    MouseHandler.MouseClick();
                    await Delay(BaseDelay, 5.0f);
                    Debug.WriteLine("Moving to Receipt Maintenance.");
                    await PWHClickAt(PWHLocationsOnScreen.ReceiptMaintenanceHeader, new Point(5, 2), 0.75);
                    PWHMoveTo(PWHLocationsOnScreen.ReceiptMaintenanceHeader, new Point(96, 67), 0.6);
                    await Delay(BaseDelay, 1.5f);
                    MouseHandler.MouseClick(clickType.DoubleLeftClick);
                    await Delay(BaseDelay, 3.0f);
                    PWHMoveTo(PWHLocationsOnScreen.ReceiptMaintenanceHeader, new Point(96, 67), 0.6);
                    await Delay(BaseDelay, 4.0f);
                    MouseHandler.MouseClick();
                    rcvGui?.UpdateStatusLabel("Clearing the screen.");
                    PWHMoveTo(PWHLocationsOnScreen.GeneralWindowCloseButton, new Point(5, 2));
                    MouseHandler.MouseClick();
                    await Delay(BaseDelay, 2.0f);
                    PWHMoveTo(PWHLocationsOnScreen.ReceiptSearchReceiptInputBox, new Point(), 0.6);
                    MouseHandler.MouseClick();
                    await Delay(BaseDelay, 4.0f);
                    PWHMoveTo(PWHLocationsOnScreen.GeneralWindowCloseButton, new Point(5, 2));
                    MouseHandler.MouseClick();

                    CancelToken.ThrowIfCancellationRequested();
                }
                Thread.Sleep(300);
                try
                {
                    PWHMoveTo(PWHLocationsOnScreen.ItemSearchHeader, 0.85);
                }
                catch (Exception)
                {
                    rcvGui?.UpdateStatusLabel("Opening Item Search window.");
                    PWHMoveTo(PWHLocationsOnScreen.InquiryDropdownButton, new Point(15, 5));
                    MouseHandler.MouseClick();
                    await Delay(BaseDelay, 1.5f);
                    PWHMoveTo(PWHLocationsOnScreen.InquiryItemSearchButton, new Point(15, 5));
                    MouseHandler.MouseClick();
                }
                await Delay(BaseDelay, 1.5f);
                CancelToken.ThrowIfCancellationRequested();
                await PWHClickAt(PWHLocationsOnScreen.ItemSearchHeader, new Point(150, 72), 0.85);
                await Delay(BaseDelay, 1.5f);
                ips.Keyboard.TextEntry(Container.GetOwner());
                await Delay(BaseDelay, 1.5f);
                TabBetween(1);
                await Delay(BaseDelay);
                List<Item> FailedItems = new List<Item>();
                var item_with_biggest_line = items.OrderByDescending(l => l.Line)
                        .Select(r => r)
                        .Where(d => !d.GetFlag("was_received"))
                        .First();
                if (item_with_biggest_line == null)
                {
                    rcvGui?.UpdateStatusLabel($"Configuration Status: Container already received");
                    CompleteTask();
                    return ReturnCodeEnum.ReturnCode.Success;
                }
                rcvGui?.SetProgressBarMaximum(item_with_biggest_line.Line);
                rcvGui?.SetProgressBar(0);


                _ = UpdateProgressBar(this, CancelToken);

                var SessionStopwatch = new Stopwatch();
                SessionStopwatch.Start();
                var AverageCompletionTime = 20;
                foreach (var item in items)
                {
                    SessionStopwatch.Restart();
                    iteration = item.Line;
                    rcvGui?.UpdateStatusLabel($"Configuration Progress: Line: {item.Line} out of {item_with_biggest_line.Line}");
                    RcvLogger.Log($"Configuring item: {item.Line} [{DateTime.Now}]");
                    var tryresult = AverageItemTimes.TryGetValue(AverageCompletionTime, out var itemTimes);
                    AverageItemTimes.TryAdd(AverageCompletionTime, tryresult ? itemTimes++ : 1);

                    var EstimatedTimePerItem = AverageCompletionTime;
                    var ExpectedTime = CalculateWeightedAverage(AverageItemTimes) * Container.GetSpecifiedRelease(SelectedContainer.SelectedRelease).GetUnreceivedItems().Result.Count;
                    TimeSpan ConvertedTime = TimeSpan.FromSeconds((double)ExpectedTime);
                    ConvertedTime += rcvGui != null ? rcvGui.ReceivingStopwatch!.Elapsed : TimeSpan.Zero;
                    rcvGui?.UpdateExpectedTime(ConvertedTime);

                    var ItemConfigDict = item.Configurations.FirstOrDefault()?.GetAsStrings();
                    if (ItemConfigDict == null || ItemConfigDict.Count <= 0)
                    {
                        FailedItems.Add(item);
                        continue;
                    }
                    else
                    {
                        var itcfglist = ItemConfigDict.Values.ToList();
                        if (itcfglist.Contains("#VALUE!") || !item.GetFlag("is_valid"))
                        {
                            FailedItems.Add(item);
                            RcvLogger.Log($"Invalid configuration for item: {item.Line}, skipping item. [{DateTime.Now}]");
                            continue;
                        }
                    }
                    if (item.GetFlag("was_received"))
                    {
                        Debug.WriteLine("already config");
                        RcvLogger.Log($"Item already configured: {item.Line}, skipping item. [{DateTime.Now}]");
                        continue;
                    }
                    CancelToken.ThrowIfCancellationRequested();
                    var ContainerSize = Container.GetSpecifiedRelease(SelectedContainer.SelectedRelease).GetTotalSize() == null ? 0 : (int)Container.GetSpecifiedRelease(SelectedContainer.SelectedRelease).GetTotalSize()!;
                    PWHMoveTo(PWHLocationsOnScreen.ReceiptLinesWindowBorder, new Point(40, 50), 0.6);
                    MouseHandler.MouseClick();
                    var LineIterationResult = IterateThroughLines(item, ContainerSize, CancelToken);
                    if (!LineIterationResult.Result)
                    {
                        Cancel();
                    }
                    
                    ClipboardHelper.ClearClipboardData();
                    await Task.Delay(750, CancelToken);
                    CancelToken.ThrowIfCancellationRequested();

                    for (int xi = 0; xi < 2; xi++)
                    {
                        ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                        await Delay(BaseDelay, 0.25f);
                    }

                    var CopiedItemCode = ClipboardHelper.GetClipboardData()?.Trim();
                    var TimeoutStopwatch = new Stopwatch();
                    TimeoutStopwatch.Start();

                    while (string.IsNullOrEmpty(CopiedItemCode) && TimeoutStopwatch.ElapsedMilliseconds < 15000)
                    {
                        ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                        await Delay(BaseDelay, 0.25f);
                        CopiedItemCode = ClipboardHelper.GetClipboardData()?.Trim();
                    }
                    TimeoutStopwatch.Stop();

                    Debug.WriteLine(CopiedItemCode);

                    async Task AdjustExpectedItems(int items)
                    {
                        TabBetween(5);
                        ips.Keyboard.TextEntry(items.ToString());
                        await Delay(1000);
                        ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_S);
                    }

                    if (CopiedItemCode == "LICENSOR SAMPLE")
                    {
                        await AdjustExpectedItems(1);
                        await Delay(BaseDelay, 1.25f);
                        foreach (var cfg in item.Configurations)
                        {
                            cfg.Pieces = 1;
                        }
                    }

                    item.ItemCode = CopiedItemCode;
                    if (Release != null)
                    {
                        var IsRepeating = Release.IsItemRepeating(item);
                        if (IsRepeating)
                        {
                            SessionStopwatch.Stop();
                            AverageCompletionTime = SessionStopwatch.Elapsed.Seconds;
                            item.SetFlag("was_received", true);
                            continue;
                        }
                    }

                    PWHMoveTo(PWHLocationsOnScreen.ItemSearchOwnerInputBox, new Point(100, 25), 0.6);
                    MouseHandler.MouseClick();
                    ips.Keyboard.TextEntry(CopiedItemCode);
                    await (Delay(BaseDelay));
                    ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                    TabBetween(1);
                    await Delay(BaseDelay, 2.0f);
                    await Task.Delay(1000);
                    for (int i = 0; i < 3; i++)
                    {
                        ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                        var size = ClipboardHelper.GetClipboardData()?.Trim();
                        if (Container?.Owner?.Equals("BL", StringComparison.CurrentCultureIgnoreCase) ?? false)
                        {
                            if (size?.Contains("MAST", StringComparison.CurrentCultureIgnoreCase) ?? false)
                            {
                                item.Configurations.ForEach(cfg => cfg.Pieces = 1);
                            }
                        }
                        
                    }

                    PWHMoveTo(PWHLocationsOnScreen.ItemMaintenanceIcon, new Point(5, 2));
                    MouseHandler.MouseClick();
                    await Delay(BaseDelay, 2.0f);
                    PWHMoveTo(PWHLocationsOnScreen.ItemConfigurationIcon, new Point(5, 2));
                    MouseHandler.MouseClick();


                    bool EnsureDefault = await DecideBetweenDefaults(Release, item);
                    var rcv_by_pcs = await RcvCfgByPcs(item, CancelToken, OverwriteDefault, EnsureDefault);
                    if (!rcv_by_pcs && AutoCreateCfg && EnsureDefault)
                    {
                        await CloneAndRcvNewCfg(item, CancelToken);
                    }
                    else if (!rcv_by_pcs && AutoCreateCfg && !EnsureDefault)
                    {
                        await CreateAndRcvNewCfg(ItemConfigDict, item, CancelToken);
                    }
                    CancelToken.ThrowIfCancellationRequested();
                    await Delay(BaseDelay, 0.3f);
                    ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_S);
                    for (int repeat_close = 1; repeat_close <= 2; repeat_close++)
                    {
                        PWHMoveTo(PWHLocationsOnScreen.GeneralWindowCloseButton, new Point(5, 2));
                        MouseHandler.MouseClick();
                        await Delay(BaseDelay, 1.2f);
                        CancelToken.ThrowIfCancellationRequested();
                    }
                    SessionStopwatch.Stop();
                    Debug.WriteLine($"Elapsed time for this item:{SessionStopwatch.Elapsed.Seconds}");
                    AverageCompletionTime = SessionStopwatch.Elapsed.Seconds;

                }


                PWHMoveTo(PWHLocationsOnScreen.ReceiptLinesWindowBorder, new Point(40, 50), 0.6);
                if (CancelToken.IsCancellationRequested)
                {
                    CompleteTask();
                    return ReturnCodeEnum.ReturnCode.TaskCancelled;
                }


            }
            catch (Exception ex)
            {
                if (CancelToken.IsCancellationRequested)
                {
                    rcvGui?.UpdateStatusLabel("Configuration Status: Interrupted.");
                    ReceivingGUI.GetInstance()?.UpdateVisibility(ReceivingGUI.GetInstance()?.overlayTip_lbl, false);
                    rcvGui?.StopStopwatch();
                    IsRunning = false;
                    RcvLogger.SaveLog();
                    Logger.ActiveLogger = null;
                    CompleteTask();
                    return ReturnCodeEnum.ReturnCode.TaskCancelled;
                }
                rcvGui?.UpdateStatusLabel($"Configuration Status: Exception: {ex.Message}");
                RcvLogger.Log($"An error ocurred during receiving: {ex.Message} [{DateTime.Now}]\n{ex.StackTrace} [{DateTime.Now}]");
                ReceivingGUI.GetInstance()?.UpdateVisibility(ReceivingGUI.GetInstance()?.overlayTip_lbl, false);
                rcvGui?.StopStopwatch();
                IsRunning = false;
                RcvLogger.SaveLog();
                Logger.ActiveLogger = null;
                CompleteTask();
                Exception = ex;
                return ReturnCodeEnum.ReturnCode.UnknownError;
            }

            rcvGui?.UpdateStatusLabel("Configuration Status: Complete!");
            _ = AudioPlayer.PlayAudioAsync(OperationsAudioResources.operation_complete);
            ReceivingGUI.GetInstance()?.UpdateVisibility(ReceivingGUI.GetInstance()?.overlayTip_lbl, false);
            rcvGui?.StopStopwatch();
            IsRunning = false;

            CompleteTask();
            try
            {
                if (!string.IsNullOrEmpty(Release?.ScanFilePath))
                {
                    _ = HttpClientHolder.RequestUploadFile(Release?.ScanFilePath, "EtReport", Container.ContainerId);
                    DialogResult DialogRes = DialogResult.Yes;
                    if (Release.EmailSent)
                    {
                        var dr = DisplayMessageBox.Show($"Resend email for container {Container.ContainerId}?", "Confirmation", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                        DialogRes = dr;
                    }
                    if (DialogRes == DialogResult.Yes)
                    {
                        MailItem mailitem = (MailItem)OutlookHandler.GetOutlookApp().CreateItem(OlItemType.olMailItem);
                        var report = new ContainerReport(Container, Release?.GetReleaseId() ?? -999);
                        await report.GenerateReport();
                        var message = await report.GenerateEmailMessage();
                        var timeOffset = DateTime.Now.AddMinutes(5);
                        var emailSubject = $"{Container.GetOwner()}-{Container.GetContainerId()}-{Release?.ReleaseToString()}";
                        var body = $"{message}\n\nThis email was sent to you automatically.";
                        Attachment attachments = mailitem.Attachments.Add(Release?.ScanFilePath, OlAttachmentType.olByValue, Type.Missing, Type.Missing);                        
                        var to = EmailProfile.Profiles.FirstOrDefault(x => x.ProfileName == "Container Done")?.To ?? "\"Receiving Reports\" <receiving.reports@example.com>";
                        mailitem.To = to;
                        mailitem.Subject = emailSubject;

                        try
                        {

                            OutlookHandler.ScheduleSendEmail(mailitem, body, timeOffset);
                            if (Release != null)
                                Release.EmailSent = true;
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine(ex.StackTrace);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                rcvGui?.UpdateStatusLabel($"Configuration Status: An error occurred while sending the email: {ex.Message}");
                Debug.WriteLine($"Error while sending email: {ex.Message}");
                RcvLogger.Log($"{ex.StackTrace}\n{ex.Message}");
                RcvLogger.SaveLog();
            }
            RcvLogger.SaveLog();
            Logger.ActiveLogger = null;
            return ReturnCodeEnum.ReturnCode.Success;
        }

        private static async Task<bool> DecideBetweenDefaults(Release release, Item CurrentItem)
        {
            var ListOfItems = release.GetItemsFromCode(CurrentItem.ItemCode);
            if (ListOfItems.Count > 1)
            {
                var ListOfPieces = ListOfItems.Select(p => p.GetConfiguration().Pieces);
                if (CurrentItem.GetConfiguration().Pieces == ListOfPieces.Max())
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return true;
            }

        }

        internal async Task DoPutawayReport(string ArgumentReportDate)
        {
            var CT = CancellationToken;
            try
            {
                // INSTRUCTIONS FOR ANY DATE ( ALL CONTAINERS )
                if (ArgumentReportDate.Equals("*"))
                {
                    ReceivingGUI? RcvGui = ReceivingGUI.GetInstance();
                    RcvGui?.UpdateStatusLabel("Extraction Status: Beginning in a few seconds...");
                    await Task.Delay(5000);
                    RcvGui?.UpdateStatusLabel("Extraction Status: Started, bringing RDP to front.");
                    var ips = new InputSimulator();
                    var processes = Process.GetProcessesByName("mstsc");
                    if (processes.Length > 0)
                    {
                        WindowHandler.WinToFocusByName(processes[0].ProcessName);
                    }
                    RcvGui?.UpdateStatusLabel("Extraction Status: Detecting mouse states.");
                    _ = await DetectCursorStates();
                    RcvGui?.UpdateStatusLabel("Extraction Status: Ongoing.");

                    try
                    {
                        await PWHClickAt(PWHLocationsOnScreen.ReceiptPutawayByPalletHeader);
                        await Delay(BaseDelay, 1.5f);
                        PWHMoveTo(PWHLocationsOnScreen.ReceiptPutawayByPalletHeader, new Point(350, 100));
                        await Delay(BaseDelay, 1.5f);
                        MouseHandler.MouseClick();
                        ips.Keyboard.TextEntry("All Dates");
                        TabBetween(1);
                        ips.Keyboard.TextEntry("All Dates");

                    }
                    catch (Exception)
                    {
                        PWHMoveTo(PWHLocationsOnScreen.ReportsDropdownButton);
                        MouseHandler.MouseClick();
                        await Delay(BaseDelay, 1.5f);
                        PWHMoveTo(PWHLocationsOnScreen.ReportsReceiptsDropdownButton);
                        MouseHandler.MouseClick();
                        await Delay(BaseDelay, 1.5f);
                        PWHMoveTo(PWHLocationsOnScreen.ReportsPutawayByPalletButton);
                        MouseHandler.MouseClick();
                        PWHMoveTo(PWHLocationsOnScreen.ReceiptPutawayByPalletHeader, new Point(350, 100));
                        await Delay(BaseDelay, 1.5f);
                        MouseHandler.MouseClick();
                        ips.Keyboard.TextEntry("All Dates");
                        TabBetween(1);
                        ips.Keyboard.TextEntry("All Dates");

                    }
                    CT.ThrowIfCancellationRequested();
                    await PWHClickAt(PWHLocationsOnScreen.ReceiptPutawayByPalletHeader, new Point(150, 120));
                    await Delay(BaseDelay, 1.0f);
                    await PWHClickAt(PWHLocationsOnScreen.ReceiptPutawayByPalletHeader, new Point(220, 120));
                    await Delay(BaseDelay, 1.0f);
                    await Delay(BaseDelay, 1.0f);
                    await PWHClickAt(PWHLocationsOnScreen.RunReportIcon, new Point(5, 2));
                    await Task.Delay(7500);
                    var ExportFeedback = await ExportContentWithFeedback("ALLPALLETS", PWHLocationsOnScreen.FileExportSaveInDocuments, CT);
                    await Task.Delay(300000);
                    await Delay(BaseDelay);
                    await PWHClickAt(PWHLocationsOnScreen.GeneralWindowCloseButton, new Point(5, 2));
                    CT.ThrowIfCancellationRequested();
                }
                // INSTRUCTIONS FOR SPECIFIED DATE
                else
                {
                    ReceivingGUI? RcvGui = ReceivingGUI.GetInstance();
                    RcvGui?.UpdateStatusLabel("Extraction Status: Beginning in a few seconds...");
                    await Task.Delay(5000);
                    RcvGui?.UpdateStatusLabel("Extraction Status: Started, bringing RDP to front.");
                    var ips = new InputSimulator();
                    var processes = Process.GetProcessesByName("mstsc");
                    if (processes.Length > 0)
                    {
                        WindowHandler.WinToFocusByName(processes[0].ProcessName);
                    }
                    RcvGui?.UpdateStatusLabel("Extraction Status: Detecting mouse states.");
                    _ = await DetectCursorStates();
                    RcvGui?.UpdateStatusLabel("Extraction Status: Ongoing.");

                    try
                    {
                        await PWHClickAt(PWHLocationsOnScreen.ReceiptPutawayByPalletHeader);
                        await Delay(BaseDelay, 1.5f);
                        PWHMoveTo(PWHLocationsOnScreen.ReceiptPutawayByPalletHeader, new Point(350, 100));
                        await Delay(BaseDelay, 1.5f);
                        MouseHandler.MouseClick();
                        ips.Keyboard.TextEntry("All Dates");
                        TabBetween(1);
                        ips.Keyboard.TextEntry("All Dates");

                    }
                    catch (Exception)
                    {
                        PWHMoveTo(PWHLocationsOnScreen.ReportsDropdownButton);
                        MouseHandler.MouseClick();
                        await Delay(BaseDelay, 1.5f);
                        PWHMoveTo(PWHLocationsOnScreen.ReportsReceiptsDropdownButton);
                        MouseHandler.MouseClick();
                        await Delay(BaseDelay, 1.5f);
                        PWHMoveTo(PWHLocationsOnScreen.ReportsPutawayByPalletButton);
                        MouseHandler.MouseClick();
                        PWHMoveTo(PWHLocationsOnScreen.ReceiptPutawayByPalletHeader, new Point(350, 100));
                        await Delay(BaseDelay, 1.5f);
                        MouseHandler.MouseClick();
                        ips.Keyboard.TextEntry("All Dates");
                        TabBetween(1);
                        ips.Keyboard.TextEntry("All Dates");
                    }
                    CT.ThrowIfCancellationRequested();
                    var ContainerReportsPath = Path.Combine(ContainerReport.ReportFilePath, ArgumentReportDate);
                    if (Directory.Exists(ContainerReportsPath))
                    {
                        var ReportedContainers = Directory.GetFiles(ContainerReportsPath)
                            .Select(x => Path.GetFileNameWithoutExtension(x).Split('-'))
                            .Select(parts => parts.Length >= 3 ? $"{parts[0]}-{parts[1]}" : parts[0])
                            .ToList();
                        foreach (var container in ReportedContainers)
                        {
                            CT.ThrowIfCancellationRequested();
                            RcvGui?.UpdateStatusLabel($"Extraction Status: Container: {container}");
                            await PWHClickAt(PWHLocationsOnScreen.ReceiptPutawayByPalletHeader, new Point(150, 120));
                            await Delay(BaseDelay, 1.0f);
                            await PWHClickAt(PWHLocationsOnScreen.ReceiptPutawayByPalletHeader, new Point(220, 120));
                            await Delay(BaseDelay, 1.0f);
                            ips.Keyboard.TextEntry(container);
                            await Delay(BaseDelay, 1.0f);
                            await PWHClickAt(PWHLocationsOnScreen.RunReportIcon, new Point(5, 2));
                            await Task.Delay(7500);
                            var ExportFeedback = await ExportContentWithFeedback(container, PWHLocationsOnScreen.FileExportSaveInDocuments, CT);
                            await Delay(BaseDelay);
                            await PWHClickAt(PWHLocationsOnScreen.GeneralWindowCloseButton, new Point(5, 2));
                            CT.ThrowIfCancellationRequested();

                        }
                        CompleteTask();
                        RcvGui?.UpdateStatusLabel("Extraction Status: Complete");
                        _ = AudioPlayer.PlayAudioAsync(OperationsAudioResources.operation_complete);
                        return;
                    }


                }
            }
            catch (Exception ex)
            {
                ReceivingGUI? rcvGui = ReceivingGUI.GetInstance();
                if (ex is TaskCanceledException)
                {
                    Exception = ex;
                    CompleteTask();
                    rcvGui?.UpdateStatusLabel("Extraction Status: Interrupted");
                }
                else
                {
                    Exception = ex;
                    CompleteTask();
                    rcvGui?.UpdateStatusLabel("Extraction Status: An unexpected error happened.");
                }
                Debug.WriteLine(ex.Message);
            }


        }

        private static async void CreateNewConfig(int pcs, InputSimulator ips)
        {
            var BaseDelay = 500;
            await Delay(BaseDelay);
            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.INSERT);
            await Delay(BaseDelay, 0.3f);
            ips.Keyboard.TextEntry($"{pcs}PC");
            ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
        }

        private static async Task RcvByDefaultCfg(Dictionary<string, string> configurations, LegacyItem item, CancellationToken cancel_token, InputSimulator? ips = null)
        {

        }

        private static async Task<bool> RcvCfgByPcs(Item item, CancellationToken cancel_token, bool OverwriteDefaultIfNoPc = false, bool EnsureDefault = false, InputSimulator ips = null)
        {
            ips = ips == null ? new InputSimulator() : ips;
            var configurations = item.Configurations.FirstOrDefault()?.GetAsStrings();
            var check_pc_result = await ComplexCheckPieces(configurations?["pieces"], item, cancel_token, EnsureDefault);
            if (check_pc_result == "matched")
            {
                TabBetween(3);
                ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.BACK);
                await (Delay(BaseDelay, 0.35f));
                KeystrokeHandler.TypeText(configurations["cases_per_pallet"]);
                await (Delay(BaseDelay, 0.75f));
                ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.TAB);
                ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.BACK);
                await (Delay(BaseDelay, 0.35f));
                KeystrokeHandler.TypeText(configurations["cases_per_tier"]);
                cancel_token.ThrowIfCancellationRequested();
                TabBetween(7);
                KeystrokeHandler.TypeText(configurations["pallet_weight"]);
                TabBetween(2);
                KeystrokeHandler.TypeText(configurations["pallet_height"]);
                TabBetween(2);
                KeystrokeHandler.TypeText(configurations["pallet_width"]);
                TabBetween(2);
                KeystrokeHandler.TypeText(configurations["pallet_depth"]);
                TabBetween(4);
                KeystrokeHandler.TypeText(configurations["case_weight"]);
                TabBetween(2);
                KeystrokeHandler.TypeText(configurations["case_height"]);
                TabBetween(2);
                KeystrokeHandler.TypeText(configurations["case_width"]);
                TabBetween(2);
                KeystrokeHandler.TypeText(configurations["case_depth"]);
                cancel_token.ThrowIfCancellationRequested();
                item.SetFlag("was_received", true);
                return true;
            }
            else
            {
                if (OverwriteDefaultIfNoPc && check_pc_result == "unmatched_timeout")
                {
                    var end_early = (item.Owner?.Equals("BIO", StringComparison.OrdinalIgnoreCase) ?? false) ? false : true;
                    await Delay(BaseDelay);
                    await FindAndOverwriteDefault(configurations, cancel_token);
                    return false;
                }
            }
            return false;

        }

        public async Task<ReturnCodeEnum.ReturnCode> CloseContainerInPwh()
        {
            var CancelToken = CancellationToken;
            var pwhMovement = new PowerHouseMovement();
            var ips = pwhMovement.InputSimulator;
            var ContainerOwner = Container?.Owner;


            Thread.Sleep(3000);
            var processes = Process.GetProcessesByName("mstsc");
            if (processes.Length > 0)
            {
                WindowHandler.WinToFocusByName(processes[0].ProcessName);
            }
            else
            {
                CompleteTask();
                return ReturnCodeEnum.ReturnCode.PowerHouseNotRunning;
            }
            await DetectCursorStates(CancelToken);

            await pwhMovement.TravelTo(PowerHouseMovement.CommonPwhWindows.ReceiptSearch);

            TabBetween(1);

            ips.Keyboard.TextEntry(Container?.Owner);

            await Delay(BaseDelay);

            TabBetween(1);

            await Delay(BaseDelay);

            ips.Keyboard.TextEntry(Container.ContainerId);

            await Delay(BaseDelay);

            TabBetween(1);

            await Delay(BaseDelay);

            ips.Keyboard.TextEntry(Release?.ReleaseToString());

            await Delay(BaseDelay);

            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);

            await Delay(BaseDelay);

            TabBetween(1);

            if (ContainerOwner?.Equals("BIO", StringComparison.OrdinalIgnoreCase) ?? false)
            {
                async Task TakeReport()
                {
                    Debug.WriteLine("Moving to Receipt Maintenance.");

                    ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                    await Delay(BaseDelay);

                    await PWHClickAt(PWHLocationsOnScreen.ReceiptMaintenanceHeader, new Point(5, 2), 0.75);
                    PWHMoveTo(PWHLocationsOnScreen.ReceiptMaintenanceHeader, new Point(96, 67), 0.6);
                    await Delay(BaseDelay, 1.5f);
                    MouseHandler.MouseClick(clickType.DoubleLeftClick);
                    await Delay(BaseDelay, 3.0f);
                    PWHMoveTo(PWHLocationsOnScreen.ReceiptMaintenanceHeader, new Point(96, 67), 0.6);
                    await Delay(BaseDelay, 4.0f);
                    MouseHandler.MouseClick();
                    PWHMoveTo(PWHLocationsOnScreen.GeneralWindowCloseButton, new Point(5, 2));
                    MouseHandler.MouseClick();
                    await Delay(BaseDelay, 2.0f);
                    PWHMoveTo(PWHLocationsOnScreen.ReceiptSearchReceiptInputBox, new Point(), 0.6);
                    MouseHandler.MouseClick();
                    await Delay(BaseDelay, 4.0f);
                    PWHMoveTo(PWHLocationsOnScreen.GeneralWindowCloseButton, new Point(5, 2));
                    MouseHandler.MouseClick();
                    await Task.Delay(1000);
                    await (Delay(BaseDelay, 1.5f));
                    PWHMoveTo(PWHLocationsOnScreen.ReceiptLinesWindowBorder, new Point(40, 50), 0.6);
                    MouseHandler.MouseClick();
                    await pwhMovement.TravelTo(PowerHouseMovement.CommonPwhWindows.FileExport);
                }
                await TakeReport();
            }

            /*var TagClick = await pwhMovement.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "General_SelectedUntaggedItem", new Point(30, 2));
            if (!TagClick)
                return ReturnCodeEnum.ReturnCode.UnknownError;

            await Delay(BaseDelay);

            await pwhMovement.PWHClickAt(PowerHouseMovement.PwhImageCategory.UpperTab, "Icon_CloseReceipt", new Point(5, 2));

            await Delay(BaseDelay);

            TabBetween(2);

            await Delay(BaseDelay);

            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);*/

            return ReturnCodeEnum.ReturnCode.Success;



        }

        private static async Task<bool> CreateAndRcvNewCfg(Dictionary<string, string> configurations, Item item, CancellationToken cancel_token)
        {
            var ips = new InputSimulator();
            var BaseDelay = 500;
            await Delay(BaseDelay);
            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.INSERT);
            await Delay(BaseDelay, 0.3f);
            ips.Keyboard.TextEntry($"{configurations["pieces"]}PC");
            cancel_token.ThrowIfCancellationRequested();
            TabBetween(3);
            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.BACK);
            await (Delay(BaseDelay, 0.35f));
            KeystrokeHandler.TypeText(configurations["cases_per_pallet"]);
            await (Delay(BaseDelay, 0.75f));
            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.TAB);
            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.BACK);
            await (Delay(BaseDelay, 0.35f));
            KeystrokeHandler.TypeText(configurations["cases_per_tier"]);
            await (Delay(BaseDelay, 0.35f));
            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.TAB);
            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.BACK);
            await (Delay(BaseDelay, 0.35f));
            cancel_token.ThrowIfCancellationRequested();
            KeystrokeHandler.TypeText(configurations["pieces"]);
            TabBetween(6);
            KeystrokeHandler.TypeText(configurations["pallet_weight"]);
            TabBetween(2);
            KeystrokeHandler.TypeText(configurations["pallet_height"]);
            TabBetween(2);
            KeystrokeHandler.TypeText(configurations["pallet_width"]);
            TabBetween(2);
            KeystrokeHandler.TypeText(configurations["pallet_depth"]);
            TabBetween(4);
            KeystrokeHandler.TypeText(configurations["case_weight"]);
            TabBetween(2);
            KeystrokeHandler.TypeText(configurations["case_height"]);
            TabBetween(2);
            KeystrokeHandler.TypeText(configurations["case_width"]);
            TabBetween(2);
            KeystrokeHandler.TypeText(configurations["case_depth"]);

            cancel_token.ThrowIfCancellationRequested();
            item.SetFlag("was_received", true);
            return true;
        }

        private static async Task<bool> CloneAndRcvNewCfg(Item item, CancellationToken CancelToken)
        {
            var ips = new InputSimulator();
            await Task.Delay(2000);
            var end_early = (item.Owner?.Equals("BIO", StringComparison.OrdinalIgnoreCase) ?? true) ? false : true;
            CancelToken.ThrowIfCancellationRequested();
            PWHMoveTo(PWHLocationsOnScreen.ItemCloneIcon, new Point(5, 2));
            ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_S);
            MouseHandler.MouseClick();
            try
            {
                CancelToken.ThrowIfCancellationRequested();
                PWHMoveTo(PWHLocationsOnScreen.ItemConfigurationCloneCfgWindow, 0.6, 1000, 7);
                MouseHandler.MouseClick();
                await Delay(BaseDelay, 3.0f);
                TabBetween(2);

                ips.Keyboard.TextEntry(item.GetConfiguration().Pieces + "PC");
                //PWHMoveTo(PWHLocationsOnScreen.ItemConfigurationCloneCfgWindow, new Point(105, 97), 0.6);
                //MouseHandler.MouseClick();
                await Delay(BaseDelay, 1.0f);
                TabBetween(1);
                await Delay(BaseDelay, 1.0f);
                CancelToken.ThrowIfCancellationRequested();
                ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                await Delay(BaseDelay, 1.5f);
                if (await PowerHouseChecks.ItemClonedSuccess(CancelToken))
                {
                    ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                    await Task.Delay(1000);
                }
                else
                {
                    return false;
                }
                await Delay(BaseDelay, 2.5f);
                await CheckPCs(item.GetConfiguration().Pieces.ToString(), CancelToken);
                await Delay(BaseDelay);
                TabBetween(5);
                await Delay(BaseDelay, 2.5f);
                ips.Keyboard.TextEntry(item.GetConfiguration().Pieces.ToString());
                item.SetFlag("was_received", true);
                return true;

            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                Debug.WriteLine(ex.StackTrace);
                return false;
            }
        }

        private static async Task<int?> Delay(int delay, float time_multiplier = 1.0f)
        {
            var timeElapsed = new Stopwatch();
            timeElapsed.Start();
            await Task.Delay(100);
            var ResetCursorFail = 0;
            if (CursorStatesSet)
            {
                while (!MouseHandler.KnownNormalCursorStates.Contains(MouseHandler.GetCursorState()))
                {
                    await Task.Delay((int)System.Math.Round(delay * 0.6f));
                    if (timeElapsed.ElapsedMilliseconds >= 10000)
                    {
                        MouseHandler.MouseMoveTo(new Point(Cursor.Position.X + 30, Cursor.Position.Y + 15));
                        timeElapsed.Stop();
                        ResetCursorFail++;
                        if (ResetCursorFail >= 5)
                        {
                            _ = ResetProcessAndCursorStates();
                            break;
                        }
                    }
                }
                return 0;
            }
            await Task.Delay((int)Math.Round(delay * time_multiplier));
            return 0;
        }

        [STAThread]
        private static async Task<bool> IterateThroughLines(Item Item, int ContainerSize, CancellationToken CancelToken = default)
        {
            var FailLimit = 1000;
            var FailCounter = 0;
            var TargetLine = Item.Line;
            InputSimulator ips = new InputSimulator();
            try
            {
                ClipboardHelper.ClearClipboardData();
            }
            catch (Exception)
            {
                return false;
            }
            PowerHouseChecks.EnsureUnstuckKeys();
            while (true)
            {
                try
                {
                    CancelToken.ThrowIfCancellationRequested();

                    if (FailCounter > FailLimit)
                    {
                        return false;
                    }
                    for (int j = 1; j <= 3; j++)
                    {
                        ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                    }
                    var CopiedText = ClipboardHelper.GetClipboardData();
                    if (!string.IsNullOrEmpty(CopiedText) && !string.IsNullOrWhiteSpace(CopiedText))
                    {
                        FailCounter = 0;
                        var CopiedTextToNumber = int.Parse(ClipboardHelper.GetClipboardData());
                        if (CopiedTextToNumber != TargetLine)
                        {
                            var Difference = TargetLine - CopiedTextToNumber;
                            if (Difference > 0)
                            {
                                for (int i = 1; i <= Difference; i++)
                                {

                                    CancelToken.ThrowIfCancellationRequested();
                                    ips.Keyboard.KeyDown(InputSimulatorEx.Native.VirtualKeyCode.DOWN);
                                    await Task.Delay(100);

                                }
                            }
                            if (Difference < 0)
                            {
                                //if receiving breaks its probably because of this change
                                for (int i = 1; i <= Difference.ConvertNumber(); i++)
                                {
                                    CancelToken.ThrowIfCancellationRequested();
                                    ips.Keyboard.KeyDown(InputSimulatorEx.Native.VirtualKeyCode.UP);
                                    await Task.Delay(100);
                                }
                            }
                        }
                        else
                        {
                            for (int j = 1; j <= 2; j++)
                            {
                                ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                                await Task.Delay(25);
                            }

                            CopiedText = ClipboardHelper.GetClipboardData();
                            int.TryParse(CopiedText, out CopiedTextToNumber);

                            if (!string.IsNullOrEmpty(CopiedText) && !string.IsNullOrWhiteSpace(CopiedText) && CopiedTextToNumber != TargetLine)
                                continue;

                            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.TAB);
                            ips.Keyboard.KeyDown(InputSimulatorEx.Native.VirtualKeyCode.CONTROL);
                            await Task.Delay(100);
                            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                            await Task.Delay(100);
                            ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.CONTROL);
                            return true;
                        }
                    }
                    else
                    {
                        FailCounter++;
                    }
                }
                catch (Exception ex)
                {
                    if (ex is OperationCanceledException || ex is TaskCanceledException)
                    {
                        Debug.WriteLine("receiving interrupted");
                        return false;
                    }
                    if (ex.Message == "Iteration timeout")
                    {
                        return false;
                    }
                    Debug.WriteLine($"Caught Exception {ex}, line:{Clipboard.GetText()} at line iterating");
                }

            }
        }

        private static async Task UpdateProgressBar(Receiving RcvTask, CancellationToken cancel_token)
        {
            while (!RcvTask.IsComplete)
            {
                if (ReceivingGUI.GetInstance() != null)
                {
                    ReceivingGUI.GetInstance()?.SetProgressBar(iteration);
                    await Task.Delay(2500);
                }
            }

        }

        internal static async Task TestThreadSTA()
        {
            for (int i = 0; i < 10; i++)
            {
                Debug.WriteLine(ClipboardHelper.GetClipboardData());
                Thread.Sleep(500);
            }
        }
        // Calculates the weighted average given a dictionary of value (int) and weight (int)
        public static double CalculateWeightedAverage(Dictionary<int, int> valueWeights)
        {
            if (valueWeights == null || valueWeights.Count == 0)
                return 0.0;

            double weightedSum = 0;
            int totalWeight = 0;
            foreach (var kvp in valueWeights)
            {
                weightedSum += kvp.Key * kvp.Value;
                totalWeight += kvp.Value;
            }
            return totalWeight == 0 ? 0.0 : weightedSum / totalWeight;
        }
    }
}
