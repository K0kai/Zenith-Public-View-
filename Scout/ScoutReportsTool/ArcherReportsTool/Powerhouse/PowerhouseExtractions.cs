using Scout.Shared.Extensions;
using Scout.Shared.Handlers;
using Scout.Shared.Powerhouse;
using ScoutProfiles.Receiving;
using System.Diagnostics;
using static Scout.Shared.Powerhouse.PowerHouseMovement;

namespace Scout.Powerhouse
{
    public static class PowerhouseExtractions
    {
        public static bool PrinterConfigurated { get; set; } = false;

        private static async Task PrintReport(string reportName, CancellationToken CT)
        {
            var pwhMovement = new PowerHouseMovement();
            var ips = pwhMovement.InputSimulator;

            MouseHandler.MouseMoveTo(new Point(Cursor.Position.X + 50, Cursor.Position.Y + 50));

            await Task.Delay(1000, CT);

            await Delay(100);

            CT.ThrowIfCancellationRequested();

            var printRes = await pwhMovement.PWHClickAt(PwhImageCategory.UpperTab, "Reports_PrintReport", new Point(5, 2));

            if (!printRes)
                return;

            await Delay(100);

            await Task.Delay(1000, CT);

            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
            
            await Task.Delay(12000, CT);

            CT.ThrowIfCancellationRequested();

            ips.Keyboard.TextEntry(reportName);
            Debug.WriteLine("typed");

            await Delay(100);
            await Task.Delay(3000, CT);

            CT.ThrowIfCancellationRequested();

            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);

            await Delay(300);
            await Task.Delay(500, CT);

            WindowHandler.BringProcessToFront("mstsc");

            CT.ThrowIfCancellationRequested();

