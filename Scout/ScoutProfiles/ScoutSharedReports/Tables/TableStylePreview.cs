using Microsoft.Office.Interop.Excel;
using OfficeOpenXml;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;

namespace ScoutProfiles.Tables
{
    public static class TableStylePreview
    {
        public static readonly string TableStylesPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Scout", "Resources", "TableStyles");
        public static readonly string PivotStylesPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Scout", "Resources", "PivotStyles");
        private static Queue<string> FilesForRemoval = new Queue<string>();
        private static bool QueueRunning = false;

        [DllImport("user32.dll", SetLastError = true)]
        static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

        //_ = TableStylePreview.GenerateTablePreviewIcon(OfficeOpenXml.Table.TableStyles.Medium6, 140, 75);
        public static async Task GeneratePivotTablePreviewIcon(OfficeOpenXml.Table.PivotTableStyles tableStyle, int width = 90, int height = 175)
        {
            Application? excel = null;
            Workbook? workbook = null;
            Worksheet? sheet = null;
            Microsoft.Office.Interop.Excel.Range? rangeInterop = null;
            ChartObject? chartObject = null;
            Chart? chart = null;
            try
            {
                if (!Directory.Exists(PivotStylesPath))
                    Directory.CreateDirectory(PivotStylesPath);
                ExcelPackage.License.SetNonCommercialPersonal("Kokai");
                using (var excelPackage = new ExcelPackage())
                {
                    var worksheet = excelPackage.Workbook.Worksheets.Add("Preview");

                    for (int r = 1; r <= 5; r++)
                    {
                        for (int c = 1; c <= 3; c++)
                        {
                            if (r == 1)
                                worksheet.Cells[r, c].Value = $"Header{c}";
                            else
                                worksheet.Cells[r, c].Value = $"R{r}C{c}";
                        }
                    }

                    var tableRange = worksheet.Cells[1, 1, 5, 3];
                    var table = worksheet.Tables.Add(tableRange, "PreviewTable");

                    table.ShowHeader = true;
                    table.ShowFilter = true;

                    var pivotRange = worksheet.Cells[6, 1, 11, 3];
                    worksheet.PivotTables.Add(pivotRange, tableRange, "PreviewPivot");
                    var pivotTable = worksheet.PivotTables["PreviewPivot"];
                    pivotTable.DataOnRows = true;
                    pivotTable.PivotTableStyle = tableStyle;
                    pivotTable.RowFields.Add(pivotTable.Fields["Header1"]);
                    pivotTable.DataFields.Add(pivotTable.Fields["Header2"]);
                    pivotTable.DataFields.Add(pivotTable.Fields["Header3"]);




                    worksheet.View.ZoomScale = 300;

                    excelPackage.SaveAs(new FileInfo(Path.Combine(PivotStylesPath, $"{tableStyle}.xlsx")));
                }

                await Task.Delay(2000);

                var bitMap = new Bitmap(width, height);

                excel = new Application() { Visible = false, ScreenUpdating = true, DisplayAlerts = false };
                workbook = excel.Workbooks.Open(Path.Combine(PivotStylesPath, $"{tableStyle}.xlsx"));
                sheet = RetryComCall(() => (Worksheet)workbook.Sheets[1]);
                sheet.Activate();

                var Timeout = 5;

                bool TryCopyPicture()
                {
                    try
                    {
                        rangeInterop = sheet.UsedRange;
                        if (rangeInterop == null || rangeInterop.Count == 0)
                            return false;
                        var fromCell = sheet.Cells[6, 1];
                        var toCell = sheet.Cells[15, 3];
                        rangeInterop = sheet.Range[fromCell, toCell];
                        rangeInterop.Select();
                        rangeInterop.Copy();
                        rangeInterop.CopyPicture(XlPictureAppearance.xlScreen, XlCopyPictureFormat.xlBitmap);


                        chartObject = (ChartObject)sheet.ChartObjects().Add(0, 0, width, height);
                        chart = chartObject.Chart;
                        chart.Paste();

                        var ImagePath = Path.Combine(PivotStylesPath, $"{tableStyle}.png");
                        chart.Export(ImagePath, "PNG", false);
                        return true;
                    }
                    catch
                    {
                        Timeout--;
                        return false;
                    }
                }

                while (!TryCopyPicture() && Timeout > 0)
                    await Task.Delay(1000);

                workbook.Close(false);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                Debug.WriteLine(ex.StackTrace);
            }
            finally
            {
                int excelPid = 0;
                uint excelPidUint = 0;
                if (excel != null)
                {
                    var excelHandle = new IntPtr(excel.Hwnd);
                    GetWindowThreadProcessId(excelHandle, out excelPidUint);
                    excelPid = (int)excelPidUint;


                    // Release COM objects in reverse order of creation
                    if (chart != null) Marshal.ReleaseComObject(chart);
                    if (chartObject != null) Marshal.ReleaseComObject(chartObject);
                    if (rangeInterop != null) Marshal.ReleaseComObject(rangeInterop);
                    if (sheet != null) Marshal.ReleaseComObject(sheet);
                    if (workbook != null) Marshal.ReleaseComObject(workbook);
                    if (excel != null)
                    {
                        try
                        {
                            excel.Quit();
                        }
                        catch { }
                        finally
                        {
                            Marshal.ReleaseComObject(excel);
                        }
                    }
                    // Force garbage collection and wait for finalizers to ensure Excel process is released
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();
                    GC.WaitForPendingFinalizers();

                    if (excelPid != 0)
                    {
                        var excelProcess = Process.GetProcessById(excelPid);
                        if (!excelProcess.HasExited)
                            excelProcess.Kill();
                    }

                    try
                    {
                        if (File.Exists(Path.Combine(PivotStylesPath, $"{tableStyle}.xlsx")))
                            File.Delete(Path.Combine(PivotStylesPath, $"{tableStyle}.xlsx"));
                    }
                    catch
                    {
                        FilesForRemoval.Enqueue(Path.Combine(PivotStylesPath, $"{tableStyle}.xlsx"));
                        _ = ProcessDeletionQueue();
                    }

                }
            }
        }
        public static async Task GenerateTablePreviewIcon(OfficeOpenXml.Table.TableStyles tableStyle, int width, int height)
        {
            Application? excel = null;
            Workbook? workbook = null;
            Worksheet? sheet = null;
            Microsoft.Office.Interop.Excel.Range? rangeInterop = null;
            ChartObject? chartObject = null;
            Chart? chart = null;
            try
            {
                if (!Directory.Exists(TableStylesPath))
                    Directory.CreateDirectory(TableStylesPath);
                ExcelPackage.License.SetNonCommercialPersonal("Kokai");
                using (var excelPackage = new ExcelPackage())
                {
                    var worksheet = excelPackage.Workbook.Worksheets.Add("Preview");

                    for (int r = 1; r <= 5; r++)
                    {
                        for (int c = 1; c <= 3; c++)
                        {
                            if (r == 1)
                                worksheet.Cells[r, c].Value = $"Header{c}";
                            else
                                worksheet.Cells[r, c].Value = $"R{r}C{c}";
                        }
                    }

                    var tableRange = worksheet.Cells[1, 1, 5, 3];
                    var table = worksheet.Tables.Add(tableRange, "PreviewTable");

                    table.ShowHeader = true;
                    table.ShowFilter = true;

                    table.TableStyle = tableStyle;
                    worksheet.View.ZoomScale = 150;

                    excelPackage.SaveAs(new FileInfo(Path.Combine(TableStylesPath, $"{tableStyle}.xlsx")));
                }

                await Task.Delay(2000);

                var bitMap = new Bitmap(width, height);

                excel = new Application() { Visible = false, ScreenUpdating = true, DisplayAlerts = true };
                workbook = excel.Workbooks.Open(Path.Combine(TableStylesPath, $"{tableStyle}.xlsx"));
                sheet = (Worksheet)workbook.Sheets[1];
                sheet.Activate();

                var Timeout = 5;

                bool TryCopyPicture()
                {
                    try
                    {
                        rangeInterop = sheet.UsedRange;
                        if (rangeInterop == null || rangeInterop.Count == 0)
                            return false;
                        rangeInterop.Select();
                        rangeInterop.Copy();
                        rangeInterop.CopyPicture(XlPictureAppearance.xlScreen, XlCopyPictureFormat.xlBitmap);


                        chartObject = (ChartObject)sheet.ChartObjects().Add(0, 0, width, height);
                        chart = chartObject.Chart;
                        chart.Paste();

                        var ImagePath = Path.Combine(TableStylesPath, $"{tableStyle}.png");
                        chart.Export(ImagePath, "PNG", false);
                        return true;
                    }
                    catch
                    {
                        Timeout--;
                        return false;
                    }
                }

                while (!TryCopyPicture() && Timeout > 0)
                    await Task.Delay(1000);

                workbook.Close(false);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                Debug.WriteLine(ex.StackTrace);
            }
            finally
            {
                int excelPid = 0;
                uint excelPidUint = 0;
                var excelHandle = new IntPtr(excel!.Hwnd);
                GetWindowThreadProcessId(excelHandle, out excelPidUint);
                excelPid = (int)excelPidUint;


                // Release COM objects in reverse order of creation
                if (chart != null) Marshal.ReleaseComObject(chart);
                if (chartObject != null) Marshal.ReleaseComObject(chartObject);
                if (rangeInterop != null) Marshal.ReleaseComObject(rangeInterop);
                if (sheet != null) Marshal.ReleaseComObject(sheet);
                if (workbook != null) Marshal.ReleaseComObject(workbook);
                if (excel != null)
                {
                    try
                    {
                        excel.Quit();
                    }
                    catch { }
                    finally
                    {
                        Marshal.ReleaseComObject(excel);
                    }
                }
                // Force garbage collection and wait for finalizers to ensure Excel process is released
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                GC.WaitForPendingFinalizers();

                if (excelPid != 0)
                {
                    var excelProcess = Process.GetProcessById(excelPid);
                    if (!excelProcess.HasExited)
                        excelProcess.Kill();
                }

                try
                {
                    if (File.Exists(Path.Combine(TableStylesPath, $"{tableStyle}.xlsx")))
                        File.Delete(Path.Combine(TableStylesPath, $"{tableStyle}.xlsx"));
                }
                catch
                {
                    FilesForRemoval.Enqueue(Path.Combine(TableStylesPath, $"{tableStyle}.xlsx"));
                    _ = ProcessDeletionQueue();
                }


            }
        }

