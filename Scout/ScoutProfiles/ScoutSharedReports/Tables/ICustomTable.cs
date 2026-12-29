using OfficeOpenXml;
using ScoutProfiles.Attributes;
using System.Data;
using System.Text.Json.Serialization;

namespace ScoutProfiles.Tables
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(XPerYTable), nameof(XPerYTable))]
    [JsonDerivedType(typeof(SumOfXByYTable), nameof(SumOfXByYTable))]
    public interface ICustomTable
    {
        [JsonIgnore]
        DataTable SourceDataTable { get; set; }
        [JsonIgnore]
        DataTable? ProcessedDataTable { get; set; }
        [JsonIgnore]
        DataTable? PostProcessedDataTable { get; set; }
        [DynamicControlDisplay]
        ConditionalExpression? ConditionalExpression { get; set; }
        string ExcelStartAddress { get; set; }
        string ExcelEndAddress { get; set; }
        void ProcessTable();
        void PostProcessTable(ExcelPackage? excelPackage = null, string? WorksheetName = null);
    }
}
