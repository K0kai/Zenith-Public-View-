using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.Caching;
using ArcherTools_0._0._1.attributes;
using ArcherTools_0._0._1.audio;
using ArcherTools_0._0._1.classes;
using ArcherTools_0._0._1.classes.tasks;
using ArcherTools_0._0._1.controllers;
using ArcherTools_0._0._1.enums;
using ArcherTools_0._0._1.forms.auxiliary;
using ArcherTools_0._0._1.navigation;
using ArcherTools_0._0._1.navigation.powerhouse;
using ArcherTools_0._0._1.office;
using ArcherTools_0._0._1.Properties.audio;
using InputSimulatorEx;
using OfficeOpenXml;
using static ArcherTools_0._0._1.DirectoryControl;
using static ArcherTools_0._0._1.enums.ReturnCodeEnum;
using static ArcherTools_0._0._1.navigation.powerhouse.PowerHouseNavigation;
using Exception = System.Exception;

namespace ArcherTools_0._0._1.methods.powerhouse
{
    public class Prereceiving : CancellableTask
    {
        public string? FilePath { get; set; }
        public string? WorksheetName { get; set; }
        public string? Owner { get; set; }
        public bool AreItemsProcessed { get; set; } = false;
        public ConcurrentDictionary<string, int>? ExcelValueColumns { get; set; } = null;
        public int MinimumRow { get; set; }
        public static string? AccessibleFilePath { get; set; }
        public static string? AccessibleWorksheetName { get; set; }

        public static MemoryCache ProcessedItemsCache = new MemoryCache("ProcessedItems");
        public static MemoryCache ColorCache = new MemoryCache("ColorCache");

        public static int pwhMonitor;
        public static int BaseDelay = PowerHouseNavigation.BaseDelay;
        public static bool endProcess = false;
        public static int iteration = 0;

        /// <summary>
        /// A thread-safe list of the done items in this task.
        /// </summary>
        public ConcurrentBag<Item> DoneItems = new();
        /// <summary>
        /// A thread-safe list containing items in the worksheet that were already processed
        /// </summary>
        public ConcurrentBag<Item> ProcessedItems { get; set; } = new();


        public Prereceiving(string filepath, string worksheetname, string owner) : base()
        {
            Owner = owner;
            FilePath = filepath;
            WorksheetName = worksheetname;
            TaskManager.AddToList(this);
        }
        public Prereceiving(string filepath, string worksheetname, string owner, ConcurrentDictionary<string, int> excelValueColumns) : base()
        {
            Owner = owner;
            FilePath = filepath;
            WorksheetName = worksheetname;
            ExcelValueColumns = excelValueColumns;
            TaskManager.AddToList(this);
        }
        public Prereceiving() : base()
        {
            TaskManager.AddToList(this);
        }

