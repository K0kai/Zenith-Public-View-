using System.Data;

namespace ScoutProfiles.Extensions
{
    public static class GeneralExtensions
    {

        public static void RemoveEmptyColumns(this DataTable dt)
        {
            foreach (DataColumn col in dt.Columns.Cast<DataColumn>().ToList())
            {
                var isEmpty = dt.AsEnumerable().All(r => r.IsNull(col) || string.IsNullOrWhiteSpace(r[col].ToString()));

                if (isEmpty)
                    dt.Columns.Remove(col);
            }
        }

        public static bool IsIntegerColumn(this DataTable table, string columnName)
        {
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
    }
}
