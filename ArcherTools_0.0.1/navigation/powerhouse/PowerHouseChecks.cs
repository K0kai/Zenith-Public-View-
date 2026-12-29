using System.Diagnostics;
using ArcherTools_0._0._1.controllers;
using ArcherTools_0._0._1.utilities;
using ArcherTools_0._0._1.utilities.handlers;
using InputSimulatorEx;
using static ArcherTools_0._0._1.DirectoryControl;

namespace ArcherTools_0._0._1.navigation.powerhouse
{
    class PowerHouseChecks
    {
        private static int BaseDelay = PowerHouseNavigation.BaseDelay;

        public static async Task<bool> TryFindDefaultOnScreen()
        {
            Point mouseto = Point.Empty;
            for (int i = 0; i < 8; i++)
            {
                mouseto = await ScreenImageHandler.SearchImageOnScreen(ImgDirectoryLocation + "\\find\\defaultcfg.png", 0.99);
                await (Delay(BaseDelay));
                if (mouseto != new Point(0, 0) && mouseto != Point.Empty)
                {
                    return true;
                }
            }

            return false;
        }

        public static async Task<bool> CheckDefaultRequired(CancellationToken CT = default)
        {
            /*
              ---------------------------
Error
---------------------------
You have to choose one Configuration as a Default
---------------------------
OK   
---------------------------
*/
            ClipboardHelper.ClearClipboardData();
            var ips = new InputSimulator();
            for (int i = 0; i < 5; i++)
            {
                ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                if (ClipboardHelper.GetClipboardData().Contains("You have to choose one Configuration as a Default"))
                {
                    return true;
                }
                await Delay(100);
            }
            return false;

        }
        public static async Task<bool> CheckPCsForDefault(CancellationToken CT = default, bool EndEarly = false)
        {
            ClipboardHelper.ClearClipboardData();
            var FailsInARow = 0;
            InputSimulator ips = new InputSimulator();
            await Delay(BaseDelay, 3.0f);
            string? LastCopiedItem = string.Empty;
            var repeats = 0;
            for (int i = 0; i < 45; i++)
            {

                await Delay(BaseDelay);
                ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.UP);
                await Delay(BaseDelay);
                ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                await Delay(BaseDelay);
                var ThisItem = ClipboardHelper.GetClipboardData();
                if (ThisItem == LastCopiedItem)
                    repeats++;
                LastCopiedItem = ThisItem;
                if (repeats >= 5)
                    break;
                CT.ThrowIfCancellationRequested();
            }
            repeats = 0;
            LastCopiedItem = string.Empty;
            for (int i = 0; i < 70; i++)
            {
                CT.ThrowIfCancellationRequested();
                Point mouseto = await ScreenImageHandler.SearchImageOnScreen(ImgDirectoryLocation + "\\find\\defaultcfg.png", 0.99);
                if (mouseto == new Point(0, 0))
                {
                    await Task.Delay(400);
                    await Delay(BaseDelay, 1.0f);
                    ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.DOWN);
                    await Task.Delay(150);
                    await Delay(BaseDelay, 1.0f);
                    Debug.WriteLine("Nothing");
                    FailsInARow++;
                }
                else
                {
                    Debug.WriteLine("Found the default config");
                    return true;
                }
                if (EndEarly)
                {
                    if (FailsInARow >= 15)
                    {
                        return false;
                    }
                }
                await Delay(BaseDelay);
                ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                await Delay(BaseDelay);
                var ThisItem = ClipboardHelper.GetClipboardData();
                if (ThisItem == LastCopiedItem)
                    repeats++;
                LastCopiedItem = ThisItem;
                if (repeats >= 5)
                    break;
                CT.ThrowIfCancellationRequested();
            }