        [QueueableTask]
        public async Task<ReturnCode> FillContainerFromPL()
        {
            await Task.Delay(5000);
            try
            {
                CancellationToken CancelToken = CancellationToken;

                var processes = Process.GetProcessesByName("mstsc");
                if (processes.Length > 0)
                {
                    WindowHandler.WinToFocusByName(processes[0].ProcessName);
                }
                else
                {
                    MessageBox.Show("Please open the RDP first, then try again.", ReturnCodeEnum.ReturnCode.WindowNotFound.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.CompleteTask();
                    return ReturnCode.WindowNotFound;
                }

                var ips = new InputSimulator();
                CancelToken.ThrowIfCancellationRequested();
                await DetectCursorStates();
                await Task.Delay(2000);
                CancelToken.ThrowIfCancellationRequested();

                CancelToken.ThrowIfCancellationRequested();

                try
                {
                    PWHMoveTo(PWHLocationsOnScreen.ItemSearchWindow, 0.6);
                }
                catch (Exception)
                {

                    PWHMoveTo(PWHLocationsOnScreen.InquiryDropdownButton, new Point(15, 5));
                    MouseHandler.MouseClick();
                    await Delay(BaseDelay, 1.5f);
                    PWHMoveTo(PWHLocationsOnScreen.InquiryItemSearchButton, new Point(15, 5));
                    MouseHandler.MouseClick();
                }

                CancelToken.ThrowIfCancellationRequested();

                try
                {
                    await ProcessAllItems();
                    ProcessedItems = new(ProcessedItems.OrderBy(x => x.Line).ToList());
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error has occurred while processing the items from the worksheet.\n{ex.Message}\n{ex.StackTrace}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    Cancel();
                    CompleteTask();
                    return ReturnCode.ExceptionThrown;
                }

                foreach (var Item in ProcessedItems.Reverse())
                {
                    var OptionalTabs = 0;
                    var CurrentItem = Item;
                    CancelToken.ThrowIfCancellationRequested();

                    if (!DoesItemRepeat(CurrentItem))
                    {

                        PWHMoveTo(PWHLocationsOnScreen.ItemSearchWindow, new Point(150, 70), 0.6);
                        MouseHandler.MouseClick();

                        await Delay(BaseDelay, 0.5f);
                        ips.Keyboard.TextEntry(Owner);
                        await Delay(BaseDelay, 0.5f);
                        TabBetween(1);
                        await Delay(BaseDelay, 0.5f);
                        ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.BACK);
                        await Delay(BaseDelay, 0.5f);
                        ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                        await Delay(BaseDelay, 1.5f);


                        await PWHClickAt(PWHLocationsOnScreen.NewItemIcon, new Point(3, 2), 0.85);

                        ips.Keyboard.TextEntry(Owner);
                        await Delay(BaseDelay, 0.2f);
                        var ItemClass = SelectItemClass();
                        CurrentItem.ItemClass = ItemClass;
                        TabBetween(1);
                        await Delay(BaseDelay, 0.2f);
                        ips.Keyboard.TextEntry(CurrentItem.ItemClass);
                        TabBetween(1);
                        await Delay(BaseDelay, 0.2f);
                        ips.Keyboard.TextEntry(CurrentItem.ItemCode);
                        TabBetween(1);
                        await Delay(BaseDelay, 0.2f);
                        ips.Keyboard.TextEntry(CurrentItem.Description);
                        // REDUCE TABS BETWEEN AND ADD MORE PROPERTIES IF NEEDED
                        // NEED TO ADD A WAY TO SELECT INVENTORY TYPE
                        TabBetween(5);
                        await Delay(BaseDelay, 0.2f);
                        ips.Keyboard.TextEntry(CurrentItem.InventoryType);
                        TabBetween(6);
                        await Delay(BaseDelay, 0.2f);
                        ips.Keyboard.TextEntry(CurrentItem.Style);
                        TabBetween(1);
                        await Delay(BaseDelay, 0.2f);
                        ips.Keyboard.TextEntry(CurrentItem.Color);
                        TabBetween(1);
                        await Delay(BaseDelay, 0.2f);
                        ips.Keyboard.TextEntry(CurrentItem.SizeX);
                        if (!string.IsNullOrEmpty(CurrentItem.SizeY))
                        {
                            TabBetween(1);
                            await Delay(BaseDelay, 0.2f);
                            ips.Keyboard.TextEntry(CurrentItem.SizeY);
                            OptionalTabs++;
                        }
                        CancelToken.ThrowIfCancellationRequested();
                        for (int i = 0; i < 2; i++)
                        {
                            ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_S);
                            await Delay(BaseDelay, 0.2f);
                        }
                        await Delay(BaseDelay, 0.1f);
                        await Task.Delay(1200);
                        await PWHClickAt(PWHLocationsOnScreen.ItemConfigurationIcon, new Point(5, 2), threshold: 0.9, delay_multiplier: 2);
                        await Task.Delay(2000);
                        await Delay(BaseDelay, 0.5f);

                        foreach (var config in CurrentItem.Configurations)
                        {
                            CancelToken.ThrowIfCancellationRequested();
                            var creationResult = await CreateNewConfig(config, SetDefault: config.IsDefault);
                        }

                        await PWHClickAt(PWHLocationsOnScreen.ItemConfigurationWindow, new Point(5, 2), 0.75, 1.5f);
                        await Delay(BaseDelay, 0.25f);
                        await PWHClickAt(PWHLocationsOnScreen.GeneralWindowCloseButton, new Point(5, 2), 0.85);
                        try
                        {
                            await PWHClickAt(PWHLocationsOnScreen.ItemMaintenanceApparel, new Point(5, 2), 0.75);
                        }
                        catch (Exception)
                        {
                            await PWHClickAt(PWHLocationsOnScreen.ItemMaintenanceApparelActivated, new Point(5, 2), 0.75);
                        }
                        await Delay(BaseDelay, 0.25f);
                        await PWHClickAt(PWHLocationsOnScreen.GeneralWindowCloseButton, new Point(5, 2), 0.85);
                    }
                    await Task.Delay(1000);
                    await Delay(BaseDelay, 0.2f);
                    PWHMoveTo(PWHLocationsOnScreen.ReceiptLinesWindowBorder, new Point(20, 30), 0.6);
                    await Delay(BaseDelay, 0.5f);
                    MouseHandler.MouseClick();
                    await Delay(BaseDelay, 3.0f);
                    ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.INSERT);
                    await Delay(BaseDelay, 0.5f);
                    ips.Keyboard.TextEntry(CurrentItem.ItemCode);
                    TabBetween(4);
                    ips.Keyboard.TextEntry(CurrentItem.ItemPieces.ToString());
                    await Delay(BaseDelay, 0.5f);
                    ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_S);
                    DoneItems.Add(CurrentItem);
                    continue;
                }
                _ = AudioPlayer.PlayAudioAsync(OperationsAudioResources.operation_complete);
                return ReturnCode.Success;
            }
            catch (Exception ex)
            {
                if (ex is TaskCanceledException)
                {
                    Debug.WriteLine($"Task cancelled. {ex.Message}");
                    return ReturnCode.TaskCancelled;
                }
                return ReturnCode.UnknownError;
            }
        }
        public string? SelectItemClass()
        {
            var itemClass = string.Empty;
            var ItemClasses = Item.ItemClasses;
            if (ItemClasses == null || ItemClasses.Count == 0)
            {
                MessageBox.Show("Please load the Item Classes list with appropriate names to continue.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CompleteTask();
                Cancel();
                return null;
            }
            if (!ItemClasses.ContainsKey(Owner))
            {
                MessageBox.Show("No such owner exists in the Item Classes list.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CompleteTask();
                Cancel();
            }
            if (ItemClasses[Owner].Count < 2)
            {
                itemClass = ItemClasses[Owner].FirstOrDefault();
            }
            else
            {
                throw new NotImplementedException("The functionality to handle more than two classes was not implemented yet.");
            }
            return itemClass;
        }

        [QueueableTask("PreInit")]
        private async Task ProcessAllItems()
        {

            if (AreItemsProcessed)
                return;

            if (ProcessedItemsCache.Get(FilePath) is ConcurrentBag<Item> cachedItems)
            {
                ProcessedItems = cachedItems;
                var procItemsAsList = ProcessedItems.ToList();
                procItemsAsList.Where(x => x.Line < MinimumRow).ToList().ForEach(x => procItemsAsList.Remove(x));
                ProcessedItems = new(procItemsAsList);
                AreItemsProcessed = true;
                return;
            }

            ExcelPackage excelPackage = new ExcelPackage(new FileInfo(FilePath));
            var ExcelSize = excelPackage.Workbook.Worksheets[WorksheetName].Dimension.End.Row;

            var ProcessItemTasks = new List<Task>();
            int maxConcurrency = 50; // adjust based on your system capacity
            using var semaphore = new SemaphoreSlim(maxConcurrency);

            async Task ProcessItem(int row)
            {
                await semaphore.WaitAsync();
                try
                {
                    var RowItem = await GetItem(row, ExcelValueColumns);
                    if (RowItem == null || string.IsNullOrEmpty(RowItem.ItemCode))
                        return;

                    var ProcessedItem = ProcessedItems.FirstOrDefault(x => x.ItemCode == RowItem.ItemCode);
                    if (ProcessedItem != null)
                    {
                        if (!ProcessedItem.Configurations.Any(x => x.Pieces == RowItem.Configurations.FirstOrDefault()?.Pieces))
                        {
                            var newCfg = new Configuration(RowItem.Configurations.FirstOrDefault())
                            {
                                IsDefault = false
                            };
                            ProcessedItem.Configurations.Add(newCfg);
                        }                        
                    }
                    RowItem.Line = row;
                    ProcessedItems.Add(RowItem);
                }
                finally
                {
                    semaphore.Release();
                }
            }

            for (int row = MinimumRow; row < ExcelSize; row++)
            {
                ProcessItemTasks.Add(ProcessItem(row));
            }

            await Task.WhenAll(ProcessItemTasks);

            AreItemsProcessed = true;
            ProcessedItemsCache.Add(new CacheItem(FilePath, ProcessedItems), new CacheItemPolicy
            {
                AbsoluteExpiration = DateTime.Now.AddMinutes(30)
            });
        }

        private bool DoesItemRepeat(Item item)
        {
            var ProcessedItem = ProcessedItems.Any(x => x.ItemCode == item.ItemCode);
            var DoneItem = DoneItems.Any(x => x.ItemCode == item.ItemCode);
            return ProcessedItem && DoneItem;
        }

        private async Task<Item> GetItem(int row, ConcurrentDictionary<string, int> ExcelValueColumns)
        {
            var PreRcvTask = this;
            CancellationToken CT = PreRcvTask.CancellationToken;
            Dictionary<string, string> ItemParts = new Dictionary<string, string>();
            ExcelHandler ExHandler = new ExcelHandler(PreRcvTask.FilePath);
            if (Owner?.Equals("IMA", StringComparison.OrdinalIgnoreCase) ?? false)
            {
                foreach (var values in ExcelValueColumns)
                {
                    CT.ThrowIfCancellationRequested();
                    var itemPart = ExHandler.GetCell(PreRcvTask.WorksheetName, row, values.Value);
                    var nameOfItemPart = values.Key;
                    if (nameOfItemPart == "Description" && string.IsNullOrEmpty(itemPart))
                    {
                        itemPart = ExHandler.GetCell(PreRcvTask.WorksheetName, row, ExcelValueColumns["P.O"]);
                    }

                    ItemParts.TryAdd(nameOfItemPart, itemPart);
                    Debug.WriteLine(nameOfItemPart + " : " + ItemParts[nameOfItemPart]);

                }
                Item FinalItem = new Item();
                var ColorCodeBeforeResolve = string.Empty;
                try
                {                    
                    ColorCodeBeforeResolve = ItemParts["Item Code"]?.Split('-')[1].Trim();
                    FinalItem.ItemCode = ItemParts["Item Code"];
                }
                catch (ArgumentException)
                {
                    var ItemCode = ItemParts["Item Code"];
                    var overLengthCode = ItemCode.Split('-')[1].Trim();
                    ResolveItemCodeOverLength(ItemCode, CT);
                    var newCode = ColorCache.Get(overLengthCode) as string ?? ItemCode;
                    Debug.WriteLine(newCode);
                    FinalItem.ItemCode = ItemCode.Replace(overLengthCode, newCode);
                }

                foreach (var itemPart in ItemParts)
                {
                    CT.ThrowIfCancellationRequested();
                    if (string.IsNullOrEmpty(itemPart.Value) && itemPart.Key != "Row")
                    {
                        return new Item();
                    }
                    switch (itemPart.Key)
                    {
                        case "P.O":
                            try
                            {
                                FinalItem.Po = (itemPart.Value);
                            }
                            catch (Exception)
                            {
                                FinalItem.Po = (itemPart.Value.Split('/')[0]);
                            }
                            break;
                        case "Style":
                            FinalItem.Style = itemPart.Value;
                            break;
                        case "Description":
                            FinalItem.Description = itemPart.Value;
                            break;
                        case "Color":
                            FinalItem.Color = TryGetColorFromCache(ColorCodeBeforeResolve) ?? itemPart.Value;
                            break;
                        case "Quantity":
                            FinalItem.GetConfiguration().Pieces = int.Parse(itemPart.Value);
                            FinalItem.GetConfiguration().IsDefault = true;
                            break;
                        case "Total PC":
                            FinalItem.ItemPieces = int.Parse(itemPart.Value);
                            break;
                        case "Size":
                            FinalItem.SizeX = itemPart.Value;
                            break;

                    }
                }
                if (DoneItems.Count > 0)
                {
                    foreach (var doneItem in DoneItems)
                    {
                        CT.ThrowIfCancellationRequested();
                        if (doneItem.ItemCode == FinalItem.ItemCode)
                        {
                            FinalItem.GetConfiguration().Pieces = doneItem.GetConfiguration().Pieces;
                        }
                    }
                }
                return await Task.FromResult(FinalItem);
            }
            else
            {
                throw new NotImplementedException($"This action was not implemented for this {Owner} owner");
            }

        }

        public static string? TryGetColorFromCache(string? color, CancellationToken CT = default)
        {
            if (string.IsNullOrWhiteSpace(color))
                return null;
            if (ColorCache.Contains(color))
                return ColorCache[color] as string;
            else
                return null;
        }

        public static void ResolveItemCodeOverLength(string itemCode, CancellationToken CT = default)
        {
            var Code = itemCode;
            var oldColorCode = itemCode.Split('-')[1].Trim();
            CT.ThrowIfCancellationRequested();            
            while (Code.Length > 30)
            {
                CT.ThrowIfCancellationRequested();
                var boxName = new List<string>() { "Color Code" };
                var presetValue = new List<string>() { itemCode.Split('-')[1].Trim() };
                var colorCode = ColorCache.Contains(oldColorCode) ? ColorCache.Get(oldColorCode).ToString()?.Trim() : "#####################################################################################################";
                Debug.WriteLine($"Cached Color Code:{colorCode}\nContains Key: {ColorCache.Contains(oldColorCode)}");
                if (Code.Replace(presetValue[0].Trim(), colorCode).Length <= 30)
                {
                    Code = ColorCache.Get(oldColorCode).ToString() + "-" + itemCode.Split('-')[1].Trim();
                    Debug.WriteLine($"Item code already cached: {Code}");
                    return;
                }

                var dibf = DynamicInputBoxForm.Show($"Abbreviate color: {itemCode.Split('-')[1]}\nfor Item: {itemCode}\n", boxName, presetValue, true);
                if (dibf != null)
                {
                    if (dibf.DialogResult == DialogResult.OK && dibf.Values.Count > 0)
                    {
                        colorCode = dibf.Values[0].Trim();
                        if (string.IsNullOrEmpty(colorCode))
                        {
                            MessageBox.Show("Invalid color code, cannot be empty", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            continue;
                        }
                        if (colorCode.Length > 0)
                        {
                            Code = itemCode.Replace(presetValue[0].Trim(), colorCode);
                            if (Code.Length > 30)
                            {
                                MessageBox.Show($"Item code is still too long after abbreviation: {Code}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }

                        }
                    }
                }
                CT.ThrowIfCancellationRequested();
            }
            ColorCache.Set(oldColorCode, Code.Split('-')[1].Trim(), new CacheItemPolicy() { AbsoluteExpiration = DateTime.Now.AddMinutes(20) });
            Debug.WriteLine($"New Item Code: {Code}");
        }

        public static void BYDPreReceive(ConcurrentDictionary<string, int> ExcelValueColumns, int MinimumRow)
        {
            for (int i = 1; i <= 3; i++)
            {

            }
        }


    }
}