        public static async Task<Bitmap> TryGetStylesFromFolder(string styleName, int width, int height)
        {
            var imagePath = Path.Combine(TableStylesPath, $"{styleName}.png");
            if (!File.Exists(imagePath))
            {
                await GenerateTablePreviewIcon((OfficeOpenXml.Table.TableStyles)Enum.Parse(typeof(OfficeOpenXml.Table.TableStyles), styleName), width, height);
            }
            return new Bitmap(imagePath);
        }

        public static async Task<string> TryGetStyleFilePathFromFolder(string styleName, bool IsPivot = false, int width = 140, int height = 75)
        {
            var filePath = IsPivot ? Path.Combine(PivotStylesPath, $"{styleName}.png") : Path.Combine(TableStylesPath, $"{styleName}.png");
            if (!File.Exists(filePath))
            {
                if (IsPivot)
                {
                    await GeneratePivotTablePreviewIcon((OfficeOpenXml.Table.PivotTableStyles)Enum.Parse(typeof(OfficeOpenXml.Table.PivotTableStyles), styleName), width = 100, 75);
                }
                else
                {
                    await GenerateTablePreviewIcon((OfficeOpenXml.Table.TableStyles)Enum.Parse(typeof(OfficeOpenXml.Table.TableStyles), styleName), width, height);
                }
            }
            return filePath;
        }

