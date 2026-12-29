using System.Diagnostics;
using ArcherTools_0._0._1.classes;

namespace ArcherTools_0._0._1.methods.powerhouse
{
    public enum PropertyFilterType
    {
        Code,
        Size,
    }
    public enum FilterCondition
    {
        Equals,
        NotEquals,
        GreaterThan,
        LessThan,
        Contains,
        StartsWith,
        EndsWith,
    }
    public enum ReceivingAction
    {
        ChangePieceConfiguration,
        ChangeExpectedAmount
    }
    public class ReceivingRule
    {
        private static readonly System.Text.Json.JsonSerializerOptions CachedJsonOptions = new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
        };
        public int Id { get; set; }
        public string Owner { get; set; } = "ALL";
        public string Name { get; set; } = "Receiving Rule";
        public PropertyFilterType FilterType { get; set; } = PropertyFilterType.Code;
        public FilterCondition PropertyFilterCondition { get; set; } = FilterCondition.Equals;
        public ReceivingAction Action { get; set; } = ReceivingAction.ChangePieceConfiguration;
        public object? ActionParameter { get; set; } = null;
        public string PropertyFilterValue { get; set; } = string.Empty;
        public bool Active { get; set; } = true;

        public ReceivingRule() { }

        public ReceivingRule(int id, string owner, PropertyFilterType filterType, FilterCondition filterCondition, string filterValue)
        {
            Id = id;
            Owner = owner;
            FilterType = filterType;
            PropertyFilterCondition = filterCondition;
            PropertyFilterValue = filterValue;
        }

        public void Serialize()
        {
            string jsonString = System.Text.Json.JsonSerializer.Serialize(this, CachedJsonOptions);

            File.WriteAllText(Path.Combine(DirectoryControl.AppReceivingRulesFolder, $"ReceivingRule_{Id}.json"), jsonString);
        }

        public bool ExecuteAction(object? param1 = null)
        {
            try
            {
                switch (Action)
                {
                    case ReceivingAction.ChangePieceConfiguration:
                        if (param1 is Item item)
                        {
                            item.Configurations.ForEach(cfg => cfg.Pieces = Convert.ToInt32(ActionParameter));
                        }
                        break;
                    case ReceivingAction.ChangeExpectedAmount:

                        break;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error executing receiving rule action: {ex.Message}");
                return false;
            }
            return true;
        }

        public static ReceivingRule? Deserialize(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("The specified receiving rule file does not exist.", filePath);
            string jsonString = File.ReadAllText(filePath);
            return System.Text.Json.JsonSerializer.Deserialize<ReceivingRule>(jsonString, CachedJsonOptions);
        }
    }
}
