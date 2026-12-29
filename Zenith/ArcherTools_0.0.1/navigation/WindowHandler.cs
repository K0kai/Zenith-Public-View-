using System.Diagnostics;
using System.Runtime.InteropServices;

namespace ArcherTools_0._0._1.navigation
{
    public class WindowHandler
    {
        [DllImport("user32.dll")]
        public static extern bool EnumWindows(EnumWindowsProc enumProc, nint lParam);
        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(nint hWnd, out RECT lpRect);
        [DllImport("user32.dll")]
        public static extern nint FindWindow(string lpClassName, string lpWindowName);
        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(nint hWnd);
        [DllImport("user32.dll")]
        public static extern bool ShowWindow(nint hWnd, int nCmdShow);
        [DllImport("user32.dll")]
        internal static extern int SetWindowLong(nint hWnd, int nIndex, uint dwNewLong);
        [DllImport("user32.dll")]
        internal static extern uint GetWindowLong(nint hWnd, int nIndex);

        internal const int GWL_EXSTYLE = -20;
        internal const uint WS_EX_TOPMOST = 0x00000008;
        private const int SW_RESTORE = 9;

        public enum ShowWindowCommands
        {
            Hide = 0,
            ShowNormal = 1,
            ShowMinimized = 2,
            ShowMaximized = 3,
            ShowNoActivate = 4,
            Show = 5,
            Minimize = 6,
            ShowMinNoActive = 7,
            ShowNa = 8,
            Restore = 9,
            ShowDefault = 10,
            ForceMinimize = 11
        }


        // Delegate for EnumWindowsProc
        public delegate bool EnumWindowsProc(nint hWnd, nint lParam);

        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;

            public Rectangle toRect()
            {
                return new Rectangle(Left, Top, Right - Left, Bottom - Top);
            }
        }

        public static void ManipulateWindowState(nint hWnd, ShowWindowCommands showState)
        {
            ShowWindow(hWnd, (int)showState);
        }

        public static Rectangle GetWindowRectFromName(string windowTitle)
        {
            nint hWnd = FindWindow(null, windowTitle);
            if (hWnd == IntPtr.Zero)
            {
                var process = Process.GetProcessesByName("mstsc.exe").FirstOrDefault();
                if (process != null)
                    hWnd = hWnd = process.MainWindowHandle;
            }
            if (hWnd != nint.Zero)
            {
                GetWindowRect(hWnd, out RECT rect);
                return rect.toRect();
            }
            return Rectangle.Empty;
        }

        /// <summary>
        /// Gets the screen where the first process found with the given name is located.
        /// </summary>
        /// <param name="processName">The name of the process to search for (without .exe extension).</param>
        /// <returns>The Screen where its window is, or null if not found or no window.</returns>
        public static Screen? GetScreenFromProcessName(string processName)
        {
            if (string.IsNullOrWhiteSpace(processName))
                return null;

            Process[] processes = Process.GetProcessesByName(processName);

            if (processes.Length == 0)
                return null;

            foreach (Process process in processes)
            {
                if (process.MainWindowHandle != IntPtr.Zero)
                {
                    if (GetWindowRect(process.MainWindowHandle, out RECT rect))
                    {
                        Rectangle windowRect = new Rectangle(rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top);
                        return Screen.FromRectangle(windowRect);
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Gets the screen where the process's main window is located.
        /// </summary>
        /// <param name="process">The target process.</param>
        /// <returns>The Screen where its window is, or null if not found.</returns>
        public static Screen? GetScreenFromProcess(Process process)
        {
            if (process == null || process.MainWindowHandle == IntPtr.Zero)
                return null;

            if (GetWindowRect(process.MainWindowHandle, out RECT rect))
            {
                Rectangle windowRect = new Rectangle(rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top);
                return Screen.FromRectangle(windowRect);
            }

            return null;
        }

        public static Rectangle GetWindowRectFromProcess(Process process)
        {
            nint hWnd = process.MainWindowHandle;
            if (hWnd != nint.Zero)
            {
                RECT rect;
                GetWindowRect(hWnd, out rect);
                return rect.toRect();
            }
            return Rectangle.Empty;
        }

        public static Rectangle GetWindowRectFromHandle(nint hWnd)
        {
            if (hWnd != nint.Zero)
            {
                GetWindowRect(hWnd, out RECT rect);
                return rect.toRect();

            }
            return Rectangle.Empty;
        }

        public static Rectangle? GetWindowPosition(string processName)
        {
            Process[] processes = Process.GetProcessesByName(processName);

            foreach (Process process in processes)
            {
                nint hWnd = process.MainWindowHandle;

                if (hWnd != nint.Zero)
                {
                    if (GetWindowRect(hWnd, out RECT rect))
                    {
                        return new Rectangle(rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top);
                    }
                }
            }

            return null; // Process not found or no visible window
        }

        public static void BringProcessToFront(string processName)
        {
            Process[] processes = Process.GetProcessesByName(processName);

            if (processes.Length > 0)
            {
                foreach (Process process in processes)
                {
                    nint hWnd = process.MainWindowHandle;

                    if (hWnd != nint.Zero)
                    {
                        ShowWindow(hWnd, SW_RESTORE); // Restore if minimized
                        SetForegroundWindow(hWnd);    // Bring to front
                        Console.WriteLine($"Brought '{processName}' to foreground.");
                        return;
                    }
                }
            }
            else
            {
                Console.WriteLine($"Process '{processName}' not found.");
            }
        }

        public static void WinToFocusByName(string windowName)
        {
            var hwnd = FindWindow(null, windowName);
            ShowWindow(hwnd, 1);
            SetForegroundWindow(hwnd);
            if (hwnd == nint.Zero)
            {
                var processList = Process.GetProcessesByName(windowName);
                if (processList.Length > 0)
                {
                    hwnd = processList[0].MainWindowHandle;
                    ShowWindow(hwnd, 1);
                    SetForegroundWindow(hwnd);
                    Debug.WriteLine($"Bringing to front: {processList[0].MainWindowTitle}");
                }
            }
        }

        public static Screen GetWindowWorkingScreen(string windowName)
        {
            var hwnd = FindWindow(null, windowName);
            if (hwnd == nint.Zero)
            {
                var processList = Process.GetProcessesByName(windowName);
                if (processList.Length > 0)
                {
                    hwnd = processList[0].MainWindowHandle;
                }
            }
            if (hwnd != nint.Zero)
            {
                RECT rect;
                GetWindowRect(hwnd, out rect);
                Rectangle windowRect = rect.toRect();
                return Screen.FromRectangle(windowRect);
            }
            return Screen.PrimaryScreen; // Default to primary screen if not found
        }
    }
}

