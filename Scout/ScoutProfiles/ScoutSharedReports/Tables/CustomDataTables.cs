using OfficeOpenXml;
using ScoutProfiles.Attributes;
using ScoutProfiles.Extensions;
using System.Data;
using System.Diagnostics;
using System.Text.Json.Serialization;

namespace ScoutProfiles.Tables
{
    public class CustomDataTables
    {
    }


    public class SumOfXByYTable : ICustomTable
    {
        [JsonIgnore]
        public DataTable SourceDataTable { get; set; }
        [DynamicControlDisplay]
        public string ColumnToSum { get; set; }
        [DynamicControlDisplay]
        public string ColumnToGroup { get; set; }
        [JsonIgnore]
        public DataTable? ProcessedDataTable { get; set; }
        [JsonIgnore]
        public DataTable? PostProcessedDataTable { get; set; }
        [DynamicControlDisplay]
        public ConditionalExpression? ConditionalExpression { get; set; }
        public string ExcelStartAddress { get; set; }
        public string ExcelEndAddress { get; set; }

        public SumOfXByYTable(DataTable sourceDataTable, string columnToSum, string columnToGroup) : this()
        {
            SourceDataTable = sourceDataTable;
            ColumnToSum = columnToSum;
            ColumnToGroup = columnToGroup;
        }

        public override string ToString()
        {
            return $"{ColumnToSum}_{ColumnToGroup}";
        }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        public SumOfXByYTable()
        {
            ConditionalExpression = new ConditionalExpression() { BoundTable = this };
        }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

        public void ProcessTable()
        {
            DataTable newDt = new DataTable();

            newDt.TableName = $"SumOf{ColumnToSum}By{ColumnToGroup}";

            newDt.Columns.Add(ColumnToGroup);
            var sumColumn = newDt.Columns.Add($"sum_of_{ColumnToSum}_by_{ColumnToGroup}", typeof(decimal));

            var enumerableDt = SourceDataTable?.AsEnumerable();

            var query = enumerableDt?
                .GroupBy(x => x[ColumnToGroup])
                .Select(r =>
                {
                    var row = newDt.NewRow();
                    var key = r.Key;
                    row[ColumnToGroup] = r.Key;
                    row[sumColumn] = r.Sum(x => Convert.ToInt32(x[ColumnToSum]));
                    return row;
                });

            if (query == null)
                throw new ArgumentNullException("Data table query returned null");

            foreach (var row in query)
            {
                newDt.Rows.Add(row);
            }
            var grandTotalRow = newDt.NewRow();
            grandTotalRow[ColumnToGroup] = "Grand Total:";
            grandTotalRow[sumColumn] = newDt.Rows.Cast<DataRow>().Select(x => Convert.ToInt32(x[sumColumn])).Sum();
            newDt.Rows.Add(grandTotalRow);
            ProcessedDataTable = newDt;
        }

        public void PostProcessTable(ExcelPackage? excelPackage = null, string? WorksheetName = null)
        {

            /*if (excelPackage != null && !string.IsNullOrWhiteSpace(WorksheetName))
            {
                var workbook = excelPackage.Workbook;
                var worksheetToProcess = workbook.Worksheets[WorksheetName];
                var FirstCell = worksheetToProcess.Cells[ExcelStartAddress];
                var FcBkgdColor = FirstCell.Style;
                var LastCell = worksheetToProcess.Cells[ExcelEndAddress];
                LastCell.Style.Font.Name = FirstCell.Style.Font.Name;
                LastCell.Style.Font.Size = FirstCell.Style.Font.Size;
                LastCell.Style.Font.Bold = FirstCell.Style.Font.Bold;
                LastCell.Style.Font.Italic = FirstCell.Style.Font.Italic;
                if (FirstCell.Style.Font.Color.Rgb != null)
                {
                    var fontColor = ColorTranslator.FromHtml("#" + FirstCell.Style.Font.Color.Rgb);
                    LastCell.Style.Font.Color.SetColor(fontColor);
                    Debug.WriteLine("first cell not null");
                }

                // Copy fill (background color)
                if (FirstCell.Style.Fill.PatternType != ExcelFillStyle.None &&
                    FirstCell.Style.Fill.BackgroundColor.Rgb != null)
                {
                    LastCell.Style.Fill.PatternType = FirstCell.Style.Fill.PatternType;
                    var bgColor = ColorTranslator.FromHtml("#" + FirstCell.Style.Fill.BackgroundColor.Rgb);
                    LastCell.Style.Fill.BackgroundColor.SetColor(bgColor);
                    Debug.WriteLine("copied");
                }
                else if (FirstCell.Style.Fill.BackgroundColor.Rgb != null)
                {
                    // fallback: force solid fill
                    LastCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    var bgColor = ColorTranslator.FromHtml("#" + FirstCell.Style.Fill.BackgroundColor.Rgb);
                    LastCell.Style.Fill.BackgroundColor.SetColor(bgColor);
                    Debug.WriteLine("oh no");
                }

                excelPackage.Save();
                Debug.WriteLine("processed");
            }*/
        }
    }

