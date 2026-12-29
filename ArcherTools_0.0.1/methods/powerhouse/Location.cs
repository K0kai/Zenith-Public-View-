using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using ArcherTools_0._0._1.classes.tasks;
using ArcherTools_0._0._1.enums;
using ArcherTools_0._0._1.navigation;
using ArcherTools_0._0._1.navigation.powerhouse;
using ArcherTools_0._0._1.utilities;
using InputSimulatorEx.Native;
using static ArcherTools_0._0._1.methods.powerhouse.Waves;
using static ArcherTools_0._0._1.navigation.powerhouse.PowerHouseNavigation;

namespace ArcherTools_0._0._1.methods.powerhouse
{
    public class Location : CancellableTask, IPwhMethod
    {

        public Location() : base()
        {
            TaskManager.AddToList(this);
        }

        public class LocationCreationResult
        {
            public ReturnCodeEnum.ReturnCode ReturnCode { get; set; }
            public DataTable? BadLocationTable { get; set; }
            public Exception? ThrownException { get; set; }


        }

        

        public async Task<LocationCreationResult> CreateLocations(DataTable LocationsTable)
        {
            var CancelToken = CancellationToken;
            var PwhNavigator = new PowerHouseMovement();
            var ips = PwhNavigator.InputSimulator;
            var CreationResult = new LocationCreationResult()            
            {
                ReturnCode = ReturnCodeEnum.ReturnCode.Success
            };
            var BadLocationsTable = LocationsTable.Clone();

            // ---------- BEGIN LOCAL FUNCTIONS ---------- //

            Dictionary<string, string> DecideLocationParameters(string LocationId)
            {
                var LocationResults = new Dictionary<string, string>()
                {
                    { "Aisle", "" },
                    { "Bay", "" },
                    { "Level", "" },
                    { "Slot", "" },
                    { "ScanCode", "" },
                    { "SortCode", "" }
                };

                if (LocationId.Contains("-"))
                {
                    var SplitLocationId = LocationId.Split('-', StringSplitOptions.RemoveEmptyEntries);

                    if (SplitLocationId.Length == 4)
                    {
                        LocationResults["Aisle"] = SplitLocationId[0];
                        LocationResults["Bay"] = SplitLocationId[1];
                        LocationResults["Level"] = SplitLocationId[2];
                        LocationResults["Slot"] = SplitLocationId[3];
                        LocationResults["ScanCode"] = LocationId.Replace("-", "");
                        LocationResults["SortCode"] = LocationId.Replace("-", "");
                    }
                }

                return LocationResults;
            }

            async Task CloneLocation(string LocationId)
            {
                await PwhNavigator.TravelTo(PowerHouseMovement.CommonPwhWindows.LocationSearch, new Point(150, 30), 0.85);
                CancelToken.ThrowIfCancellationRequested();
                TabBetween(2);
                ips.Keyboard.TextEntry(LocationId);
                await Delay(BaseDelay, 1.5f);
                ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);

                await Delay(BaseDelay, 1.5f);
                await Task.Delay(2000,CancelToken);
                var itMtnClickRes = await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.UpperTab, "Icon_ItemMaitenance", new Point(5, 2));

                if (!itMtnClickRes)
                {
                    var GetLocationRow = LocationsTable.Rows.Find(LocationId);
                    BadLocationsTable.ImportRow(GetLocationRow);
                    return;
                }

                var cloneItClickRes = await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.UpperTab, "Icon_CloneItem", new Point(5,2));

                if (!cloneItClickRes)
                {
                    var GetLocationRow = LocationsTable.Rows.Find(LocationId);
                    BadLocationsTable.ImportRow(GetLocationRow);
                    return;
                }
                var LocationParameters = DecideLocationParameters(LocationId);
                TabBetween(1);
                ips.Keyboard.TextEntry(LocationId);
                TabBetween(1);
                ips.Keyboard.TextEntry(LocationParameters["ScanCode"]);
                TabBetween(1);
                ips.Keyboard.TextEntry(LocationParameters["SortCode"]);
                TabBetween(4);
                ips.Keyboard.TextEntry(LocationParameters["Aisle"]);
                TabBetween(1);
                ips.Keyboard.TextEntry(LocationParameters["Bay"]);
                TabBetween(1);
                ips.Keyboard.TextEntry(LocationParameters["Level"]);
                TabBetween(1);
                ips.Keyboard.TextEntry(LocationParameters["Slot"]);
                TabBetween(1);
                await Delay(BaseDelay, 1.5f);
                CancelToken.ThrowIfCancellationRequested();
                ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                await Delay(BaseDelay, 1.25f);
                await Task.Delay(1200, CancelToken);

