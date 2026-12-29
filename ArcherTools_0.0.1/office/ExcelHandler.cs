using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.InteropServices;
using ArcherTools_0._0._1.forms.auxiliary;
using ArcherTools_0._0._1.utilities.strings;
using OfficeOpenXml;
using static ArcherTools_0._0._1.utilities.strings.Strings;
using Excel = Microsoft.Office.Interop.Excel;

namespace ArcherTools_0._0._1.office
{
    internal class ExcelHandler
    {
        public string _filePath { get; set; }

        public ExcelHandler(string filePath)
        {

            ExcelPackage.License.SetNonCommercialPersonal("Kokai");

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"The Excel file does not exist in the specified path: {filePath} ");
            }
            _filePath = filePath;
            FileInfo fileInfo = new FileInfo(_filePath);
        }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        public ExcelHandler() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

        public static int ExcelColLettersToNum(string column)
        {
            var sum = 0;
            for (int i = 0; i < column.Length; i++)
            {
                if (i == 0 && column.Length > 1)
                    sum = ConvertCharToNumber(column[i]) * 26;
                else
                    sum += ConvertCharToNumber(column[i]);

            }
            return sum;
        }
        public static string ExcelColNumsToLetter(int column)
        {
            string columnString = "";
            decimal columnNumber = column;
            while (columnNumber > 0)
            {
                decimal currentLetterNumber = (columnNumber - 1) % 26;
                char currentLetter = (char)(currentLetterNumber + 65);
                columnString = currentLetter + columnString;
                columnNumber = (columnNumber - (currentLetterNumber + 1)) / 26;
            }
            return columnString;
        }
        internal static void ConvertXlsxToPdf(string excelPath, string pdfPath)
        {
            Excel.Application? excelApp = null;
            Excel.Workbook? workbook = null;

            try
            {
                if (!Directory.Exists(Path.GetDirectoryName(pdfPath)))
                    Directory.CreateDirectory(Path.GetDirectoryName(pdfPath));

                excelApp = new Excel.Application();
                excelApp.Visible = false;
                excelApp.ScreenUpdating = false;
                excelApp.DisplayAlerts = false;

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
#pragma warning disable CS1998 // Async method lacks 'await' operators and will run synchronously
        internal static async Task<bool> ConvertCsvToXlsx(string csvPath)
#pragma warning restore CS1998 // Async method lacks 'await' operators and will run synchronously
        {
            try
            {
                var xlsxPath = Path.ChangeExtension(csvPath, ".xlsx");
                ExcelPackage.License.SetNonCommercialPersonal("Kokai");
                using (var package = new ExcelPackage())
                {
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
                }

                return true;
            }
            catch (Exception ex)
            {
                DisplayMessageBox.Show($"Error converting file to xlsx, {ex.StackTrace}", $"{ex.Message}", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public int GetTotalSize(string worksheetName)
        {
            ExcelPackage.License.SetNonCommercialPersonal("Kokai");
            using (var package = new ExcelPackage(new FileInfo(_filePath)))
            {
                if (package == null)
                {
                    throw new FileNotFoundException("The Excel package is empty.");
                }
                if (package.Workbook == null)
                {
                    throw new FileNotFoundException("No workbook was found in the excel file.");
                }
                return package.Workbook.Worksheets
                    .Where(ws => ws.Name.Equals(worksheetName, StringComparison.OrdinalIgnoreCase)).FirstOrDefault()?.Dimension?.End.Row ?? 0;
            }
        }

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

        internal Dictionary<string, Dictionary<string, int>> SearchWorksheetFor<T>(string worksheetName, ConcurrentBag<T> itemsToSearch, int StartingRow = 1)
        {
            using (ExcelPackage package = new ExcelPackage(new FileInfo(_filePath)))
            {
                Dictionary<string, Dictionary<string, int>> locationsOfItems = new Dictionary<string, Dictionary<string, int>>();
                if (WorksheetExists(worksheetName))
                {
                    Debug.WriteLine($"worksheet ({worksheetName}) to search for exists");
                    var workbook = package.Workbook;
                    if (workbook != null)
                    {
                        var worksheet = workbook.Worksheets.FirstOrDefault(ws => ws.Name == worksheetName);
                        if (worksheet != null)
                        {
                            int totalColumns = worksheet.Dimension?.Columns ?? 0;
                            int totalRows = worksheet.Dimension?.Rows ?? 0;
                            for (int col = 1; col <= totalColumns; col++)
                            {
                                for (int row = StartingRow; row <= totalRows; row++)
                                {
                                    var cell = worksheet.Cells[row, col];
                                    /*Parallel.ForEach(itemsToSearch, item =>
                                    {
                                        Debug.WriteLine(StringMatching.CosineSimilarity(item?.ToString(), cell.Text));
                                        if (StringMatching.CosineSimilarity(item?.ToString(), cell.Text) > 70)
                                        {
                                            lock(locationsOfItems)
                                            {
                                                Debug.WriteLine("found item");
                                                locationsOfItems.Add(item.ToString(), new Dictionary<string, int> { { "row", row }, { "column", col } });
                                            }
                                        }
                                    });*/
                                    foreach (var item in itemsToSearch)
                                    {
                                        var matching = Strings.CosineSimilarity(item?.ToString(), cell.Text);
                                        if (matching > 0)
                                        {
                                            Debug.WriteLine(matching);
                                        }
                                        if (Strings.CosineSimilarity(item?.ToString(), cell.Text) > 40)
                                        {
                                            Debug.WriteLine($"found item: {item}");
                                            if (!locationsOfItems.TryAdd(item.ToString(), new Dictionary<string, int> { { "row", row }, { "column", col } }))
                                            {
                                                locationsOfItems.Remove(item.ToString());
                                                locationsOfItems.TryAdd(item.ToString(), new Dictionary<string, int> { { "row", row }, { "column", col } });
                                            }

                                        }
                                    }
                                }
                            }
                            return locationsOfItems;
                        }
                    }
                }
                return locationsOfItems;
            }
        }

        internal Dictionary<string, Dictionary<string, int>> SearchWorksheetFor(string worksheetName, ConcurrentDictionary<string, int> itemsToSearch, int StartingRow = 1)
        {
            using (ExcelPackage package = new ExcelPackage(new FileInfo(_filePath)))
            {
                Dictionary<string, Dictionary<string, int>> locationsOfItems = new Dictionary<string, Dictionary<string, int>>();
                if (WorksheetExists(worksheetName))
                {
                    Debug.WriteLine($"worksheet ({worksheetName}) to search for exists");
                    var workbook = package.Workbook;
                    if (workbook != null)
                    {
                        var worksheet = workbook.Worksheets.FirstOrDefault(ws => ws.Name == worksheetName);
                        if (worksheet != null)
                        {
                            int totalColumns = worksheet.Dimension?.Columns ?? 0;
                            int totalRows = worksheet.Dimension?.Rows ?? 0;
                            for (int col = 1; col <= totalColumns; col++)
                            {
                                for (int row = StartingRow; row <= totalRows; row++)
                                {
                                    var cell = worksheet.Cells[row, col];
                                    /*Parallel.ForEach(itemsToSearch, item =>
                                    {
                                        Debug.WriteLine(StringMatching.CosineSimilarity(item?.ToString(), cell.Text));
                                        if (StringMatching.CosineSimilarity(item?.ToString(), cell.Text) > 70)
                                        {
                                            lock(locationsOfItems)
                                            {
                                                Debug.WriteLine("found item");
                                                locationsOfItems.Add(item.ToString(), new Dictionary<string, int> { { "row", row }, { "column", col } });
                                            }
                                        }
                                    });*/
                                    foreach (var item in itemsToSearch)
                                    {
                                        var matching = Strings.CosineSimilarity(item.Key.ToString(), cell.Text);
                                        if (matching > 0)
                                        {
                                            Debug.WriteLine(matching);
                                        }
                                        if (Strings.CosineSimilarity(item.Key.ToString(), cell.Text) > item.Value)
                                        {
                                            Debug.WriteLine($"found item: {item}");
                                            if (!locationsOfItems.TryAdd(item.Key.ToString(), new Dictionary<string, int> { { "row", row }, { "column", col } }))
                                            {

                                            }

                                        }
                                    }
                                }
                            }
                            return locationsOfItems;
                        }
                    }
                }
                return locationsOfItems;
            }
        }
        internal bool WorksheetExists(string worksheetName)
        {
            using (ExcelPackage package = new ExcelPackage(new FileInfo(_filePath)))
            {
                if (package != null)
                {

                    {
                        foreach (var sheet in package.Workbook.Worksheets)
                        {
                            if (sheet.Name.Equals(worksheetName, StringComparison.OrdinalIgnoreCase))
                            {
                                return true;
                            }
                        }

                    }
                }
            }
            return false;
        }

        internal List<ExcelWorksheet> GetWorksheets()
        {
            using (var package = new ExcelPackage(new FileInfo(_filePath)))
            {
                return package.Workbook.Worksheets.ToList();
            }
        }

        public string? GetCell(string worksheetName, int row, int column)
        {
            using (ExcelPackage package = new ExcelPackage(new FileInfo(_filePath)))
            {
                if (package == null)
                {
                    throw new FileNotFoundException("The Excel package is empty.");
                }

                if (!WorksheetExists(worksheetName))
                {
                    throw new ArgumentException($"The worksheet \"{worksheetName}\" does not exist within the excel.");
                }

                var worksheet = package.Workbook.Worksheets[worksheetName];
                if (worksheet != null)
                {
                    worksheet.Cells[row, column].Calculate();
                    var cellValue = worksheet.Cells[row, column].Value;
                    if (worksheet.Cells[row, column].Merge)
                    {
                        var mergeId = worksheet.MergedCells[row, column];
                        if (worksheet.Cells[mergeId].First().Value != null)
                        {
                            worksheet.Cells[mergeId].First().Calculate();
                            cellValue = worksheet.Cells[mergeId].First().Value.ToString();
                        }

                    }

                    if (cellValue != null)
                    {
                        return cellValue.ToString();
                    }
                }
            }
            return null;
        }

        public void SetCell<T>(string worksheetName, int row, int column, T value)
        {
            using (ExcelPackage package = new ExcelPackage(new FileInfo(_filePath)))
            {
                if (package == null)
                {
                    throw new FileNotFoundException("Cannot write to an empty package.");
                }
                if (package.Workbook == null)
                {
                    throw new FileNotFoundException("No workbook was found to write to.");
                }
                if (!WorksheetExists(worksheetName))
                {
                    throw new FileNotFoundException("No worksheet with this name was found to write to.");
                }
                ExcelWorkbook excelWorkbook = package.Workbook;
                ExcelWorksheet excelWorksheet = excelWorkbook.Worksheets[worksheetName];
                if (excelWorksheet == null)
                {
                    throw new FileNotFoundException($"Worksheet \"{worksheetName}\" does not exist.\nInfo: worksheetName: {worksheetName}, row: {row}, column: {column}, value: {value}");
                }
                if (excelWorksheet.Dimension == null)
                {
                    throw new InvalidOperationException($"Worksheet \"{worksheetName}\" has empty dimensions.");
                }
                var cell = excelWorksheet.Cells[row, column];
                if (cell.Merge)
                {
                    var mergeId = excelWorksheet.MergedCells[row, column];
                    var mergedCell = excelWorksheet.Cells[mergeId];
                    mergedCell.Value = value;
                }
                else
                {
                    cell.Value = value;
                }
                package.Save();
                package.Dispose();

            }
        }

        public int GetLastFilledRow(string worksheetName, int column, int startrow = 1)
        {
            using (ExcelPackage package = new ExcelPackage(new FileInfo(_filePath)))
            {
                if (!WorksheetExists(worksheetName))
                {
                    throw new FileNotFoundException($"No worksheet with this name \"{worksheetName}\" was found to get this column.");
                }

                ExcelWorkbook excelWorkbook = package.Workbook;
                ExcelWorksheet excelWorksheet = excelWorkbook.Worksheets[worksheetName];
                if (excelWorksheet == null)
                {
                    throw new InvalidOperationException($"Worksheet \"{worksheetName}\" has empty dimensions.");
                }
                ConcurrentBag<int> lastRows = new ConcurrentBag<int>();
                Parallel.For(startrow, excelWorksheet.Dimension.Rows, row =>
                {
                    {

                        var cell = excelWorksheet.Cells[row, column];
                        string? cellValue = null;
                        if (cell.Value != null)
                            cellValue = cell.Value.ToString();
                        if (cell.Merge)
                        {
                            var mergeId = excelWorksheet.MergedCells[row, column];
                            if (excelWorksheet.Cells[mergeId].First().Value != null)
                            {
                                cellValue = excelWorksheet.Cells[mergeId].First().Value.ToString();
                            }
                        }
                        if (!string.IsNullOrWhiteSpace(cellValue))
                        {
                            lastRows.Add(row);
                        }
                    }
                });
                var lastFilledRow = 0;
                if (lastRows.Any())
                {
                    lastFilledRow = lastRows.Max();
                }
                Debug.WriteLine($"This is the last filled row found: {lastFilledRow}");
                return lastFilledRow;
            }
        }



        public List<string> GetColumn(string worksheetName, int column, int startrow = 1)
        {
            using (ExcelPackage package = new ExcelPackage(new FileInfo(_filePath)))
            {
                if (!WorksheetExists(worksheetName))
                {
                    throw new FileNotFoundException($"No worksheet with this name \"{worksheetName}\" was found to get this column.");
                }

                ExcelWorkbook excelWorkbook = package.Workbook;
                ExcelWorksheet excelWorksheet = package.Workbook.Worksheets[worksheetName];
                if (excelWorksheet.Dimension == null)
                {
                    throw new InvalidOperationException($"Worksheet \"{worksheetName}\" has empty dimensions.");
                }
                List<string> columnData = new List<string>();
                Parallel.For(startrow, excelWorksheet.Dimension.Rows, row =>
                {
                    {

                        var cell = excelWorksheet.Cells[row, column];
                        string? cellValue = null;
                        if (cell.Value != null)
                            cellValue = cell.Value.ToString();
                        if (cell.Merge)
                        {
                            var mergeId = excelWorksheet.MergedCells[row, column];
                            if (excelWorksheet.Cells[mergeId].First().Value != null)
                            {
                                cellValue = excelWorksheet.Cells[mergeId].First().Value.ToString();
                            }
                        }
                        if (!string.IsNullOrWhiteSpace(cellValue))
                        {
                            lock (columnData)
                            {
                                columnData.Add(cellValue);
                            }
                        }
                    }
                });
                Debug.WriteLine(columnData.Count);
                return columnData;
            }
        }

        public void SetColumn<T>(string worksheetName, int column, List<T> values, int startrow = 1, bool nullAll = false, int nullUpToRow = 1)
        {
            using (ExcelPackage package = new ExcelPackage(new FileInfo(_filePath)))
            {
                if (!WorksheetExists(worksheetName))
                {
                    throw new FileNotFoundException($"No worksheet with this name \"{worksheetName}\" was found to set this column.");
                }

                ExcelWorkbook excelWorkbook = package.Workbook;
                ExcelWorksheet excelWorksheet = package.Workbook.Worksheets[worksheetName];
                if (excelWorksheet == null)
                {
                    throw new FileNotFoundException($"Worksheet \"{worksheetName}\" is null");
                }
                if (excelWorksheet.Dimension == null)
                {
                    throw new InvalidOperationException($"Worksheet \"{worksheetName}\" has empty dimensions.");
                }
                List<string> columnData = new List<string>();
                if (!nullAll)
                {

                    excelWorksheet.Cells[startrow, column].LoadFromCollection(values);
                    package.Save();

                }
                else
                {
                    for (int row = startrow; row < nullUpToRow + startrow; row++)
                    {
                        SetCell(worksheetName, row, column, " ");
                        Thread.Sleep(5);
                    }
                }

            }
        }

        public List<string> GetRow(string worksheetName, int row)
        {
            using (ExcelPackage package = new ExcelPackage(new FileInfo(_filePath)))
            {
                if (!WorksheetExists(worksheetName))
                {
                    throw new FileNotFoundException($"No worksheet with this name \"{worksheetName}\" was found to get this row.");
                }

                ExcelWorkbook excelWorkbook = package.Workbook;
                ExcelWorksheet excelWorksheet = package.Workbook.Worksheets[worksheetName];
                if (excelWorksheet.Dimension == null)
                {
                    throw new InvalidOperationException($"Worksheet \"{worksheetName}\" has empty dimensions.");
                }
                List<string> rowData = new List<string>();
                for (int column = 1; column <= excelWorksheet.Dimension.Columns; column++)
                {
                    var cellValue = excelWorksheet.Cells[row, column].Text;
                    if (!string.IsNullOrWhiteSpace(cellValue))
                    {
                        rowData.Add(cellValue);
                    }
                }
                return rowData;
            }
        }

        public static List<string> GetWorksheetNames(string excelPath)
        {
            List<string> nameList = new List<string>();
            if (File.Exists(excelPath))
            {
                try
                {
                    using (ExcelPackage package = new ExcelPackage(excelPath))
                    {
                        ExcelWorkbook workbook = package.Workbook;
                        ExcelWorksheets worksheets = workbook.Worksheets;
                        foreach (var sheet in worksheets)
                        {
                            nameList.Add(sheet.Name);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error getting worksheet names.\n Error message: {ex.Message}");
                }

            }
            return nameList;

        }

        public void SaveExcel(ExcelPackage package)
        {
            if (package == null)
            {
                throw new ArgumentNullException("Package cannot be null");
            }
            try
            {
                package.Save();
            }
            catch (Exception ex)
            {
                Console.WriteLine("There was an error while saving the excel file");
                Console.WriteLine(ex.Message);
            }
            finally
            {
                package.Dispose();
            }
        }
    }
}










/*internal DataTable ReadExcel(string filePath, string worksheetName)
{
    DataTable dataTable = new DataTable();

    using (ExcelPackage package = new ExcelPackage(new FileInfo(filePath)))
    {
        if (WorksheetExists(filePath, worksheetName))
        {

        }
        }
    }

*/
