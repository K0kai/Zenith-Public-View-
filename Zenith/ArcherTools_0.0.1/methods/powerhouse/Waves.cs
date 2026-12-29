using System.Data;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using ArcherTools_0._0._1.classes;
using ArcherTools_0._0._1.classes.tasks;
using ArcherTools_0._0._1.controllers;
using ArcherTools_0._0._1.forms.auxiliary;
using ArcherTools_0._0._1.forms.user_controls;
using ArcherTools_0._0._1.logging;
using ArcherTools_0._0._1.navigation;
using ArcherTools_0._0._1.navigation.powerhouse;
using ArcherTools_0._0._1.utilities;
using ArcherTools_0._0._1.utilities.strings;
using InputSimulatorEx.Native;
using OfficeOpenXml;
using static ArcherTools_0._0._1.DirectoryControl;
using static ArcherTools_0._0._1.enums.ReturnCodeEnum;
using static ArcherTools_0._0._1.navigation.powerhouse.PowerHouseNavigation;
using static ArcherTools_0._0._1.utilities.extensions.Extensions;

namespace ArcherTools_0._0._1.methods.powerhouse
{
    public class Waves : CancellableTask, IPwhMethod
    {
        public Waves() : base()
        {
            TaskManager.AddToList(this);
        }

        public enum CalculationMethod
        {
            Cartons,
            Pieces
        }