                var locationMtnClickRes = await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "LocationMaintenance_Header", new Point(50, 10), 0.85);
                if (locationMtnClickRes)
                    await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "General_WindowCloseBtn", new Point(5, 2), 0.85);


            }

            // ---------- END LOCAL FUNCTIONS ---------- //

            try
            {
                await Task.Delay(3000);

                await PreInitAsync(CancelToken);

                foreach (DataRow row in LocationsTable.Rows)
                {
                    await CloneLocation(row["Location"].ToString());
                    await Task.Delay(1000);
                    await Delay(BaseDelay, 1.25f);
                }


                return CreationResult;
            }
            catch (Exception ex)
            {
                CreationResult.ThrownException = ex;
                CreationResult.ReturnCode = ReturnCodeEnum.ReturnCode.ExceptionThrown;
                CompleteTask();
                return CreationResult;
            }
            
        }

        public async Task<ReturnCodeEnum.ReturnCode> DeleteItemsFromLocations(string Location, string Owner)
        {
            var CancelToken = CancellationToken;
            var PwhNavigator = new PowerHouseMovement();
            var ips = PwhNavigator.InputSimulator;
            ClipboardHelper.ClearClipboardData();

            async Task CopySelection()
            {
                for (int i = 0; i < 3; i++)
                {
                    ips.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.VK_C);
                    await Delay(500, 0.5f);
                }
            }

            try
            {

                await Task.Delay(3000, CancelToken);

                await PreInitAsync(CancelToken);

                await PwhNavigator.TravelTo(PowerHouseMovement.CommonPwhWindows.AdjustInventorySearch, new Point(150, 50));

                var HeaderClickRes = await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "AdjustInventory_Header", new Point(150, 50));

                TabBetween(1);
                ips.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.HOME);

                TabBetween(1);

                ips.Keyboard.TextEntry(Location);

                await Task.Delay(1000);

                TabBetween(4);

                ips.Keyboard.TextEntry(Owner);

                await Task.Delay(1000);

                ips.Keyboard.KeyPress(VirtualKeyCode.RETURN);

                await Delay(BaseDelay);

                TabBetween(1);

                await CopySelection();

                var CopiedLocation = ClipboardHelper.GetClipboardData()?.Trim();

                TabBetween(3);

                await CopySelection();

                var CopiedOwner = ClipboardHelper.GetClipboardData()?.Trim();

                CancelToken.ThrowIfCancellationRequested();

                if (!string.IsNullOrEmpty(CopiedLocation) && !string.IsNullOrEmpty(CopiedOwner) && CopiedLocation == Location && CopiedOwner == Owner)
                {
                    var InvalidContentErrorCount = 0;
                    for (int i = 0; i < 999; i++)
                    {
                        if (InvalidContentErrorCount > 5)
                        {
                            break;
                        }
                        ips.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.HOME);
                        await Delay(BaseDelay, 0.25f);
                        for (int j = 0; j < i; j++)
                        {
                            ips.Keyboard.KeyPress(VirtualKeyCode.DOWN);
                            await Delay(BaseDelay, 0.25f);
                            await Task.Delay(75, CancelToken);
                            CancelToken.ThrowIfCancellationRequested();
                        }
                        CancelToken.ThrowIfCancellationRequested();
                        await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.UpperTab, "Icon_AdjustInventory", new Point(5, 2));

                        var ErrorCheck = await PowerHouseChecks.InvalidContentError(CancelToken);
                        if (ErrorCheck)
                        {
                            ips.Keyboard.KeyPress(VirtualKeyCode.RETURN);
                            await Delay(BaseDelay, 0.5f);
                            InvalidContentErrorCount++;
                            continue;
                        }
                        await Delay(BaseDelay, 0.25f);
                        await Task.Delay(1500, CancelToken);

                        await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.UpperTab, "Icon_InventoryLock", new Point(5, 2));

                        await Delay(BaseDelay, 2.0f);
                        await Task.Delay(2000, CancelToken);

                        CancelToken.ThrowIfCancellationRequested();
                        ips.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.DELETE);
                        await Delay(BaseDelay, 2.0f);
                        CancelToken.ThrowIfCancellationRequested();
                        ips.Keyboard.KeyPress(VirtualKeyCode.RETURN);

                        await Task.Delay(1250, CancelToken);
                        await Delay(BaseDelay, 1.5f);

                        if (await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "AdjustInventory_Header", new Point(50, 10)))
                            await PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "General_WindowCloseBtn", new Point(5, 2), 0.85);
                        InvalidContentErrorCount = InvalidContentErrorCount > 0 ? InvalidContentErrorCount - 1 : 0;
                    }
                }
                CompleteTask();
                return ReturnCodeEnum.ReturnCode.Success;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"{ex.StackTrace} during location removals");
                CompleteTask();
                return ReturnCodeEnum.ReturnCode.ExceptionThrown;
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
                Debug.WriteLine($"{ex.Message} at Waving task.");
            }
        }
    }
}