            return false;
        }

        public static async Task<Dictionary<string, bool>> CheckIfPcsIsDefault(string pcs, CancellationToken cancel_token = default)
        {
            await Delay(BaseDelay, 2.2f);
            Dictionary<string, bool> Results = new()
            {
                { "pieces_exist" , false},
                { "is_default", false }
            };
            InputSimulator ips = new InputSimulator();
            Debug.WriteLine(pcs);
            var charsToRemove = new string[] { "P", "C", "S", "p", "c", "s" };
            foreach (string c in charsToRemove)
            {
                pcs = pcs.Replace(c, string.Empty);
            }
            int intPcs = 0;
            int.TryParse(pcs, out intPcs);
            var FailsInARow = 0;
            for (int i = 0; i < 7; i++)
            {
                ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.UP);
                await Delay(BaseDelay, 0.2f);

            }
            for (int i = 0; i < 7; i++)
            {
                cancel_token.ThrowIfCancellationRequested();
                try
                {
                    ClipboardHelper.ClearClipboardData();
                    await Task.Delay(1000);
                    string copiedPcs = string.Empty;
                    for (int y = 0; y < 5; y++)
                    {
                        ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                        copiedPcs = ClipboardHelper.GetClipboardData();
                        await Task.Delay(500);
                    }
                    foreach (string c in charsToRemove)
                    {
                        copiedPcs = copiedPcs.Replace(c, string.Empty);
                    }
                    int intCopiedPcs = int.Parse(copiedPcs);
                    Debug.WriteLine($"Cfg pcs: {intPcs} vs Copied pcs: {intCopiedPcs}");
                    FailsInARow = 0;
                    if (intPcs == intCopiedPcs)
                    {
                        Debug.WriteLine("Matched");
                        Results["pieces_exist"] = true;
                        if (await TryFindDefaultOnScreen())
                        {
                            Results["is_default"] = true;
                        }
                        return Results;
                    }
                    else
                    {
                        ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.DOWN);
                        await Task.Delay(500);
                        await Delay(BaseDelay, 0.5f);

                    }

                }
                catch (Exception ex)
                {
                    if (ex is TaskCanceledException)
                    {
                        return Results;
                    }
                    Debug.WriteLine($"Exception at matching pieces: {ex.Message}", ex);
                    FailsInARow++;
                    if (FailsInARow >= 3)
                    {
                        return Results;
                    }
                }
            }
            return Results;
        }

        internal static async Task<bool> ItemClonedSuccess(CancellationToken CT)
        {
            /*---------------------------
Message
---------------------------
The Item CFG Code was successfully created.
---------------------------
OK   
---------------------------
*/
            ClipboardHelper.ClearClipboardData();
            var ips = new InputSimulator();
            for (int i = 0; i < 5; i++)
            {
                ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                if (ClipboardHelper.GetClipboardData()?.Contains("The Item CFG Code was successfully created.") ?? false)
                {
                    return true;
                }
                await Delay(100);
            }
            return false;

        }

        public static async Task<bool> InvalidContentError(CancellationToken CT)
        {
            /*---------------------------
Error
---------------------------
Invalid Content.
---------------------------
OK   
---------------------------
*/
            ClipboardHelper.ClearClipboardData();
            var ips = new InputSimulator();
            for (int i = 0; i < 5; i++)
            {
                ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                if (ClipboardHelper.GetClipboardData()?.Contains("Invalid Content.") ?? false)
                {
                    return true;
                }
                await Task.Delay(250, CT);
                await Delay(100);
            }
            return false;

        }

        internal static async Task<bool> CFGCodeExists(CancellationToken CT)
        {
            /*           
            ---------------------------
Error
---------------------------
This CFG Code exists.
---------------------------
OK   
---------------------------
*/
            ClipboardHelper.ClearClipboardData();
            var ips = new InputSimulator();
            for (int i = 0; i < 5; i++)
            {
                ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                if (ClipboardHelper.GetClipboardData()?.Contains("This CFG Code exists.") ?? false)
                {
                    return true;
                }
                await Delay(100);
            }
            return false;
        }

        public static async Task<bool> NoDefaultConfigError(CancellationToken CT, int initialDelay = 2000)
        {
            /*---------------------------
Error
---------------------------
You have to choose one Configuration as a Default
---------------------------
OK   
---------------------------
*/
            await Task.Delay(initialDelay);
            ClipboardHelper.ClearClipboardData();
            var ips = new InputSimulator();
            for (int i = 0; i < 5; i++)
            {
                ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                if (ClipboardHelper.GetClipboardData()?.Contains("You have to choose one Configuration as a Default") ?? false)
                {
                    return true;
                }
                await Delay(100);
            }
            return false;
        }
        public static async Task<bool> CheckForCloneSuccess(CancellationToken CT)
        {
            /*---------------------------
Message
---------------------------
The Item CFG Code was successfully created.
---------------------------
OK   
---------------------------
*/
            ClipboardHelper.ClearClipboardData();
            var ips = new InputSimulator();
            for (int i = 0; i < 10; i++)
            {
                ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                if (ClipboardHelper.GetClipboardData()?.Contains("The Item CFG Code was successfully created.") ?? false)
                {
                    return true;
                }
                await Delay(100);
            }
            return false;

        }

        internal static async Task<bool> CheckForDuplicateCfg(CancellationToken CT)
        {
            /*---------------------------
            Error
            -------------------------- -
Violation of PRIMARY KEY constraint 'item_configuration_00'.Cannot insert duplicate key in object 'dbxx.item_configuration'.The duplicate key value is (WFW7727416 - SS B0001 3X, 22PC, BYD).

No changes made to database.

INSERT INTO dbxx.item_configuration(owner_id, item_id, cfg_code, cases_per_pallet, cases_per_tier, pieces_per_case, pieces_per_inner, usr_pallet_weight, usr_pallet_height, usr_pallet_width, usr_pallet_depth, usr_case_weight, usr_case_height, usr_case_width, usr_case_depth, usr_piece_weight, usr_piece_height, usr_piece_width, usr_piece_depth, uom_pallet_weight, uom_pallet_height, uom_pallet_width, uom_pallet_depth, uom_case_weight, uom_case_height, uom_case_width, uom_case_depth, uom_piece_weight, uom_piece_height, uom_piece_width, uom_piece_depth, standard_cfg, cubiscanned_flag, usr_inner_weight, usr_inner_height, usr_inner_width, usr_inner_depth, uom_inner_weight, uom_inner_height, uom_inner_width, uom_inner_depth) VALUES('BYD', 'WFW7727416-SS B0001 3X', '22PC', 1, 1, 22, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'LB', 'IN', 'IN', 'IN', 'LB', 'IN', 'IN', 'IN', 'LB', 'IN', 'IN', 'IN', 'N', 'N', 0, 0, 0, 0, 'LB', 'IN', 'IN', 'IN')
-------------------------- -
OK
-------------------------- -*/
            //Template above

            ClipboardHelper.ClearClipboardData();
            var ips = new InputSimulator();
            for (int i = 0; i < 10; i++)
            {
                ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                if (ClipboardHelper.GetClipboardData()?.Contains("Violation of PRIMARY KEY constraint") ?? false)
                {
                    return true;
                }
                await Delay(100);
            }

            return false;
        }
        internal static async Task<bool> FileExportedSuccessfully(CancellationToken CT, bool OverwriteIfExists = false)
        {
            var ips = new InputSimulator();
            for (int i = 0; i < 7; i++)
            {
                ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                var copied_value = ClipboardHelper.GetClipboardData();
                if (copied_value?.Contains("Data exported to file", StringComparison.OrdinalIgnoreCase) ?? false)
                {
                    return true;
                }
                else if (copied_value?.Contains("The selected file exists. Do you want overwrite it?", StringComparison.OrdinalIgnoreCase) ?? false)
                {
                    if (OverwriteIfExists)
                    {
                        PowerHouseNavigation.TabBetween(1);
                        ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                        await Delay(BaseDelay);
                        return true;
                    }
                    else
                    {
                        ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                        return false;
                    }
                }
                await Task.Delay(1000);
            }
            return false;
        }

        internal static async Task<bool> SaveYourChangesError(CancellationToken CT)
        {
            /*---------------------------
Message
---------------------------
Please save your changes first.
---------------------------
OK   
---------------------------
*/
            ClipboardHelper.ClearClipboardData();
            var ips = new InputSimulator();
            for (int i = 0; i < 5; i++)
            {
                ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                if (ClipboardHelper.GetClipboardData()?.Contains("Please save your changes first.") ?? false)
                {
                    return true;
                }
                await Delay(100);
            }
            return false;
        }

        public static void EnsureUnstuckKeys()
        {
            InputSimulator ips = new InputSimulator();
            ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.END);
            Thread.Sleep(200);
            ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.CONTROL);
            Thread.Sleep(200);
            ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.SHIFT);
            Thread.Sleep(200);
            ips.Keyboard.KeyUp(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
        }

        private static async Task<int?> Delay(int delay, float time_multiplier = 1.0f)
        {
            await Task.Delay(100);
            var timeElapsed = new Stopwatch();
            timeElapsed.Start();
            try
            {
                if (PowerHouseNavigation.CursorStatesSet)
                {
                    while (!MouseHandler.KnownNormalCursorStates.Contains(MouseHandler.GetCursorState()))
                    {
                        await Task.Delay((int)Math.Round(delay * 0.2f));
                        if (timeElapsed.ElapsedMilliseconds >= 30000)
                        {
                            MouseHandler.MouseMoveTo(new Point(Cursor.Position.X + 30, Cursor.Position.Y + 15));
                        }
                    }
                    return 0;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Exception caught in Delay method: {ex}");
            }
            await Task.Delay((int)Math.Round(delay * time_multiplier));
            return 0;
        }
    }
}
