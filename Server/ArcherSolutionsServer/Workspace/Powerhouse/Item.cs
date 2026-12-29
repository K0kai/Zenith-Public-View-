using ArcherSolutionsServer.Workspace.Powerhouse;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using ZenithObjects.Attributes;
using static ArcherSolutionsServer.Workspace.Powerhouse.Item;

namespace ArcherSolutionsServer.Workspace.Powerhouse
{


    public partial class Item
    {
        public HashSet<int> ConfigurationsUsedIds { get; } = [];
        public static HashSet<int> ExistingItemIds { get; } = [];
        [ServerOnly]
        public int Id { get; set; } = GetNextId();
        [ServerOnly]
        public int BoundReleaseId { get; set; } = -1;
        public int Line { get; set; }

        public string? ItemCode { get; set; }
        public string? Style { get; set; }
        public string? Color { get; set; }
        public string? SizeX { get; set; }
        public string? SizeY { get; set; }
        public string? Owner { get; set; }
        public string? Description { get; set; }

        public string? Upc1 { get; set; }
        public string? Upc2 { get; set; }

        public ItemFlags Flags { get; set; } = new();

        public string? ItemClass { get; set; }
        public string? InventoryType { get; set; } = "1";
        public string? Po { get; set; }
        public ItemStatusEnum Status { get; set; } = ItemStatusEnum.Standby;

        public List<Configuration> Configurations { get; set; } = [];
        [JsonIgnore]
        public ConcurrentDictionary<int, Configuration> ConfigurationLookup { get; } = [];

        public Item() { }

        public Configuration? GetFirstDefaultConfiguration()
        {
            return Configurations.FirstOrDefault(x => x.Default);
        }

        public Configuration? GetConfiguration(int pieces)
        {
            return Configurations.FirstOrDefault(x => x.Pieces == pieces);
        }

        public override string ToString()
        {
            return ItemCode ?? "null code";
        }

        public static int GetNextId()
        {
            var id = 1;

            while (ExistingItemIds.Contains(id))
                id++;

            ExistingItemIds.Add(id);
            return id;
        }

        public int GetNextCfgId()
        {
            var id = 00000001;
            while (ExistingItemIds.Contains(id))
                id++;

            ExistingItemIds.Add(id);
            return id;
        }

        public class ItemFlags
        {
            public bool IsReceived { get; set; } = false;
        }

        public enum ItemStatusEnum
        {
            Standby,
            Complete,
            Faulty
        }

        public class Configuration
        {
            [ServerOnly]
            public int BoundItemId { get; set; } = 1;
            [ServerOnly]
            public int Id { get; set; } = 1;
            [ConfigurationPart(Type = "Pieces", IsBaseCfg = true)]
            public int Pieces { get; set; } = 1;
            [ServerOnly]
            public int CasesPerTier { get; set; } = 1000;
            [ServerOnly]
            public int CasesPerPallet { get; set; } = 1000;

            [ConfigurationPart(Type = "Pallets")]
            public double PalletWidth { get; set; } = 40.0;
            [ConfigurationPart(Type = "Pallets")]
            public double PalletDepth { get; set; } = 48.0;
            [ConfigurationPart(Type = "Pallets")]
            public double PalletHeight { get; set; } = -1.0;
            [ConfigurationPart(Type = "Pallets")]
            public double PalletWeight { get; set; } = -1.0;

            [ConfigurationPart(Type = "Cases", IsBaseCfg = true)]
            public double CaseWidth { get; set; } = -1.0;
            [ConfigurationPart(Type = "Cases", IsBaseCfg = true)]
            public double CaseDepth { get; set; } = -1.0;
            [ConfigurationPart(Type = "Cases", IsBaseCfg = true)]
            public double CaseHeight { get; set; } = -1.0;
            [ConfigurationPart(Type = "Cases", IsBaseCfg = true)]
            [ServerOnly]
            public double CaseWeight { get; set; } = -1.0;
            [ServerOnly]
            public float PalletCube { get; set; } = 0.0f;
            [ServerOnly]
            public float CaseCube { get; set; } = 0.0f;
            [ServerOnly]
            public bool CasesFilled { get; set; } = false;
            [ServerOnly]
            public bool PalletsFilled { get; set; } = false;
            [ServerOnly]
            public bool Default { get; set; } = false;

            public Configuration(string cfgString)
            {
                string pattern = @"^\s*(-?\d+(\.\d+)?)(\/-?\d+(\.\d+)?)*\s*$";
                Regex regex = new(pattern, RegexOptions.Compiled);
                var result = regex.Match(cfgString);
                if (result.Success)
                {
                    var first = result.Groups[0].Value.Trim();
                    var sep = first.Split('/');
                    var thisType = this.GetType();
                    var thisProp = thisType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                        .Where(p => p.GetCustomAttribute<ConfigurationPart>()?.IsBaseCfg == true)
                        .ToArray();

                    for (int i = 0; i < Math.Min(5, sep.Length); i++)
                    {
                        try
                        {
                            var tryParse = Convert.ChangeType(sep[i], thisProp[i].PropertyType, CultureInfo.InvariantCulture);
                            thisProp[i].SetValue(this, tryParse);
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine($"Caught exception: {ex.Message} during parsing of config: {cfgString}");
                        }
                    }
                }
                CheckIfCasesFilled();
                CheckIfPalletsFilled();
                CalculatePallets();
                CalculateCubes();
            }

            public Configuration() { }

            public void CheckIfCasesFilled()
            {
                var filled = true;
                var thisType = this.GetType();
                var thisProp = thisType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.GetCustomAttribute<ConfigurationPart>() != null);

