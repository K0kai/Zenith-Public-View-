using System.Diagnostics;
using ArcherTools_0._0._1.classes;
using ArcherTools_0._0._1.classes.tasks;
using ArcherTools_0._0._1.navigation;
using ArcherTools_0._0._1.utilities;
using InputSimulatorEx;
using static ArcherTools_0._0._1.controllers.MouseHandler;
using static ArcherTools_0._0._1.enums.ReturnCodeEnum;
using static ArcherTools_0._0._1.navigation.powerhouse.PowerHouseNavigation;


namespace ArcherTools_0._0._1.methods.powerhouse
{
    internal class Waving : CancellableTask
    {
        public Waving() : base()
        {
            TaskManager.AddToList(this);
        }

        public List<string> CycledItemCodes { get; set; } = new();

        [STAThread]
        public async Task<ReturnCode> ManualAdjustmentOfToPickItems(List<Item> OrderItems, string? Owner = null)
        {
            try
            {
                if (OrderItems.Count <= 0)
                {
                    Debug.WriteLine("Empty order items.");
                    return ReturnCode.UnknownError;
                }
                var IPS = new InputSimulator();
                var CancellationToken = this.CancellationToken;
                bool UseCycledItemList = false;

                await DetectCursorStates();
                CancellationToken.ThrowIfCancellationRequested();

                var processes = Process.GetProcessesByName("mstsc");
                if (processes.Length > 0)
                {
                    WindowHandler.WinToFocusByName(processes[0].ProcessName);
                }
                else
                {
                    MessageBox.Show("RDP not found.", ReturnCode.PowerHouseNotRunning.ToString(), MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                    return ReturnCode.PowerHouseNotRunning;
                }

                try
                {
                    PWHMoveTo(PWHLocationsOnScreen.OrderLinesHeader, new Point(5, 2), 0.85);
                }
                catch (Exception)
                {
                    MessageBox.Show("Order lines window not found.", ReturnCode.WindowNotFound.ToString(), MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                    return ReturnCode.WindowNotFound;
                }
                await Delay(BaseDelay);
                MouseClick();
                foreach (var Item in OrderItems)
                {
                    if (string.IsNullOrEmpty(Item.ItemCode))
                    {
                        continue;
                    }
                    if (UseCycledItemList)
                        if (!CycledItemCodes.Contains(Item.ItemCode.Trim()))
                            continue;
                    await PWHClickAt(PWHLocationsOnScreen.OrderLinesHeader, new Point(100, 50), 0.85);
                    string? CopiedString = null;

                    bool IsItemCorrect = false;
                    var result1 = false;
                    var result2 = false;
                    var BreakThreshold = 0;
                    while (!IsItemCorrect && BreakThreshold < 2)
                    {
                        result1 = await FindItemByCode(Item, 200, () =>
                    IPS.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.DOWN), CancellationToken, this);
                        if (!result1)
                        {
                            Debug.WriteLine("Trying to go up");
                            result2 = result1 ? true : await FindItemByCode(Item, 200, () =>
                        IPS.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.UP), CancellationToken, this);
                        }
                        await Task.Delay(500);
                        for (int i = 0; i <= 3; i++)
                        {
                            IPS.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                            await Task.Delay(75);
                        }
                        await Task.Delay(250);
                        await Delay(BaseDelay, 0.5f);
                        CopiedString = ClipboardHelper.GetClipboardData();
                        Debug.WriteLine(CopiedString.Trim() + " = " + Item.ItemCode.Trim());
                        IsItemCorrect = Item.ItemCode.Trim().Equals(CopiedString.Trim(), StringComparison.OrdinalIgnoreCase);
                        Debug.WriteLine(IsItemCorrect);
                        if (!IsItemCorrect)
                        {
                            result1 = false;
                            result2 = false;
                            BreakThreshold++;
                            if (BreakThreshold >= 2 && !UseCycledItemList)
                                UseCycledItemList = true; // Probably means that it has cycled through the entire list and found nothing, we have enough item codes.                            
                        }
                    }

                    if ((result1 || result2) && IsItemCorrect)
                    {
                        TabBetween(5);
                        IPS.Keyboard.TextEntry(Item.ItemPieces.ToString());
                    }
                }

            }
            catch (Exception Ex)
            {
                if (Ex is TaskCanceledException)
                {
                    Debug.WriteLine("Waving task cancelled.");
                }
            }

            return ReturnCode.Success;
        }
    }
}