    public class XPerYTable : ICustomTable
    {
        [JsonIgnore]
        public DataTable SourceDataTable { get; set; }
        [DynamicControlDisplay]
        public string[] ColumnsToGroup { get; set; }
        [DynamicControlDisplay]
        public string ColumnToAverage { get; set; }
        [DynamicControlDisplay]
        public string ByproductColumnName { get; set; }
        [JsonIgnore]
        public DataTable? ProcessedDataTable { get; set; }
        [JsonIgnore]
        public DataTable? PostProcessedDataTable { get; set; }
        [DynamicControlDisplay]
        public ConditionalExpression? ConditionalExpression { get; set; }
        public string ExcelStartAddress { get; set; }
        public string ExcelEndAddress { get; set; }

        public XPerYTable(DataTable sourceDataTable, string[] columnsToGroup, string columnToAverage, string byproductColumnName) : this()
        {
            SourceDataTable = sourceDataTable;
            ColumnsToGroup = columnsToGroup;
            ColumnToAverage = columnToAverage;
            ByproductColumnName = byproductColumnName;
        }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        public XPerYTable()
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        {
            ConditionalExpression = new ConditionalExpression() { BoundTable = this };
        }

        public void ProcessTable()
        {
            DataTable newDt = SourceDataTable.Clone();

            newDt.TableName = $"{ColumnToAverage}_per_hour";

            var hoursTotalCol = newDt.Columns.Add(ByproductColumnName, typeof(decimal));

            var averageResultCol = newDt.Columns.Add($"{ColumnToAverage}_per_hour", typeof(decimal));

            var enumerableDt = SourceDataTable.AsEnumerable();

            var timeColumn = SourceDataTable.Columns.OfType<DataColumn>().FirstOrDefault(x => x.ColumnName.Contains("time", StringComparison.OrdinalIgnoreCase))?.ColumnName;

            var query = enumerableDt
                // Here we select the rows we want, the key of this group is a joined list of all the column names to group in the table
                // The join is necessary, these are the names of the columns we are going to group and access
                .GroupBy(x => string.Join("|", ColumnsToGroup.Select(c => x[c])))
                .Select(g =>
                {
                    var row = newDt.NewRow();
                    // Splits the key so we can access the column names
                    var keyParts = g.Key.Split('|');


                    var TimeHashSet = new HashSet<string>();
                    var HourHashSet = new HashSet<int>();

                    foreach (DataRow item in g)
                    {
                        TimeHashSet.Add(item[timeColumn!].ToString() ?? string.Empty);
                    }
                    foreach (var hash in TimeHashSet)
                    {
                        var Hour = hash[..hash.IndexOf(':')];
                        var parseRes = int.TryParse(Hour, out int hour);

                        if (parseRes)
                            HourHashSet.Add(hour);
                    }
                    TimeHashSet.Clear();
                    var HighestHour = HourHashSet.Max();
                    var LowestHour = HourHashSet.Min();

                    //var otherColumns = dt.Columns.OfType<DataColumn>().Select(x => x.ColumnName).Where(x => !groupColumns.Contains(x) && x != columnToDivide);

                    var AverageTime = Math.Max(1, HighestHour - LowestHour);
                    Debug.WriteLine($"average time: {AverageTime} = {HighestHour} - {LowestHour}");

                    // Fills all the grouped rows in the table with their respective values
                    // Note that these are all the rows passed in the GroupBy part of the query
                    for (int i = 0; i < keyParts.Length; i++)
                    {
                        row[ColumnsToGroup[i]] = keyParts[i];
                    }
                    var sum = g.Sum(x => Convert.ToDouble(x[ColumnToAverage]));
                    row[averageResultCol] = Convert.ToInt32((int)Math.Ceiling(sum / AverageTime));
                    row[ByproductColumnName] = AverageTime;
                    return row;
                });

            foreach (var row in query)
            {
                newDt.Rows.Add(row);
            }
            newDt.RemoveEmptyColumns();
            ProcessedDataTable = newDt;
        }

        public void PostProcessTable(ExcelPackage? excelPackage = null, string? WorksheetName = null)
        {
        }
    }
}
