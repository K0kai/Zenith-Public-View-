using System.Collections;
using System.Diagnostics;
using System.Resources;
using ArcherTools_0._0._1.controllers;
using ArcherTools_0._0._1.Properties.powerhouse.errors;
using ArcherTools_0._0._1.Properties.powerhouse.upper_tab;
using ArcherTools_0._0._1.Properties.powerhouse.windows;
using ArcherTools_0._0._1.utilities.handlers;
using InputSimulatorEx;

namespace ArcherTools_0._0._1.navigation.powerhouse
{
    public class PowerHouseMovement
    {
        public static int RDPConnectionProcessId = 0;
        public enum PwhImageCategory
        {
            UpperTab,
            Errors,
            Windows
        }

        public enum CommonPwhWindows
        {
            ItemSearch,
            AdjustInventorySearch,
            LocationSearch,
            HistorySearch,
            ReceiptSearch,
            FileExport,
        }

        public static Dictionary<string, Bitmap> PwhImageCollection = new()
        {

        };
        public static bool PwhResourcesInitialized { get; private set; } = false;
        /// <summary>
        /// Multiplier for the speed of mouse movements in PowerHouse.
        /// </summary>
        ///  <remarks>
        ///  Affects delay times as well.
        ///  </remarks>
        public double SpeedMultiplier { get; set; } = 1.0;
        public InputSimulator InputSimulator { get; set; } = new InputSimulator();
        /// <summary>
        /// If set to true, the mouse will instantly move to the specified point without any delay.
        /// </summary>
        public bool SnapToPoint { get; set; } = true;
        internal static bool CursorStatesSet { get; set; } = false;

        internal static bool HasOpenedExportBefore = false;


        public PowerHouseMovement(double speedMultiplier = 1.0, bool snapToPoint = true)
        {
            SpeedMultiplier = speedMultiplier;
            SnapToPoint = snapToPoint;
        }
        public PowerHouseMovement() { }

        /// <summary>
        /// Initializes the PowerHouse resources if they have not been initialized yet.
        /// </summary>
        public static void InitializeResources()
        {
            PwhImageCollection.Clear();
            AddResourcesToDict(PwhUpperTabBtnsResources.ResourceManager, PwhImageCollection, $"{PwhImageCategory.UpperTab}-");
            //AddResourcesToDict(PwhErrorsResources.ResourceManager, PwhImageCollection, $"{PwhImageCategory.Errors}-");
            AddResourcesToDict(PwhWindowsResources.ResourceManager, PwhImageCollection, $"{PwhImageCategory.Windows}-");
            PwhResourcesInitialized = true;
        }

        public static void TabBetween(int times, int start = 1)
        {
            if (times == 0)
                return;

            var inputSim = new InputSimulator();
            for (int i = start; i <= times; i++)
            {
                inputSim.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.TAB);
                Thread.Sleep((int)Math.Ceiling(500 * 0.35));
            }
        }

        /// <summary>
        /// Adds resources from the specified ResourceManager to the provided dictionary.
        /// </summary>
        /// <param name="rm"></param>
        /// <param name="dict"></param>
        /// <param name="prefix"></param>
        private static void AddResourcesToDict(ResourceManager rm, Dictionary<string, Bitmap> dict, string prefix = "")
        {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            foreach (DictionaryEntry entry in rm.GetResourceSet(System.Globalization.CultureInfo.InvariantCulture, true, true))
            {
                if (entry.Value is Bitmap bmp)
                    dict[prefix + entry.Key] = bmp;
            }
#pragma warning restore CS8602 // Dereference of a possibly null reference.
        }
        /// <summary>
        /// Clicks at the specified image resource in the PowerHouse UI.
        /// </summary>
        /// <param name="category"></param>
        /// <param name="imageResource"></param>
        /// <param name="offset"></param>
        /// <param name="threshold"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> PWHClickAt(PwhImageCategory category, string imageResource, Point? offset = null, double threshold = 0.9)
        {
            var trueOffset = offset ?? new Point(0, 0);
            var moveResult = await PWHMoveTo(category, imageResource, trueOffset, threshold);
            if (!moveResult)
                return false;
            MouseHandler.MouseClick();
            await Task.Delay(200);
            return true;
        }

