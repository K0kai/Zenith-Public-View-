using System.Diagnostics;
using System.Runtime.Caching;
using ArcherTools_0._0._1.classes;
using ArcherTools_0._0._1.classes.tasks;
using ArcherTools_0._0._1.controllers;
using ArcherTools_0._0._1.methods.powerhouse;
using ArcherTools_0._0._1.utilities;
using ArcherTools_0._0._1.utilities.handlers;
using InputSimulatorEx;
using static ArcherTools_0._0._1.DirectoryControl;

namespace ArcherTools_0._0._1.navigation.powerhouse
{
    public enum ControlType
    {
        ReceiptLineWindow,
        ReceiptLineFirstLine,
        ItemSearchWindow,
        ItemSearchInquiry,
        ItemMaintenanceWindow,
        ItemConfigurationWindow,
        PowerHouseUpperTab,
        ItemLocationsWindow,
        InventoryWindow,
        ReceiptSearchWindow,
        ReceiptMaintenanceWindow
    }

    public class PowerHouseNavigation
    {
        internal static bool CursorStatesSet { get; set; } = false;
        internal static bool HasOpenedExportBefore = false;

        internal static ObjectCache Cache = MemoryCache.Default;

        public enum PWHLocationsOnScreen
        {
            ActivitiesDropdownButton,
            ReceiptProcessingDropdown,
            ReceiptProcessingReceiptSearch,
            ReceiptSearchOwnerInputBox,
            ReceiptSearchReceiptInputBox,
            ReceiptLinesWindowBorder,
            ReceiptMaintenanceWindow,
            ReceiptMaintenanceHeader,
            FileDropdownButton,
            InquiryDropdownButton,
            ReportsDropdownButton,
            ReportsPutawayByPalletButton,
            ReportsReceiptsDropdownButton,
            InquiryItemSearchButton,
            InquiryAdjInvSearch,
            AdjInvSearchHeader,
            AdjInvSearchPalletsInact,
            AdjInvSearchPalletsAct,
            AdjInvSearchContentsInact,
            AdjInvSearchContentsAct,
            ItemSearchWindow,
            ItemSearchItemInputBox,
            ItemSearchHeader,
            ItemSearchOwnerInputBox,
            ItemMaintenanceIcon,
            ItemConfigurationIcon,
            AdjustInventoryIcon,
            AdjInvLockIcon,
            AdjInvMoveIcon,
            MoveContentHeader,
            MovePalletHeader,
            RunReportIcon,
            ItemCloneIcon,
            NewItemIcon,
            ItemStatusIcon,
            ItemMaintenanceApparel,
            ItemMaintenanceApparelActivated,
            ItemConfigurationWindow,
            GeneralWindowCloseButton,
            ItemConfigurationCloneCfgWindow,
            ItemStatusContentsButton,
            ItemStatusContentsButtonActivated,
            ReceiptPutawayByPalletHeader,
            FileExportButton,
            FileExportSaveIn,
            FileExportSaveInDocuments,
            OrderLinesHeader,

        }