            for (int i = 0; i < 2; i++)
                ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.F4);
        }
        private static async Task ConfigurePrinter()
        {               
            if (PrinterConfigurated)
                return;

            var cfg = MessageBox.Show("Would you like to skip printer configuration?", "Printer Configuration", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);

            if (cfg == DialogResult.Yes)
            {
                PrinterConfigurated = true;
                return;
            }
            var pwhMovement = new PowerHouseMovement();
            var ips = pwhMovement.InputSimulator;

            MouseHandler.MouseMoveTo(new Point(Cursor.Position.X + 50, Cursor.Position.Y + 50));

            await Task.Delay(1000);

            await Delay(100);

            var printRes = await pwhMovement.PWHClickAt(PwhImageCategory.UpperTab, "Reports_PrintReport", new Point(5, 2));
            
            if (!printRes) return;

            await Delay(100);
            await Task.Delay(3000);
            TabBetween(3);
            await Delay(100);
            await Task.Delay(5000);
            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
            await Delay(100);
            await Task.Delay(5000);
            ips.Keyboard.TextEntry("A");            
            await Delay(100);
            await Task.Delay(5000);
            TabBetween(3);
            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
            await Delay(100);
            await Task.Delay(5000);
            ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.TAB);
            await Delay(100);
            ips.Keyboard.TextEntry("Landscape");
            await Delay(100);
            TabBetween(3);
            await Delay(100);
            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
            await Delay(100);
            await Task.Delay(2000);
            TabBetween(1);
            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
           
            await Delay(100);
            await Task.Delay(2000);
            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);

            await Delay(100);
            TabBetween(2);
            await Delay(100);
            await Task.Delay(3000);
            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.ESCAPE);
            MouseHandler.MouseMoveTo(new Point(Cursor.Position.X + 50, Cursor.Position.Y + 50));
            PrinterConfigurated = true;
        }
        public static async Task ExtractActualVsRcvd(ExpectedVsActual ReportTemplate, CancellationToken CT = default)
        {
            var pwhMovement = new PowerHouseMovement();
            var ips = pwhMovement.InputSimulator;
            var steps = 0;
            switch (ReportTemplate.ReportType)
            {
                case ReportTypeEnum.Pieces:
                    steps = 10;
                    break;
                default:
                    steps = 8;
                    break;
            }

            await Task.Delay(3000, CT);

            WindowHandler.BringProcessToFront("mstsc");

            await Task.Delay(1500, CT);

            await pwhMovement.DetectCursorStates(CT);

            try
            {
                async Task MoveToReport()
                {
                    await pwhMovement.PWHClickAt(PwhImageCategory.UpperTab, "Reports", new Point(10, 2));

                    CT.ThrowIfCancellationRequested();

                    await Delay(2000);

                    for (int i = 0; i < 19; i++)
                    {
                        ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.DOWN);
                        await Delay(500);
                        await Task.Delay(75);
                        CT.ThrowIfCancellationRequested();
                    }
                    ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);

                    CT.ThrowIfCancellationRequested();

                    await Delay(500);
                    await Task.Delay(2000);

                    for (int i = 0; i < steps; i++)
                    {
                        ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.DOWN);
                        await Delay(500);
                        await Task.Delay(75);
                    }

                    await pwhMovement.PWHClickAt(PwhImageCategory.UpperTab, "Reports_RunReport", new Point(5, 2));

                    await Task.Delay(2500);
                    await Delay(100);

                }

                await MoveToReport();

                async Task FillReport()
                {
                    ips.Keyboard.TextEntry(ReportTemplate.Receipt);
                    CT.ThrowIfCancellationRequested();

                    TabBetween(1);
                    await Delay(100);

                    ips.Keyboard.TextEntry(ReportTemplate.Release);
                    CT.ThrowIfCancellationRequested();

                    TabBetween(1);
                    await Delay(100);

                    CT.ThrowIfCancellationRequested();
                    ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                }

                await FillReport();

                await Delay(100);
                await Task.Delay(1500);

                await ConfigurePrinter();

                await Delay(100);
                await Task.Delay(2000);

                await PrintReport($"{ReportTemplate.Receipt}_expvsact_{ReportTemplate.ReportType.ToString().ToLower()}", CT);               
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }
        public static async Task ExtractAllReports(AllRcvReports ReportTemplate, CancellationTokenSource? CTS = null)
        {
            var pwhMovement = new PowerHouseMovement();
            var ips = pwhMovement.InputSimulator;
            var CT = CTS != null ? CTS.Token : CancellationToken.None;
            await Task.Delay(3000, CT);
            WindowHandler.BringProcessToFront("mstsc");
            await Task.Delay(1500, CT);
            await pwhMovement.DetectCursorStates(CT);
            bool Complete = false;

            _ = Task.Run(() =>
            {
                while (!Complete)
                {
                    if (ips.InputDeviceState.IsHardwareKeyDown(InputSimulatorEx.Native.VirtualKeyCode.END))
                    {
                        CTS?.Cancel();
                        break;
                    }
                    Thread.Sleep(10);
                }
            });

            try
            {

                foreach (var kvp in ReportTemplate.ReceiptForm)
                {
                    var ReceiptsWithCF = new ReceiptsWithCF
                    {
                        Receipt = kvp.Key.Trim(),
                        Release = kvp.Value.Trim(),
                        DateMethod = ReportTemplate.SpecifyDate,
                        StartDate = ReportTemplate.StartDate,
                        EndDate = ReportTemplate.EndDate
                    };
                    var ExpVsActualPcs = new ExpectedVsActual
                    {
                        Receipt = kvp.Key.Trim(),
                        Release = kvp.Value.Trim(),
                        ReportType = ReportTypeEnum.Pieces
                    };
                    var ExpVsActualCs = new ExpectedVsActual
                    {
                        Receipt = kvp.Key.Trim(),
                        Release = kvp.Value.Trim(),
                        ReportType = ReportTypeEnum.Cases
                    };

                    await Task.Delay(500, CT);

                    await ExtractReceiptsCFReport(ReceiptsWithCF, CT);
                    await Task.Delay(1000, CT);
                    await Delay(100);
                    await ExtractActualVsRcvd(ExpVsActualPcs, CT);
                    await Task.Delay(1000, CT);
                    await Delay(100);
                    await ExtractActualVsRcvd(ExpVsActualCs, CT);
                    await Task.Delay(1000, CT);
                    await Delay(100);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                Debug.WriteLine(ex.StackTrace);
            }
            finally
            {
                Complete = true;
            }
        }
        public static async Task ExtractReceiptsCFReport(ReceiptsWithCF ReportTemplate, CancellationToken CT = default)
        {
            var pwhMovement = new PowerHouseMovement();
            var ips = pwhMovement.InputSimulator;

            await Task.Delay(3000, CT);

            WindowHandler.BringProcessToFront("mstsc");

            await Task.Delay(1500, CT);

            await pwhMovement.DetectCursorStates(CT);

            async Task MoveToReport()
            {
                await pwhMovement.PWHClickAt(PwhImageCategory.UpperTab, "Reports", new Point(10, 2));

                await Delay(2000);

                for (int i=0; i<13; i++)
                {
                    ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.DOWN);
                    await Delay(500);
                    await Task.Delay(75);
                }
                ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);

                await Delay(500);

                for (int i = 0; i < 20; i++)
                {
                    ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.DOWN);
                    await Delay(500);
                    await Task.Delay(75);
                }

                ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);

            }
            await Delay(100);

            await MoveToReport();

            async Task FillReport()
            {
                TabBetween(1);
                await Delay(100);
                if (!string.IsNullOrWhiteSpace(ReportTemplate.Owner))
                    ips.Keyboard.TextEntry(ReportTemplate.Owner);
                TabBetween(3);
                await Delay(100);
                ips.Keyboard.TextEntry(ReportTemplate.DateMethod.ToString().SplitCamelCase());
                TabBetween(ReportTemplate.DateMethod == SpecifyDate.AllDates ? 1 : 2);
                await Delay(100);
                ips.Keyboard.TextEntry(ReportTemplate.DateMethod.ToString().SplitCamelCase());
                TabBetween(ReportTemplate.DateMethod == SpecifyDate.AllDates ?  1 : 2);
                ips.Keyboard.TextEntry(ReportTemplate.UOM.ToString());
                await Delay(100);
                ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.HOME);
                await Delay(100);
                TabBetween(3);
                await Delay(100);
                ips.Keyboard.TextEntry($"{ReportTemplate.Receipt}");
                await Task.Delay(2000, CT);
                await Delay(100);
                await Task.Delay(1000, CT);
                await pwhMovement.PWHClickAt(PwhImageCategory.UpperTab, "Reports_RunReport", new Point(5, 2));

                
            }

            await FillReport();

            await Delay(100);
            await Task.Delay(2000, CT);

            await ConfigurePrinter();

            await Task.Delay(500);

            await PrintReport($"{ReportTemplate.Receipt}_cf", CT);

        }
    }
}
