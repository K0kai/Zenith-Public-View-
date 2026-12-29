using System.Data;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using ArcherTools_0._0._1.audio;
using ArcherTools_0._0._1.classes;
using ArcherTools_0._0._1.classes.legacy;
using ArcherTools_0._0._1.classes.tasks;
using ArcherTools_0._0._1.controllers;
using ArcherTools_0._0._1.logging;
using ArcherTools_0._0._1.navigation;
using ArcherTools_0._0._1.navigation.powerhouse;
using ArcherTools_0._0._1.Properties.audio;
using ArcherTools_0._0._1.utilities;
using ArcherTools_0._0._1.utilities.handlers;
using ArcherTools_0._0._1.utilities.strings;
using InputSimulatorEx;
using static ArcherTools_0._0._1.DirectoryControl;
using static ArcherTools_0._0._1.enums.ReturnCodeEnum;
using static ArcherTools_0._0._1.navigation.powerhouse.PowerHouseNavigation;

namespace ArcherTools_0._0._1.methods.powerhouse
{

    internal class Inventory : CancellableTask, ICloneable, IPwhMethod
    {

        public static int PwhMonitor = 0;
        private static int BaseDelay = 500;
        internal static string[] Params = new List<string>()
        {
            "create",
            "create nodefault",
            "clone",
            "clone, frompwh",
            "clone, nodefault",
            "shortage",
            "extraction",
            "extraction styles"
        }.ToArray();

        public enum InventoryMoveSettings
        {
            None = 0,
            PalletIsDestination = 1,

        }

        public Inventory() : base()
        {
            TaskManager.AddToList(this);
        }

        public static List<string> FantasyLocations = new() { "BP", "RESEARCH", "LPR" };
        public async Task<ReturnCode> ExtractItemCodes(List<Item> Items)
        {
            var CancelToken = this.CancellationToken;

            await Task.Delay(3000);

            await PreInitAsync(CancelToken);

            if (Items.Count == 0)
            {
                MessageBox.Show("There are no styles for extraction.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return ReturnCode.TaskCancelled;
            }
            try
            {
                await Task.Delay(2000);
                CancelToken.ThrowIfCancellationRequested();
                await Task.Delay(1000);
                var Owner = "(ALL)";
                var sb = new StringBuilder();
                var ips = new InputSimulator();
                var InvLogger = new Logger(ContainerReport.ReportFilePath + $"\\logs\\inventory_log{DateTime.Today.ToString("dd-MM-yyyy")}.txt");
                string tempFilePath = Path.Combine(Path.GetTempPath(), "TempStyles.txt");
                InvLogger.Log($"Style extraction initialized [{DateTime.Now}]");
                ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.CONTROL);
                ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.END);
                ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.SHIFT);
                ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                // Move to Item Search Window
                await DetectCursorStates(CancelToken);

                await Delay(BaseDelay, 1.5f);