        private static Dictionary<PWHLocationsOnScreen, string> PWHLocationsWithImages = new Dictionary<PWHLocationsOnScreen, string>()
        {
            { PWHLocationsOnScreen.ActivitiesDropdownButton, ImgDirectoryLocation + "\\find\\powerhouse\\buttons\\upper_tab\\activities\\activities.png" },
            { PWHLocationsOnScreen.ReceiptProcessingDropdown, ImgDirectoryLocation + "\\find\\powerhouse\\buttons\\upper_tab\\activities\\receipt_processing.png" },
            { PWHLocationsOnScreen.ReceiptProcessingReceiptSearch, ImgDirectoryLocation + "\\find\\powerhouse\\buttons\\upper_tab\\activities\\receipt_processing-receipt_search.png" },
            { PWHLocationsOnScreen.ReceiptSearchOwnerInputBox, ImgDirectoryLocation + "\\find\\powerhouse\\windows\\receipt_search\\receipt_search-owner&receipt.png" },
            { PWHLocationsOnScreen.ReceiptSearchReceiptInputBox, ImgDirectoryLocation + "\\find\\powerhouse\\windows\\receipt_search\\receipt_search-owner&receipt.png" },
            { PWHLocationsOnScreen.ReceiptMaintenanceWindow, ImgDirectoryLocation + "\\find\\powerhouse\\windows\\receipt_maintenance\\receipt_maintenance-window.png" },
            { PWHLocationsOnScreen.ReceiptMaintenanceHeader, ImgDirectoryLocation + "\\find\\powerhouse\\windows\\receipt_maintenance\\receipt_maintenance-header.png" },
            { PWHLocationsOnScreen.InquiryDropdownButton, ImgDirectoryLocation + "\\find\\powerhouse\\buttons\\upper_tab\\inquiry\\inquiry.png" },
            { PWHLocationsOnScreen.InquiryItemSearchButton, ImgDirectoryLocation + "\\find\\powerhouse\\buttons\\upper_tab\\inquiry\\inquiry-item_search.png" },
            { PWHLocationsOnScreen.InquiryAdjInvSearch, ImgDirectoryLocation + "\\find\\powerhouse\\buttons\\upper_tab\\inquiry\\inquiry-adj_inv.png" },
            { PWHLocationsOnScreen.FileDropdownButton, ImgDirectoryLocation + "\\find\\powerhouse\\buttons\\upper_tab\\file\\file_button.png" },
            { PWHLocationsOnScreen.ReportsDropdownButton, ImgDirectoryLocation + "\\find\\powerhouse\\buttons\\upper_tab\\reports\\reports.png" },
            { PWHLocationsOnScreen.ReportsReceiptsDropdownButton, ImgDirectoryLocation + "\\find\\powerhouse\\buttons\\upper_tab\\reports\\reports_receipts.png" },
            { PWHLocationsOnScreen.ReportsPutawayByPalletButton, ImgDirectoryLocation + "\\find\\powerhouse\\buttons\\upper_tab\\reports\\reports_receipts-putaway_by_pallet.png" },
            { PWHLocationsOnScreen.ItemSearchWindow, ImgDirectoryLocation + "\\find\\powerhouse\\windows\\item_search\\item_search.png" },
            { PWHLocationsOnScreen.ItemSearchItemInputBox, ImgDirectoryLocation + "\\find\\powerhouse\\windows\\item_search\\item_search-item.png" },
            { PWHLocationsOnScreen.ItemSearchOwnerInputBox, ImgDirectoryLocation + "\\find\\powerhouse\\windows\\item_search\\item_search-owner.png" },
            { PWHLocationsOnScreen.ItemSearchHeader, ImgDirectoryLocation + "\\find\\powerhouse\\windows\\item_search\\item_search-header.png" },
            { PWHLocationsOnScreen.ItemMaintenanceIcon, ImgDirectoryLocation + "\\find\\powerhouse\\buttons\\upper_tab\\icons\\item_mtn-icon.png" },
            { PWHLocationsOnScreen.ItemConfigurationIcon, ImgDirectoryLocation + "\\find\\powerhouse\\buttons\\upper_tab\\icons\\item_cfg-icon.png" },
            { PWHLocationsOnScreen.ItemConfigurationWindow, ImgDirectoryLocation + "\\find\\powerhouse\\windows\\item_configuration\\item_cfg-window.png" },
            { PWHLocationsOnScreen.AdjustInventoryIcon, ImgDirectoryLocation + "\\find\\powerhouse\\buttons\\upper_tab\\icons\\adj_inv-icon.png" },
            { PWHLocationsOnScreen.AdjInvSearchHeader, ImgDirectoryLocation + "\\find\\powerhouse\\windows\\adjust_inventory_search\\adj_inv-header.png" },
            { PWHLocationsOnScreen.AdjInvSearchPalletsAct, ImgDirectoryLocation + "\\find\\powerhouse\\windows\\adjust_inventory_search\\adj_inv-palletsact.png" },
            { PWHLocationsOnScreen.AdjInvSearchPalletsInact, ImgDirectoryLocation + "\\find\\powerhouse\\windows\\adjust_inventory_search\\adj_inv-palletsinact.png" },
            { PWHLocationsOnScreen.AdjInvSearchContentsAct, ImgDirectoryLocation + "\\find\\powerhouse\\windows\\adjust_inventory_search\\adj_inv-contentsact.png" },
            { PWHLocationsOnScreen.AdjInvSearchContentsInact, ImgDirectoryLocation + "\\find\\powerhouse\\windows\\adjust_inventory_search\\adj_inv-contentsinact.png" },
            { PWHLocationsOnScreen.MoveContentHeader, ImgDirectoryLocation + "\\find\\powerhouse\\windows\\move_split_content\\move_split-header.png" },
            { PWHLocationsOnScreen.MovePalletHeader, ImgDirectoryLocation + "\\find\\powerhouse\\windows\\move_split_content\\move_pallet-header.png"  },
            { PWHLocationsOnScreen.ItemCloneIcon, ImgDirectoryLocation + "\\find\\powerhouse\\buttons\\upper_tab\\icons\\clone_item-icon.png" },
            { PWHLocationsOnScreen.NewItemIcon, ImgDirectoryLocation + "\\find\\powerhouse\\buttons\\upper_tab\\icons\\new_item-icon.png" },
            { PWHLocationsOnScreen.ItemStatusIcon, ImgDirectoryLocation + "\\find\\powerhouse\\buttons\\upper_tab\\icons\\item_status-icon.png" },
            { PWHLocationsOnScreen.RunReportIcon, ImgDirectoryLocation + "\\find\\powerhouse\\buttons\\upper_tab\\icons\\run_report-icon.png" },
            { PWHLocationsOnScreen.AdjInvMoveIcon, ImgDirectoryLocation + "\\find\\powerhouse\\buttons\\upper_tab\\icons\\inv_move-icon.png" },
            { PWHLocationsOnScreen.AdjInvLockIcon, ImgDirectoryLocation + "\\find\\powerhouse\\buttons\\upper_tab\\icons\\inv_lock-icon.png" },
            { PWHLocationsOnScreen.ItemMaintenanceApparel, ImgDirectoryLocation + "\\find\\powerhouse\\windows\\item_maintenance\\item_mtn-apparel.png" },
            { PWHLocationsOnScreen.ItemMaintenanceApparelActivated, ImgDirectoryLocation + "\\find\\powerhouse\\windows\\item_maintenance\\item_mtn-apparel_activated.png" },
            { PWHLocationsOnScreen.ReceiptLinesWindowBorder, ImgDirectoryLocation + "\\find\\powerhouse\\windows\\receipt_lines\\receipt_lines-line&item.png" },
            { PWHLocationsOnScreen.GeneralWindowCloseButton, ImgDirectoryLocation + "\\find\\powerhouse\\windows\\general\\general-window_close.png" },
            { PWHLocationsOnScreen.ItemConfigurationCloneCfgWindow, ImgDirectoryLocation + "\\find\\powerhouse\\windows\\item_configuration\\clone_item_cfg-window.png" },
            { PWHLocationsOnScreen.ItemStatusContentsButton, ImgDirectoryLocation + "\\find\\powerhouse\\windows\\item_status\\item_status-contents.png" },
            { PWHLocationsOnScreen.ItemStatusContentsButtonActivated, ImgDirectoryLocation + "\\find\\powerhouse\\windows\\item_status\\item_status-contents_activated.png" },
            { PWHLocationsOnScreen.ReceiptPutawayByPalletHeader, ImgDirectoryLocation + "\\find\\powerhouse\\windows\\reports\\receipt_putaway_by_pallet\\receipt_putaway-header.png" },
            { PWHLocationsOnScreen.FileExportButton, ImgDirectoryLocation + "\\find\\powerhouse\\buttons\\upper_tab\\file\\file-export_button.png" },
            { PWHLocationsOnScreen.FileExportSaveIn, ImgDirectoryLocation + "\\find\\powerhouse\\buttons\\upper_tab\\file\\file-export_save_in.png" },
            { PWHLocationsOnScreen.FileExportSaveInDocuments, ImgDirectoryLocation + "\\find\\powerhouse\\buttons\\upper_tab\\file\\file-export_save_in_documents.png" },
            { PWHLocationsOnScreen.OrderLinesHeader, ImgDirectoryLocation + "\\find\\powerhouse\\windows\\order_lines\\order_lines-top.png" },
        };

