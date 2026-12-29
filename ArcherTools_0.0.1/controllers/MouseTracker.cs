using System.Diagnostics;
using ArcherTools_0._0._1.forms;
using InputSimulatorEx;

namespace ArcherTools_0._0._1.controllers
{

    internal class MouseTracker
    {

        public async Task<Point> TrackMouse(CancellationTokenSource CTS, CancellationToken cancellationToken)
        {
            _ = CheckForEnd(CTS, cancellationToken);
            while (!cancellationToken.IsCancellationRequested)
            {

                Point currentPosition = Cursor.Position;
                if (MouseTrackLabel.instance != null)
                {
                    MouseTrackLabel.instance.UpdateAsync(currentPosition);
                }

                await Task.Delay(50);
            }
            MouseTrackLabel.instance?.Dispose();
            return Point.Empty;
        }

        private static async Task CheckForEnd(CancellationTokenSource CTS, CancellationToken cancel_token = default)
        {
            var ips = new InputSimulator();
            while (!cancel_token.IsCancellationRequested)
            {
                cancel_token.ThrowIfCancellationRequested();
                if (ips.InputDeviceState.IsHardwareKeyDown(InputSimulatorEx.Native.VirtualKeyCode.END))
                {
                    Debug.WriteLine("Cancellation requested for this mouse tracking session.");
                    CTS.Cancel();
                    return;
                }
                await Task.Delay(25);

            }
        }
    }
}