                try
                {
                    PWHMoveTo(PWHLocationsOnScreen.ItemSearchWindow, 0.6);
                }
                catch (Exception)
                {
                    try
                    {
                        CancelToken.ThrowIfCancellationRequested();
                        PWHMoveTo(PWHLocationsOnScreen.InquiryDropdownButton, new Point(15, 5));
                        MouseHandler.MouseClick();
                        await Delay(BaseDelay, 1.5f);
                        PWHMoveTo(PWHLocationsOnScreen.InquiryItemSearchButton, new Point(15, 5));
                        MouseHandler.MouseClick();
                        ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.CONTROL);
                        ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.SHIFT);
                        ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                        CancelToken.ThrowIfCancellationRequested();
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine("Interrupting extraction");
                        Debug.WriteLine(ex.StackTrace);
                        InvLogger.Log($"Could not find the required window, ending extraction: {ex.Message} [{DateTime.Now}]");
                        return ReturnCode.ExceptionThrown;
                    }
                }
                // Stop program if can't
                await Delay(BaseDelay, 1.5f);
                PWHMoveTo(PWHLocationsOnScreen.ItemSearchWindow, new Point(150, 70), 0.5);
                MouseHandler.MouseClick();
                await Delay(BaseDelay, 1.5f);
                ips.Keyboard.TextEntry(Owner);
                await Delay(BaseDelay);
                TabBetween(2);
                await (Delay(BaseDelay));
                await Task.Delay(1200);

                foreach (var Item in Items)
                {
                    ClipboardHelper.ClearClipboardData();
                    InvLogger.Log($"Extracting items for style {Item.Style} [{DateTime.Now}]");
                    CancelToken.ThrowIfCancellationRequested();
                    PWHMoveTo(PWHLocationsOnScreen.ItemSearchOwnerInputBox, new Point(200, 28), 0.6);
                    MouseHandler.MouseClick();
                    await (Delay(BaseDelay));
                    ips.Keyboard.TextEntry(Item.Style);
                    await (Delay(BaseDelay));
                    ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                    await (Delay(BaseDelay));
                    TabBetween(1);
                    await (Delay(BaseDelay, 3.0f));
                    MouseHandler.MouseMoveTo(new Point(Cursor.Position.X + 200, Cursor.Position.Y + 100));
                    var ItemCodeList = await ReadItemCodes(100, () => { ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.DOWN); }, CancelToken, this);
                    if (ItemCodeList != null && ItemCodeList.Count > 0)
                    {
                        foreach (var itemCode in ItemCodeList)
                        {
                            var sb_string = sb.ToString().Trim();
                            if (!sb_string.Contains(itemCode.Trim()))
                                sb.AppendLine(itemCode.Trim());
                        }
                    }

                }
                File.WriteAllText(tempFilePath, sb.ToString());
                Process.Start("notepad.exe", tempFilePath);
                _ = AudioPlayer.PlayAudioAsync(OperationsAudioResources.operation_complete);
                InvLogger.SaveLog();
                return ReturnCode.Success;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"{ex.Message} at extraction");
                return ReturnCode.UnknownError;
            }
        }

        public async Task<ReturnCode> ExtractConfigurations(List<Item> Items)
        {
            var CancelToken = this.CancellationToken;

            await Task.Delay(3000);

            await PreInitAsync(CancelToken);

            if (Items.Count == 0)
            {
                MessageBox.Show("There are no items for extraction.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return ReturnCode.TaskCancelled;
            }
            try
            {
                await Task.Delay(2000);
                CancelToken.ThrowIfCancellationRequested();
                await Task.Delay(1000);
                var Owner = "(ALL)";
                var sb = new StringBuilder();
                var ips = new InputSimulator();
                var InvLogger = new Logger(ContainerReport.ReportFilePath + $"\\logs\\inventory_log{DateTime.Today.ToString("dd-MM-yyyy")}.txt");
                string tempFilePath = Path.Combine(Path.GetTempPath(), "TempConfigs.txt");
                InvLogger.Log($"Config extraction initialized [{DateTime.Now}]");
                ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.CONTROL);
                ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.END);
                ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.SHIFT);
                ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                // Move to Item Search Window
                await DetectCursorStates(CancelToken);

                await Delay(BaseDelay, 1.5f);

                try
                {
                    PWHMoveTo(PWHLocationsOnScreen.ItemSearchWindow, 0.6);
                }
                catch (Exception)
                {
                    try
                    {
                        CancelToken.ThrowIfCancellationRequested();
                        PWHMoveTo(PWHLocationsOnScreen.InquiryDropdownButton, new Point(15, 5));
                        MouseHandler.MouseClick();
                        await Delay(BaseDelay, 1.5f);
                        PWHMoveTo(PWHLocationsOnScreen.InquiryItemSearchButton, new Point(15, 5));
                        MouseHandler.MouseClick();
                        ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.CONTROL);
                        ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.SHIFT);
                        ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                        CancelToken.ThrowIfCancellationRequested();
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine("Interrupting extraction");
                        Debug.WriteLine(ex.StackTrace);
                        InvLogger.Log($"Could not find the required window, ending extraction: {ex.Message} [{DateTime.Now}]");
                        return ReturnCode.ExceptionThrown;
                    }
                }
                // Stop program if can't
                await Delay(BaseDelay, 1.5f);
                PWHMoveTo(PWHLocationsOnScreen.ItemSearchWindow, new Point(150, 70), 0.5);
                MouseHandler.MouseClick();
                await Delay(BaseDelay, 1.5f);
                ips.Keyboard.TextEntry(Owner);
                await Delay(BaseDelay);
                TabBetween(2);
                await (Delay(BaseDelay));

                foreach (var Item in Items)
                {
                    InvLogger.Log($"Extracting config for item [{DateTime.Now}]");
                    CancelToken.ThrowIfCancellationRequested();
                    PWHMoveTo(PWHLocationsOnScreen.ItemSearchOwnerInputBox, new Point(200, 28), 0.6);
                    MouseHandler.MouseClick();
                    await (Delay(BaseDelay));
                    ips.Keyboard.TextEntry(Item.ItemCode);
                    await (Delay(BaseDelay));
                    ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                    await (Delay(BaseDelay));
                    TabBetween(1);
                    await (Delay(BaseDelay, 3.0f));
                    MouseHandler.MouseMoveTo(new Point(PwhMonitor + 200, 100));

                    CancelToken.ThrowIfCancellationRequested();
                    PWHMoveTo(PWHLocationsOnScreen.ItemMaintenanceIcon, new Point(5, 2));
                    await (Delay(BaseDelay, 0.4f));
                    MouseHandler.MouseClick();
                    await (Delay(BaseDelay, 2.0f));
                    PWHMoveTo(PWHLocationsOnScreen.ItemConfigurationIcon, new Point(5, 2));
                    MouseHandler.MouseClick();
                    try
                    {
                        await PWHClickAt(PWHLocationsOnScreen.ItemConfigurationWindow, new Point(132, 33), 0.75);
                        await (Delay(BaseDelay, 0.4f));
                        await PWHClickAt(PWHLocationsOnScreen.ItemConfigurationWindow, new Point(200, 68));
                    }
                    catch (Exception)
                    {
                        InvLogger.Log($"Could not find the required window ({PWHLocationsOnScreen.ItemConfigurationWindow.ToString()}) at: Item code: {Item.ItemCode} [{DateTime.Now}]");
                        continue;
                    }

                    CancelToken.ThrowIfCancellationRequested();
                    var PcsCheckResult = await ComplexCheckPieces(99999.ToString(), Item, CancelToken, EnsureDefault: false);
                    sb.Append($"{Item.ItemCode} = ");
                    sb.Append($"{Item.Configurations?.Select(p => p).Where(it => it.IsDefault).FirstOrDefault()?.Pieces} | ");
                    Item.Configurations?.Remove(Item.Configurations?.Select(p => p).Where(it => it.IsDefault).FirstOrDefault());
                    Item.Configurations?.Select(a => a).Where(a => a.Pieces != 0).ToList().ForEach(p => sb.Append($"{p.Pieces} |"));
                    sb.AppendLine();

                    await Delay(BaseDelay, 1.0f);
                    ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_S);
                    await Delay(BaseDelay, 1.0f);
                    await Delay(100);
                    await PWHClickAt(PWHLocationsOnScreen.GeneralWindowCloseButton, new Point(5, 2), 0.85);
                    await Delay(BaseDelay, 2.0f);
                    await Delay(100);
                    await PWHClickAt(PWHLocationsOnScreen.GeneralWindowCloseButton, new Point(5, 2), 0.85);
                    continue;
                }
                InvLogger.SaveLog();
                File.WriteAllText(tempFilePath, sb.ToString());
                Process.Start("notepad.exe", tempFilePath);
                _ = AudioPlayer.PlayAudioAsync(OperationsAudioResources.operation_complete);
                return ReturnCode.Success;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"{ex.Message} at shortage adjustment");
                return ReturnCode.UnknownError;
            }


        }

        public static bool IsFantasyLocation(string location)
        {
            if (string.IsNullOrEmpty(location))
            {
                return false;
            }
            foreach (var fantasyLocation in FantasyLocations)
            {
                if (location.StartsWith(fantasyLocation, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return FantasyLocations.Contains(location.ToUpperInvariant().Trim());
        }

        public class InventoryMoveResult
        {
            public List<DataRow>? FailedDataRows { get; set; }
            public ReturnCode? ResultCode { get; set; }
            public InventoryMoveResult(List<DataRow> failedDataRows, ReturnCode result)
            {
                FailedDataRows = failedDataRows;
                ResultCode = result;
            }
            public InventoryMoveResult()
            {

            }
        }

        public async Task<InventoryMoveResult> MoveLocationsForContents(DataTable DataTableContents, InventoryMoveSettings Settings = InventoryMoveSettings.None, string? OverrideLocation = null)
        {
            List<DataRow> FailedDataRows = new();
            var ips = new InputSimulator();
            var CancelToken = CancellationToken;
            var InvLog = new Logger(ContainerReport.ReportFilePath + $"\\logs\\inventory_move_log_{DateTime.Today.ToString("g")}.txt");
            var InventoryResult = new InventoryMoveResult();
            var PwhMonitor = WindowHandler.GetScreenFromProcessName("mstsc") ?? WindowHandler.GetScreenFromProcessName("Remote Desktop Connection");

            async Task<bool> VerifyLocationIsMoved(string location)
            {
                ClipboardHelper.ClearClipboardData();
                location = location.Trim();
                await Delay(BaseDelay, 0.25f);
                ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.HOME);
                TabBetween(1);
                await Delay(BaseDelay, 0.5f);
                ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.UP);
                var copiedLocation = string.Empty;
                for (int copy = 0; copy < 3; copy++)
                {
                    ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                    await Delay(BaseDelay, 0.25f);
                }
                copiedLocation = ClipboardHelper.GetClipboardData()?.Trim();
                return copiedLocation?.Equals(location, StringComparison.OrdinalIgnoreCase) ?? true;
            }

            async Task<bool> IterateThroughContentsPWH(string content)
            {
                content = content.Trim();
                var DuplicateTolerance = 5;
                var ExceptionsInARow = 0;
                var GoUp = () => { ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.UP); };
                var GoDown = () => { ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.DOWN); };
                try
                {
                    ClipboardHelper.ClearClipboardData();
                    var LastItem = string.Empty;
                    var Duplicates = 0;

                    for (int i = 0; i < 400; i++)
                    {
                        CancelToken.ThrowIfCancellationRequested();
                        if (Duplicates > DuplicateTolerance)
                        {
                            return false;
                        }
                        var CopiedItem = string.Empty;
                        for (int copy = 0; copy < 2; copy++)
                        {
                            ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                            await Delay(BaseDelay, 0.5f);
                        }
                        CopiedItem = ClipboardHelper.GetClipboardData()?.Trim();
                        if (CopiedItem == LastItem)
                        {
                            Duplicates++;
                        }
                        if (CopiedItem == content)
                        {
                            for (int copy = 0; copy < 2; copy++)
                            {
                                ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                                await Delay(BaseDelay, 0.5f);
                            }
                            CopiedItem = ClipboardHelper.GetClipboardData()?.Trim();

                            if (CopiedItem == content)
                                return true;
                        }
                        else
                        {
                            Duplicates--;
                            if (i >= 400 / 2)
                            {
                                GoUp();
                            }
                            else
                            {
                                GoDown();
                            }
                        }

                        ExceptionsInARow--;
                        await Delay(BaseDelay, 0.5f);

                    }
                }
                catch (Exception ex)
                {
                    ExceptionsInARow++;
                    InvLog.Log($"{ex.Message} during iteration through contents in PWH");
                    Debug.WriteLine($"{ex.Message} during iteration through contents in PWH");
                }
                return false;
            }

            async Task<bool> TryClickOnContent(string content)
            {
                ClipboardHelper.ClearClipboardData();
                content = content.Trim();
                var OcrClicker = new OcrClicker(PwhMonitor);
                try
                {
                    CancelToken.ThrowIfCancellationRequested();
                    var result = OcrClicker.ClickTextOnFullScreen(content, 0.60);
                    if (!result)
                    {
                        return false;
                    }
                    else
                    {
                        var CopiedResult = string.Empty;
                        for (int it = 0; it < 2; it++)
                        {
                            ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                            await Delay(BaseDelay, 0.1f);
                        }
                        CancelToken.ThrowIfCancellationRequested();
                        CopiedResult = ClipboardHelper.GetClipboardData()?.Trim();
                        if (CopiedResult != content)
                        {
                            return false;
                        }
                        else
                        {
                            return true;
                        }
                    }
                }
                catch (Exception Ex)
                {
                    InvLog.Log($"Clicking text on screen failed: {Ex.Message}");
                    return false;
                }
            }

            await Task.Delay(5000);
            await PreInitAsync(CancelToken);
            await Task.Delay(1000);
            try
            {
                CancelToken.ThrowIfCancellationRequested();
                ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.CONTROL);
                ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.END);
                ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.SHIFT);
                ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                // Move to Item Search Window
                await DetectCursorStates(CancelToken);

                await Delay(BaseDelay, 1.5f);

                try
                {
                    PWHMoveTo(PWHLocationsOnScreen.ItemSearchWindow, 0.6);
                }
                catch (Exception)
                {
                    try
                    {
                        CancelToken.ThrowIfCancellationRequested();
                        PWHMoveTo(PWHLocationsOnScreen.InquiryDropdownButton, new Point(15, 5));
                        MouseHandler.MouseClick();
                        await Delay(BaseDelay, 1.5f);
                        PWHMoveTo(PWHLocationsOnScreen.InquiryAdjInvSearch, new Point(15, 5));
                        MouseHandler.MouseClick();
                        CancelToken.ThrowIfCancellationRequested();
                    }
                    catch (Exception ex)
                    {
                        InvLog.Log($"Could not find the required window, ending inventory move: {ex.Message}\n{ex.StackTrace} [{DateTime.Now}]");
                        InvLog.SaveLog();
                        InventoryResult.FailedDataRows = FailedDataRows;
                        InventoryResult.ResultCode = ReturnCode.ExceptionThrown;
                        return InventoryResult;
                    }
                }
                var HasPalletColumn = DataTableContents.Columns.Contains("Pallet");
                var HasItemColumn = DataTableContents.Columns.Contains("Item");
                var HasLocationColumn = DataTableContents.Columns.Contains("Location");
                var HasOwnerColumn = DataTableContents.Columns.Contains("Owner");
                foreach (DataRow rowContent in DataTableContents.Rows)
                {
                    if ((HasItemColumn && HasLocationColumn) || (HasPalletColumn && HasLocationColumn))
                    {
                        try
                        {
                            await PWHClickAt(PWHLocationsOnScreen.AdjInvSearchHeader, null, threshold: 0.80);
                        }
                        catch
                        {
                            await PWHClickAt(PWHLocationsOnScreen.InquiryDropdownButton, new Point(15, 5));
                            await Delay(BaseDelay, 0.1f);
                            await PWHClickAt(PWHLocationsOnScreen.InquiryAdjInvSearch, new Point(15, 5));
                        }
                        var PalletRow = HasPalletColumn ? rowContent["Pallet"] : null;
                        var ItemRow = HasItemColumn ? rowContent["Item"] : null;
                        var LocationRow = rowContent["Location"];
                        var OwnerRow = HasOwnerColumn ? rowContent["Owner"] : null;

                        var LocationStringFromTable = LocationRow.ToString()?.Trim();
                        var FinalLocationString = string.IsNullOrWhiteSpace(OverrideLocation) ? LocationStringFromTable : OverrideLocation;

                        if (PalletRow != null)
                        {
                            var PalletString = PalletRow.ToString()?.Trim();
                            var ItemString = ItemRow?.ToString()?.Trim();
                            var UsePallet = !string.IsNullOrWhiteSpace(PalletString);
                            var OwnerString = OwnerRow?.ToString()?.Trim();

                            var ClickContentResult = false;
                            for (int it = 0; it < 2; it++)
                            {
                                try
                                {
                                    if (UsePallet)
                                        await PWHClickAt(PWHLocationsOnScreen.AdjInvSearchPalletsInact, offset: new Point(30, 2), threshold: 0.85);
                                    else if (!string.IsNullOrWhiteSpace(ItemString) && !UsePallet)
                                        await PWHClickAt(PWHLocationsOnScreen.AdjInvSearchContentsInact, offset: new Point(30, 2), threshold: 0.85);
                                    else
                                    {
                                        InvLog.Log($"Data is invalid, unable to continue\nItemString: {ItemString}\nPalletString{PalletString}");
                                        FailedDataRows.Add(rowContent);
                                        continue;
                                    }

                                }
                                catch (Exception)
                                {
                                    if (!string.IsNullOrWhiteSpace(PalletString))
                                        await PWHClickAt(PWHLocationsOnScreen.AdjInvSearchPalletsAct, offset: new Point(30, 2), threshold: 0.85);
                                    else if (!string.IsNullOrWhiteSpace(ItemString) && !UsePallet)
                                        await PWHClickAt(PWHLocationsOnScreen.AdjInvSearchContentsAct, offset: new Point(30, 2), threshold: 0.85);
                                    else
                                    {
                                        InvLog.Log($"Data is invalid, unable to continue\nItemString: {ItemString}\nPalletString{PalletString}");
                                        FailedDataRows.Add(rowContent);
                                        continue;
                                    }
                                }
                                CancelToken.ThrowIfCancellationRequested();
                                await Task.Delay(1200);
                                await Delay(BaseDelay, 0.1f);
                                if (UsePallet)
                                {
                                    TabBetween(2);
                                    await Delay(BaseDelay, 0.25f);
                                    ips.Keyboard.TextEntry(PalletString);
                                    ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                                    await Delay(BaseDelay, 1.0f);
                                    ClickContentResult = await TryClickOnContent(PalletString);
                                    if (ClickContentResult)
                                    {
                                        break;
                                    }
                                    else
                                    {
                                        await PWHClickAt(PWHLocationsOnScreen.AdjInvSearchHeader, null, threshold: 0.80);
                                    }
                                }
                                else
                                {
                                    if (string.IsNullOrWhiteSpace(OwnerString))
                                    {
                                        FailedDataRows.Add(rowContent);
                                        continue;
                                    }
                                    TabBetween(1);
                                    ips.Keyboard.TextEntry(LocationStringFromTable);
                                    await Delay(BaseDelay, 0.5f);
                                    TabBetween(4);
                                    await Delay(BaseDelay, 0.25f);
                                    ips.Keyboard.TextEntry(OwnerString);
                                    TabBetween(1);
                                    ips.Keyboard.TextEntry(ItemString);
                                    await Delay(BaseDelay, 1.0f);
                                    CancelToken.ThrowIfCancellationRequested();
                                    ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                                }

                            }
                            if (UsePallet && !ClickContentResult)
                            {
                                InvLog.Log($"OCR Click at content result failed, going manual");
                                TabBetween(2);
                                var iterationResult = await IterateThroughContentsPWH(PalletString);
                                if (!iterationResult)
                                {
                                    FailedDataRows.Add(rowContent);
                                    continue;
                                }

                            }
                            if (UsePallet)
                            {
                                var IsAlreadyMoved = await VerifyLocationIsMoved(FinalLocationString);
                                if (IsAlreadyMoved)
                                {
                                    FailedDataRows.Add(rowContent);
                                    continue;
                                }
                            }

                            await PWHClickAt(PWHLocationsOnScreen.AdjustInventoryIcon, offset: new Point(5, 2));
                            await Delay(BaseDelay, 1.25f);
                            try
                            {
                                await PWHClickAt(PWHLocationsOnScreen.AdjInvLockIcon, offset: new Point(5, 2));
                            }
                            catch (Exception ex)
                            {
                                Debug.WriteLine($"Unable to find Lock icon {ex.Message}");
                                FailedDataRows.Add(rowContent);
                                await PWHClickAt(PWHLocationsOnScreen.GeneralWindowCloseButton, new Point(5, 2));
                                InvLog.Log($"Unable to find Lock icon {ex.Message}");
                                continue;
                            }
                            await Task.Delay(1500);
                            await Delay(BaseDelay, 0.5f);
                            await PWHClickAt(PWHLocationsOnScreen.AdjInvMoveIcon, new Point(5, 2));
                            try
                            {
                                await PWHClickAt(PWHLocationsOnScreen.MoveContentHeader, new Point(10, 2));
                            }
                            catch
                            {
                                await PWHClickAt(PWHLocationsOnScreen.MovePalletHeader, new Point(10, 2));
                            }
                            if (UsePallet)
                            {
                                TabBetween(1);
                                ips.Keyboard.TextEntry(FinalLocationString);
                                TabBetween(1);
                                ips.Keyboard.TextEntry("ADJUSTMENTS");
                                TabBetween(2);
                            }
                            else
                            {
                                TabBetween(1);
                                ips.Keyboard.TextEntry(FinalLocationString);
                                TabBetween(1);
                                if (Settings == InventoryMoveSettings.PalletIsDestination)
                                    ips.Keyboard.TextEntry(PalletString);
                                TabBetween(3);
                                ips.Keyboard.TextEntry("ADJUSTMENTS");
                                TabBetween(2);
                            }
                            CancelToken.ThrowIfCancellationRequested();
                            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                            await Task.Delay(1000);
                            await Delay(BaseDelay, 0.1f);
                            await PWHClickAt(PWHLocationsOnScreen.GeneralWindowCloseButton, new Point(5, 2));

                        }
                    }
                    else
                    {
                        MessageBox.Show("It's required to have at least an item column and location column or a pallet column and location column\nUnless specified in the settings.", "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                        InventoryResult.ResultCode = ReturnCode.InvalidInput;
                        CompleteTask();
                        return InventoryResult;
                    }
                }
                InvLog.Log($"The program has completed its run successfully.\nTotal failed rows: {FailedDataRows.Count}");
                InvLog.SaveLog();
                InventoryResult.FailedDataRows = FailedDataRows;
                InventoryResult.ResultCode = ReturnCode.Success;
                CompleteTask();
                return InventoryResult;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"{ex.Message} during moving locations");
                InvLog.Log($"Fatal error occurred during locations move {ex.Message}");
                InvLog.SaveLog();
                InventoryResult.FailedDataRows = FailedDataRows;
                InventoryResult.ResultCode = ReturnCode.ExceptionThrown;
                CompleteTask();
                return InventoryResult;
            }


        }
        public async Task<ReturnCode> AdjustCfgShortagesForItems(List<Item> Items, string Owner = "")
        {
            var CancelToken = this.CancellationToken;
            if (Items.Count == 0)
            {
                MessageBox.Show("There are no configurations to be created", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return ReturnCode.TaskCancelled;
            }
            try
            {
                await Task.Delay(2000);
                CancelToken.ThrowIfCancellationRequested();
                await Task.Delay(1000);
                Owner = string.IsNullOrEmpty(Owner) ? "(ALL)" : Owner;
                var ips = new InputSimulator();
                var InvLogger = new Logger(ContainerReport.ReportFilePath + $"\\logs\\inventory_log{DateTime.Today.ToString("dd-MM-yyyy")}.txt");
                InvLogger.Log($"Inventory config creation initialized [{DateTime.Now}]");
                ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.CONTROL);
                ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.END);
                ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.SHIFT);
                ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                // Move to Item Search Window
                await DetectCursorStates(CancelToken);

                await Delay(BaseDelay, 1.5f);

                try
                {
                    PWHMoveTo(PWHLocationsOnScreen.ItemSearchWindow, 0.6);
                }
                catch (Exception)
                {
                    try
                    {
                        CancelToken.ThrowIfCancellationRequested();
                        PWHMoveTo(PWHLocationsOnScreen.InquiryDropdownButton, new Point(15, 5));
                        MouseHandler.MouseClick();
                        await Delay(BaseDelay, 1.5f);
                        PWHMoveTo(PWHLocationsOnScreen.InquiryItemSearchButton, new Point(15, 5));
                        MouseHandler.MouseClick();
                        ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.CONTROL);
                        ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.SHIFT);
                        ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                        CancelToken.ThrowIfCancellationRequested();
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine("Interrupting inventory configuration");
                        Debug.WriteLine(ex.StackTrace);
                        InvLogger.Log($"Could not find the required window, ending inventory configuration: {ex.Message} [{DateTime.Now}]");
                        return ReturnCode.ExceptionThrown;
                    }
                }
                // Stop program if can't
                await Delay(BaseDelay, 1.5f);
                PWHMoveTo(PWHLocationsOnScreen.ItemSearchWindow, new Point(150, 70), 0.5);
                MouseHandler.MouseClick();
                await Delay(BaseDelay, 1.5f);
                ips.Keyboard.TextEntry(Owner);
                await Delay(BaseDelay);
                TabBetween(2);
                await (Delay(BaseDelay));

                foreach (var Item in Items)
                {
                    if (Item.ItemPieces <= 0)
                        continue;
                    InvLogger.Log($"Creating configuration for item [{DateTime.Now}]");
                    CancelToken.ThrowIfCancellationRequested();
                    PWHMoveTo(PWHLocationsOnScreen.ItemSearchOwnerInputBox, new Point(200, 28), 0.6);
                    MouseHandler.MouseClick();
                    await (Delay(BaseDelay));
                    ips.Keyboard.TextEntry(Item.ItemCode);
                    await (Delay(BaseDelay));
                    ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                    await (Delay(BaseDelay));
                    TabBetween(1);
                    await (Delay(BaseDelay, 3.0f));
                    MouseHandler.MouseMoveTo(new Point(PwhMonitor + 200, 100));

                    CancelToken.ThrowIfCancellationRequested();
                    PWHMoveTo(PWHLocationsOnScreen.ItemMaintenanceIcon, new Point(5, 2));
                    await (Delay(BaseDelay, 0.4f));
                    MouseHandler.MouseClick();
                    await (Delay(BaseDelay, 2.0f));
                    PWHMoveTo(PWHLocationsOnScreen.ItemConfigurationIcon, new Point(5, 2));
                    MouseHandler.MouseClick();

                    InvLogger.Log($"Figuring out configuration for item {Item.ItemCode}");
                    try
                    {
                        await PWHClickAt(PWHLocationsOnScreen.ItemConfigurationWindow, new Point(132, 33), 0.75);
                        await (Delay(BaseDelay, 0.4f));
                        await PWHClickAt(PWHLocationsOnScreen.ItemConfigurationWindow, new Point(200, 68));
                    }
                    catch (Exception)
                    {
                        InvLogger.Log($"Could not find the required window ({PWHLocationsOnScreen.ItemConfigurationWindow.ToString()}) at: Item code: {Item.ItemCode} [{DateTime.Now}]");
                    }

                    CancelToken.ThrowIfCancellationRequested();
                    var TempItem = new Item("TEMP_ITEM");
                    var CheckResult = await PowerHouseChecks.CheckPCsForDefault(CancelToken, !Owner.Equals("BIO"));
                    if (CheckResult)
                    {
                        ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                        var CopiedPCs = Regex.Match(ClipboardHelper.GetClipboardData(), @"\d+").Value;
                        var IntCopiedPcs = 0;
                        int.TryParse(CopiedPCs, out IntCopiedPcs);
                        CancelToken.ThrowIfCancellationRequested();
                        if (IntCopiedPcs > 0)
                        {
                            var RestResult = Item.ItemPieces % IntCopiedPcs;
                            var DividedPieces = 0;
                            var TotalMinusDivision = 0;
                            var FinalPcs = 0;
                            if (RestResult > 0)
                            {
                                DividedPieces = (int)Math.Floor((float)Item.ItemPieces / IntCopiedPcs);
                                TotalMinusDivision = Item.ItemPieces - (IntCopiedPcs * DividedPieces);
                                FinalPcs = TotalMinusDivision;
                                Debug.WriteLine($"DividedPieces: {DividedPieces}\nTotalMinusDivision: {TotalMinusDivision}");
                                Item.Owner = Owner;
                                Item.AddConfiguration(new Configuration(DividedPieces));
                            }
                            else
                            {
                                await Delay(BaseDelay, 1.0f);
                                ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_S);
                                await Delay(BaseDelay, 1.0f);
                                await Delay(100);
                                await PWHClickAt(PWHLocationsOnScreen.GeneralWindowCloseButton, new Point(5, 2), 0.85);
                                await Delay(BaseDelay, 2.0f);
                                await Delay(100);
                                await PWHClickAt(PWHLocationsOnScreen.GeneralWindowCloseButton, new Point(5, 2), 0.85);
                                continue;
                            }
                            if (IntCopiedPcs > Item.ItemPieces)
                            {
                                FinalPcs = Item.ItemPieces;
                                DividedPieces = 1;
                            }
                            var PcsCheckResult = await ComplexCheckPieces(FinalPcs.ToString(), Item, CancelToken, EnsureDefault: false);
                            var ClonePieces = IntCopiedPcs > 0 && DividedPieces > 0 && (!PcsCheckResult.Equals("matched") && !PcsCheckResult.Equals("unmatched_canceled"));
                            if (ClonePieces)
                            {
                                PWHMoveTo(PWHLocationsOnScreen.ItemCloneIcon, new Point(5, 2));
                                MouseHandler.MouseClick();
                                try
                                {
                                    PWHMoveTo(PWHLocationsOnScreen.ItemConfigurationCloneCfgWindow, 0.6);
                                    MouseHandler.MouseClick();
                                    await Delay(BaseDelay, 3.0f);
                                    TabBetween(2);

                                    ips.Keyboard.TextEntry(FinalPcs + "PC");
                                    PWHMoveTo(PWHLocationsOnScreen.ItemConfigurationCloneCfgWindow, new Point(105, 97), 0.6);
                                    MouseHandler.MouseClick();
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
                                        return ReturnCode.UnknownError;
                                    }
                                    await Delay(BaseDelay, 2.5f);
                                    var tempItem = new Item();
                                    tempItem.Configurations.Add(new Configuration(FinalPcs.ToString()));
                                    await ComplexCheckPieces(FinalPcs.ToString(), tempItem, CancelToken, false);
                                    await Delay(BaseDelay);
                                    TabBetween(5);
                                    await Delay(BaseDelay, 2.5f);
                                    ips.Keyboard.TextEntry(FinalPcs.ToString());

                                }
                                catch (Exception)
                                {
                                    InvLogger.Log($"Could not find the required window ({PWHLocationsOnScreen.ItemConfigurationCloneCfgWindow.ToString()}), ending inventory configuration: {FinalPcs} [{DateTime.Now}]");
                                    return ReturnCode.UnknownError;
                                }
                            }
                            CancelToken.ThrowIfCancellationRequested();

                        }
                        CancelToken.ThrowIfCancellationRequested();
                        await Delay(BaseDelay, 1.0f);
                        ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_S);
                        await Delay(BaseDelay, 1.0f);
                        await Delay(100);
                        await PWHClickAt(PWHLocationsOnScreen.GeneralWindowCloseButton, new Point(5, 2), 0.85);
                        await Delay(BaseDelay, 2.0f);
                        await Delay(100);
                        await PWHClickAt(PWHLocationsOnScreen.GeneralWindowCloseButton, new Point(5, 2), 0.85);
                    }
                }
                InvLogger.SaveLog();
                _ = AudioPlayer.PlayAudioAsync(OperationsAudioResources.operation_complete);
                return ReturnCode.Success;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"{ex.Message} at shortage adjustment");
                return ReturnCode.UnknownError;
            }
        }
        public async Task<ReturnCode> CloneNewConfigForItems(Dictionary<LegacyItem, string> Items, string Owner = "", string[]? args = null)
        {
            var CancelToken = this.CancellationToken;
            if (Items.Count <= 0)
            {
                Debug.WriteLine("empty items, returning");
                return ReturnCode.UnknownError;
            }
            await Task.Delay(2000);
            CancelToken.ThrowIfCancellationRequested();
            await Task.Delay(1000);
            Owner = string.IsNullOrEmpty(Owner) ? "(ALL)" : Owner;
            var ips = new InputSimulator();
            var InvLogger = new Logger(ContainerReport.ReportFilePath + $"\\logs\\inventory_log{DateTime.Today.ToString("dd-MM-yyyy")}.txt");
            InvLogger.Log($"Inventory config cloning initialized [{DateTime.Now}]");
            ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.CONTROL);
            ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.END);
            ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.SHIFT);
            ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.VK_C);
            // Move to Item Search Window
            await DetectCursorStates(CancelToken);

            await Delay(BaseDelay, 1.5f);

            try
            {
                PWHMoveTo(PWHLocationsOnScreen.ItemSearchWindow, 0.6);
            }
            catch (Exception)
            {
                try
                {
                    CancelToken.ThrowIfCancellationRequested();
                    PWHMoveTo(PWHLocationsOnScreen.InquiryDropdownButton, new Point(15, 5));
                    MouseHandler.MouseClick();
                    await Delay(BaseDelay, 1.5f);
                    PWHMoveTo(PWHLocationsOnScreen.InquiryItemSearchButton, new Point(15, 5));
                    MouseHandler.MouseClick();
                    ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.CONTROL);
                    ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.END);
                    ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.SHIFT);
                    ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                    CancelToken.ThrowIfCancellationRequested();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Interrupting inventory configuration");
                    Debug.WriteLine(ex.StackTrace);
                    InvLogger.Log($"Could not find the required window, ending inventory configuration: {ex.Message} [{DateTime.Now}]");
                    return ReturnCode.ExceptionThrown;
                }
            }
            // Stop program if can't
            await Delay(BaseDelay, 1.5f);
            PWHMoveTo(PWHLocationsOnScreen.ItemSearchWindow, new Point(150, 70), 0.6);
            MouseHandler.MouseClick();
            await Delay(BaseDelay, 1.5f);
            ips.Keyboard.TextEntry(Owner);
            await Delay(BaseDelay);
            TabBetween(1);
            await (Delay(BaseDelay));
            if (Items.Count > 0)
            {
                foreach (var item_cfg in Items)
                {
                    try
                    {
                        InvLogger.Log($"Cloning configuration for item [{DateTime.Now}]");
                        CancelToken.ThrowIfCancellationRequested();
                        await (Delay(BaseDelay));
                        PWHMoveTo(PWHLocationsOnScreen.ItemSearchOwnerInputBox, new Point(200, 28), 0.6);
                        await (Delay(BaseDelay));
                        MouseHandler.MouseClick();
                        await (Delay(BaseDelay));
                        ips.Keyboard.TextEntry(item_cfg.Key.item_code);
                        await (Delay(BaseDelay));
                        ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                        await (Delay(BaseDelay));
                        TabBetween(1);
                        await (Delay(BaseDelay, 3.0f));
                        MouseHandler.MouseMoveTo(new Point(PwhMonitor + 200, 100));

                        CancelToken.ThrowIfCancellationRequested();
                        PWHMoveTo(PWHLocationsOnScreen.ItemMaintenanceIcon, new Point(5, 2));
                        await (Delay(BaseDelay, 0.4f));
                        MouseHandler.MouseClick();
                        await (Delay(BaseDelay, 2.0f));
                        PWHMoveTo(PWHLocationsOnScreen.ItemConfigurationIcon, new Point(5, 2));
                        MouseHandler.MouseClick();
                        var split_pcs = item_cfg.Value.Split(',');
                        foreach (var pcs in split_pcs)
                        {
                            var clean_string = new string(pcs.Where(char.IsDigit).ToArray());
                            if (clean_string.Equals("0"))
                            {
                                continue;
                            }
                            InvLogger.Log($"Cloning configuration for pcs [{pcs}] [{DateTime.Now}]");
                            var CheckPcs = CheckPCs(pcs.Trim(), CancelToken);
                            CancelToken.ThrowIfCancellationRequested();
                            await (Delay(BaseDelay, 2.0f));
                            Debug.WriteLine(CheckPcs);
                            if (!await CheckPcs)
                            {
                                await Task.Delay(2000);
                                var end_early = Owner.Equals("BIO", StringComparison.OrdinalIgnoreCase) ? false : true;
                                InvLogger.Log($"Owner is {Owner}, ending early? {end_early} [{DateTime.Now}]");
                                var default_check = await PowerHouseChecks.CheckPCsForDefault(CancelToken, end_early);
                                PWHMoveTo(PWHLocationsOnScreen.ItemCloneIcon, new Point(5, 2));
                                MouseHandler.MouseClick();
                                try
                                {
                                    PWHMoveTo(PWHLocationsOnScreen.ItemConfigurationCloneCfgWindow, 0.6);
                                    MouseHandler.MouseClick();
                                    await Delay(BaseDelay, 3.0f);
                                    TabBetween(2);

                                    ips.Keyboard.TextEntry(clean_string + "PC");
                                    PWHMoveTo(PWHLocationsOnScreen.ItemConfigurationCloneCfgWindow, new Point(105, 97), 0.6);
                                    MouseHandler.MouseClick();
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
                                    else if (await PowerHouseChecks.CFGCodeExists(CancelToken))
                                    {
                                        ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                                        await Task.Delay(1000);
                                        TabBetween(2);
                                        ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                                        await Delay(BaseDelay, 1.0f);
                                        ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_S);
                                        await Delay(BaseDelay, 1.0f);
                                        await PWHClickAt(PWHLocationsOnScreen.GeneralWindowCloseButton, new Point(5, 2), 0.85);
                                        await Delay(BaseDelay, 2.0f);
                                        await PWHClickAt(PWHLocationsOnScreen.GeneralWindowCloseButton, new Point(5, 2), 0.85);
                                        continue;
                                    }
                                    else
                                    {
                                        return ReturnCode.UnknownError;
                                    }
                                    await Delay(BaseDelay, 2.5f);
                                    var tempItem = new Item();
                                    tempItem.Configurations.Add(new Configuration(pcs.Trim()));
                                    await ComplexCheckPieces(pcs.Trim(), tempItem, CancelToken, false);
                                    await Delay(BaseDelay);
                                    TabBetween(5);
                                    await Delay(BaseDelay, 2.5f);
                                    ips.Keyboard.TextEntry(clean_string);

                                }
                                catch (Exception)
                                {
                                    InvLogger.Log($"Could not find the required window ({PWHLocationsOnScreen.ItemConfigurationCloneCfgWindow.ToString()}), ending inventory configuration: {pcs} [{DateTime.Now}]");
                                    return ReturnCode.UnknownError;
                                }
                            }
                            else
                            {
                                await Delay(BaseDelay);
                                TabBetween(5);
                                await Delay(BaseDelay);
                                ips.Keyboard.TextEntry(clean_string);
                                await Delay(BaseDelay);
                                await Task.Delay(1000);
                                await PWHClickAt(PWHLocationsOnScreen.ItemConfigurationWindow, new Point(132, 33), 0.75);
                                continue;
                            }
                        }
                        CancelToken.ThrowIfCancellationRequested();
                        await Delay(BaseDelay, 1.0f);
                        ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_S);
                        await Delay(BaseDelay, 1.0f);
                        await PWHClickAt(PWHLocationsOnScreen.GeneralWindowCloseButton, new Point(5, 2), 0.85);
                        await Delay(BaseDelay, 2.0f);
                        await PWHClickAt(PWHLocationsOnScreen.GeneralWindowCloseButton, new Point(5, 2), 0.85);
                    }
                    catch (Exception ex)
                    {
                        InvLogger.Log($"Error cloning configuration: {ex.Message} [{DateTime.Now}]");
                        Debug.WriteLine(ex.Message);
                        return ReturnCode.ExceptionThrown;
                    }
                }
            }

            InvLogger.SaveLog();
            _ = AudioPlayer.PlayAudioAsync(OperationsAudioResources.operation_complete);
            return ReturnCode.Success;
        }

        internal async Task<ReturnCode> CreateNewConfigForItems(List<Item> Items, string Owner, string[]? Arguments = null)
        {
            var CancelToken = CancellationToken;
            if (Items.Count == 0)
            {
                MessageBox.Show("There are no configurations to be created", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return ReturnCode.TaskCancelled;
            }
            try
            {
                await Task.Delay(2000);
                CancelToken.ThrowIfCancellationRequested();
                await Task.Delay(1000);
                Owner = string.IsNullOrEmpty(Owner) ? "(ALL)" : Owner;
                var ips = new InputSimulator();
                var InvLogger = new Logger(ContainerReport.ReportFilePath + $"\\logs\\inventory_log{DateTime.Today.ToString("dd-MM-yyyy")}.txt");
                InvLogger.Log($"Inventory config creation initialized [{DateTime.Now}]");
                ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.CONTROL);
                ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.END);
                ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.SHIFT);
                ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                // Move to Item Search Window
                await DetectCursorStates(CancelToken);

                var processes = Process.GetProcessesByName("mstsc");
                if (processes.Length > 0)
                {
                    WindowHandler.WinToFocusByName(processes[0].ProcessName);
                }

                await Delay(BaseDelay, 1.5f);

                try
                {
                    PWHMoveTo(PWHLocationsOnScreen.ItemSearchWindow, 0.6);
                }
                catch (Exception)
                {
                    try
                    {
                        CancelToken.ThrowIfCancellationRequested();
                        PWHMoveTo(PWHLocationsOnScreen.InquiryDropdownButton, new Point(15, 5));
                        MouseHandler.MouseClick();
                        await Delay(BaseDelay, 1.5f);
                        PWHMoveTo(PWHLocationsOnScreen.InquiryItemSearchButton, new Point(15, 5));
                        MouseHandler.MouseClick();
                        ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.CONTROL);
                        ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.SHIFT);
                        ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                        CancelToken.ThrowIfCancellationRequested();
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine("Interrupting inventory configuration");
                        Debug.WriteLine(ex.StackTrace);
                        InvLogger.Log($"Could not find the required window, ending inventory configuration: {ex.Message} [{DateTime.Now}]");
                        return ReturnCode.ExceptionThrown;
                    }
                }
                // Stop program if can't
                await Delay(BaseDelay, 1.5f);
                PWHMoveTo(PWHLocationsOnScreen.ItemSearchWindow, new Point(150, 70), 0.5);
                MouseHandler.MouseClick();
                await Delay(BaseDelay, 1.5f);
                ips.Keyboard.TextEntry(Owner);
                await Delay(BaseDelay);
                TabBetween(2);
                await (Delay(BaseDelay));
                await Task.Delay(1200);

                foreach (var Item in Items)
                {
                    var charsToRemove = new[] { "P", "C", "S", "p", "c", "s" };
                    if (Item.Configurations.Count <= 0 || !Item.GetFlag("is_valid"))
                    {
                        continue;
                    }
                    InvLogger.Log($"Creating configuration for item [{DateTime.Now}]");
                    CancelToken.ThrowIfCancellationRequested();
                    PWHMoveTo(PWHLocationsOnScreen.ItemSearchOwnerInputBox, new Point(200, 28), 0.6);
                    MouseHandler.MouseClick();
                    await (Delay(BaseDelay));
                    ips.Keyboard.TextEntry(Item.ItemCode);
                    await (Delay(BaseDelay));
                    ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                    await (Delay(BaseDelay));
                    TabBetween(1);
                    await (Delay(BaseDelay, 3.0f));
                    MouseHandler.MouseMoveTo(new Point(PwhMonitor + 200, 100));
                    CancelToken.ThrowIfCancellationRequested();
                    PWHMoveTo(PWHLocationsOnScreen.ItemStatusIcon, new Point(5, 2));
                    try
                    {
                        PWHMoveTo(PWHLocationsOnScreen.ItemMaintenanceIcon, new Point(5, 2));
                        await (Delay(BaseDelay, 0.4f));
                        MouseHandler.MouseClick();
                    }
                    catch (Exception)
                    {
                        continue;
                    }
                    await (Delay(BaseDelay, 2.0f));
                    try
                    {
                        PWHMoveTo(PWHLocationsOnScreen.ItemConfigurationIcon, new Point(5, 2));
                        MouseHandler.MouseClick();
                    }
                    catch (Exception)
                    {
                        continue;
                    }

                    foreach (var cfg in Item.Configurations)
                    {
                        if (cfg.Pieces <= 0)
                        {
                            continue;
                        }
                        InvLogger.Log($"Creating configuration {cfg.Pieces}PC for item {Item.ItemCode}");
                        try
                        {
                            await PWHClickAt(PWHLocationsOnScreen.ItemConfigurationWindow, new Point(132, 33), 0.75);
                            await (Delay(BaseDelay, 0.4f));
                            await PWHClickAt(PWHLocationsOnScreen.ItemConfigurationWindow, new Point(200, 68));
                        }
                        catch (Exception)
                        {
                            InvLogger.Log($"Could not find the required window ({PWHLocationsOnScreen.ItemConfigurationWindow.ToString()}) at: Item code: {Item.ItemCode} & {cfg.Pieces}PC [{DateTime.Now}]");
                        }
                        CancelToken.ThrowIfCancellationRequested();
                        var TempItem = new Item("TEMP_ITEM");
                        var CheckPcsResult = await ComplexCheckPieces(cfg.Pieces.ToString(), TempItem, CancelToken, false);

                        var TempItemCfgs = TempItem.Configurations;

                        if (TempItemCfgs != null && TempItemCfgs.Count > 0 && !TempItemCfgs.ToList().Select(p => p.Pieces).ToList().Contains(cfg.Pieces))
                        {
                            CancelToken.ThrowIfCancellationRequested();
                            await CreateNewConfig(cfg.Pieces, ips, SetDefault: false);
                            await Delay(BaseDelay);
                            if (await PowerHouseChecks.CheckDefaultRequired(CancelToken))
                                ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                            await Delay(BaseDelay);
                            TempItemCfgs.Add(new Configuration(cfg.Pieces) { IsDefault = false });
                            await PWHClickAt(PWHLocationsOnScreen.ItemConfigurationWindow, new Point(132, 33), 0.75);
                        }
                        if (TempItemCfgs != null && TempItemCfgs.Count > 0)
                        {
                            CancelToken.ThrowIfCancellationRequested();

                            if (!Arguments.Contains("nodefault"))
                            {
                                switch (TempItemCfgs.Select(p => p).Where(p => p.Pieces == cfg.Pieces).FirstOrDefault()?.IsDefault, cfg.IsDefault)
                                {
                                    case (true, true):
                                        Debug.WriteLine("Required cfg exists and is default");
                                        await Delay(BaseDelay, 1.0f);
                                        continue;
                                    case (false, false):
                                        Debug.WriteLine("Unrequired cfg exists and isn't default");
                                        await Delay(BaseDelay, 1.0f);
                                        continue;
                                    case (true, false):
                                        Debug.WriteLine("Required cfg exists but is not default");
                                        await PWHClickAt(PWHLocationsOnScreen.ItemConfigurationWindow, new Point(132, 68));
                                        await (Delay(BaseDelay, 0.4f));
                                        await PWHClickAt(PWHLocationsOnScreen.ItemConfigurationWindow, new Point(132, 33), 0.75);
                                        await (Delay(BaseDelay, 0.4f));
                                        await Delay(BaseDelay, 1.0f);
                                        continue;
                                    case (false, true):
                                        Debug.WriteLine("Required cfg exists, is not default, but has default");
                                        var defaultExists = await PowerHouseChecks.CheckPCsForDefault(CancelToken);
                                        if (defaultExists)
                                        {
                                            await (Delay(BaseDelay, 0.4f));
                                            await PWHClickAt(PWHLocationsOnScreen.ItemConfigurationWindow, new Point(132, 68));
                                            await (Delay(BaseDelay, 0.4f));
                                            await PWHClickAt(PWHLocationsOnScreen.ItemConfigurationWindow, new Point(132, 33), 0.75);
                                            await (Delay(BaseDelay, 0.4f));
                                        }
                                        CheckPcsResult = await ComplexCheckPieces(cfg.Pieces.ToString(), TempItem, CancelToken, false);
                                        await (Delay(BaseDelay, 0.4f));
                                        await PWHClickAt(PWHLocationsOnScreen.ItemConfigurationWindow, new Point(132, 68));
                                        await (Delay(BaseDelay, 0.4f));
                                        await PWHClickAt(PWHLocationsOnScreen.ItemConfigurationWindow, new Point(132, 33), 0.75);
                                        await (Delay(BaseDelay, 0.4f));
                                        await Delay(BaseDelay, 1.0f);
                                        continue;
                                }
                            }
                            else
                            {
                                CancelToken.ThrowIfCancellationRequested();
                                continue;
                            }

                        }
                        else
                        {
                            try
                            {
                                Debug.WriteLine("Empty temp item cfgs");
                                CancelToken.ThrowIfCancellationRequested();
                                await CreateNewConfig(cfg.Pieces, ips, SetDefault: true);
                                await PWHClickAt(PWHLocationsOnScreen.ItemConfigurationWindow, new Point(132, 33), 0.75);
                            }
                            catch (Exception ex)
                            {
                                if (TempItemCfgs != null && TempItemCfgs.Count > 0)
                                {
                                    Debug.WriteLine("=======PROBLEMATIC CFGS============");
                                    TempItemCfgs?.ForEach(p => Debug.WriteLine(p.Pieces));
                                    Debug.WriteLine("===================================");

                                }
                                else
                                { Debug.WriteLine($"{ex.Message}"); }

                            }
                        }
                        await Delay(BaseDelay, 1.0f);
                        ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_S);
                        var check_dupe = await PowerHouseChecks.CheckForDuplicateCfg(CancelToken);
                        if (check_dupe)
                        {
                            await ResolveDuplication(CancelToken);
                            ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_S);
                        }

                    }
                    await Delay(BaseDelay, 1.0f);
                    ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_S);
                    for (int x = 1; x <= 2; x++)
                    {
                        await Delay(BaseDelay, 1.0f);
                        try
                        {
                            PWHMoveTo(PWHLocationsOnScreen.GeneralWindowCloseButton, new Point(5, 2), 0.85);
                        }
                        catch (Exception)
                        {

                        }
                        await Delay(BaseDelay, 1.0f);
                        MouseHandler.MouseClick();
                    }

                }
                return ReturnCode.Success;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"{ex.Message} at config creation");
                return ReturnCode.ExceptionThrown;
            }


        }

        /*public async Task<ReturnCode> CloneNewStyle(List<Item> ListOfStyles, string Owner, string ModelItemCode = "", bool OverwriteUpc = false)
        {
            return ReturnCode.Success;
        }*/

        internal async Task<ReturnCode> CloneNewStyle(List<LegacyItem> ListOfStyles, string Owner, string ModelItemCode = "", bool OverwriteUpc = false)
        {
            var cancel_token = this.CancellationToken;
            if (ListOfStyles.Count > 0)
            {
                try
                {
                    await DetectCursorStates();
                    await Delay(BaseDelay, 2.5f);
                    var ips = new InputSimulator();
                    cancel_token.ThrowIfCancellationRequested();
                    try
                    {
                        PWHMoveTo(PWHLocationsOnScreen.ItemSearchWindow, 0.6);
                    }

                    catch (Exception)
                    {
                        try
                        {
                            cancel_token.ThrowIfCancellationRequested();
                            PWHMoveTo(PWHLocationsOnScreen.InquiryDropdownButton, new Point(15, 5));
                            MouseHandler.MouseClick();
                            await Delay(BaseDelay, 1.5f);
                            PWHMoveTo(PWHLocationsOnScreen.InquiryItemSearchButton, new Point(15, 5));
                            MouseHandler.MouseClick();
                            ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.CONTROL);
                            ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.END);
                            ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.SHIFT);
                            ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                            cancel_token.ThrowIfCancellationRequested();
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine("Interrupting inventory configuration");
                            Debug.WriteLine(ex.StackTrace);
                            return ReturnCode.ExceptionThrown;
                        }
                    }
                    await Delay(BaseDelay, 1.5f);
                    PWHMoveTo(PWHLocationsOnScreen.ItemSearchWindow, new Point(150, 70), 0.6);
                    MouseHandler.MouseClick();
                    await Delay(BaseDelay, 1.5f);
                    ips.Keyboard.TextEntry(Owner);
                    await Delay(BaseDelay);
                    TabBetween(2);
                    await (Delay(BaseDelay));
                    await PWHClickAt(PWHLocationsOnScreen.ItemSearchOwnerInputBox, new Point(200, 28), 0.6);
                    cancel_token.ThrowIfCancellationRequested();
                    if (string.IsNullOrEmpty(ModelItemCode))
                    {
                        MessageBox.Show("Model item cannot be empty, ending task now.", ReturnCode.DataNotMatching.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        return ReturnCode.DataNotMatching;
                    }
                    LegacyItem ModelItem = new LegacyItem(ModelItemCode);
                    ips.Keyboard.TextEntry(ModelItem.item_code);
                    await (Delay(BaseDelay));
                    ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                    await (Delay(BaseDelay));
                    await PWHClickAt(PWHLocationsOnScreen.ItemMaintenanceIcon, new Point(5, 2));

                    foreach (var style in ListOfStyles)
                    {
                        cancel_token.ThrowIfCancellationRequested();
                        try
                        {

                            PWHMoveTo(PWHLocationsOnScreen.ItemMaintenanceApparel, new Point(120, 40), 0.85);
                        }
                        catch (Exception)
                        {
                            PWHMoveTo(PWHLocationsOnScreen.ItemMaintenanceApparelActivated, new Point(120, 40), 0.75);
                        }
                        await Delay(BaseDelay, 1.5f);
                        MouseHandler.MouseClick();
                        await Delay(BaseDelay, 1.5f);
                        cancel_token.ThrowIfCancellationRequested();
                        try
                        {
                            PWHMoveTo(PWHLocationsOnScreen.ItemMaintenanceApparel, new Point(5, 2), 0.8);
                            MouseHandler.MouseClick();
                        }
                        catch (Exception)
                        {
                            PWHMoveTo(PWHLocationsOnScreen.ItemMaintenanceApparelActivated, new Point(5, 2), 0.8);
                            MouseHandler.MouseClick();
                        }

                        cancel_token.ThrowIfCancellationRequested();
                        await Delay(BaseDelay, 1.5f);
                        MouseHandler.MouseClick();
                        await Delay(BaseDelay, 1.5f);

                        await PWHClickAt(PWHLocationsOnScreen.ItemCloneIcon, new Point(3, 2), 0.85);
                        await Delay(BaseDelay, 1.5f);
                        MouseHandler.MouseClick();
                        await Delay(BaseDelay, 3.0f);
                        Debug.WriteLine(style.item_code);
                        if (string.IsNullOrEmpty(style.item_code)) { return ReturnCode.InvalidCfgData; }
                        TabBetween(1);
                        ips.Keyboard.TextEntry(style.item_code);
                        TabBetween(1);
                        await Task.Delay((int)Math.Ceiling(BaseDelay * 2.25));
                        if (await CheckIfItemExists())
                        {
                            cancel_token.ThrowIfCancellationRequested();
                            await Task.Delay((int)Math.Ceiling(BaseDelay * 3.0));
                            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                            await Task.Delay((int)Math.Ceiling(BaseDelay * 1.5));
                            if (await CheckIfItemExists())
                            {
                                ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                                await Task.Delay((int)Math.Ceiling(BaseDelay * 1.5));
                            }
                            await Task.Delay((int)Math.Ceiling(BaseDelay * 1.5));
                            TabBetween(3);
                            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                            continue;
                        }
                        cancel_token.ThrowIfCancellationRequested();
                        if (!string.IsNullOrEmpty(style.description))
                        {
                            ips.Keyboard.TextEntry(style.description);
                        }
                        TabBetween(1);
                        ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                        await Delay(BaseDelay, 1.5f);
                        ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                        await Delay(BaseDelay, 1.5f);

                        try
                        {
                            PWHMoveTo(PWHLocationsOnScreen.ItemMaintenanceApparel, new Point(0, -85), 0.75);
                        }
                        catch (Exception)
                        {
                            PWHMoveTo(PWHLocationsOnScreen.ItemMaintenanceApparelActivated, new Point(0, -85), 0.75);
                        }
                        await Delay(BaseDelay, 1.5f);
                        MouseHandler.MouseClick();
                        ClipboardHelper.ClearClipboardData();
                        var copiedupc = string.Empty;
                        cancel_token.ThrowIfCancellationRequested();
                        if (!OverwriteUpc)
                        {
                            for (int y = 0; y <= 2; y++)
                            {
                                ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                                await Task.Delay(500);
                                copiedupc = ClipboardHelper.GetClipboardData();
                            }
                            cancel_token.ThrowIfCancellationRequested();
                            if (!string.IsNullOrEmpty(copiedupc) && !string.IsNullOrEmpty(style.upc1))
                            {
                                ips.Keyboard.TextEntry(style.upc1);
                            }
                            ClipboardHelper.ClearClipboardData();
                            copiedupc = string.Empty;
                            TabBetween(1);
                            for (int y = 0; y <= 2; y++)
                            {
                                ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                                await Task.Delay(500);
                                copiedupc = ClipboardHelper.GetClipboardData();
                            }
                            cancel_token.ThrowIfCancellationRequested();
                            if (!string.IsNullOrEmpty(copiedupc) && !string.IsNullOrEmpty(style.upc2))
                            {
                                ips.Keyboard.TextEntry(style.upc2);
                            }
                            TabBetween(8);
                            ips.Keyboard.TextEntry(style.style);
                            TabBetween(1);
                            ips.Keyboard.TextEntry(style.color);
                            TabBetween(1);
                            ips.Keyboard.TextEntry(style.sizeX);
                            TabBetween(1);
                            if (!string.IsNullOrEmpty(style.sizeY))
                            {
                                ips.Keyboard.TextEntry(style.sizeY);
                            }
                        }
                        else
                        {
                            cancel_token.ThrowIfCancellationRequested();
                            if (!string.IsNullOrEmpty(style.upc1))
                            {
                                ips.Keyboard.TextEntry(style.upc1);
                            }
                            ClipboardHelper.ClearClipboardData();
                            copiedupc = string.Empty;
                            TabBetween(1);
                            cancel_token.ThrowIfCancellationRequested();
                            if (!string.IsNullOrEmpty(style.upc2))
                            {
                                ips.Keyboard.TextEntry(style.upc2);
                            }
                            TabBetween(8);
                            ips.Keyboard.TextEntry(style.style);
                            TabBetween(1);
                            ips.Keyboard.TextEntry(style.color);
                            TabBetween(1);
                            ips.Keyboard.TextEntry(style.sizeX);
                            TabBetween(1);
                            if (!string.IsNullOrEmpty(style.sizeY))
                            {
                                ips.Keyboard.TextEntry(style.sizeY);
                            }
                        }
                        await Delay(BaseDelay, 1.5f);
                        for (int i = 0; i < 5; i++)
                        {
                            ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_S);
                            await Delay(BaseDelay, 0.2f);
                        }

                    }
                    await (Delay(BaseDelay));
                    /*try
                    {
                         PWHMoveTo(PWHLocationsOnScreen.ItemCloneIcon, new Point(5, 2));
                        await Delay(BaseDelay);
                        MouseHandler.MouseClick();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Couldn't find the item clone button, maybe the model item code was incorrect?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        return ReturnCodeEnum.ReturnCode.TaskCancelled;
                    }*/
                    MouseHandler.MouseMoveTo(new Point(Cursor.Position.X + 30, Cursor.Position.Y + 30));

                    await (Delay(BaseDelay));
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"{ex.Message} at style clone");
                    return ReturnCode.ExceptionThrown;
                }
            }

            return ReturnCode.Success;
        }

        private async static Task<bool> CheckIfItemExists()
        {
            Point mouseto = ScreenImageHandler.SearchImageOnScreen(ImgDirectoryLocation + "\\find\\powerhouse\\errors\\item-exists.png", 0.90).Result;
            if (mouseto != new Point(0, 0))
            {
                await Task.Delay(25);
                return true;
            }
            return false;
        }

        public static async Task<Dictionary<string, string>> InventoryCheckUp()
        {
            Dictionary<string, string> Results = new();
            await DetectCursorStates();
            return Results;

        }

        private static async Task ResolveDuplication(CancellationToken CT)
        {
            await Delay(BaseDelay);
            var ips = new InputSimulator();
            var dupe_error = ClipboardHelper.GetClipboardData();
            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
            var strings_in_parentheses = Strings.GetSubstringsFromParentheses(dupe_error);

            var charsToRemove = new[] { "P", "C", "S", "p", "c", "s" };
            string extracted = strings_in_parentheses[0]; // includes parentheses
            Console.WriteLine(extracted);

            var problematic_pieces = extracted.Split(',', StringSplitOptions.RemoveEmptyEntries)[1];
            var result = await ComplexCheckPieces(Strings.RemoveCharacters(problematic_pieces, charsToRemove), new Item(), CT, false);
            await Delay(BaseDelay);
            if (result == "matched")
            {
                ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.DELETE);
                await Delay(BaseDelay);
                ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_S);
            }

        }

        private static async Task<int?> Delay(int delay, float time_multiplier = 1.0f)
        {
            var timeElapsed = new Stopwatch();
            timeElapsed.Start();
            Thread.Sleep(100);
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

        public object Clone()
        {
            return this.MemberwiseClone();
        }

        public async Task PreInitAsync(CancellationToken CancelToken)
        {
            var processes = Process.GetProcessesByName("mstsc");
            if (processes.Length > 0)
            {
                WindowHandler.WinToFocusByName(processes[0].ProcessName);
            }
            try
            {
                _ = await DetectCursorStates(CancelToken);
                CancelToken.ThrowIfCancellationRequested();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"{ex.Message} at Waving task.");
            }
        }
    }
}