        internal static Dictionary<string, ControlType> PWHControlAssociations = new Dictionary<string, ControlType>()
        {
            { "ReceiptLine", ControlType.ReceiptLineWindow },
            { "ItemSearch", ControlType.ItemSearchWindow },
            { "ItemConfiguration", ControlType.ItemConfigurationWindow },
            { "ItemMaintenance", ControlType.ItemMaintenanceWindow },
            { "PowerHouseTopIcons", ControlType.PowerHouseUpperTab },
            { "ReceiptSearch", ControlType.ReceiptSearchWindow },
            { "ReceiptMaintenance", ControlType.ReceiptMaintenanceWindow }
        };

        private static Dictionary<string, Point> PWHControlLocations = new Dictionary<string, Point>()
        {
            { "itemSearchBox", new Point(190,90) },
            { "itemSearch_OwnerInputBox", new Point(160,70) },
            { "itemMtnApparelButton", new Point(144, 244) },
            { "itemCfgPcsBox", new Point(160, 38) },
            { "cloneMtnIcon", new Point(516, 54) },
            { "itemMtnIcon", new Point(355, 54) },
            { "itemCfgIcon", new Point(264, 54) },
            { "receiptLineBorder", new Point(18, 33) },
            { "receiptLnFirstLn", new Point(55, 52) },
            { "activitiesTab", new Point(100, 31) },
            { "receiptSearchReceipt", new Point(200, 120) },
            { "receiptMtnBlankSpot", new Point(227, 314) }
        };

        internal static Dictionary<string, Point> PWHRelativeControlLocations = new Dictionary<string, Point>();

        internal static bool IsGoodToGo = false;
        internal static int BaseDelay = 500;



