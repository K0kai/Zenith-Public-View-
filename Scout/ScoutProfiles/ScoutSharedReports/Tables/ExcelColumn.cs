using ScoutProfiles.Attributes;

namespace ScoutProfiles.Tables
{
    public class ExcelColumn
    {
        [DynamicControlDisplay]
        public string Header { get; set; } = string.Empty;
        [DynamicControlDisplay]
        public string Renamed { get; set; } = string.Empty;
        [DynamicControlDisplay]
        public PivotCategoryEnum PivotCategory { get; set; } = PivotCategoryEnum.None;
        [DynamicControlDisplay]
        public DataTypeEnum DataType { get; set; } = DataTypeEnum.String;
        public ConditionalExpression? ConditionalExpression { get; set; } = null;
        [DynamicControlDisplay]
        public bool GroupBy { get; set; } = false;
        public bool Unique { get; set; } = false;

        public ExcelColumn() { }

        public enum DataTypeEnum
        {
            String,
            Integer,
            Decimal,
            Date,
            Time,
            Boolean
        }
        public enum PivotCategoryEnum
        {
            None,
            DataField,
            RowField,
            ColumnField
        }

        public override string ToString()
        {
            return Header;
        }

    }
}
