using System.Collections.ObjectModel;

namespace ArcherTools_0._0._1.methods.powerhouse
{
    public class ReceivingRulesManager
    {
        public static ReceivingRulesManager MainInstance { get; } = new ReceivingRulesManager();
        public ObservableCollection<ReceivingRule> ReceivingRules { get; private set; } = [];
        public HashSet<int> UsedIds { get; private set; } = [];
        public int NextAvailableId
        {
            get
            {
                int id = 1;
                while (UsedIds.Contains(id))
                {
                    id++;
                }
                return id;
            }
        }

        public ReceivingRulesManager()
        {
            LoadReceivingRules();
        }

        public void LoadReceivingRules()
        {
            ReceivingRules.Clear();
            UsedIds.Clear();
            var ruleFiles = Directory.GetFiles(DirectoryControl.AppReceivingRulesFolder, "ReceivingRule_*.json");
            foreach (var file in ruleFiles)
            {
                var rule = ReceivingRule.Deserialize(file);
                if (rule != null)
                {
                    ReceivingRules.Add(rule);
                    UsedIds.Add(rule.Id);
                }
            }
        }
        public void NewReceivingRule(string owner, PropertyFilterType filterType, FilterCondition filterCondition, string filterValue)
        {
            int newId = NextAvailableId;
            var newRule = new ReceivingRule(newId, owner, filterType, filterCondition, filterValue);
            ReceivingRules.Add(newRule);
            UsedIds.Add(newId);
            newRule.Serialize();
        }
        public void NewReceivingRule()
        {
            int newId = NextAvailableId;
            var newRule = new ReceivingRule()
            {
                Id = newId,
                Owner = "ALL",
                Name = "New Receiving Rule",
                FilterType = PropertyFilterType.Code,
                PropertyFilterCondition = FilterCondition.Equals,
                PropertyFilterValue = string.Empty,
                Active = true
            };
            ReceivingRules.Add(newRule);
            UsedIds.Add(newId);
            newRule.Serialize();
        }
        public void AddReceivingRule(ReceivingRule rule)
        {
            if (UsedIds.Contains(rule.Id))
                throw new InvalidOperationException($"A receiving rule with ID {rule.Id} already exists.");
            ReceivingRules.Add(rule);
            UsedIds.Add(rule.Id);
            rule.Serialize();
        }
        public void RemoveReceivingRule(ReceivingRule rule)
        {
            if (ReceivingRules.Remove(rule))
            {
                UsedIds.Remove(rule.Id);
                var filePath = Path.Combine(DirectoryControl.AppReceivingRulesFolder, $"ReceivingRule_{rule.Id}.json");
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
        }
        public void UpdateReceivingRule(ReceivingRule rule)
        {
            var existingRule = ReceivingRules.FirstOrDefault(r => r.Id == rule.Id);
            if (existingRule != null)
            {
                int index = ReceivingRules.IndexOf(existingRule);
                ReceivingRules[index] = rule;
                rule.Serialize();
            }
            else
            {
                throw new InvalidOperationException($"No receiving rule with ID {rule.Id} exists to update.");
            }
        }

    }
}