        /// <summary>
        /// Moves the mouse at the specified image resource in the PowerHouse UI.
        /// </summary>
        /// <param name="category"></param>
        /// <param name="imageResource"></param>
        /// <param name="offset"></param>
        /// <param name="threshold"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> PWHMoveTo(PwhImageCategory category, string imageResource, Point? offset = null, double threshold = 0.9)
        {
            var trueOffset = offset ?? new Point(0, 0);
            var dictionaryImage = PwhImageCollection[$"{category}-{imageResource}"];
            var point = await ScreenImageHandler.SearchImageOnScreen(dictionaryImage, threshold);
            if (point == new Point(0, 0))
            {
                return false;
            }
            point = new Point(point.X + trueOffset.X, point.Y + trueOffset.Y);
            MouseHandler.MouseMoveTo(point);
            await Task.Delay(100);
            return true;
        }
        /// <summary>
        /// Moves the mouse at the specified image resource in the PowerHouse UI asynchronously.
        /// </summary>
        /// <param name="category"></param>
        /// <param name="imageResource"></param>
        /// <param name="offset"></param>
        /// <param name="threshold"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> PWHMoveToAsync(PwhImageCategory category, string imageResource, Point offset, double threshold = 0.9)
        {
            for (int i = 0; i < 3; i++)
            {
                var point = ScreenImageHandler.SearchImageOnScreen(PwhImageCollection[$"{category}-{imageResource}"], threshold).Result;
                if (point == new Point(0, 0))
                {
                    await Task.Delay(1000);
                    continue;
                }
                point = new Point(point.X + offset.X, point.Y + offset.Y);
                MouseHandler.MouseMoveTo(point);
                Thread.Sleep(50);
                return true;
            }
            throw new Exception("Did not find the PowerHouse location on screen.");
        }

