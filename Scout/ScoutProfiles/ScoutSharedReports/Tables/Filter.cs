using ScoutProfiles.Attributes;

namespace ScoutProfiles.Tables
{
    public class Filter()
    {
        [DynamicControlDisplay]
        public string Column { get; set; } = string.Empty;
        [DynamicControlDisplay]
        public FilterValue[] Filters { get; set; } = [];

        public class FilterValue
        {
            [DynamicControlDisplay]
            public string[] Values { get; set; } = [];
            [DynamicControlDisplay]
            public FilterMethodEnum Method { get; set; }
            [DynamicControlDisplay]
            public FilterTypeEnum FilterType { get; set; }
            [DynamicControlDisplay]
            public bool Enabled { get; set; } = true;
        }
        public enum FilterTypeEnum
        {
            Blacklist,
            Whitelist,
        }
        public enum FilterMethodEnum
        {
            Equals,
            StartsWith,
            EndsWith,
            Contains,
        }
    }
}
