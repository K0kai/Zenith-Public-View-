using ScoutProfiles.Attributes;
using ScoutProfiles.Json.Converter;
using System.Drawing;
using System.Text.Json.Serialization;

namespace ScoutProfiles.Tables
{
    public class ConditionalExpression
    {
        [JsonIgnore]
        public ICustomTable? BoundTable { get; set; }
        [DynamicControlDisplay]
        public string Formula { get; set; } = string.Empty;
        private string DecipheredFormula { get; set; } = string.Empty;
        [DynamicControlDisplay]
        public string ColumnToApply { get; set; } = string.Empty;

        [JsonConverter(typeof(ColorJsonConverter))]
        [DynamicControlDisplay]
        public Color BackgroundColor { get; set; } = Color.White;

        [JsonConverter(typeof(ColorJsonConverter))]
        [DynamicControlDisplay]
        public Color TextColor { get; set; } = Color.Black;

        public ConditionalExpression() { }

        public ConditionalExpression(ICustomTable boundTable, string formula, string columnToApply)
        {
            BoundTable = boundTable;
            Formula = formula;
            ColumnToApply = columnToApply;
        }

        public ConditionalExpression(ICustomTable boundTable)
        {
            BoundTable = boundTable;
        }

        public void SetDecipheredFormula(string decipheredFormula)
        {
            DecipheredFormula = decipheredFormula;
        }
        public string GetDecipheredFormula()
        {
            return DecipheredFormula;
        }

        public override string ToString()
        {
            return $"{Formula} on {ColumnToApply}";
        }


    }
}
