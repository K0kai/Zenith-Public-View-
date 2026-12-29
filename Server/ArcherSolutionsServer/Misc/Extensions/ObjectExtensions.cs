using Newtonsoft.Json.Linq;

namespace ArcherSolutionsServer.Misc.Extensions
{
    public static class ObjectExtensions
    {
        public static List<string> ToStringList(this object value)
        {
            if (value == null)
                return new List<string>();

            if (value is List<string> list)
                return list;

            if (value is IEnumerable<string> strEnum)
                return strEnum.ToList();

            if (value is JArray jarr)
                return jarr.ToObject<List<string>>() ?? new List<string>();

            if (value is string s)
                return s.Split([','], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).ToList();

            // Fallback for e.g. object[] or other IEnumerable
            if (value is IEnumerable<object> objEnum)
                return objEnum.Select(x => x?.ToString() ?? string.Empty).ToList();

            return new List<string> { value.ToString()! };
        }
    }
}
