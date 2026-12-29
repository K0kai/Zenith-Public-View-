using System.Diagnostics;
using System.Runtime.InteropServices;
using OfficeOpenXml;
using Excel = Microsoft.Office.Interop.Excel;

namespace Scout.Shared.Helpers
{
    public static class ExcelHelpers
    {
        static string[] ParseCsvLine(string line)
        {
            var values = new List<string>();
            var sb = new System.Text.StringBuilder();
            bool insideQuotes = false;

            foreach (char c in line)
            {
                if (c == '\"')
                {
                    insideQuotes = !insideQuotes;
                }
                else if (c == ',' && !insideQuotes)
                {
                    values.Add(sb.ToString());
                    sb.Clear();
                }
                else
                {
                    sb.Append(c);
                }
            }
            values.Add(sb.ToString());
            return values.ToArray();
        }
#pragma warning disable CS1998 // Async method lacks 'await' operators and will run synchronously
        internal static async Task<bool> ConvertCsvToXlsx(string csvPath)
#pragma warning restore CS1998 // Async method lacks 'await' operators and will run synchronously
        {
            try
            {
                var xlsxPath = Path.ChangeExtension(csvPath, ".xlsx");
                ExcelPackage.License.SetNonCommercialPersonal("Kokai");
                using var package = new ExcelPackage();
                var worksheet = package.Workbook.Worksheets.Add(Path.GetFileNameWithoutExtension(csvPath));

                int row = 1;

                using (var reader = new StreamReader(csvPath))
                {
                    while (!reader.EndOfStream)
                    {
                        var line = reader.ReadLine();
                        var values = ParseCsvLine(line); // <- custom robust CSV parser

                        for (int col = 0; col < values.Length; col++)
                        {
                            worksheet.Cells[row, col + 1].Value = values[col];
                        }

                        row++;
                    }
                }
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                package.SaveAs(new FileInfo(xlsxPath));

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error converting file to xlsx, {ex.StackTrace}", $"{ex.Message}", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        internal static void ConvertXlsxToPdf(string excelPath, string pdfPath)
        {
            Excel.Application? excelApp = null;
            Excel.Workbook? workbook = null;

            try
            {
                if (!Directory.Exists(Path.GetDirectoryName(pdfPath)))
                    Directory.CreateDirectory(Path.GetDirectoryName(pdfPath)!);

                excelApp = new Excel.Application
                {
                    Visible = false,
                    ScreenUpdating = false,
                    DisplayAlerts = false
                };

                workbook = excelApp.Workbooks.Open(excelPath);

                workbook.ExportAsFixedFormat(
                    Excel.XlFixedFormatType.xlTypePDF,
                    pdfPath,
                    Excel.XlFixedFormatQuality.xlQualityStandard,
                    IncludeDocProperties: true,
                    IgnorePrintAreas: false,
                    OpenAfterPublish: false
                );
            }
            finally
            {
                if (workbook != null)
                {
                    workbook.Close(SaveChanges: false);
                    Marshal.ReleaseComObject(workbook);
                    workbook = null;
                }

                if (excelApp != null)
                {
                    excelApp.Quit();
                    Marshal.ReleaseComObject(excelApp);
                    excelApp = null;
                }

                // Force cleanup of all pending COM objects
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();


                foreach (var process in Process.GetProcessesByName("EXCEL"))
                {
                    process.Kill();
                }
            }
        }
    }
}
