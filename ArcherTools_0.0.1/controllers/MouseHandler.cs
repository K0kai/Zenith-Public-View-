using System.Diagnostics;
using System.Runtime.InteropServices;
using InputSimulatorEx;

namespace ArcherTools_0._0._1.controllers
{

    public enum clickType
    {
        SingleLeftClick,
        SingleLeftClickHold,
        SingleLeftClickRelease,
        SingleRightClick,
        DoubleLeftClick,
        DoubleRightClick,
        MiddleMouseClick
    }

    public enum mouseEventKeys
    {
        MOUSEEVENTF_LEFTDOWN = 0x0002,
        MOUSEEVENTF_LEFTUP = 0x0004
    }


    internal static class MouseHandler
    {
        [DllImport("user32.dll")]
        private static extern bool SetCursorPos(int X, int Y);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, IntPtr dwExtraInfo);

        static InputSimulator sim = new InputSimulator();

        internal readonly static HashSet<string> KnownNormalCursorStates = new();

        internal static string GetCursorState()
        {
            var h = Cursors.WaitCursor.Handle;

            CURSORINFO pci;
            pci.cbSize = Marshal.SizeOf(typeof(CURSORINFO));
            GetCursorInfo(out pci);


            return pci.hCursor.ToString();
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct POINT
        {
            public Int32 x;
            public Int32 y;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct CURSORINFO
        {
            public Int32 cbSize;        // Specifies the size, in bytes, of the structure. 
                                        // The caller must set this to Marshal.SizeOf(typeof(CURSORINFO)).
            public Int32 flags;         // Specifies the cursor state. This parameter can be one of the following values:
                                        //    0             The cursor is hidden.
                                        //    CURSOR_SHOWING    The cursor is showing.
            public IntPtr hCursor;          // Handle to the cursor. 
            public POINT ptScreenPos;       // A POINT structure that receives the screen coordinates of the cursor. 
        }

        [DllImport("user32.dll")]
        internal static extern bool GetCursorInfo(out CURSORINFO pci);

        internal static void SetCursorPosRelative(int X, int Y)
        {
            Point curMousePos = Control.MousePosition;
            X += curMousePos.X;
            Y += curMousePos.Y;
            SetCursorPos(X, Y);
        }

        internal static Point pointFromList(List<int> list)
        {
            if (list == null || list.Count == 0)
            {
                throw new Exception("The list is empty, unable to make point.");
            }
            Point convPoint = new Point(list[0], list[1]);
            return convPoint;
        }
        internal static void MouseMoveTo(Point coords)
        {
            SetCursorPos(coords.X, coords.Y);
        }
        internal static void MouseClick(clickType clkType = clickType.SingleLeftClick)
        {
            switch (clkType)
            {
                case clickType.SingleLeftClickHold:
                    sim.Mouse.LeftButtonDown();
                    break;
                case clickType.SingleLeftClickRelease:
                    sim.Mouse.LeftButtonUp();
                    break;
                case clickType.DoubleLeftClick:
                    sim.Mouse.LeftButtonDoubleClick();
                    break;
                case clickType.SingleRightClick:
                    sim.Mouse.RightButtonClick();
                    break;
                default:
                    sim.Mouse.LeftButtonClick();
                    break;
            }
            Thread.Sleep(250);
        }

        internal static void RelativeMouseDrag(Point startPos, Point endPos, bool snap = false)
        {
            int startPosX = startPos.X;
            int startPosY = startPos.Y;
            int endPosX = endPos.X;
            int endPosY = endPos.Y;
            int stepsX = endPosX - startPosX;
            int stepsY = endPosY - startPosY;
            int stepX = 10;
            int stepY = 2;

            MouseClick(clickType.SingleLeftClickHold);
            if (snap)
            {
                SetCursorPos(endPosX, endPosY);

                Thread.Sleep(50);
            }
            else
            {
                while (startPosX != endPosX || startPosY != endPosY)
                {
                    int nextX = startPosX + Math.Sign(endPosX - startPosX) * Math.Min(stepX, Math.Abs(endPosX - startPosX));
                    int nextY = startPosY + Math.Sign(endPosY - startPosY) * Math.Min(stepY, Math.Abs(endPosY - startPosX));

                    SetCursorPos(nextX, nextY);

                    startPosX = nextX;
                    startPosY = nextY;

                    Thread.Sleep(1);

                    SetCursorPos(startPosX, startPosY);
                }

            }
            MouseClick(clickType.SingleLeftClickRelease);
            Debug.WriteLine("Mouse drag finished.");


        }
    }
}