                foreach (var prop in thisProp)
                {
                    var attrTypeProp = prop.GetCustomAttributes().FirstOrDefault()?.GetType().GetProperty("Type");
                    var attrValue = attrTypeProp?.GetValue(prop.GetCustomAttributes().FirstOrDefault(), null);
                    if (attrValue != null && attrValue.ToString() == "Cases")
                    {
                        var propValue = prop.GetValue(this);
                        if (propValue == null)
                        {
                            filled = false;
                            continue;
                        }

                        if ((double)propValue <= 0)
                            continue;
                    }
                }
                CasesFilled = filled;
            }

            public void CheckIfPalletsFilled()
            {
                var filled = true;
                var thisType = this.GetType();
                var thisProp = thisType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.GetCustomAttribute<ConfigurationPart>() != null);

                foreach (var prop in thisProp)
                {
                    var attrTypeProp = prop.GetCustomAttributes().FirstOrDefault()?.GetType().GetProperty("Type");
                    var attrValue = attrTypeProp?.GetValue(prop.GetCustomAttributes().FirstOrDefault(), null);
                    if (attrValue != null && attrValue.ToString() == "Pallets")
                    {
                        var propValue = prop.GetValue(this);
                        if (propValue == null)
                        {
                            filled = false;
                            continue;
                        }

                        if ((double)propValue <= 0)
                            continue;
                    }
                }
                PalletsFilled = filled;
            }

            public void CalculateCubes()
            {
                if (CasesFilled && PalletsFilled)
                {
                    float CalculatePalletCube()
                    {
                        int CubicConstant = 1728;
                        if (PalletWidth != 0 && PalletHeight != 0 && PalletDepth != 0)
                            return (float)(PalletHeight * PalletWidth * PalletDepth) / CubicConstant;
                        else
                            return 0.0f;
                    }

                    float CalculateCaseCube()
                    {
                        int CubicConstant = 1728;
                        if (CaseHeight != 0 && CaseWidth != 0 && CaseDepth != 0)
                            return (float)(CaseHeight * CaseWidth * CaseDepth) / CubicConstant;
                        else
                            return 0.0f;
                    }

                    CaseCube = CalculateCaseCube();
                    PalletCube = CalculatePalletCube();
                }
            }

            public void CalculatePallets()
            {
                int GetCasesPerTier()
                {
                    var palletDepth = 48;
                    var palletWidth = 40;

                    var caseDepth = (float)CaseDepth;
                    var caseWidth = (float)CaseWidth;

                    float palletDepByCaseDep = palletDepth / caseDepth;
                    float palletDepByCaseWid = palletDepth / caseWidth;
                    float palletWidByCaseWid = palletWidth / caseWidth;
                    float palletWidByCaseDep = palletWidth / caseDepth;

                    float roundUp1 = palletWidByCaseWid * palletDepByCaseDep;
                    float roundUp2 = palletWidByCaseDep * palletDepByCaseWid;

                    double trueRoundUp = Math.Ceiling(roundUp1) >= Math.Ceiling(roundUp2) ? Math.Ceiling(roundUp1) : Math.Ceiling(roundUp2);
                    return (int)trueRoundUp;
                }

                int GetCasesPerPallet()
                {
                    var roundDown = Convert.ToInt32(Math.Floor(48f / CaseHeight));
                    double trueRoundUp = CasesPerTier;
                    var casesPerPallet = (roundDown * trueRoundUp) + roundDown;
                    return (int)casesPerPallet;
                }

                double GetPalletHeight()
                {
                    var caseHeight = CaseHeight;
                    var palletHeight = (48 / caseHeight) * caseHeight + 4;
                    return palletHeight;
                }

                double GetPalletWeight()
                {
                    var casesPerPallet = GetCasesPerPallet();
                    var palletWeight = Convert.ToInt32(CaseWeight * (float)casesPerPallet);
                    return palletWeight;
                }

                if (CasesFilled)
                {
                    PalletHeight = GetPalletHeight();
                    PalletWidth = GetPalletWeight();
                    CasesPerPallet = GetCasesPerPallet();
                    CasesPerTier = GetCasesPerTier();
                }
            }

            public override string ToString()
            {
                return $"{Pieces}/{CaseWidth}/{CaseDepth}/{CaseHeight}/{CaseWeight}";
            }

            public string FormatToString()
            {
                return $"CFG: {Pieces}PC | CWD: {CaseWidth} | CD: {CaseDepth} | CH: {CaseHeight} | CWG: {CaseWeight}";
            }
        }
    }
}
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class ConfigurationPart : Attribute
{
    public string? Type { get; set; } = string.Empty;
    public bool IsBaseCfg { get; set; } = false;
}
public static class ItemExtensions
{
    public static void AddConfiguration(this Item item)
    {
        var cfg = new Configuration() { Id = item.GetNextCfgId(), BoundItemId = item.Id };
        item.Configurations.Add(cfg);        
        item.ConfigurationsUsedIds.Add(cfg.Id);
    }
    public static void AddConfiguration(this Item item, Configuration cfg)
    {
        var existingItem = ContainerManager.Instance.ItemLookup.TryGetValue(cfg.BoundItemId, out var it) ? it : null;

        if (existingItem != null)
        {
            existingItem.Configurations.Remove(cfg);
        }

        cfg.BoundItemId = item.Id;
        cfg.Id = item.GetNextCfgId();
        item.Configurations.Add(cfg);
    }
    public static void RemoveConfiguration(this Item item, int cfgId)
    {
        item.Configurations.RemoveAll(x => x.Id == cfgId);
        item.ConfigurationsUsedIds.Remove(cfgId);
    }
}