        public async Task<List<Item>> ExtractContentsFromPWH()
        {
            var CancelToken = CancellationToken;
            PowerHouseMovement PwhNavigator = new PowerHouseMovement();
            var ips = PwhNavigator.InputSimulator;
            Logger WaveLogger = new Logger(AppReportsFolder + $"\\logs\\wave_log{DateTime.Now}");
            List<Item> ExtractedContents = new List<Item>();
            async Task LoopThroughContentRows()
            {
                HashSet<int> ProcessedLines = new HashSet<int>();
                ClipboardHelper.ClearClipboardData();
                var LastContentRow = string.Empty;
                while (true)
                {
                    CancelToken.ThrowIfCancellationRequested();
                    ips.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.HOME);
                    int contentLineNumber = 0;
                    var RepeatingLines = 0;
                    var RepeatTolerance = 10; // Adjust this value as needed
                    var LastLine = 0;

                    while (contentLineNumber == 0 || ProcessedLines.Contains(contentLineNumber))
                    {
                        CancelToken.ThrowIfCancellationRequested();
                        for (int i = 0; i < 3; i++)
                        {
                            ips.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.VK_C);
                            await Delay(500, 0.5f);
                        }
                        var ContentLine = ClipboardHelper.GetClipboardData()?.Trim();
                        if (string.IsNullOrEmpty(ContentLine))
                        {
                            WaveLogger.Log("Content line is empty, continuing the loop.");
                            RepeatingLines++;
                            continue;
                        }
                        contentLineNumber = int.TryParse(ContentLine, out var parsed) ? parsed : 0;
                        if (ProcessedLines.Contains(contentLineNumber))
                        {
                            WaveLogger.Log($"Content line {contentLineNumber} has already been processed, moving down");

                            if (contentLineNumber == LastLine)
                                RepeatingLines++;
                            else
                                RepeatingLines = 0;

                            LastLine = contentLineNumber;
                            ips.Keyboard.KeyPress(VirtualKeyCode.DOWN);
                            await Delay(500, 0.5f);
                        }
                        if (RepeatingLines >= RepeatTolerance)
                        {
                            WaveLogger.Log($"Repeating lines above tolerance: {RepeatingLines} > {RepeatTolerance}. Ending method.");
                            return;
                        }
                    }
                    RepeatingLines = 0;
                    TabBetween(1);
                    await Delay(500, 0.5f);
                    for (int i = 0; i < 3; i++)
                    {
                        ips.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.VK_C);
                        await Delay(500, 0.5f);
                    }
                    var ContentRow = ClipboardHelper.GetClipboardData();
                    TabBetween(5);
                    for (int i = 0; i < 3; i++)
                    {
                        ips.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.VK_C);
                        await Delay(500, 0.5f);
                    }
                    var ToPickRow = ClipboardHelper.GetClipboardData()?.TrimEnd('.')?.Trim().Replace(",", "");
                    if (string.IsNullOrEmpty(ContentRow) || string.IsNullOrEmpty(ToPickRow))
                    {
                        WaveLogger.Log("Content row or ToPick row is empty, continuing the loop.");
                        continue;
                    }
                    var ItemFromContent = new Item(ContentRow) { ItemPieces = int.TryParse(ToPickRow, out var itemPieces) ? itemPieces : -1 };
                    ExtractedContents.Add(ItemFromContent);
                    LastContentRow = ContentRow;
                    ProcessedLines.Add(contentLineNumber);
                }

            }

            try
            {
                await Task.Delay(3000, CancelToken);
                await PreInitAsync(CancelToken);
                await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "OrderLines_Header", new Point(50, 5), 0.85);
                await Delay(500, 0.5f);
                var task = Task.Run(LoopThroughContentRows, CancelToken);
                await Task.WhenAll(task);
                CompleteTask();
                WaveLogger.SaveLog();
                return ExtractedContents;
            }
            catch (Exception ex)
            {
                WaveLogger.Log($"Exception at ExtractContentsFromPWH task: {ex.Message}\n{ex.StackTrace}");
                WaveLogger.SaveLog();
                Exception = ex;
                CompleteTask();
                return ExtractedContents;
            }
        }

        public async Task<ReturnCode> CreateConfigurationsForWave(IEnumerable<Item> ItemEnumerable)
        {
            var CancelToken = CancellationToken;
            PowerHouseMovement PwhNavigator = new PowerHouseMovement();
            var ips = PwhNavigator.InputSimulator;
            Logger WaveLogger = new Logger(AppReportsFolder + $"\\logs\\wave_log{DateTime.Now}");

            // Replace inside MergeDuplicateItems()
            void MergeDuplicateItems()
            {
                var ungroupedItems = ItemEnumerable;
                var groupedItems = ungroupedItems.GroupBy(item => item.ItemCode)
                    .Select(group => new Item
                    {
                        ItemCode = group.Key,
                        Configurations = group.SelectMany(item => item.Configurations).ToList(),
                        ItemPieces = group.Sum(item => item.ItemPieces) // Sum the pieces for all items with the same code
                    }).ToList();
                ItemEnumerable = groupedItems;
            }

            try
            {
                MergeDuplicateItems();

                await Task.Delay(3000);

                await PreInitAsync(CancelToken);

                if (ItemEnumerable == null || !ItemEnumerable.Any())
                {
                    WaveLogger.Log("No items provided for configuration creation.");
                    return ReturnCode.InvalidInput;
                }

                try
                {
                    await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.UpperTab, "Inquiry", new Point(15, 5));
                    await Delay(500, 0.5f);
                    await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.UpperTab, "Inquiry_ItemSearch", new Point(15, 5));
                    await Delay(500, 0.5f);
                    ips.Keyboard.KeyUp(VirtualKeyCode.CONTROL);
                    ips.Keyboard.KeyUp(VirtualKeyCode.SHIFT);
                    ips.Keyboard.KeyUp(VirtualKeyCode.VK_C);
                    CancelToken.ThrowIfCancellationRequested();

                }
                catch (Exception ex)
                {
                    WaveLogger.Log($"Exception while trying to open item search window: {ex.Message}");
                }

                await Delay(BaseDelay, 1.5f);
                await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "ItemSearch_MainWindow", new Point(150, 70), 0.5);
                await Delay(BaseDelay, 1.5f);
                ips.Keyboard.TextEntry("(ALL)");

                foreach (var item in ItemEnumerable)
                {
                    var charsToRemove = new[] { "P", "C", "S", "p", "c", "s" };
                    WaveLogger.Log($"Processing item: {item.ItemCode} with configurations {string.Join(',', item.Configurations)}");
                    if (item == null || item.Configurations.Count <= 0)
                    {
                        WaveLogger.Log($"Invalid item detected: {(item?.ItemCode ?? "null")} with configurations {string.Join(',', item?.Configurations)}");
                        continue;
                    }

                    await Delay(BaseDelay);
                    TabBetween(2);
                    await (Delay(BaseDelay));
                    await Task.Delay(1200, CancelToken);
                    CancelToken.ThrowIfCancellationRequested();
                    await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "ItemSearch_Owner", new Point(200, 28), 0.6);
                    await (Delay(BaseDelay));
                    ips.Keyboard.TextEntry(item.ItemCode);
                    await (Delay(BaseDelay));
                    ips.Keyboard.KeyPress(VirtualKeyCode.RETURN);
                    await (Delay(BaseDelay));
                    TabBetween(1);
                    await (Delay(BaseDelay, 3.0f));
                    MouseHandler.MouseMoveTo(new Point(Cursor.Position.X + 200, 100));
                    CancelToken.ThrowIfCancellationRequested();
                    await PwhNavigator.PWHMoveTo(PowerHouseMovement.PwhImageCategory.UpperTab, "Icon_ItemStatus", new Point(200, 28), 0.6);
                    await Delay(BaseDelay, 1.5f);
                    try
                    {
                        await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.UpperTab, "Icon_ItemMaintenance", new Point(5, 2));
                    }
                    catch (Exception)
                    {
                        continue;
                    }
                    await Delay(BaseDelay, 3.0f);
                    await Task.Delay(1250, CancelToken);
                    try
                    {
                        await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.UpperTab, "Icon_ItemConfiguration", new Point(5, 2));
                    }
                    catch (Exception)
                    {
                        continue;
                    }
                    foreach (var cfg in item.Configurations)
                    {
                        var TempItem = new Item();
                        CancelToken.ThrowIfCancellationRequested();

                        var checkResult = await ComplexCheckPieces(cfg.Pieces.ToString(), TempItem, CancelToken, false);

                        if (checkResult.Equals("matched") || checkResult.Equals("unmatched_canceled"))
                        {
                            WaveLogger.Log($"Configuration {cfg.Pieces} for item {item.ItemCode} {(checkResult.Equals("matched") ? "already exists" : "was canceled")}, skipping.");
                            continue;
                        }

                        await PowerHouseChecks.CheckPCsForDefault(CancelToken, false);

                        var CreationResult = await ItemConfigurationWindow.CreateNewConfiguration(cfg, ItemConfigurationWindow.CreationMethod.CloneExisting, false, PwhNavigator, CancelToken);
                        if (CreationResult.Success)
                        {
                            WaveLogger.Log($"Configuration {cfg.Pieces} for item {item.ItemCode} created successfully.");
                        }
                        CancelToken.ThrowIfCancellationRequested();
                    }
                    await Delay(BaseDelay, 1.5f);

                    for (int i = 0; i < 2; i++)
                    {
                        ips.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.VK_S);
                        await Delay(500, 0.5f);
                    }
                    await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "General_WindowCloseBtn", new Point(5, 2), 0.85);
                    await Task.Delay(1000, CancelToken);
                    await Delay(500, 0.5f);
                    try
                    {
                        await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "ItemMaintenance_ApparelButtonPressed", new Point(10, 2), 0.85);
                        await Delay(500, 0.5f);
                        await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "General_WindowCloseBtn", new Point(5, 2), 0.85);
                    }
                    catch (Exception ex)
                    {
                        WaveLogger.Log($"Exception while closing item window: {ex.Message}");
                    }
                }
                CompleteTask();
                WaveLogger.Log("All items processed successfully.");
                WaveLogger.SaveLog();
                return ReturnCode.Success;
            }
            catch (Exception ex)
            {
                WaveLogger.Log($"Exception at CreateConfigurationsForWave task: {ex.Message}\n{ex.StackTrace}");
                WaveLogger.SaveLog();
                Exception = ex;
                CompleteTask();
                return ReturnCode.ExceptionThrown;
            }
        }

        public class AdjustWaveOptions
        {
            public bool AllowAddMorePieces { get; set; } = false;
            public bool AllowMoveFromLocation { get; set; } = false;
            public bool UnitsAsCartons { get; set; } = true;
            public CalculationMethod CalculationMethod { get; set; } = CalculationMethod.Cartons;
            public AdjustWaveOptions() { }

        }

        public class AdjustWaveReturn
        {
            public DataTable? BadItemsTable { get; set; }
            public DataTable? AdjustedItemsTable { get; set; }
            public AdjustWaveReturn() { }
        }

        public class AdjustInvSearchObject
        {
            public string? ItemCode { get; set; }
            public int Line { get; set; }
            public string? Location { get; set; }
            public string? InvType { get; set; }
            public int Onhand { get; set; }
            public override bool Equals(object? obj)
            {
                return base.Equals(obj);
            }
            public bool Matches(AdjustInvSearchObject Obj)
            {
                return Obj.Location == Location && Obj.InvType == InvType && (Obj.Onhand == Onhand);
            }

            public override int GetHashCode()
            {
                return (base.GetHashCode()) ^ Line;
            }
        }

        public async Task<AdjustWaveReturn> AdjustWaveForCalculation(DataTable Contents, string Location, AdjustWaveOptions Options, int WaveNumber)
        {
            var adjustWaveReturn = new AdjustWaveReturn() { AdjustedItemsTable = Contents.Clone(), BadItemsTable = Contents.Clone() };
            var AdjustedItemTable = adjustWaveReturn.AdjustedItemsTable;
            var BadItemTable = adjustWaveReturn.BadItemsTable;
            var CancelToken = CancellationToken;
            PowerHouseMovement PwhNavigator = new PowerHouseMovement();
            var ips = PwhNavigator.InputSimulator;
            var PowerHouseScreen = WindowHandler.GetScreenFromProcessName("mstsc");
            Logger WaveLogger = new Logger(AppReportsFolder + $"\\logs\\wave_log{DateTime.Now}");
            DataRow? CurrentRow = null;

            // ---------- BEGIN GLOBAL VARIABLES ---------- //

            var CreateItemAtLocation = false;

            // ---------- END GLOBAL VARIABLES ---------- //

            // ---------- BEGIN LOCAL FUNCTIONS ---------- //
            
            async Task CopySelection()
            {
                for (int i = 0; i < 3; i++)
                {
                    ips.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.VK_C);
                    await Delay(500, 0.5f);
                }
            }

            async Task<bool> FillItemInLocation(int PiecesToSum)
            {
                ClipboardHelper.ClearClipboardData();
                var adjClickRes = await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.UpperTab, "Icon_AdjustInventory", new Point(5, 2));
                if (adjClickRes)
                    return false;
                await Delay(BaseDelay, 0.5f);
                await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.UpperTab, "Icon_InventoryLock", new Point(5, 2));
                await Delay(BaseDelay, 0.5f);
                await Task.Delay(2500, CancelToken);
                CancelToken.ThrowIfCancellationRequested();
                await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.UpperTab, "Icon_EditItem", new Point(5, 2));
                await Delay(BaseDelay, 0.5f);
                TabBetween(13);
                ips.Keyboard.TextEntry("P");
                TabBetween(11);
                var Pieces = 0;
                while (Pieces == 0)
                {
                    await CopySelection();
                    Pieces = ClipboardHelper.GetClipboardData()?.Trim().StripStringsFromNumber() ?? 0;
                }
                ips.Keyboard.TextEntry($"{Pieces + PiecesToSum}");
                TabBetween(4);
                ips.Keyboard.KeyPress(VirtualKeyCode.RETURN);
                await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "General_WindowCloseBtn", new Point(5, 2), 0.85);
                return true;
            }

            async Task<bool> DeleteItemInLocation()
            {
                var adjClickRes = await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.UpperTab, "Icon_AdjustInventory", new Point(5, 2));
                if (adjClickRes)
                    return false;
                await Delay(BaseDelay, 0.5f);
                await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.UpperTab, "Icon_InventoryLock", new Point(5, 2));
                await Delay(BaseDelay, 0.5f);
                await Task.Delay(2500, CancelToken);
                CancelToken.ThrowIfCancellationRequested();
                ips.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.DELETE);
                var dr = DisplayMessageBox.Show("Please confirm that the program is deleting the correct content if not, close the window.", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning, PowerHouseScreen);

                if (dr != DialogResult.OK)
                    return false;

                TabBetween(2);
                ips.Keyboard.KeyPress(VirtualKeyCode.RETURN);
                await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "General_WindowCloseBtn", new Point(5, 2), 0.85);
                return true;
            }

            async Task<bool> LoopThroughLocationsList()
            {
                var EmptyTolerance = 5;
                var Iteration = 0;
                var Stopwatch = new Stopwatch();
                Dictionary<int, AdjustInvSearchObject> ObjectsAndIterations = new Dictionary<int, AdjustInvSearchObject>();
                Stopwatch.Start();
                ClipboardHelper.ClearClipboardData();

                await Delay(BaseDelay, 0.5f);
                await Task.Delay(1000, CancelToken);
                

                while (Stopwatch.ElapsedMilliseconds < 60000)
                {
                    CancelToken.ThrowIfCancellationRequested();
                    var adjInvObject = new AdjustInvSearchObject();
                    CancelToken.ThrowIfCancellationRequested();
                    ips.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.HOME);
                    for (int i = 0; i < Iteration; i++)
                    {
                        ips.Keyboard.KeyPress(VirtualKeyCode.DOWN);
                        await Delay(BaseDelay, 0.5f);
                        await Task.Delay(400, CancelToken);
                        CancelToken.ThrowIfCancellationRequested();
                    }
                    TabBetween(6);
                    await CopySelection();
                    var CopiedInventoryType = ClipboardHelper.GetClipboardData()?.Trim();

                    adjInvObject.InvType = CopiedInventoryType;
                    adjInvObject.Location = Location;
                    adjInvObject.Line = Iteration;

                    if (string.IsNullOrWhiteSpace(CopiedInventoryType))
                    {
                        EmptyTolerance--;
                        continue;
                    }

                    if (EmptyTolerance == 0)
                        break;

                    TabBetween(7);
                    await CopySelection();
                    adjInvObject.Onhand = ClipboardHelper.GetClipboardData()?.Trim().StripStringsFromNumber() ?? 0;

                    if (adjInvObject.Onhand == 0)
                    {
                        EmptyTolerance--;
                        continue;
                    }

                    if (!ObjectsAndIterations.Values.Any(x => x.Matches(adjInvObject)))
                    {
                        ObjectsAndIterations.Add(Iteration, adjInvObject);

                        if (EmptyTolerance < 5)
                            EmptyTolerance++;
                    }
                    else
                    {
                        EmptyTolerance--;                      
                    }                      
                    Iteration++;
                }
                if (ObjectsAndIterations.Count > 1)
                {
                    while (ObjectsAndIterations.Count > 1)
                    {
                        ips.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.HOME);
                        await Delay(BaseDelay);
                        var CurrentItemKey = ObjectsAndIterations.Last().Key;
                        for (int i = 0; i < CurrentItemKey; i++)
                        {
                            ips.Keyboard.KeyPress(VirtualKeyCode.DOWN);
                            await Delay(BaseDelay, 0.5f);
                            await Task.Delay(400, CancelToken);
                            CancelToken.ThrowIfCancellationRequested();
                        }
                        var DeletionResult = await DeleteItemInLocation();

                        await FillItemInLocation(ObjectsAndIterations[CurrentItemKey].Onhand);

                        if (DeletionResult)
                            ObjectsAndIterations.Remove(CurrentItemKey);

                    }
                }

                return false;
            }
            async Task SearchAndOpenItem(DataRow row)
            {
                PowerHouseChecks.EnsureUnstuckKeys();
                var itemCode = row["Item"].ToString();
                itemCode = itemCode?.Trim();
                var owner = row["Owner"].ToString();
                if (string.IsNullOrWhiteSpace(itemCode))
                {
                    WaveLogger.Log($"Item code: {itemCode} was detected null.");
                    throw new Exception($"Failed to open item {itemCode}.");
                }
                await PwhNavigator.TravelTo(PowerHouseMovement.CommonPwhWindows.AdjustInventorySearch);
                await Delay(BaseDelay, 1.5f);
                await Task.Delay(1250);
                for (int i = 0; i < 3; i++)
                {
                    await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "AdjInvSearch_Header", new Point(150, 50), 0.5);
                    await Task.Delay(500);
                    ips.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.HOME);
                    await Delay(BaseDelay, 1.5f);
                    TabBetween(1);
                    ips.Keyboard.TextEntry(Location);
                    TabBetween(4);
                    ips.Keyboard.TextEntry(owner);
                    TabBetween(1);
                    ips.Keyboard.TextEntry(itemCode);
                    await Delay(BaseDelay, 0.25f);
                    ips.Keyboard.ModifiedKeyStroke(new List<VirtualKeyCode>() { VirtualKeyCode.CONTROL, VirtualKeyCode.SHIFT }, VirtualKeyCode.VK_A);
                    var IsCopyMatching = false;
                    ips.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.VK_C);
                    await Task.Delay(500);
                    IsCopyMatching = ClipboardHelper.GetClipboardData()?.Trim().Equals(itemCode, StringComparison.OrdinalIgnoreCase) ?? false ? true : false;

                    if (IsCopyMatching)
                        break;
                    else
                        ips.Keyboard.TextEntry(itemCode);

                    await Task.Delay(1000, CancelToken);
                    await Delay(BaseDelay, 1.5f);
                }
                ips.Keyboard.KeyPress(VirtualKeyCode.RETURN);
                await Delay(BaseDelay, 2.0f);
               // var MultipleLocationDr = DisplayMessageBox.Show("Location Check", $"Does the item appear multiple times in {Location}?.", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                CancelToken.ThrowIfCancellationRequested();
                //var NoLocationDr = MultipleLocationDr != DialogResult.Yes ? DisplayMessageBox.Show("Location Check", $"Does the item have no location at all?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) : DialogResult.No;                
                //CancelToken.ThrowIfCancellationRequested();
                /*if (MultipleLocationDr == DialogResult.Yes)
                {
                    await Task.Delay(1000, CancelToken);
                    WaveLogger.Log($"Multiple {Location} locations detected, skipping item {itemCode}.");
                    await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "General_WindowCloseBtn", new Point(5, 2), 0.85);
                    throw new Exception($"Multiple {Location} locations detected, skipping item {itemCode}.");
                }*/
                /*if (NoLocationDr == DialogResult.Yes)
                {
                    await Task.Delay(1000, CancelToken);
                    WaveLogger.Log($"No {Location} location detected, skipping item {itemCode}.");
                    await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "General_WindowCloseBtn", new Point(5, 2), 0.85);
                    throw new Exception($"No {Location} location detected, skipping item {itemCode}.");
                }*/
                var LocationFound = await LoopThroughLocationsList();
                if (!LocationFound && !Options.AllowAddMorePieces && !Options.AllowMoveFromLocation)
                {
                    WaveLogger.Log($"Item {itemCode} is not located at {Location}, skipping.");
                    await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "General_WindowCloseBtn", new Point(5, 2), 0.85);
                    throw new Exception($"Item {itemCode} is not located at {Location}, skipping.");
                }
                else if (!LocationFound && Options.AllowAddMorePieces)
                {
                    var dr = DisplayMessageBox.Show($"Item {itemCode} was not found at {Location}, requesting authorization to create one.", "Location Check", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
                    await Task.Delay(2000, CancelToken);
                    CancelToken.ThrowIfCancellationRequested();

                    if (dr != DialogResult.Yes)
                        throw new Exception($"Item {itemCode} is not located at {Location}, skipping.");

                    CreateItemAtLocation = true;
                    WaveLogger.Log($"Item {itemCode} is not located at {Location}, authorized to create item at location.");
                    await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "General_WindowCloseBtn", new Point(5, 2), 0.85);
                    await Delay(BaseDelay, 1.5f);
                    await PwhNavigator.TravelTo(PowerHouseMovement.CommonPwhWindows.LocationSearch);
                    await Delay(BaseDelay, 1.5f);
                    await Task.Delay(2000);
                    TabBetween(1);
                    ips.Keyboard.TextEntry(Location);
                    await Delay(BaseDelay, 1.5f);
                    ips.Keyboard.KeyPress(VirtualKeyCode.RETURN);
                    await Delay(BaseDelay, 1.5f);
                    await Task.Delay(1000, CancelToken);
                    await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.UpperTab, "Icon_AdjustInventory", new Point(5, 2));
                    CancelToken.ThrowIfCancellationRequested();
                    return;
                }
                WaveLogger.Log($"Item {itemCode} is located at {Location}, proceeding with calculation.");
                await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.UpperTab, "Icon_AdjustInventory", new Point(5, 2));
                CancelToken.ThrowIfCancellationRequested();
            }
            async Task<bool> AdjustItemInLocation(DataRow dataRow)
            {
                try
                {
                    var Configuration1 = dataRow.GetSafeValue<string>("Configuration 1");
                    var Configuration2 = dataRow.GetSafeValue<string>("Configuration 2");

                    if (string.IsNullOrEmpty(Configuration1) && string.IsNullOrEmpty(Configuration2))
                    {
                        WaveLogger.Log($"Invalid configurations for item {dataRow["Item"]}, skipping.");
                        BadItemTable.ImportRow(dataRow);
                        return false;
                    }

                    var ClickAdjustInv = await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "AdjustInventory_Header", new Point(50, 10), 0.80);

                    if (ClickAdjustInv)
                        await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "General_WindowCloseBtn", new Point(5, 2), 0.85);

                    var ClickItemStatusHead = await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "ItemStatus_Header", new Point(50, 10), 0.80);

                    if (ClickItemStatusHead)
                        await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "General_WindowCloseBtn", new Point(5, 2), 0.85);

                    var item = (dataRow["Item"] as string)?.Trim();
                    if (item == null || string.IsNullOrEmpty(item))
                    {
                        WaveLogger.Log($"Invalid item detected: {item ?? "null"}");
                        BadItemTable.ImportRow(dataRow);
                        return false;
                    }

                    await SearchAndOpenItem(dataRow);

                    await Delay(BaseDelay, 1.5f);
                    await Task.Delay(1500, CancelToken);
                    await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.UpperTab, "Icon_InventoryLock", new Point(3, 2));
                    await Task.Delay(1250, CancelToken);

                    if (CreateItemAtLocation)
                    {

                        await Delay(BaseDelay, 1.5f);
                        await Task.Delay(1000, CancelToken);

                        if (!string.IsNullOrEmpty(Configuration1))
                        {
                            await CreateItem(Configuration1, dataRow);
                        }
                        if (!string.IsNullOrWhiteSpace(Configuration2))
                        {
                            await CreateItem(Configuration2, dataRow);
                        }
                        return true;
                    }

                    await Delay(500, 1.0f);
                    await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.UpperTab, "Icon_EditItem", new Point(3, 2));
                    await Delay(BaseDelay, 1.5f);
                    TabBetween(13);
                    ips.Keyboard.TextEntry("P");
                    ips.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.HOME);
                    await Delay(BaseDelay, 1.5f);
                    TabBetween(11);
                    for (int i = 0; i < 3; i++)
                    {
                        ips.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.VK_C);
                        await Delay(500, 0.5f);
                    }
                    var CopiedPieces = ClipboardHelper.GetClipboardData()?.Trim();
                    CopiedPieces = CopiedPieces?.Substring(0, CopiedPieces.IndexOf('.')).Trim();
                    if (string.IsNullOrEmpty(CopiedPieces) || !int.TryParse(CopiedPieces, out var pieces))
                    {
                        WaveLogger.Log($"Failed to retrieve pieces for item {item}, skipping.");
                        ips.Keyboard.KeyPress(VirtualKeyCode.ESCAPE);
                        await Delay(BaseDelay, 1.5f);

                        ClickAdjustInv = await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "AdjustInventory_Header", new Point(50, 10), 0.85);

                        if (ClickAdjustInv)
                            await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "General_WindowCloseBtn", new Point(5, 2), 0.85);

                        ClickItemStatusHead = await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "ItemStatus_Header", new Point(50, 10), 0.85);

                        if (ClickItemStatusHead)
                            await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "General_WindowCloseBtn", new Point(5, 2), 0.85);

                        BadItemTable.ImportRow(dataRow);
                        return false;
                    }

                    var CopiedPcsParseResult = int.TryParse(CopiedPieces, out var IntCpdPieces);
                    var NeededPieces = GetNeededPieces(dataRow);

                    Debug.WriteLine($"Needed pieces for item {item}: {NeededPieces} vs Copied pcs{CopiedPieces}");



                    if (!CopiedPcsParseResult)
                    {
                        WaveLogger.Log($"Failed to parse the copied pieces from PowerHouse for item: {item}");
                        BadItemTable.ImportRow(dataRow);

                        await Delay(BaseDelay, 1.5f);

                        ClickAdjustInv = await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "AdjustInventory_Header", new Point(50, 10), 0.85);

                        if (ClickAdjustInv)
                            await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "General_WindowCloseBtn", new Point(5, 2), 0.85);

                        ClickItemStatusHead = await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "ItemStatus_Header", new Point(50, 10), 0.85);

                        if (ClickItemStatusHead)
                            await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "General_WindowCloseBtn", new Point(5, 2), 0.85);

                        return false;
                    }
                    if (IntCpdPieces == 0)
                    {
                        WaveLogger.Log($"Item {item} has zero pieces copied from PowerHouse, skipping.");
                        BadItemTable.ImportRow(dataRow);

                        await Delay(BaseDelay, 1.5f);

                        ClickAdjustInv = await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "AdjustInventory_Header", new Point(50, 10), 0.85);

                        if (ClickAdjustInv)
                            await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "General_WindowCloseBtn", new Point(5, 2), 0.85);

                        ClickItemStatusHead = await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "ItemStatus_Header", new Point(50, 10), 0.85);

                        if (ClickItemStatusHead)
                            await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "General_WindowCloseBtn", new Point(5, 2), 0.85);

                        return false;
                    }
                    if (IntCpdPieces < NeededPieces && !Options.AllowAddMorePieces)
                    {
                        WaveLogger.Log($"Item {item} has insufficient pieces: {IntCpdPieces} < {NeededPieces}, skipping.");
                        ips.Keyboard.KeyPress(VirtualKeyCode.ESCAPE);
                        await Delay(BaseDelay, 1.5f);

                        ClickAdjustInv = await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "AdjustInventory_Header", new Point(50, 10), 0.85);

                        if (ClickAdjustInv)
                            await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "General_WindowCloseBtn", new Point(5, 2), 0.85);

                        ClickItemStatusHead = await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "ItemStatus_Header", new Point(50, 10), 0.85);

                        if (ClickItemStatusHead)
                            await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "General_WindowCloseBtn", new Point(5, 2), 0.85);

                        BadItemTable.ImportRow(dataRow);
                        return false;
                    }
                    else if (IntCpdPieces > NeededPieces)
                    {
                        var AdjOvPcRes = await AdjustOverPieces();
                        CancelToken.ThrowIfCancellationRequested();

                        if (AdjOvPcRes)
                        {
                            AdjustedItemTable.ImportRow(dataRow);
                            return true;
                        }
                        else
                        {
                            return false;
                        }

                        async Task<bool> AdjustOverPieces()
                        {
                            WaveLogger.Log($"Item {item} has more pieces than needed, adjusting over pieces.");
                            if (Options.CalculationMethod == CalculationMethod.Cartons)
                            {
                                try
                                {
                                    ips.Keyboard.TextEntry($"{IntCpdPieces - NeededPieces}");
                                    TabBetween(4);
                                    ips.Keyboard.KeyPress(VirtualKeyCode.RETURN);

                                    await Delay(BaseDelay, 1.5f);
                                    await Task.Delay(1000, CancelToken);

                                    if (!string.IsNullOrEmpty(Configuration1))
                                    {
                                        await CreateItem(Configuration1, dataRow);
                                    }
                                    if (!string.IsNullOrWhiteSpace(Configuration2))
                                    {
                                        await CreateItem(Configuration2, dataRow);
                                    }
                                    return true;
                                }
                                catch (Exception ex)
                                {
                                    WaveLogger.Log($"Exception while adjusting over pieces for item {item} as cartons: {ex.StackTrace}");
                                    BadItemTable.ImportRow(dataRow);
                                    return false;
                                }
                            }
                            else
                            {
                                throw new NotImplementedException("This section was not implemented yet");
                                try
                                {
                                    return true;
                                }
                                catch (Exception ex)
                                {
                                    WaveLogger.Log($"Exception while adjusting over pieces for item {item} as pieces: {ex.StackTrace}");
                                    BadItemTable.ImportRow(dataRow);
                                    return false;
                                }
                            }
                        }

                    }

                    if (Options.UnitsAsCartons)
                    {
                        TabBetween(1);
                        await Delay(BaseDelay, 1.0f);
                        ips.Keyboard.TextEntry("C");
                        await Delay(BaseDelay, 1.0f);
                    }
                    ips.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.HOME);
                    if (!string.IsNullOrWhiteSpace(Configuration1))
                    {
                        TabBetween(8);
                        var CfgCode = Configuration1.Split('*')[0].Trim();
                        var Units = Configuration1.Split('*')[1].Trim().StripStringsFromNumber();
                        await Delay(BaseDelay, 0.5f);
                        ips.Keyboard.TextEntry(CfgCode);
                        await Delay(BaseDelay, 0.5f);
                        if (!Options.UnitsAsCartons)
                        {
                            TabBetween(3);
                            ips.Keyboard.TextEntry(Units.ToString());
                        }
                        else
                        {
                            TabBetween(4);
                            ips.Keyboard.TextEntry("C");
                            ips.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.HOME);
                            TabBetween(11);
                            ips.Keyboard.TextEntry(Units.ToString());
                        }
                        TabBetween(4);
                        ips.Keyboard.KeyPress(VirtualKeyCode.RETURN);
                    }
                    if (!string.IsNullOrEmpty(Configuration2))
                    {
                        await CreateItem(Configuration2, dataRow);
                    }

                    WaveLogger.Log($"{item} successfully adjusted in location: {Location}");
                    AdjustedItemTable.ImportRow(dataRow);
                    return true;
                }
                catch (Exception ex)
                {
                    WaveLogger.Log($"Exception while adjusting item from row: {dataRow.ToReadableString()}: {ex.Message}");
                    BadItemTable.ImportRow(dataRow);
                    return false;
                }
            }

            int GetNeededPieces(DataRow dataRow)
            {
                var ConfigValue1 = dataRow.GetSafeValue("Configuration 1") as string;
                var ConfigValue2 = dataRow.GetSafeValue("Configuration 2") as string;
                var Cfg1Pieces = 0;
                var Cfg2Pieces = 0;

                if (!string.IsNullOrWhiteSpace(ConfigValue1))
                {
                    if (Options.UnitsAsCartons)
                    {
                        var cfgCode = ConfigValue1.Split('*')[0].Trim().StripStringsFromNumber();
                        var cartons = ConfigValue1.Split('*')[1].Trim().StripStringsFromNumber();
                        var finalValue = cfgCode * cartons;
                        Cfg1Pieces = finalValue;
                    }
                    else
                    {
                        var pieces = ConfigValue1.Split('*')[1].Trim().StripStringsFromNumber();
                        Cfg1Pieces = pieces;
                    }
                }

                if (!string.IsNullOrWhiteSpace(ConfigValue2))
                {
                    if (Options.UnitsAsCartons)
                    {
                        var cfgCode = ConfigValue2.Split('*')[0].Trim().StripStringsFromNumber();
                        var cartons = ConfigValue2.Split('*')[1].Trim().StripStringsFromNumber();
                        var finalValue = cfgCode * cartons;
                        Cfg2Pieces = finalValue;
                    }
                    else
                    {
                        var pieces = ConfigValue2.Split('*')[1].Trim().StripStringsFromNumber();
                        Cfg2Pieces = pieces;
                    }
                }
                return Cfg1Pieces + Cfg2Pieces;
            }

            async Task CreateItem(string Configuration, DataRow dataRow)
            {
                if (!string.IsNullOrEmpty(Configuration))
                {
                    var CfgCode = Configuration?.Split('*')[0].Trim();
                    var Units = Configuration?.Split('*')[1].Trim().StripStringsFromNumber();

                    await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.UpperTab, "Icon_NewItem", new Point(3, 2));
                    await Delay(BaseDelay, 1.0f);
                    await Task.Delay(3000, CancelToken);
                    await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "AddContent_ContentCheckBox", new Point(30, 2), 0.85);
                    await Delay(BaseDelay, 1.0f);
                    await Task.Delay(1000, CancelToken);

                    CancelToken.ThrowIfCancellationRequested();
                    TabBetween(2);
                    ips.Keyboard.TextEntry(dataRow.GetSafeValue<string>("Owner"));
                    TabBetween(1);
                    ips.Keyboard.TextEntry(dataRow.GetSafeValue<string>("Item"));
                    TabBetween(7);
                    ips.Keyboard.TextEntry(CfgCode);
                    CancelToken.ThrowIfCancellationRequested();
                    if (!Options.UnitsAsCartons)
                    {
                        TabBetween(4);
                        ips.Keyboard.TextEntry("P");
                        ips.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.HOME);
                        TabBetween(11);
                        ips.Keyboard.TextEntry(Units.ToString());
                    }
                    else
                    {
                        TabBetween(3);
                        ips.Keyboard.TextEntry(Units.ToString());
                    }
                    TabBetween(2);
                    ips.Keyboard.TextEntry("A");
                    TabBetween(2);
                    CancelToken.ThrowIfCancellationRequested();
                    ips.Keyboard.KeyPress(VirtualKeyCode.RETURN);
                    await Task.Delay(1000, CancelToken);
                    await Delay(BaseDelay, 2.0f);
                }
            }

            // ---------- END LOCAL FUNCTIONS ---------- //

            try
            {
                await Task.Delay(3000, CancelToken);

                await PreInitAsync(CancelToken);

                ClipboardHelper.ClearClipboardData();

                var dr = DisplayMessageBox.Show("Please make sure the configurations are properly created, if they aren't this action will cause serious issues", "WARNING!!!", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning, PowerHouseScreen);
                await Task.Delay(2000, CancelToken);
                if (dr != DialogResult.OK)
                {
                    CompleteTask();
                    return adjustWaveReturn;
                }

                foreach (DataRow dataRow in Contents.Rows)
                {
                    CurrentRow = dataRow;
                    CalculateWaveModule.Instance?.HighlightRow(dataRow.Table.Rows.IndexOf(dataRow));

                    CreateItemAtLocation = false;

                    ClipboardHelper.ClearClipboardData();

                    CancelToken.ThrowIfCancellationRequested();
                    if (dataRow == null || dataRow.IsNull("Item") || string.IsNullOrWhiteSpace(dataRow["Item"].ToString()))
                    {
                        WaveLogger.Log($"Invalid row detected: {dataRow?.ToReadableString() ?? "null"}");
                        BadItemTable.ImportRow(dataRow);
                        continue;
                    }
                    var item = dataRow["Item"].ToString()?.Trim();
                    if (string.IsNullOrWhiteSpace(item))
                    {
                        WaveLogger.Log($"Empty item code in row: {dataRow.ToReadableString()}");
                        BadItemTable.ImportRow(dataRow);
                        continue;
                    }
                    var adjustResult = await AdjustItemInLocation(dataRow);
                    if (!adjustResult)
                    {
                        WaveLogger.Log($"Failed to adjust item from row: {dataRow.ToReadableString()}");
                    }
                    await Task.Delay(2000, CancelToken);
                    await Delay(BaseDelay, 1.5f);

                    var ClickAdjustInv = await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "AdjustInventory_Header", new Point(50, 10), 0.80);

                    if (ClickAdjustInv)
                        await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "General_WindowCloseBtn", new Point(5, 2), 0.85);

                    var ClickItemStatusHead = await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "ItemStatus_Header", new Point(50, 10), 0.80);

                    if (ClickItemStatusHead)
                        await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "General_WindowCloseBtn", new Point(5, 2), 0.85);

                    var ClickLocationSearchHead = await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "LocationSearch_Header", new Point(50, 10), 0.80);

                    if (ClickLocationSearchHead)
                        await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "General_WindowCloseBtn", new Point(5, 2), 0.85);
                }

                var generateReportDr = DisplayMessageBox.Show("Generate Excel report from the result of this action?", "Conclusion", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (generateReportDr == DialogResult.Yes)
                {
                    var outputPath = Path.Combine(AppReportsFolder, "Waves", $"{WaveNumber}_{Location}_{DateTime.Now.ToString("dd/mm/yyyy").Replace("/", "")}.xlsx");

                    if (!Directory.Exists(Path.Combine(AppReportsFolder, "Waves")))
                    {
                        Directory.CreateDirectory(Path.Combine(AppReportsFolder, "Waves"));
                    }

                    ExcelPackage.License.SetNonCommercialPersonal("Kokai");
                    using (var ExcelPackage = new ExcelPackage())
                    {
                        var workBook = ExcelPackage.Workbook;
                        workBook.Worksheets.Add("Adjusted Items");
                        workBook.Worksheets.Add("Bad Items");

                        workBook.Worksheets["Adjusted Items"].Cells.LoadFromDataTable(AdjustedItemTable, true);
                        workBook.Worksheets["Bad Items"].Cells.LoadFromDataTable(BadItemTable, true);

                        ExcelPackage.SaveAs(outputPath);
                    }
                }
                CompleteTask();
                return adjustWaveReturn;
            }
            catch (Exception ex)
            {
                WaveLogger.Log($"Exception at AdjustWaveForCalculation task: {ex.Message}\n{ex.StackTrace}");
                WaveLogger.SaveLog();
                Exception = ex;
                CompleteTask();
                return adjustWaveReturn;
            }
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
                Debug.WriteLine($"{ex.Message} at pre-init setup task.");
            }
        }
    }
}