        public static async Task<bool> PWHMoveTo(Point location)
        {
            if (IsGoodToGo)
            {
                if (location == new Point(0, 0) || location.IsEmpty)
                {
                    throw new InvalidDataException("Location was an empty or (0,0) point");
                }
                MouseHandler.MouseMoveTo(location);
                await Delay(BaseDelay, 0.2f);
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool ClonePCs(CancellationToken cancel_token = default)
        {
            return false;
        }

        public static async Task<bool> CheckPCsStatic(string pcs, CancellationToken cancel_token = default)
        {
            await Delay(BaseDelay, 2.2f);

            InputSimulator ips = new InputSimulator();
            Debug.WriteLine(pcs);
            var charsToRemove = new string[] { "P", "C", "S", "p", "c", "s" };
            foreach (string c in charsToRemove)
            {
                pcs = pcs.Replace(c, string.Empty);
            }
            int intPcs = int.Parse(pcs);
            var FailsInARow = 0;
            for (int i = 0; i < 7; i++)
            {
                cancel_token.ThrowIfCancellationRequested();
                try
                {
                    Thread.Sleep((int)Math.Ceiling(BaseDelay * 1.5));
                    ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                    Thread.Sleep((int)Math.Ceiling(BaseDelay * 0.8));
                    string? copiedPcs = ClipboardHelper.GetClipboardData();
                    foreach (string c in charsToRemove)
                    {
                        copiedPcs = copiedPcs?.Replace(c, string.Empty);
                    }
                    int intCopiedPcs = int.Parse(copiedPcs);
                    Debug.WriteLine($"Cfg pcs: {intPcs} vs Copied pcs: {intCopiedPcs}");
                    FailsInARow = 0;
                    if (intPcs == intCopiedPcs)
                    {
                        Debug.WriteLine("Matched");
                        return true;
                    }
                    else
                    {
                        Thread.Sleep((int)Math.Ceiling(BaseDelay * 0.25));
                    }

                }
                catch (Exception ex)
                {
                    if (ex is TaskCanceledException)
                    {
                        return false;
                    }
                    Debug.WriteLine($"Exception at matching pieces: {ex.Message}", ex);
                    FailsInARow++;
                    if (FailsInARow >= 3)
                    {
                        return false;
                    }
                }
            }
            return false;
        }
        public static async Task<List<string>?> ReadItemCodes(int ScrollCount, Action Scroll, CancellationToken cancellationToken = default, CancellableTask? AttachedTask = null)
        {
            int RepeatingItem = 0;
            var IPS = new InputSimulator();
            string? CopiedItem = null;
            string? LastCopiedItem = null;
            var CacheKey = "ItCodeExtList";
            List<string>? ItemCodes = null;
            ClipboardHelper.ClearClipboardData();

            await Delay(BaseDelay, 2.2f);
            try
            {
                ItemCodes = Cache.Get(CacheKey) as List<string>;
                if (ItemCodes != null && ItemCodes.Count > 0)
                {
                    var dr = MessageBox.Show("Do you wish to pick off of where you were?", "Continue?", buttons: MessageBoxButtons.YesNo, icon: MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                    if (dr != DialogResult.Yes)
                    {
                        ItemCodes = new List<string>();
                        Cache.Remove(CacheKey);
                    }
                }

                if (ItemCodes == null)
                    ItemCodes = new List<string>();

                cancellationToken.ThrowIfCancellationRequested();

                for (int i = 1; i <= ScrollCount; i++)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    if (RepeatingItem > 5)
                    {
                        return ItemCodes;
                    }
                    for (int j = 1; j <= 3; j++)
                    {
                        await Delay(75);
                        await Task.Delay(75);
                        IPS.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                        cancellationToken.ThrowIfCancellationRequested();
                    }
                    CopiedItem = ClipboardHelper.GetClipboardData()?.Trim();
                    if (string.IsNullOrEmpty(CopiedItem))
                    {
                        RepeatingItem++;
                        continue;
                    }
                    if (CopiedItem == LastCopiedItem)
                    {
                        RepeatingItem++;
                    }
                    else
                    {
                        ItemCodes?.Add(CopiedItem);
                        RepeatingItem = 0;
                    }
                    LastCopiedItem = CopiedItem;
                    Scroll();
                }
                return ItemCodes;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"{ex.Message} at reading item codes");
                Cache.Set(CacheKey, ItemCodes, new CacheItemPolicy { AbsoluteExpiration = DateTimeOffset.Now.AddMinutes(30) });
                return ItemCodes;
            }


        }
        public static async Task<bool> FindItemByCode(object? obj, int ScrollCount, Action Scroll, CancellationToken cancel_token = default, CancellableTask? AttachedTask = null)
        {
            await Delay(BaseDelay, 2.2f);

            int RepeatingItem = 0;
            var IPS = new InputSimulator();
            string? CopiedItem = null;
            string? LastCopiedItem = null;
            ClipboardHelper.ClearClipboardData();

            if (obj is Item item)
            {
                if (item?.ItemCode == null || string.IsNullOrEmpty(item.ItemCode.Trim()))
                {
                    Debug.WriteLine("Item code is null or empty.");
                    return false;
                }
                for (int scroll = 0; scroll <= ScrollCount; scroll++)
                {
                    cancel_token.ThrowIfCancellationRequested();

                    if (RepeatingItem > 5)
                    {
                        return false;
                    }
                    IPS.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                    await Delay(BaseDelay, 0.1f);
                    CopiedItem = ClipboardHelper.GetClipboardData();

                    if (item.ItemCode.Trim().Equals(CopiedItem?.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        Debug.WriteLine("Found the item.");
                        ClipboardHelper.ClearClipboardData();
                        return true;
                    }
                    else
                    {
                        if (CopiedItem == LastCopiedItem)
                        {
                            Scroll();
                            RepeatingItem++;
                        }
                        else
                        {
                            Scroll();
                            RepeatingItem = 0;
                        }
                        LastCopiedItem = CopiedItem?.Trim();

                        if (AttachedTask != null && AttachedTask is Waving WavingTask)
                            WavingTask.CycledItemCodes.Add(LastCopiedItem);

                        await Task.Delay(250);
                        await Delay(BaseDelay, 0.3f);
                    }
                }
            }
            else if (obj is List<Item> ItemList)
            {
                if (ItemList == null || ItemList.Count <= 0)
                {
                    Debug.WriteLine("Item list is null or empty.");
                    return false;
                }
                var CodeList = ItemList.Select(i => i.ItemCode).ToList();
                for (int scroll = 0; scroll <= ScrollCount; scroll++)
                {
                    cancel_token.ThrowIfCancellationRequested();

                    if (RepeatingItem > 5)
                    {
                        return false;
                    }
                    IPS.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                    await Delay(BaseDelay, 0.1f);
                    CopiedItem = ClipboardHelper.GetClipboardData();

                    if (CodeList.Contains(CopiedItem?.Trim()))
                    {
                        Debug.WriteLine("The list contains the copied code.");
                        ClipboardHelper.ClearClipboardData();
                        return true;
                    }
                    else
                    {
                        if (CopiedItem == LastCopiedItem)
                        {
                            Scroll();
                            RepeatingItem++;
                        }
                        else
                        {
                            Scroll();
                            RepeatingItem = 0;
                        }
                        LastCopiedItem = CopiedItem?.Trim();

                        if (AttachedTask != null && AttachedTask is Waving WavingTask)
                            WavingTask.CycledItemCodes.Add(LastCopiedItem);

                        await Task.Delay(250);
                        await Delay(BaseDelay, 0.3f);
                    }
                }
            }

            return false;
        }

        public static async Task<string> ComplexCheckPieces(string pcs, Item item, CancellationToken cancel_token = default, bool EnsureDefault = false)
        {
            await Delay(BaseDelay, 2.2f);

            var ips = new InputSimulator();
            var charsToRemove = new[] { "P", "C", "S", "p", "c", "s" };
            int targetPcs = int.Parse(RemoveCharacters(pcs, charsToRemove));
            if (targetPcs == -1)
                EnsureDefault = false;
            ClipboardHelper.ClearClipboardData();
            var bio_rule = 1;
            var state = new MatchingState();

            // BIO FUCKING WOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOORLD
            if (item != null && !string.IsNullOrEmpty(item.Owner))
                bio_rule = item.Owner.Equals("BIO", StringComparison.OrdinalIgnoreCase) || item.Owner.Equals("(ALL)", StringComparison.OrdinalIgnoreCase) ? 5 : 1;

            // First loop: scroll up
            var result = await TryFindPCSAsync(targetPcs, ips, charsToRemove, () =>
                ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.UP), cancel_token, state, 40 * bio_rule, breakOnRepeats: true, item);

            if (result.Matched)
                if (!EnsureDefault || result.IsDefault)
                    return "matched";
            if (result.TooManyExceptions)
                return "unmatched_toomanyexceptions";
            if (result.Canceled)
                return "unmatched_canceled";

            if (!result.Matched || !result.TooManyExceptions || !result.Canceled)
            {
                Debug.WriteLine("First PCs loop ended. Starting second loop (scrolling down).");
                state = new MatchingState();

                // Second loop: scroll down
                result = await TryFindPCSAsync(targetPcs, ips, charsToRemove, () =>
                    ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.DOWN), cancel_token, state, 40 * bio_rule, breakOnRepeats: true, item);

                if (result.Matched)
                    if (!EnsureDefault || result.IsDefault)
                        return "matched";
                if (result.TooManyExceptions)
                    return "unmatched_toomanyexceptions";
                if (result.Canceled)
                    return "unmatched_canceled";
            }

            Debug.WriteLine("Ensure default state: " + EnsureDefault);
            if (EnsureDefault)
            {
                Debug.WriteLine($"Result of the search: Matched: {result.Matched} Is default? {result.IsDefault} Too many exceptions? {result.TooManyExceptions}");
                if (result.Matched && !result.IsDefault)
                {
                    await PowerHouseChecks.CheckPCsForDefault(cancel_token, item?.Owner?.Equals("BIO", StringComparison.CurrentCultureIgnoreCase) ?? false);
                    await PWHClickAt(PWHLocationsOnScreen.ItemConfigurationWindow, new Point(132, 68));
                    await Delay(BaseDelay, 0.5f);
                    await PWHClickAt(PWHLocationsOnScreen.ItemConfigurationWindow, new Point(132, 33), 0.75);
                    await (Delay(BaseDelay, 0.4f));
                    state = new MatchingState();
                    result = await TryFindPCSAsync(targetPcs, ips, charsToRemove, () =>
                    ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.UP), cancel_token, state, 40, breakOnRepeats: true, item);
                    if (result.Matched)
                    {
                        await PWHClickAt(PWHLocationsOnScreen.ItemConfigurationWindow, new Point(132, 68));
                        await (Delay(BaseDelay, 0.4f));
                        await PWHClickAt(PWHLocationsOnScreen.ItemConfigurationWindow, new Point(132, 33), 0.75);
                        await (Delay(BaseDelay, 0.4f));
                        Debug.WriteLine("Correcting pieces default");
                        return "matched";
                    }
                    else
                    {
                        state = new MatchingState();
                        result = await TryFindPCSAsync(targetPcs, ips, charsToRemove, () =>
                        ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.DOWN), cancel_token, state, 40, breakOnRepeats: true, item);
                        if (result.Matched)
                        {
                            await PWHClickAt(PWHLocationsOnScreen.ItemConfigurationWindow, new Point(132, 68));
                            await (Delay(BaseDelay, 0.4f));
                            await PWHClickAt(PWHLocationsOnScreen.ItemConfigurationWindow, new Point(132, 33), 0.75);
                            await (Delay(BaseDelay, 0.4f));
                            Debug.WriteLine("Correcting pieces default");
                            return "matched";
                        }

                    }
                }
            }