        public static async Task TryDeleteRemainingXlsx(string styleName, bool IsPivot = false)
        {
            var filePath = IsPivot ? Path.Combine(PivotStylesPath, $"{styleName}.xlsx") : Path.Combine(TableStylesPath, $"{styleName}.xlsx");
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            await Task.Delay(5);
        }

        private static async Task ProcessDeletionQueue()
        {
            if (QueueRunning)
                return;
            QueueRunning = true;
            while (FilesForRemoval.Count > 0)
            {
                var FailTolerance = 5;
                var Success = false;
                while (!Success && FailTolerance > 0)
                {
                    try
                    {
                        Success = false;
                        var nextFile = FilesForRemoval.Dequeue();
                        if (File.Exists(nextFile))
                        {
                            File.Delete(nextFile);
                            Success = true;
                        }
                    }
                    catch (Exception ex)
                    {
                        Success = false;
                        FailTolerance--;
                    }
                    await Task.Delay(500);
                }
            }
            QueueRunning = false;
        }

        private static T RetryComCall<T>(Func<T> action, int retries = 5, int delayMs = 100)
        {
            for (int i = 0; i < retries; i++)
            {
                try
                {
                    return action();
                }
                catch (COMException ex) when ((uint)ex.ErrorCode == 0x80010001)
                {
                    // callee busy, wait and retry
                    Thread.Sleep(delayMs);
                }
            }
            throw new Exception("Excel COM call failed after retries.");
        }
    }
}
