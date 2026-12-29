using System.Data;
using System.Diagnostics;
using System.Globalization;

namespace ScoutProfiles.Enums
{
    public static class TimeFormat
    {
        public enum TimeFormatType
        {
            TwelveHour,
            TwentyFourHour,
        }


        public static void ConvertDateTimeToFormat(this DataTable dt, string Column, TimeFormatType? Format = null)
        {
            if (Format == null)
            {
                var TwelveFormat = dt.AsEnumerable().Select(x => (x[Column]) as string).Where(x => (x?.Contains("AM", StringComparison.OrdinalIgnoreCase) ?? false) || (x?.Contains("PM", StringComparison.OrdinalIgnoreCase) ?? false)).Any();
                if (TwelveFormat)
                    Format = TimeFormatType.TwentyFourHour;
                else
                    Format = TimeFormatType.TwelveHour;
            }
            if (dt.Columns.Contains(Column))
            {
                var column = dt.Columns[Column];
                var FormatCulture = Format == TimeFormatType.TwelveHour ? "en-US" : "en-GB";
                var FormatString = "t";
                if (column != null)
                {

                    foreach (DataRow row in dt.Rows)
                    {
                        var value = DateTime.Today.ToString("d", CultureInfo.InvariantCulture) + " " + row[column].ToString();
                        var parseRes = DateTime.TryParse(value.ToString(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var convTime);

                        if (parseRes)
                        {
                            row[column] = convTime.ToString(FormatString, CultureInfo.CreateSpecificCulture(FormatCulture));
                        }
                        else
                        {
                            row[column] = "#ERROR!";
                            Debug.WriteLine($"{value} parse result: {parseRes}");
                        }
                    }
                }
            }
        }
    }
}