        public async Task<bool?> DetectCursorStates(CancellationToken CT = default)
        {
            if (RDPConnectionProcessId == ProcessHandler.GetProcessId("mstsc") && CursorStatesSet)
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
                await TravelTo(CommonPwhWindows.ItemSearch, threshold: 0.6);
                MouseHandler.MouseClick();
                await Task.Delay(750);
                MouseHandler.KnownNormalCursorStates.Add(MouseHandler.GetCursorState());
                await PWHMoveTo(PwhImageCategory.Windows, "ItemSearch_MainWindow", new Point(100, -5), 0.6);
                MouseHandler.MouseClick();
                await Task.Delay(1000);
                MouseHandler.KnownNormalCursorStates.Add(MouseHandler.GetCursorState());
                await Task.Delay(500);
                await PWHMoveTo(PwhImageCategory.Windows, "ItemSearch_MainWindow", new Point(2, 20), 0.6);
                MouseHandler.MouseClick();
                await Task.Delay(1000);
                MouseHandler.KnownNormalCursorStates.Add(MouseHandler.GetCursorState());
                CT.ThrowIfCancellationRequested();
                await Task.Delay(500);
                await PWHMoveTo(PwhImageCategory.Windows, "General_WindowCloseBtn", new Point(5, 2), 0.85);
                await Task.Delay(500);
                MouseHandler.KnownNormalCursorStates.Add(MouseHandler.GetCursorState());
                MouseHandler.MouseClick();
                MouseHandler.KnownNormalCursorStates.Add("65539");
                MouseHandler.KnownNormalCursorStates.Add("65541");
                MouseHandler.KnownNormalCursorStates.Add("65567");
                MouseHandler.KnownNormalCursorStates.Add("0");
                CT.ThrowIfCancellationRequested();
                RDPConnectionProcessId = ProcessHandler.GetProcessId("mstsc");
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

        public static async Task ResetProcessAndCursorStates()
        {
            CursorStatesSet = false;
            RDPConnectionProcessId = 0;
        }

        /// <summary>
        /// Travels all the way to the specified common PowerHouse window.  
        /// </summary>
        /// <param name="commonWindow"></param>
        /// <param name="offset"></param>
        /// <param name="threshold"></param>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public async Task TravelTo(CommonPwhWindows commonWindow, Point? offset = null, double threshold = 0.9)
        {
            var ips = new InputSimulator();
            if (!PwhResourcesInitialized)
            {
                InitializeResources();
            }
            Action delayMethod = CursorStatesSet ? async () => { await Delay(500, 1.0f); } : async () => { await Task.Delay(500); };
            switch (commonWindow)
            {
                case CommonPwhWindows.ItemSearch:
                    var res = await PWHMoveTo(PwhImageCategory.Windows, "ItemSearch_MainWindow", offset ?? new Point(0, 0), 0.6);
                    if (res)
                        MouseHandler.MouseClick();
                    if (!res)
                    {
                        await PWHClickAt(PwhImageCategory.UpperTab, "Inquiry", new Point(15, 5));
                        delayMethod();
                        ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.DOWN);
                        delayMethod();
                        ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                    }

                    break;
                case CommonPwhWindows.AdjustInventorySearch:
                    res = await PWHMoveTo(PwhImageCategory.Windows, "AdjInvSearch_Header", offset ?? new Point(50, 7), 0.8);
                    if (res)
                        MouseHandler.MouseClick();
                    if (!res)
                    {
                        await PWHClickAt(PwhImageCategory.UpperTab, "Inquiry", new Point(15, 5));
                        delayMethod();
                        for (int i = 0; i < 4; i++)
                        {
                            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.DOWN);
                            delayMethod();
                        }
                        ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                    }
                    break;
                case CommonPwhWindows.LocationSearch:
                    res = await PWHMoveTo(PwhImageCategory.Windows, "LocationSearch_Header", offset ?? new Point(50, 7), threshold);
                    delayMethod();
                    if (res)
                        MouseHandler.MouseClick();
                    delayMethod();
                    if (!res)
                    {
                        await PWHClickAt(PwhImageCategory.UpperTab, "Inquiry", new Point(15, 5));
                        delayMethod();
                        for (int i = 0; i < 2; i++)
                        {
                            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.DOWN);
                            delayMethod();
                        }
                        ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                    }
                    break;
                case CommonPwhWindows.HistorySearch:
                    res = await PWHMoveTo(PwhImageCategory.Windows, "HistorySearch_Header", offset ?? new Point(50, 7), threshold);
                    delayMethod();
                    if (res)
                        MouseHandler.MouseClick();
                    delayMethod();
                    if (!res)
                    {
                        await PWHClickAt(PwhImageCategory.UpperTab, "Inquiry", new Point(15, 5));
                        delayMethod();
                        for (int i = 0; i < 3; i++)
                        {
                            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.DOWN);
                            delayMethod();
                        }
                        ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                    }
                    break;
                case CommonPwhWindows.ReceiptSearch:
                    res = await PWHMoveTo(PwhImageCategory.UpperTab, "Activities", new Point(15, 5));
                    delayMethod();
                    for (int i = 0; i < 2; i++)
                    {
                        ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.DOWN);
                        delayMethod();
                    }
                    ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                    for (int i= 0; i < 3; i++)
                    {
                        ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.DOWN);
                        delayMethod();
                    }
                    delayMethod();
                    ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                    break;
                case CommonPwhWindows.FileExport:
                    res = await PWHMoveTo(PwhImageCategory.UpperTab, "File", new Point(15, 5));
                    delayMethod();
                    for (int i = 0; i < 5; i++)
                    {
                        ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.DOWN);
                        delayMethod();
                    }
                    delayMethod();
                    ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(commonWindow), commonWindow, null);
            }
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

    }
}
