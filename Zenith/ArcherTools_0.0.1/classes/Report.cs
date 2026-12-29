using System.Collections.Concurrent;
using System.Data;
using System.Diagnostics;
using ArcherTools_0._0._1.classes.tasks;
using ArcherTools_0._0._1.forms;
using ArcherTools_0._0._1.forms.auxiliary;
using ArcherTools_0._0._1.methods.powerhouse;
using ArcherTools_0._0._1.office;
using OfficeOpenXml;
using static ArcherTools_0._0._1.DirectoryControl;

namespace ArcherTools_0._0._1.classes
{
    public enum ReportType
    {
        PalletPutaway, // Report for pallet putaway operations
        ContainerStatusReport, // Report for container status operations
    }

    public class Report : CancellableTask
    {
        public List<string>? SupportedFileTypes { get => ExtensionAllowedPerType(Type); set => throw new NotImplementedException(); } // Supported file types for reports
        public string ReportName { get; set; } = string.Empty; // Name of the report
        public string Description { get; set; } = string.Empty; // Description of the report
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow; // Date when the report was created
        public string InputFilepath { get; set; } = string.Empty; // Path to the input file for the report
        public string FileName { get; set; } = string.Empty; // Name of the report file
        public string OutputType { get; set; } = string.Empty; // Output type of the report (e.g., csv, xlsx)
        private string? filePathOverride;
        public string FilePath { get => filePathOverride == null ? Path.Combine(AppReportsFolder, $"{FileName}{(!FileName.Contains(OutputType) ? "_" + OutputType : string.Empty)}") : filePathOverride; set => filePathOverride = value; } // Full path of the report file
        ReportType Type { get; set; } // Type of the report
        public Report() : base() { }
        public Report(string reportName, string description, ReportType reportType) : base()
        {
            ReportName = reportName;
            Description = description;
            Type = reportType;
        }
        public Report(string reportName, string description, ReportType reportType, string inputFilepath) : base()
        {
            ReportName = reportName;
            Description = description;
            Type = reportType;
            InputFilepath = inputFilepath;
        }

        private static List<string> ExtensionAllowedPerType(ReportType Type)
        {
            Dictionary<ReportType, List<string>> fileTypes = new Dictionary<ReportType, List<string>>
            {
                { ReportType.PalletPutaway, new List<string> { ".csv", ".xlsx", ".pdf" } },
                { ReportType.ContainerStatusReport, new List<string> { ".txt", ".csv", ".xlsx" } }
            };
            return fileTypes.TryGetValue(Type, out var types) ? types : new List<string> { ".txt" }; // Default to txt if type not found
        }

        private void GenerateProceduralFileName(string outputType)
        {
            // Generate a procedural file name based on the report type and current date
            FileName = $"{ReportName}_{Type}_{CreatedDate:yyyyMMdd_HHmmss}{outputType}";
        }


#pragma warning disable CS1998 // Async method lacks 'await' operators and will run synchronously
        public async Task RunReportAsync(string outputType)
#pragma warning restore CS1998 // Async method lacks 'await' operators and will run synchronously
        {
            // BEGIN LOCAL FUNCTIONS
            async Task PreInit()
            {

                if (Type == ReportType.PalletPutaway)
                {
                    var GetAllowedInputExtensions = ExtensionAllowedPerType(Type);
                    var GetInputFileExtension = Path.GetExtension(InputFilepath)?.ToLowerInvariant() ?? string.Empty;
                    OutputType = outputType.ToLowerInvariant();
                    if (GetInputFileExtension.Equals(".pdf"))
                    {
                        Debug.WriteLine($"Given file is already a processed PDF file: {InputFilepath}");
                        FilePath = InputFilepath;
                        return; // If the input file is already a PDF, we can skip processing
                    }
                    GenerateProceduralFileName(outputType);
                    if (GetInputFileExtension.Equals(".csv", StringComparison.OrdinalIgnoreCase))
                    {
                        await ExcelHandler.ConvertCsvToXlsx(InputFilepath); // Convert CSV to XLSX if needed
                        InputFilepath = Path.ChangeExtension(InputFilepath, ".xlsx"); // Update the input file path to the new XLSX file
                    }
                    if (!GetAllowedInputExtensions.Contains(GetInputFileExtension))
                    {
                        throw new NotSupportedException($"Input type {GetInputFileExtension} is not supported for {Type} report.");
                    }
                    return;
                }
            }
            // END LOCAL FUNCTIONS
            if (Type == ReportType.PalletPutaway)
            {

                await PreInit();
                await GeneratePutawayReport(InputFilepath, Path.ChangeExtension(FilePath, ".xlsx")); // Generate the putaway report synchronously
                if (outputType.Equals(".pdf", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        ExcelHandler.ConvertXlsxToPdf(Path.ChangeExtension(FilePath, ".xlsx"), Path.ChangeExtension(FilePath, ".pdf")); // Convert XLSX to PDF if needed
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException($"Failed to convert report to PDF: {ex.Message}", ex);
                    }
                }

            }
            else if (Type == ReportType.ContainerStatusReport)
            {
                // Logic for generating a container status report
                // This could involve querying a database or processing data related to container statuses
            }
            else
            {
                Debug.WriteLine($"Report type {Type} is not supported.");
                throw new NotSupportedException($"Report type {Type} is not supported.");
            }
        }


