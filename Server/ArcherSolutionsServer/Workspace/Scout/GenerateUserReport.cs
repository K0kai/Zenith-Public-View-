using ArcherSolutionsServer.Connection;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using ScoutProfiles.Enums;
using ScoutProfiles.Tables;
using ScoutProfiles.User;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using static ScoutProfiles.User.EmployeeTopLevel;
using static ScoutProfiles.User.UserReport;

namespace ArcherSolutionsServer.Workspace.Scout
{
    public static class GenerateUserReport
    {
        public static byte[] MakeReport(UserReport? report, IFormFile file)
        {
            if (report == null)
            {
                Console.WriteLine($"[{ServerProperties.GetServerTime()}] User report was null");
                return new byte[0];
            }

            using var Ms = new MemoryStream();
            file.CopyTo(Ms);
            var FileBytes = Ms.ToArray();
            var FileName = Path.GetFileNameWithoutExtension(file.FileName);
            byte[] reportBytes;


            var Settings = report.Settings;
            var Employees = report.Employees;

            var CheckActivityTime = string.IsNullOrWhiteSpace(Settings?.ActivityTime) ? false : true;


            report.SplitActivityToRange();
            report.SyncTime();

            Debug.WriteLine($"Search for activity time: {Settings?.ActivityTime}");
            Debug.WriteLine($"Search for users: {string.Join(',', Employees.Select(x => x.Username).ToList())}");

            bool IsIntegerColumn(DataTable table, string columnName)
            {
                if (!table.Columns.Contains(columnName))
                    return false;

                foreach (DataRow row in table.Rows)
                {
                    var value = row[columnName]?.ToString();
                    if (!string.IsNullOrWhiteSpace(value) && !int.TryParse(value, out _))
                    {
                        return false; // Found a non-integer
                    }
                }
                return true;
            }

            DataTable MergeDataTable(DataTable dt, string[] groupColumns, string[] sumColumns)
            {
                var query = dt.AsEnumerable()
                    .GroupBy(r => string.Join("|", groupColumns.Select(c => r[c])))
                    .Select(g =>
                    {
                        var row = dt.NewRow();
                        var keyParts = g.Key.Split('|');

                        for (int i = 0; i < groupColumns.Length; i++)
                            row[groupColumns[i]] = keyParts[i];

                        for (int i = 0; i < sumColumns.Length; i++)
                        {
                            row[sumColumns[i]] = g.Sum(r => Convert.ToInt32(r[sumColumns[i]]));
                        }

                        return row;
                    });

                DataTable result = dt.Clone();
                foreach (var r in query)
                    result.Rows.Add(r.ItemArray);

                return result;
            }


            void ConvertColumnToInt(DataTable table, string columnName)
            {
                string tempName = columnName + "_tmp";
                table.Columns.Add(tempName, typeof(int));

                foreach (DataRow row in table.Rows)
                {
                    var str = row[columnName]?.ToString();
                    if (int.TryParse(str, out int num))
                        row[tempName] = num;
                }

                int ordinal = table.Columns[columnName]!.Ordinal;
                table.Columns.Remove(columnName);
                table.Columns[tempName]!.ColumnName = columnName;
                table.Columns[columnName]!.SetOrdinal(ordinal);
            }

            ExcelPackage.License.SetNonCommercialPersonal("Kokai");
            var TableHeaders = Settings?.Headers;
            var TableFilterHeaders = Settings.Filters.Select(x => x.Column).ToList();
            DataTable ReportDataTable = new DataTable();
            ReportDataTable.BeginLoadData();
            using (var excelPackage = new ExcelPackage(Ms))
            {

                var Workbook = excelPackage.Workbook;

                if (Workbook.Worksheets.FirstOrDefault(x => x.Name == "Report") != null)
                    Workbook.Worksheets.Delete("Report");

                Workbook.Worksheets.Add("Report");
                var ReportWorksheet = Workbook.Worksheets["Report"];
                Workbook.Worksheets.MoveBefore("Report", FileName);
                ReportWorksheet.View.TabSelected = true;
                var DataWorksheet = Workbook.Worksheets[FileName];
                var FirstCells = DataWorksheet.Cells[1, 1, 1, DataWorksheet.Dimension.End.Column];
                var ColumnWithIndex = new Dictionary<string, int>();
                foreach (var cell in FirstCells)
                {
                    var value = cell.Value;
                    var valueAsString = value.ToString()?.Trim();

                    if (string.IsNullOrEmpty(valueAsString))
                        continue;

                    var IsWantedHeader = TableHeaders?.Select(x => x.Header).Contains(valueAsString) ?? false;
                    var IsFilterHeader = TableFilterHeaders.Contains(valueAsString);

                    if (!string.IsNullOrWhiteSpace(valueAsString) && TableHeaders != null && (IsWantedHeader || IsFilterHeader))
                    {
                        var Range = DataWorksheet.Cells[cell.Start.Column, cell.Start.Row + 1, DataWorksheet.Dimension.End.Row, cell.Start.Column];
                        ColumnWithIndex.Add(valueAsString, cell.Start.Column);
                        if (IsWantedHeader)
                            ReportDataTable.Columns.Add(valueAsString);

                    }
                }
                bool FilterByExpr(string columnName, int row, Func<string, bool> expr)
                {
                    var ColumnIndex = ColumnWithIndex[columnName];
                    var cell = DataWorksheet.Cells[row, ColumnIndex];
                    var cellValue = cell.Value.ToString() ?? string.Empty;
                    //Debug.WriteLine($"Filter {columnName}: expression value: {expr.Target} cell: {cellValue} result: {expr(cellValue)}");
                    return expr(cellValue);
                }

                // Blacklist filter method
                bool FilterByBlacklist(int row, Filter[]? filters = null)
                {
                    // Only consider the columns that have blacklist filters
                    if (filters == null)
                        filters = Settings?.Filters.ToArray();

                    if (filters == null)
                        return true;

                    var blacklistColumns = filters
                        .Where(f => f.Filters.Any(v => v.FilterType == Filter.FilterTypeEnum.Blacklist))
                        .Select(f => f.Column)
                        .ToHashSet();

                    foreach (var colName in blacklistColumns)
                    {
                        if (!ColumnWithIndex.TryGetValue(colName, out int colIndex))
                            continue;

                        var cellValue = DataWorksheet.Cells[row, colIndex].Value?.ToString()?.Trim() ?? string.Empty;
                        var columnFilters = filters.Where(f => f.Column == colName).SelectMany(f => f.Filters)
                                                   .Where(f => f.FilterType == Filter.FilterTypeEnum.Blacklist);

                        foreach (var filter in columnFilters)
                        {
                            bool matches = false;

                            switch (filter.Method)
                            {
                                case Filter.FilterMethodEnum.Equals:
                                    matches = filter.Values.Any(v => v.Equals(cellValue, StringComparison.OrdinalIgnoreCase));
                                    break;
                                case Filter.FilterMethodEnum.StartsWith:
                                    matches = filter.Values.Any(v => cellValue.StartsWith(v, StringComparison.OrdinalIgnoreCase));
                                    break;
                                case Filter.FilterMethodEnum.EndsWith:
                                    matches = filter.Values.Any(v => cellValue.EndsWith(v, StringComparison.OrdinalIgnoreCase));
                                    break;
                                case Filter.FilterMethodEnum.Contains:
                                    matches = filter.Values.Any(v => cellValue.Contains(v, StringComparison.OrdinalIgnoreCase));
                                    break;
                            }

                            if (matches)
                                return true; // row fails if any blacklist filter matches
                        }
                    }

                    return false; // row passes all blacklist checks
                }


                // Whitelist filter method
                bool FilterByWhitelist(int row, Filter[]? filters = null)
                {
                    if (filters == null)
                        filters = Settings?.Filters.ToArray();
                    // Only consider the columns that have whitelist filters

                    if (filters == null)
                        return false;

                    var whitelistColumns = filters
                        .Where(f => f.Filters.Any(v => v.FilterType == Filter.FilterTypeEnum.Whitelist))
                        .Select(f => f.Column)
                        .ToHashSet();

                    foreach (var colName in whitelistColumns)
                    {
                        if (!ColumnWithIndex.TryGetValue(colName, out int colIndex))
                            continue;

                        var cellValue = DataWorksheet.Cells[row, colIndex].Value?.ToString()?.Trim() ?? string.Empty;
                        var columnFilters = filters.Where(f => f.Column == colName).SelectMany(f => f.Filters)
                                                   .Where(f => f.FilterType == Filter.FilterTypeEnum.Whitelist);

                        bool columnPasses = true;

                        foreach (var filter in columnFilters)
                        {
                            switch (filter.Method)
                            {
                                case Filter.FilterMethodEnum.Equals:
                                    if (!filter.Values.Any(v => v.Equals(cellValue, StringComparison.OrdinalIgnoreCase)))
                                        columnPasses = false;
                                    break;
                                case Filter.FilterMethodEnum.StartsWith:
                                    if (!filter.Values.Any(v => cellValue.StartsWith(v, StringComparison.OrdinalIgnoreCase)))
                                        columnPasses = false;
                                    break;
                                case Filter.FilterMethodEnum.EndsWith:
                                    if (!filter.Values.Any(v => cellValue.EndsWith(v, StringComparison.OrdinalIgnoreCase)))
                                        columnPasses = false;
                                    break;
                                case Filter.FilterMethodEnum.Contains:
                                    if (!filter.Values.Any(v => cellValue.Contains(v, StringComparison.OrdinalIgnoreCase)))
                                        columnPasses = false;
                                    break;
                            }

                            if (!columnPasses)
                                break; // column fails to pass if one of the filters didn't match.
                        }

                        if (!columnPasses)
                            return false; // row fails if any column fails
                    }

                    return true; // row passes all whitelist columns
                }

                bool Contains(int row, IEnumerable<string?> filterValues)
                {

                    foreach (var col in ColumnWithIndex.Keys.ToList())
                    {
                        if (Settings?.IncludeUsersNotInList ?? false)
                        {
                            if ((col.Contains("usr") || col.Contains("user")) && col.Contains("id"))
                                return true;
                        }

                        var ColumnIndex = ColumnWithIndex[col];
                        var cell = DataWorksheet.Cells[row, ColumnIndex];
                        var HasUsername = filterValues.Contains(cell.Value) || filterValues.Contains(cell.Text.Trim());
                        if (HasUsername)
                            return HasUsername;
                    }
                    return false;
                }
                string? BashTimeSpans(string? timeSpan)
                {
                    try
                    {
                        var DateTimeParse = DateTime.TryParse(timeSpan, out var dtTime);

                        if (DateTimeParse)
                            return dtTime.ToString("HH:00:00");

                        var IntTryParse = int.TryParse(timeSpan, out var _);

                        if (IntTryParse)
                            return null;

                        var Today = DateTime.Today;

                        var ParseTimeSpan = TimeSpan.TryParse(timeSpan, out var time);
                        var TodayWithTime = DateTime.Today.Add(time);
                        return ParseTimeSpan ? TodayWithTime.ToString("HH:00:00") : null;
                    }
                    catch
                    {
                        return null;
                    }
                }
                string? FindAndConvertUsernames(string? username)
                {
                    if (int.TryParse(username, out var _))
                        return username;
                    if (double.TryParse(username, out var _))
                        return username;

                    Employees.TryGetFullName(username ?? "#############", out string? realname);
                    return realname ?? username;
                }
                void ProcessRow(int r)
                {
                    var dtRow = ReportDataTable.NewRow();

                    foreach (var columnKvp in ColumnWithIndex)
                    {
                        var c = columnKvp.Value;
                        var cName = columnKvp.Key;

                        var cell = DataWorksheet.Cells[r, c];
                        var cellValue = cell.Value;
                        var finalValue = cellValue;

                        var IsTimeChecked = false;
                        foreach (var column in Settings?.Headers.Where(x => x.DataType == ScoutProfiles.Tables.ExcelColumn.DataTypeEnum.Time)!)
                        {
                            IsTimeChecked = CheckActivityTime && !FilterByExpr(column.Header, r, t => CheckIfInTimeRange(t, Settings));
                            if (IsTimeChecked)
                                break;
                        }

                        if (IsTimeChecked)
                        {
                            continue;
                        }


                        finalValue = FindAndConvertUsernames(finalValue?.ToString());
                        finalValue = BashTimeSpans(cellValue?.ToString()) ?? finalValue;

                        if (dtRow.Table.Columns.Contains(cName))
                            dtRow[cName] = finalValue;


                    }
                    var IsEmpty = dtRow?.ItemArray.All(x => x == null || string.IsNullOrWhiteSpace(x.ToString())) ?? true;
                    if (!IsEmpty && dtRow != null)
                    {
                        ReportDataTable.Rows.Add(dtRow);
                    }
                }

                for (int r = 2; r <= DataWorksheet.Dimension.End.Row; r++)
                {
                    var containsUsername = Contains(r, Employees.Select(x => x.Username).ToList() ?? []);
                    var filterByBlacklist = FilterByBlacklist(r);
                    var filterByWhitelist = FilterByWhitelist(r);

                    if (!containsUsername || filterByBlacklist || !filterByWhitelist)
                        continue;

                    ProcessRow(r);

                }
                foreach (var columnName in ColumnWithIndex.Keys.ToList())
                {
                    if (IsIntegerColumn(ReportDataTable, columnName))
                    {
                        //Debug.WriteLine($"Found integer only column: {columnName}");
                        ConvertColumnToInt(ReportDataTable, columnName);
                    }
                }

                if (Settings?.MergeDuplicatesAndSum ?? false)
                {
                    ReportDataTable = MergeDataTable(ReportDataTable, Settings.Headers.Where(x => x.GroupBy).Select(x => x.Header).ToArray(), Settings.Headers.Where(x => !x.GroupBy && x.DataType == ScoutProfiles.Tables.ExcelColumn.DataTypeEnum.Integer || x.DataType == ScoutProfiles.Tables.ExcelColumn.DataTypeEnum.Decimal).Select(x => x.Header).ToArray());
                }
                foreach (var CstTable in Settings?.CustomTables ?? new List<ICustomTable>())
                {
                    CstTable.SourceDataTable = ReportDataTable;
                    CstTable.ProcessTable();
                    CstTable.PostProcessTable();
                }

                void ApplyConditionalExpression(ExcelRange CfRange, string Formula, ExcelWorksheet Worksheet)
                {
                    var cf = ReportWorksheet.ConditionalFormatting.AddExpression(ReportWorksheet.Cells[CfRange.Start.Row, CfRange.Start.Column, CfRange.End.Row, CfRange.End.Column]);
                    cf.Formula = Formula;
                    cf.Style.Font.Color.Color = Color.Yellow;
                    cf.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    cf.Style.Fill.BackgroundColor.Color = Color.FromArgb(192, 0, 0);
                    cf.PivotTable = true;
                }

                void AddTableToSheet(DataTable dt, ExcelWorksheet Worksheet, ExcelAddress StartAddress, bool PrintHeaders = false)
                {
                    var StartRow = StartAddress.Start.Row;
                    var StartColumn = StartAddress.Start.Column;
                    var TableColumns = dt.Columns.Count;
                    var TableRows = dt.Rows.Count;

                    int[] firstCell = new int[2];
                    int[] lastCell = new int[2];
                    if (PrintHeaders)

                    {
                        for (int i = 0; i < TableColumns; i++)
                        {
                            var c = i + StartAddress.Start.Column;
                            var currentCell = ReportWorksheet.Cells[StartRow, c];
                            currentCell.Value = dt.Columns[i].ColumnName;
                            if (i == 0)
                            {
                                firstCell[1] = c;
                            }
                            else
                            {
                                lastCell[1] = c;
                            }
                        }
                        StartRow++;
                    }

                    firstCell[0] = StartRow - 1;
                    lastCell[0] = StartRow - 1;

                    if (TableRows > 0)
                    {
                        for (int i = 0; i < TableRows; i++)
                        {
                            for (int x = 0; x < TableColumns; x++)
                            {
                                var r = StartRow + i;
                                var c = x + StartColumn;
                                var dtTableValue = dt.Rows[i][x];
                                var currentCell = ReportWorksheet.Cells[r, c];
                                currentCell.Value = dtTableValue;

                                if (i == 0 && x == 0)
                                {
                                    firstCell[0] = r - 1; firstCell[1] = c; Debug.WriteLine($"first cell\nr:{r} | c:{c}");
                                }
                                if (i == TableRows - 1 && x == TableColumns - 1)
                                {
                                    lastCell[0] = r; lastCell[1] = c; Debug.WriteLine($"last cell\nr:{r} | c:{c}");
                                }

                            }

                        }
                    }

                    var SumExcelTable = ReportWorksheet.Tables.Add(ReportWorksheet.Cells[firstCell[0], firstCell[1], lastCell[0], lastCell[1]], $"{dt.TableName}");
                    SumExcelTable.TableStyle = Settings.TableStyle;
                }

                void WriteIndentedReport(DataTable dt, string[] rowFields, string[] dataFields)
                {
                    foreach (var col in Settings?.Headers.Where(x => x.DataType == ScoutProfiles.Tables.ExcelColumn.DataTypeEnum.Time)!)
                    {
                        dt.ConvertDateTimeToFormat(col.Header);
                    }

                    ReportWorksheet.Cells.LoadFromDataTable(dt, true);
                    var dataRange = ReportWorksheet.Cells[1, 1, dt.Rows.Count + 1, dt.Columns.Count];
                    var SourceTable = ReportWorksheet.Tables.Add(dataRange, "SourceTable");
                    SourceTable.TableStyle = Settings.TableStyle;

                    if (SourceTable.Columns.FirstOrDefault(x => x.Name == "usr_id") != null && SourceTable.Columns.FirstOrDefault(x => x.Name == "pieces") != null)
                    {
                        var usr_idCol = SourceTable.Columns["usr_id"];
                        var pieces_Col = SourceTable.Columns["pieces"];

                        var pieces_ColIndex = pieces_Col.Position + SourceTable.Address.Start.Column;
                        var usr_idColIndex = usr_idCol.Position + SourceTable.Address.Start.Column;

                        ApplyConditionalExpression(ReportWorksheet.Cells[SourceTable.Address.Start.Row, usr_idColIndex, SourceTable.Address.End.Row, usr_idColIndex], $"{ReportWorksheet.Cells[SourceTable.Address.Start.Row, pieces_ColIndex].Address}<100", ReportWorksheet);
                    }
                    var PivotTableRowFieldCount = 0;
                    var PivotTableDataFieldCount = 0;
                    var PivotTableColumnFieldCount = 0;
                    if (dt.Rows.Count >= 2)
                    {
                        var PivotTable = ReportWorksheet.PivotTables.Add
                            (
                            ReportWorksheet.Cells[dt.Rows.Count + 3, 1],
                            dataRange,
                            "ScoutReport"
                            );
                        PivotTable.DataOnRows = true;
                        PivotTable.PivotTableStyle = Settings.PivotTableStyle;


                        foreach (var rowField in rowFields)
                        {
                            PivotTable.RowFields.Add(PivotTable.Fields[rowField]);
                        }
                        foreach (var dataField in dataFields)
                        {
                            PivotTable.DataFields.Add(PivotTable.Fields[dataField]);
                        }
                        PivotTableRowFieldCount = PivotTable.RowFields.Count;
                        PivotTableDataFieldCount = PivotTable.DataFields.Count;
                        PivotTableColumnFieldCount = PivotTable.ColumnFields.Count;
                    }

                    var AuxiliaryTableColOffset = 1;
                    var AuxiliaryTableRowOffset = 0;

                    var AuxiliaryTablesStartRow = ReportWorksheet.Dimension.End.Row + 3;
                    var AuxiliaryTablesStartCol = PivotTableRowFieldCount + PivotTableDataFieldCount + PivotTableColumnFieldCount + AuxiliaryTableColOffset;

                    var ProcessedTables = Settings.CustomTables.Where(x => x.ProcessedDataTable != null && x.ProcessedDataTable.Rows.Count > 0).ToList();

                    for (int i = 0; i < ProcessedTables.Count; i++)
                    {
                        var tbl = ProcessedTables[i];
                        AddTableToSheet(tbl.ProcessedDataTable!, ReportWorksheet, ReportWorksheet.Cells[AuxiliaryTablesStartRow + AuxiliaryTableRowOffset, AuxiliaryTablesStartCol + AuxiliaryTableColOffset], PrintHeaders: true);
                        tbl.ExcelStartAddress = ReportWorksheet.Cells[AuxiliaryTablesStartRow + AuxiliaryTableRowOffset, AuxiliaryTablesStartCol + AuxiliaryTableColOffset].Address;
                        AuxiliaryTableRowOffset += tbl.ProcessedDataTable!.Rows.Count + 3;
                        tbl.ExcelEndAddress = ReportWorksheet.Cells[AuxiliaryTablesStartRow + AuxiliaryTableRowOffset - 3, AuxiliaryTablesStartCol + AuxiliaryTableColOffset].Address;
                        excelPackage.Workbook.Calculate();
                        excelPackage.Save();
                        tbl.PostProcessTable(excelPackage, ReportWorksheet.Name);
                    }

                    var TablesWithExpression = Settings.CustomTables.Where(x => x.ConditionalExpression != null && !string.IsNullOrWhiteSpace(x.ConditionalExpression?.Formula) && !string.IsNullOrWhiteSpace(x.ConditionalExpression?.ColumnToApply)).ToList();

                    for (int i = 0; i < TablesWithExpression.Count; i++)
                    {
                        var tbl = TablesWithExpression[i];
                        var CE = tbl.ConditionalExpression!;
                        var tblName = tbl.ProcessedDataTable!.TableName;
                        if (!ReportWorksheet.Tables.Any(x => x.Name == tblName))
                            continue;
                        var excelTable = ReportWorksheet.Tables[tblName];
                        var colIndex = excelTable.Columns[tbl.ConditionalExpression!.ColumnToApply!].Position + excelTable.Address.Start.Column;

                        var SplitFormula = CE.Formula.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (var word in SplitFormula)
                        {
                            if (word.Contains('(') || word.Contains(')') || word.Contains('=') || word.Contains('<') || word.Contains('>') || word.Equals("AND", StringComparison.OrdinalIgnoreCase) || word.Equals("OR", StringComparison.OrdinalIgnoreCase) || word.Equals("NOT", StringComparison.OrdinalIgnoreCase))
                                continue;
                            if (excelTable.Columns.Any(x => x.Name == word))
                            {
                                var wordColIndex = excelTable.Columns[word].Position + excelTable.Address.Start.Column;
                                CE.SetDecipheredFormula(CE.Formula.Replace(word, ReportWorksheet.Cells[excelTable.Address.Start.Row, wordColIndex].Address));
                            }
                        }
                        ApplyConditionalExpression(ReportWorksheet.Cells[excelTable.Address.Start.Row, colIndex, excelTable.Address.End.Row, colIndex], CE.GetDecipheredFormula(), ReportWorksheet);
                    }
                }



                ReportDataTable.EndLoadData();
                WriteIndentedReport(ReportDataTable, Settings!.Headers.Where(x => x.PivotCategory == ScoutProfiles.Tables.ExcelColumn.PivotCategoryEnum.RowField).Select(x => x.Header).ToArray(), Settings!.Headers.Where(x => x.PivotCategory == ScoutProfiles.Tables.ExcelColumn.PivotCategoryEnum.DataField).Select(x => x.Header).ToArray());
                ReportWorksheet.Calculate();
                ReportWorksheet.Cells.AutoFitColumns();
                using (var outMs = new MemoryStream())
                {
                    excelPackage.SaveAs(outMs);
                    outMs.Position = 0;
                    reportBytes = outMs.ToArray();
                }
            }
            Debug.WriteLine("Saved excel package");
            return reportBytes;
        }

        public static bool CheckIfInTimeRange(object hour, UserReportSettings? Settings)
        {
            int hourInt = 0;
            if (hour is string hourString)
            {
                if (hourString.Contains(':'))
                    hourString = hourString.Substring(0, hourString.IndexOf(':'));
                int.TryParse(hourString, out hourInt);
            }
            else if (hour is int intHour)
                hourInt = intHour;
            else return false;

            //Debug.WriteLine($"Hour: {hourInt}");

            if (Settings?.ActivityRange != null)
            {
                var hour1Parse = int.TryParse(Settings?.ActivityRange?[0], out int hour1);
                var hour2Parse = int.TryParse(Settings?.ActivityRange?[1], out int hour2);

                //Debug.WriteLine($"{hour1Parse} {hour2Parse} {hourInt >= hour1} {hourInt <= hour2}");

                return hour1Parse && hour2Parse && (hourInt >= hour1 && hourInt <= hour2);
            }
            else
            {
                var ActivityHour = Settings?.ActivityTime.Substring(0, Settings.ActivityTime.IndexOf(':'));
                var parseRes = int.TryParse(ActivityHour, out int actHour);
                return parseRes && hourInt == actHour;
            }
        }

    }
}
