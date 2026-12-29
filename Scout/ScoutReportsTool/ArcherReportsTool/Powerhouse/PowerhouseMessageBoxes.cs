using InputSimulatorEx;
using Scout.Shared.Helpers;
using static Scout.Shared.Powerhouse.PowerHouseMovement;

namespace Scout.Powerhouse
{
    public static class PowerhouseMessageBoxes
    {
        internal static async Task<bool> FileExportedSuccessfully(CancellationToken CT, bool OverwriteIfExists = false)
        {
            ClipboardHelper.ClearClipboardData();
            var ips = new InputSimulator();
            for (int i = 0; i < 7; i++)
            {
                while (ClipboardHelper.GetClipboardData()?.Trim() == string.Empty)
                {
                    ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_C);
                    await Task.Delay(100);
                }
                var copied_value = ClipboardHelper.GetClipboardData()?.Trim();
                if (copied_value?.Contains("Data exported to file", StringComparison.OrdinalIgnoreCase) ?? false)
                {
                    return true;
                }
                else if (copied_value?.Contains("The selected file exists. Do you want overwrite it?", StringComparison.OrdinalIgnoreCase) ?? false)
                {
                    if (OverwriteIfExists)
                    {
                        TabBetween(1);
                        ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                        await Delay(500);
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
    }
}