        public void RunReport(string outputType)
        {
            // Run the report synchronously
            RunReportAsync(outputType).GetAwaiter().GetResult();
        }

        private async Task GeneratePutawayReport(string input_filepath, string output_filepath)
        {
            ReceivingGUI? rcvGui = ReceivingGUI.GetInstance();
            var LabelTitle = Path.GetFileNameWithoutExtension(input_filepath);
            rcvGui?.UpdateStatusLabel($"Generating Report: {LabelTitle}");
            FileInfo fileInfo = new FileInfo(output_filepath);
            ExcelPackage.License.SetNonCommercialPersonal("Kokai");
            if (!File.Exists(output_filepath))
            {

                using (ExcelPackage excelPackage = new ExcelPackage(fileInfo))
                {
                    var worksheet = excelPackage.Workbook.Worksheets.Add(Path.GetFileNameWithoutExtension(input_filepath));
                    worksheet.Cells["A2:C2"].Merge = true;
                    worksheet.Cells["A2"].Value = "TRUE LOCATIONS";
                    worksheet.Cells["A2"].Style.Font.Bold = true;
                    worksheet.Cells["A2"].Style.Font.Size = 14;
                    worksheet.Cells["A2"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    worksheet.Cells["A2"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1"].Value = $"Disclaimer: This report was generated programmatically.";
                    worksheet.Cells["A3"].Value = "CONTAINER:";
                    worksheet.Cells["B3"].Value = "LOCATION:";
                    worksheet.Cells["C3"].Value = "PALLET:";
                    worksheet.Cells[2, 1, 3, 3].Style.Font.Bold = true;
                    worksheet.Cells[2, 1, 3, 3].Style.Font.Size = 14;
                    worksheet.Cells[2, 1, 3, 3].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    worksheet.Cells[2, 1, 3, 3].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                    worksheet.Cells.AutoFitColumns();

                    excelPackage.SaveAs(output_filepath);
                }
                    ;
            }


            var OtherLocDataTable = new DataTable();
            var TrueLocDataTable = new DataTable();
            OtherLocDataTable.Columns.Add("CONTAINER", typeof(string));
            OtherLocDataTable.Columns.Add("LOCATION", typeof(string));
            OtherLocDataTable.Columns.Add("PALLET", typeof(string));
            TrueLocDataTable.Columns.Add("CONTAINER", typeof(string));
            TrueLocDataTable.Columns.Add("LOCATION", typeof(string));
            TrueLocDataTable.Columns.Add("PALLET", typeof(string));
            ExcelHandler ExHandler = new ExcelHandler(input_filepath);
            var Headers = ExHandler.GetRow(ExHandler.GetWorksheets()[0].Name, 1);
            var ImportantHeaders = new Dictionary<string, string>();
            var iterator = 1;
            foreach (var header in Headers)
            {
                if (header.Equals("location_id") || header.Equals("pallet_id") || header.Equals("rec_rel"))
                {
                    ImportantHeaders.Add(header, iterator.ToString());
                }
                iterator++;
            }
            if (ImportantHeaders.Count > 0)
            {
                var location_id = int.Parse(ImportantHeaders["location_id"]);
                var pallet_id = int.Parse(ImportantHeaders["pallet_id"]);
                var receipt_id = int.Parse(ImportantHeaders["rec_rel"]);
                var location_id_col = ExHandler.GetColumn(ExHandler.GetWorksheets()[0].Name, location_id, 2);
                var pallet_id_col = ExHandler.GetColumn(ExHandler.GetWorksheets()[0].Name, pallet_id, 2);
                var receipt_and_location = new ConcurrentDictionary<string, string>();
                var pallet_and_receipt = new ConcurrentDictionary<string, ConcurrentDictionary<string, string>>();
                var fantasy_pallet_and_receipt = new Dictionary<string, ConcurrentDictionary<string, string>>();
                using (ExcelPackage inputPackage = new ExcelPackage(new FileInfo(input_filepath)))
                {
                    var worksheet = inputPackage.Workbook.Worksheets[0];

                    var lastRow = worksheet.Dimension.End.Row;

                    for (int i = worksheet.Dimension.End.Row; i >= 1; i--)
                    {
                        if (!string.IsNullOrEmpty(worksheet.Cells[i, location_id].GetValue<string>()))
                        {
                            lastRow = i;
                            break;
                        }
                    }
                    var midrow = lastRow / 2;
                    var range = worksheet.Cells[2, location_id, lastRow, location_id];
                    OtherLocDataTable.BeginLoadData();
                    TrueLocDataTable.BeginLoadData();
                    var range_count = range.Count();

                    void ProcessRange(ExcelWorksheet ws, int startRow, int endRow)
                    {
                        for (int row = startRow; row <= endRow; row++)
                        {
                            var locationValue = ws.Cells[row, 2].GetValue<string>();
                            if (!string.IsNullOrEmpty(locationValue) && !ValidateRealLocation(locationValue))
                            {
                                // Process the location value
                                ProcessRow(ws, row);

                            }
                        }
                    }

                    void ProcessRangeReverse(ExcelWorksheet ws, int startRow, int endRow)
                    {
                        for (int row = startRow; row >= endRow; row--)
                        {
                            var locationValue = ws.Cells[row, 2].GetValue<string>();
                            if (!string.IsNullOrEmpty(locationValue) && !ValidateRealLocation(locationValue))
                            {
                                // Process the location value
                                ProcessRow(ws, row);
                            }
                        }
                    }

                    void ProcessRow(ExcelWorksheet ws, int row)
                    {
                        string locationValue = ws.Cells[row, location_id].GetValue<string>();
                        if (string.IsNullOrEmpty(locationValue)) return;

                        bool isFantasy = Inventory.IsFantasyLocation(locationValue);
                        string? palletValue = ws.Cells[row, pallet_id].GetValue<string>()?.Trim();
                        string? receiptValue = ws.Cells[row, receipt_id].GetValue<string>()?.Trim();

                        if (string.IsNullOrEmpty(palletValue) || string.IsNullOrEmpty(receiptValue)) return;

                        if (!ValidateRealLocation(locationValue) && !isFantasy)
                        {
                            lock (TrueLocDataTable)
                            {
                                TrueLocDataTable.Rows.Add(receiptValue, locationValue, palletValue);
                            }
                        }
                        else if (!ValidateRealLocation(locationValue) && isFantasy)
                        {
                            lock (OtherLocDataTable)
                            {
                                OtherLocDataTable.Rows.Add(receiptValue, locationValue, palletValue);
                            }
                        }
                    }

                    var task1 = Task.Run(() => ProcessRange(worksheet, 2, midrow));
                    var task2 = Task.Run(() => ProcessRangeReverse(worksheet, lastRow, midrow + 1));

                    Task.WaitAll(task1, task2);

                    /*foreach (var cell in range)
                    {
                        receipt_and_location.Clear();
                        var locationValue = cell.GetValue<string>();
                        rcvGui?.UpdateStatusLabel($"{LabelTitle}: Checking cell: {cell_it} of {range_count}.");
                        var IsFantasy = Inventory.IsFantasyLocation(locationValue);

                        if (!string.IsNullOrEmpty(locationValue) &&
                            !ValidateRealLocation(locationValue) && !IsFantasy)
                        {
                            var palletValue = worksheet.Cells[cell.Start.Row, pallet_id].GetValue<string>().Trim();
                            var receiptValue = worksheet.Cells[cell.Start.Row, receipt_id].GetValue<string>().Trim();

                            if (!string.IsNullOrEmpty(palletValue))
                            {
                                RealDataTable.Rows.Add(receiptValue, locationValue, palletValue);                               
                            }
                        }
                        else if (!string.IsNullOrEmpty(locationValue) &&
                            !ValidateRealLocation(locationValue) && IsFantasy)
                        {
                            var palletValue = worksheet.Cells[cell.Start.Row, pallet_id].GetValue<string>().Trim();
                            var receiptValue = worksheet.Cells[cell.Start.Row, receipt_id].GetValue<string>().Trim();
                            if (!string.IsNullOrEmpty(palletValue))
                            {
                                FantasyDataTable.Rows.Add(receiptValue, locationValue, palletValue);                               
                            }
                        }
                        cell_it++;
                    }*/
                    TrueLocDataTable.EndLoadData();
                    OtherLocDataTable.EndLoadData();
                }


                var Stopwatch = new Stopwatch();
                Stopwatch.Start();

                while (!File.Exists(output_filepath) && Stopwatch.Elapsed < TimeSpan.FromSeconds(6))
                {
                    await Task.Delay(500);
                }


                rcvGui?.UpdateStatusLabel($"{LabelTitle}: Writing to report...");
                using (ExcelPackage excelPackage = new ExcelPackage(new FileInfo(output_filepath)))
                {
                    var worksheet = excelPackage.Workbook.Worksheets[0];




                    int lastRealRow = 1;

                    for (int i = worksheet.Dimension.End.Row; i >= 1; i--)
                    {
                        if (!string.IsNullOrEmpty(worksheet.Cells[i, 1].GetValue<string>()))
                        {
                            lastRealRow = i;
                            if (!worksheet.Cells[i, 1].GetValue<string>().Contains("CONTAINER"))
                                lastRealRow = lastRealRow + 1;
                            break;
                        }
                    }

                    int row = lastRealRow + 1;

                    worksheet.Cells[row, 1].LoadFromDataTable(TrueLocDataTable, false);

                    row += TrueLocDataTable.Rows.Count;

                    var range = worksheet.Cells[2, 1, row - 1, 3];
                    foreach (var cell in range)
                    {
                        var border = cell.Style.Border;
                        border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    }



                    if (OtherLocDataTable.Rows.Count > 0)
                    {


                        worksheet.Cells[row + 1, 1, row + 1, 3].Merge = true;
                        worksheet.Cells[row + 1, 1].Value = "OTHER LOCATIONS";
                        worksheet.Cells[row + 1, 1].Style.Font.Bold = true;
                        worksheet.Cells[row + 1, 1].Style.Font.Size = 14;

                        worksheet.Cells[row + 2, 1].Value = "CONTAINER:";
                        worksheet.Cells[row + 2, 2].Value = "LOCATION:";
                        worksheet.Cells[row + 2, 3].Value = "PALLET:";
                        worksheet.Cells[row + 2, 1, row + 2, 3].Style.Font.Bold = true;
                        worksheet.Cells[row + 2, 1, row + 2, 3].Style.Font.Size = 14;
                        worksheet.Cells[row + 2, 1, row + 2, 3].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                        worksheet.Cells[row + 2, 1, row + 2, 3].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                        worksheet = excelPackage.Workbook.Worksheets[0];

                        row = worksheet.Dimension.End.Row; // Start writing after the last row of real locations

                        worksheet.Cells[row, 1].LoadFromDataTable(OtherLocDataTable, false);

                        row += OtherLocDataTable.Rows.Count + 1;




                        range = worksheet.Cells[2, 1, row - 1, 3];
                        foreach (var cell in range)
                        {
                            var border = cell.Style.Border;
                            border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        }
                    }
                    worksheet.Cells.AutoFitColumns();
                    excelPackage.Save();
                }

            }
            else
            {
                DisplayMessageBox.Show("Message", "No valid headers found.");
            }
        }



        private bool ValidateRealLocation(string location)
        {
            var split_loc = location.Split('-');
            if (split_loc.Length == 4)
            {
                int string_as_int = 0;
                if (int.TryParse(split_loc[0], out string_as_int) && int.TryParse(split_loc[1], out string_as_int) && int.TryParse(split_loc[2], out string_as_int))
                {
                    if (char.IsDigit(split_loc[3][0]) && char.IsLetter(split_loc[3][1]))
                    {
                        return true;
                    }

                }
            }
            return false;
        }

    }
}