            return "unmatched_timeout";
        }

        private static string RemoveCharacters(string input, string[] charsToRemove)
        {
            foreach (var c in charsToRemove)
                input = input.Replace(c, string.Empty);
            return input;
        }

        internal class MatchingState
        {
            public int LastPiece = 0;
            public int RepeatingPieces = 0;
            public int FailsInARow = 0;
        }

        internal class MatchingResult
        {
            public bool Matched { get; set; }
            public bool IsDefault { get; set; } = false;
            public bool TooManyExceptions { get; set; }
            public bool Canceled { get; set; }
        }

        internal static async Task<MatchingResult> TryFindPCSAsync(
            int targetPcs,
            InputSimulator ips,
            string[] charsToRemove,
            Action navigationAction,
            CancellationToken cancel_token,
            MatchingState state,
            int iterations,
            bool breakOnRepeats,
            Item? Item = null
            )
        {
            ClipboardHelper.ClearClipboardData();
            await Task.Delay(750);
            for (int i = 0; i < iterations; i++)
            {
                try
                {
                    cancel_token.ThrowIfCancellationRequested();
                    await Delay(BaseDelay, 0.1f);
                    ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                    await Task.Delay(125);
                    string? copiedStr = ClipboardHelper.GetClipboardData();
                    if (string.IsNullOrEmpty(copiedStr))
                        throw new ArgumentNullException("Pieces cannot be null or empty");
                    int copiedPcs = int.Parse(RemoveCharacters(copiedStr, charsToRemove));
                    if (copiedPcs == targetPcs)
                    {
                        var is_default = await PowerHouseChecks.TryFindDefaultOnScreen();
                        Configuration? item_cfg = Item?.Configurations?.ToList()?.FirstOrDefault(c => c.Pieces == copiedPcs);
                        if (item_cfg != null)
                            item_cfg.IsDefault = is_default;
                        if (item_cfg == null)
                        {
                            if (Item != null && Item.Configurations != null)
                            {
                                var new_Cfg = new Configuration(copiedPcs);
                                new_Cfg.IsDefault = is_default;
                                new_Cfg.CfgOrigin = Configuration.Origin.Powerhouse;
                                Item.AddConfiguration(new_Cfg);
                            }
                        }
                        Debug.WriteLine("Matched");
                        return new MatchingResult { Matched = true, IsDefault = is_default };
                    }
                    if (copiedPcs == state.LastPiece)
                    {
                        state.RepeatingPieces++;
                        if (breakOnRepeats && state.RepeatingPieces > 3)
                            Debug.WriteLine("break repeat");
                        return new MatchingResult { Matched = false };
                    }
                    else
                    {
                        var item_configs = Item?.Configurations.ToList();
                        if (item_configs.FirstOrDefault(cfg => cfg.Pieces == copiedPcs) == null)
                        {
                            var new_cfg = new Configuration(copiedPcs);
                            var is_default = await PowerHouseChecks.TryFindDefaultOnScreen();
                            if (is_default && targetPcs == -1)
                                return new MatchingResult { Matched = true };
                            new_cfg.IsDefault = is_default;
                            new_cfg.CfgOrigin = Configuration.Origin.Powerhouse;
                            Item?.Configurations.Add(new_cfg);
                        }
                        state.RepeatingPieces = 0;
                    }
                    state.LastPiece = copiedPcs;
                    state.FailsInARow = 0;

                    Debug.WriteLine($"Cfg pcs: {targetPcs} vs Copied pcs: {copiedPcs}");



                    navigationAction();
                    await Task.Delay(75);
                    await Delay(BaseDelay, 0.5f);
                }
                catch (TaskCanceledException)
                {
                    return new MatchingResult { Canceled = true };
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Exception at matching pieces: {ex.Message}", ex);
                    state.FailsInARow++;
                    if (state.FailsInARow > 10)
                        return new MatchingResult { TooManyExceptions = true };
                }
            }

            return new MatchingResult();
        }

        public static async Task<bool> CheckPCs(string pcs, CancellationToken cancel_token = default)
        {
            await Delay(BaseDelay, 2.2f);

            InputSimulator ips = new InputSimulator();
            Debug.WriteLine(pcs);
            var LastCopiedPcs = 0;
            var charsToRemove = new string[] { "P", "C", "S", "p", "c", "s", " " };
            foreach (string c in charsToRemove)
            {
                pcs = pcs.Replace(c, string.Empty);
            }
            int intPcs = int.Parse(pcs);
            var FailsInARow = 0;
            for (int i = 0; i < 7; i++)
            {
                ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.UP);
                await Task.Delay(300);
                await Delay(BaseDelay, 0.25f);

            }
            for (int i = 0; i < 7; i++)
            {
                cancel_token.ThrowIfCancellationRequested();
                try
                {
                    await Delay(BaseDelay, 1.5f);
                    await Task.Delay(150);
                    ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                    await Delay(BaseDelay, 0.8f);
                    await Task.Delay(150);
                    string? copiedPcs = ClipboardHelper.GetClipboardData();
                    foreach (string c in charsToRemove)
                    {
                        copiedPcs = copiedPcs?.Replace(c, string.Empty);
                    }
                    int intCopiedPcs = int.Parse(copiedPcs);
                    if (intCopiedPcs == LastCopiedPcs)
                    {
                        FailsInARow++;
                    }
                    LastCopiedPcs = intCopiedPcs;
                    Debug.WriteLine($"Cfg pcs: {intPcs} vs Copied pcs: {intCopiedPcs}");
                    FailsInARow = 0;
                    if (intPcs == intCopiedPcs)
                    {
                        Debug.WriteLine("Matched");
                        return true;
                    }
                    else
                    {
                        ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.DOWN);
                        await Task.Delay(150);
                        await Delay(BaseDelay, 0.5f);
                    }
                    if (FailsInARow >= 3)
                    {
                        return false;
                    }

                }
                catch (Exception ex)
                {
                    if (ex is TaskCanceledException)
                    {
                        return false;
                    }
                    Debug.WriteLine($"Exception at matching pieces: {ex.Message}", ex);
                    FailsInARow++;
                    if (FailsInARow >= 3)
                    {
                        return false;
                    }
                }
            }
            return false;

        }
        internal static async Task<int?> Delay(int delay, float time_multiplier = 1.0f, int timeToleranceInMs = 10000)
        {
            await Task.Delay(100);
            var timeElapsed = new Stopwatch();
            timeElapsed.Start();
            if (CursorStatesSet)
            {
                while (!MouseHandler.KnownNormalCursorStates.Contains(MouseHandler.GetCursorState()))
                {
                    await Task.Delay((int)Math.Round(delay * 0.2f));
                    if (timeElapsed.ElapsedMilliseconds >= timeToleranceInMs)
                    {
                        MouseHandler.MouseMoveTo(new Point(Cursor.Position.X + 30, Cursor.Position.Y + 15));
                        timeElapsed.Stop();
                        break;
                    }

                }
                return 0;
            }
            await Task.Delay((int)Math.Round(delay * time_multiplier));
            return 0;
        }

        public static bool? PWHMoveTo(PWHLocationsOnScreen loc, Point offset, double threshold = 0.9)
        {
            for (int i = 0; i < 3; i++)
            {
                var point = ScreenImageHandler.SearchImageOnScreen(PWHLocationsWithImages[loc], threshold).Result;
                if (point == new Point(0, 0))
                {
                    Thread.Sleep(500);
                    continue;
                }
                point = new Point(point.X + offset.X, point.Y + offset.Y);
                MouseHandler.MouseMoveTo(point);
                Thread.Sleep(50);
                return true;
            }
            throw new Exception("Did not find the PowerHouse location on screen.");
        }

        public static bool? PWHMoveTo(PWHLocationsOnScreen loc, double threshold = 0.9, int DelayInSeconds = 500, int LoopCount = 3)
        {
            for (int i = 0; i < LoopCount; i++)
            {
                var point = ScreenImageHandler.SearchImageOnScreen(PWHLocationsWithImages[loc], threshold).Result;
                if (point == new Point(0, 0))
                {
                    Task.Delay(DelayInSeconds).Wait();
                    continue;
                }
                MouseHandler.MouseMoveTo(point);
                return true;
            }
            throw new Exception("Did not find the PowerHouse location on screen.");
        }

        public static async Task PWHClickAt(PWHLocationsOnScreen location, Point? offset = null, double threshold = 0.75, float delay_multiplier = 1.0f)
        {
            PWHMoveTo(location, offset ?? new Point(0, 0), threshold);
            await Delay(BaseDelay, delay_multiplier);
            MouseHandler.MouseClick();
        }

        public static async Task<bool> ResetExportPrompt(CancellationToken CT = default)
        {
            if (ProcessHandler.RDPConnectionProcessId == ProcessHandler.GetProcessId("mstsc") && HasOpenedExportBefore)
            {
                return true;
               
            }
            try
            {
                var pwhMovement = new PowerHouseMovement();
                await pwhMovement.TravelTo(PowerHouseMovement.CommonPwhWindows.FileExport);
                CT.ThrowIfCancellationRequested();
                await Delay(BaseDelay, 0.5f);
                TabBetween(6);
                var ips = pwhMovement.InputSimulator;
                ips.Keyboard.TextEntry('Z');
                await Delay(BaseDelay, 0.5f);
                CT.ThrowIfCancellationRequested();
                ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                await Delay(BaseDelay, 0.5f);
                ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.ESCAPE);
                await Delay(BaseDelay, 0.5f);
                HasOpenedExportBefore = true;
                CT.ThrowIfCancellationRequested();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.StackTrace);
                Debug.WriteLine("Failed to reset the export prompt.");
                return false;
            }

        }

        public static async Task<bool?> DetectCursorStates(CancellationToken CT = default)
        {
            if (ProcessHandler.RDPConnectionProcessId == ProcessHandler.GetProcessId("mstsc") && CursorStatesSet)
            {
                return true;
            }
            try
            {
                var processes = Process.GetProcessesByName("mstsc");
                if (processes.Length > 0)
                {
                    WindowHandler.WinToFocusByName(processes[0].ProcessName);
                }
                CT.ThrowIfCancellationRequested();
                MouseHandler.KnownNormalCursorStates.Clear();
                PWHMoveTo(PWHLocationsOnScreen.InquiryDropdownButton, new Point(15, 5));
                MouseHandler.MouseClick();
                await Task.Delay(750);
                PWHMoveTo(PWHLocationsOnScreen.InquiryItemSearchButton, new Point(15, 5));
                MouseHandler.MouseClick();
                await Task.Delay(750);
                CT.ThrowIfCancellationRequested();
                PWHMoveTo(PWHLocationsOnScreen.ItemSearchWindow, 0.6);
                MouseHandler.MouseClick();
                await Task.Delay(750);
                MouseHandler.KnownNormalCursorStates.Add(MouseHandler.GetCursorState());
                PWHMoveTo(PWHLocationsOnScreen.ItemSearchWindow, new Point(100, -5), 0.6);
                MouseHandler.MouseClick();
                await Task.Delay(1000);
                MouseHandler.KnownNormalCursorStates.Add(MouseHandler.GetCursorState());
                await Task.Delay(500);
                PWHMoveTo(PWHLocationsOnScreen.ItemSearchWindow, new Point(2, 20), 0.6);
                MouseHandler.MouseClick();
                await Task.Delay(1000);
                MouseHandler.KnownNormalCursorStates.Add(MouseHandler.GetCursorState());
                CT.ThrowIfCancellationRequested();
                await Task.Delay(500);
                PWHMoveTo(PWHLocationsOnScreen.GeneralWindowCloseButton, new Point(5, 2), 0.85);
                await Task.Delay(500);
                MouseHandler.KnownNormalCursorStates.Add(MouseHandler.GetCursorState());
                MouseHandler.MouseClick();
                MouseHandler.KnownNormalCursorStates.Add("65539");
                MouseHandler.KnownNormalCursorStates.Add("65541");
                MouseHandler.KnownNormalCursorStates.Add("65567");
                MouseHandler.KnownNormalCursorStates.Add("0");
                CT.ThrowIfCancellationRequested();
                ProcessHandler.RDPConnectionProcessId = ProcessHandler.GetProcessId("mstsc");
                CursorStatesSet = true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.StackTrace);
                Debug.WriteLine("Failed to set the cursor states.");
                _ = ResetProcessAndCursorStates();
                return false;
            }
            return CursorStatesSet;
        }

        public static async Task<bool> PWHMoveTo(String location)
        {
            if (IsGoodToGo)
            {
                if (!PWHRelativeControlLocations.ContainsKey(location))
                {
                    if (PWHControlLocations.ContainsKey(location))
                    {
                        if (PWHRelativeControlLocations.ContainsKey($"rl{char.ToUpper(location[0]) + location.Substring(1)}"))
                        {
                            location = $"rl{char.ToUpper(location[0]) + location.Substring(1)}";
                        }
                        else
                        {
                            throw new InvalidDataException("Location does not exist within the relative control locations.");
                        }
                    }
                    else
                    {
                        throw new InvalidDataException("Location does not exist within the control locations.");
                    }
                }
                MouseHandler.MouseMoveTo(PWHRelativeControlLocations[location]);
                await Delay(BaseDelay, 0.2f);
                return true;
            }
            else
            {
                return false;
            }
        }


        public static void TabBetween(int times, int start = 1)
        {
            if (times == 0)
                return;

            var inputSim = new InputSimulator();
            for (int i = start; i <= times; i++)
            {
                inputSim.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.TAB);
                Thread.Sleep((int)Math.Ceiling(BaseDelay * 0.35));
            }
        }

        /*public static Task<bool> FindAndOverwrite(int OldPieces, int NewPieces)
        {

        }*/

        public static async Task<bool> FindAndOverwriteDefault(Dictionary<string, string> ItemConfigurations, CancellationToken cancel_token = default)
        {
            try
            {
                if (await PowerHouseChecks.CheckPCsForDefault())
                {
                    var ips = new InputSimulator();
                    PowerHouseNavigation.TabBetween(3);
                    ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.BACK);
                    await (Delay(BaseDelay, 0.35f));
                    KeystrokeHandler.TypeText(ItemConfigurations["cases_per_pallet"]);
                    await (Delay(BaseDelay, 0.75f));
                    ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.TAB);
                    ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.BACK);
                    await (Delay(BaseDelay, 0.35f));
                    KeystrokeHandler.TypeText(ItemConfigurations["cases_per_tier"]);
                    cancel_token.ThrowIfCancellationRequested();
                    PowerHouseNavigation.TabBetween(7);
                    KeystrokeHandler.TypeText(ItemConfigurations["pallet_weight"]);
                    PowerHouseNavigation.TabBetween(2);
                    KeystrokeHandler.TypeText(ItemConfigurations["pallet_height"]);
                    PowerHouseNavigation.TabBetween(2);
                    KeystrokeHandler.TypeText(ItemConfigurations["pallet_width"]);
                    PowerHouseNavigation.TabBetween(2);
                    KeystrokeHandler.TypeText(ItemConfigurations["pallet_depth"]);
                    PowerHouseNavigation.TabBetween(4);
                    KeystrokeHandler.TypeText(ItemConfigurations["case_weight"]);
                    PowerHouseNavigation.TabBetween(2);
                    KeystrokeHandler.TypeText(ItemConfigurations["case_height"]);
                    PowerHouseNavigation.TabBetween(2);
                    KeystrokeHandler.TypeText(ItemConfigurations["case_width"]);
                    PowerHouseNavigation.TabBetween(2);
                    KeystrokeHandler.TypeText(ItemConfigurations["case_depth"]);
                    MouseHandler.MouseMoveTo(new Point(2000, 100));
                    cancel_token.ThrowIfCancellationRequested();
                    return true;
                }
                else
                {
                    throw new Exception("There was no default cfg");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Failed to overwrite config.");
                Debug.WriteLine(ex.Source);
                Debug.WriteLine(ex.StackTrace);
                return false;
            }

        }

        public static async Task<bool> FindAndOverwriteDefault(int Pieces, CancellationToken cancellationToken, bool ZeroEverything = false)
        {
            try
            {
                if (await PowerHouseChecks.CheckPCsForDefault())
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var ips = new InputSimulator();
                    ips.Keyboard.TextEntry(Pieces + "PC");
                    TabBetween(3);
                    ips.Keyboard.TextEntry("1000");
                    TabBetween(2);
                    ips.Keyboard.TextEntry(Pieces.ToString());
                    if (ZeroEverything)
                    {
                        TabBetween(6);
                        for (int i = 1; i <= 4; i++)
                        {
                            cancellationToken.ThrowIfCancellationRequested();
                            ips.Keyboard.TextEntry("0.0000");
                            Thread.Sleep((int)Math.Ceiling(BaseDelay * 0.5));
                            TabBetween(2);
                        }
                        TabBetween(2);
                        for (int i = 1; i <= 4; i++)
                        {
                            cancellationToken.ThrowIfCancellationRequested();
                            ips.Keyboard.TextEntry("0.0000");
                            Thread.Sleep((int)Math.Ceiling(BaseDelay * 0.5));
                            TabBetween(2);
                        }
                    }
                    Thread.Sleep((int)Math.Ceiling(BaseDelay * 0.5));
                    ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_S);
                    Thread.Sleep((int)Math.Ceiling(BaseDelay * 0.5));
                    await PWHClickAt(PWHLocationsOnScreen.GeneralWindowCloseButton, new Point(3, 2), 0.80);
                    Thread.Sleep((int)Math.Ceiling(BaseDelay * 0.5));
                    MouseHandler.MouseClick();
                    cancellationToken.ThrowIfCancellationRequested();
                    return true;
                }
                else
                {
                    throw new Exception("There was no default cfg");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Failed to overwrite config.");
                Debug.WriteLine(ex.Source);
                Debug.WriteLine(ex.StackTrace);
                return false;
            }

        }
        internal static async Task<bool> CreateNewConfig(Configuration configuration, bool SetDefault = false)
        {
            var ips = new InputSimulator();
            Debug.WriteLine("Creating new Config");
            var BaseDelay = 500;
            await Delay(BaseDelay);
            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.INSERT);
            await Delay(BaseDelay, 0.3f);
            ips.Keyboard.TextEntry($"{configuration.Pieces}PC");
            TabBetween(3);
            ips.Keyboard.TextEntry("1000");
            TabBetween(2);
            ips.Keyboard.TextEntry(configuration.Pieces.ToString());
            if (SetDefault)
            {
                PWHMoveTo(PWHLocationsOnScreen.ItemConfigurationWindow, new Point(132, 68), 0.75);
                await Delay(BaseDelay);
                MouseHandler.MouseClick();

            }

            await Delay(BaseDelay, 2.0f);
            ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_S);
            return true;
        }

        internal static async Task<bool> CreateNewConfig(int pcs, InputSimulator ips, bool SetDefault = false)
        {
            Debug.WriteLine("Creating new Config");
            var BaseDelay = 500;
            await Delay(BaseDelay);
            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.INSERT);
            await Delay(BaseDelay, 0.3f);
            ips.Keyboard.TextEntry($"{pcs}PC");
            ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
            TabBetween(5);
            ips.Keyboard.TextEntry(pcs.ToString());
            if (SetDefault)
            {
                PWHMoveTo(PWHLocationsOnScreen.ItemConfigurationWindow, new Point(132, 68), 0.75);
                await Delay(BaseDelay);
                MouseHandler.MouseClick();
            }
            await Delay(BaseDelay, 2.0f);
            ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_S);
            return true;
        }

        internal static async Task<bool> ExportContentWithFeedback(string FileName, PWHLocationsOnScreen PWHFolder, CancellationToken CT = default)
        {
            var ips = new InputSimulator();
            await PWHClickAt(PWHLocationsOnScreen.FileDropdownButton, new Point(5, 2));
            await Delay(BaseDelay);
            await PWHClickAt(PWHLocationsOnScreen.FileExportButton, new Point(5, 2));
            await Delay(BaseDelay);
            try
            {
                await PWHClickAt(PWHLocationsOnScreen.FileExportSaveIn, new Point(75, 5), 0.75);
                await Delay(BaseDelay);
            }
            catch (Exception)
            {
                await PWHClickAt(PWHLocationsOnScreen.FileExportSaveIn, new Point(75, 5), 0.75);
                await Delay(BaseDelay);
            }
            await PWHClickAt(PWHFolder, new Point(10, 2), 0.75);
            await Delay(BaseDelay);
            TabBetween(1);
            await Delay(BaseDelay);
            await PWHClickAt(PWHLocationsOnScreen.FileExportSaveIn, new Point(150, 185), 0.75);
            ips.Keyboard.TextEntry(FileName);
            MouseHandler.MouseMoveTo(new Point(Cursor.Position.X + 30, Cursor.Position.Y + 15));
            await Delay(BaseDelay);
            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
            await Delay(BaseDelay);
            if (await PowerHouseChecks.FileExportedSuccessfully(CT, OverwriteIfExists: true))
            {
                ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
            }
            else
            {
                throw new Exception("The handling of this case was not implemented yet.");
            }
            return true;
        }

        public async void CloneNewConfig(CancellationToken CancelToken, int pieces, bool setDefault = false)
        {
            var ips = new InputSimulator();
            await Delay(BaseDelay, 1.5f);
            PWHMoveTo(PWHLocationsOnScreen.ItemCloneIcon, new Point(5, 2));
            MouseHandler.MouseClick();
            try
            {
                PWHMoveTo(PWHLocationsOnScreen.ItemConfigurationCloneCfgWindow, 0.6);
                MouseHandler.MouseClick();
                await Delay(BaseDelay, 3.0f);
                TabBetween(2);

                ips.Keyboard.TextEntry(pieces + "PC");
                if (setDefault)
                {
                    PWHMoveTo(PWHLocationsOnScreen.ItemConfigurationCloneCfgWindow, new Point(105, 97), 0.6);
                    MouseHandler.MouseClick();
                }
                await Delay(BaseDelay, 1.0f);
                TabBetween(!setDefault ? 2 : 1);
                await Delay(BaseDelay, 1.0f);
                CancelToken.ThrowIfCancellationRequested();
                ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                await Delay(BaseDelay, 1.5f);
                var tempItem = new Item();
                var CheckPcsResult = await ComplexCheckPieces(pieces.ToString(), tempItem, CancelToken, false);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"{ex.Message} at cloning cfg");
            }
        }


        public static async Task ResetProcessAndCursorStates()
        {
            CursorStatesSet = false;
            ProcessHandler.RDPConnectionProcessId = 0;
        }
    }
}
