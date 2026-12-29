using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Text.Json.Serialization;

namespace ArcherTools_0._0._1.classes.legacy
{

    [JsonSerializable(typeof(LegacyItem))]
    public class LegacyItem
    {
        private int _line { get; set; }
        [JsonInclude]
        public int line { get => _line; set => _line = value; }
        public int pieces { get; set; }
        public int total_pieces { get; set; }
        public int po { get; set; }
        public string? owner { get; set; }
        public string? style { get; set; }
        public string? item_code { get => _itemcode; set => _itemcode = value; }
        private string? _itemcode { get; set; }
        public string? color { get; set; }
        public string? colorCode { get; set; }
        public string? sizeX { get; set; }
        public string? sizeY { get; set; }
        public string? upc1 { get; set; }
        public string? upc2 { get; set; }
        public string? description { get; set; }
        private bool _wasconfigurated { get; set; }
        [JsonInclude]
        public bool WasConfigurated
        {
            get => _wasconfigurated;
            set
            {
                var oldvalue = _wasconfigurated;
                _wasconfigurated = value;
                if (oldvalue != _wasconfigurated)
                {
                    OnPropertyChanged(nameof(WasConfigurated));
                }
            }
        }
        private string? _configuration { get; set; }
        [JsonInclude]
        public string? configuration
        {
            get => _configuration;
            set
            {
                var oldvalue = _configuration;
                if (!string.IsNullOrEmpty(value) && value.Contains(';'))
                {
                    value = value.Replace(';', '.');
                }
                _configuration = value;
                if (oldvalue != _configuration)
                {
                    var split_config = _configuration?.Split('/');
                    int parsed_cfg_code = 0;
                    int.TryParse(split_config?[0], out parsed_cfg_code);
                    pieces = parsed_cfg_code;
                    OnPropertyChanged(nameof(configuration));
                }
            }
        }


        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public LegacyItem(string itemCode, int po = 0, string style = "", string color = "", string colorCode = "", string[]? size = null, string description = "", string owner = "")
        {
            this.po = po;
            this.owner = owner;
            this.style = style;
            item_code = itemCode;
            this.color = color;
            this.colorCode = colorCode;
            sizeX = size[0];
            if (size.Length >= 2)
            {
                sizeY = size[1];
            }
            this.description = description;

        }

        public LegacyItem()
        {
        }

        public LegacyItem(string owner, string itemCode)
        {
            this.owner = owner;
            item_code = itemCode;
        }

        public LegacyItem(string itemCode)
        {
            item_code = itemCode;
        }

        public string GetStyleFromCode(string code)
        {
            string[] splitItem = code.Split(new char[] { '-', '\n', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return splitItem[0];
        }

        public void SetLine(int _line)
        {
            var CurrentLine = this._line;
            this._line = _line;
            if (CurrentLine != this._line)
            {
                OnPropertyChanged(nameof(LegacyItem._line));
            }
        }

        public int GetLine()
        {
            return _line;
        }

        public void SetConfigurationStatus(bool status)
        {
            WasConfigurated = status;
        }

        public bool WasItemConfigurated()
        {
            return WasConfigurated;
        }

        public static bool CompareSizes(string size1, string size2)
        {
            try
            {
                if (size1.Equals(size2))
                {
                    return true;
                }
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.Message);
            }
            return false;
        }

        public string GetItemInformation()
        {
            var bodyString = "";
            foreach (PropertyInfo propertyInfo in GetType().GetProperties())
            {
                bodyString += $"{propertyInfo.Name} : {propertyInfo.GetValue(this)}\n";
            }
            return bodyString;
        }

        public string GetConfiguration()
        {
            return string.IsNullOrEmpty(configuration) ? string.Empty : configuration;
        }

        public string GetPalletWeight()
        {
            if (!string.IsNullOrEmpty(configuration))
            {
                var split_config = configuration?.Split('/');
                if (split_config?.Length == 5)
                {
                    var cases_per_pallet = GetCasesPerPallet();
                    var pallet_weight = Convert.ToInt32(float.Parse(split_config[4], CultureInfo.InvariantCulture) * float.Parse(cases_per_pallet));
                    return pallet_weight.ToString("F4");
                }
                return "#VALUE!";
            }
            else
            {
                throw new InvalidDataException("Configuration is empty and as such, cannot be calculated");
            }
        }

        public string GetPalletHeight()
        {
            if (!string.IsNullOrEmpty(configuration))
            {
                var split_config = configuration?.Split('/');
                if (split_config?.Length == 5)
                {
                    var case_height = double.Parse(split_config[3]);
                    var pallet_height = 48 / case_height * case_height + 4;
                    return pallet_height.ToString("F4");
                }
                return "#VALUE!";
            }
            else
            {
                throw new InvalidDataException("Configuration is empty and as such, cannot be calculated");
            }
        }
        public string GetCasesPerPallet()
        {
            if (!string.IsNullOrEmpty(configuration))
            {
                var split_config = configuration?.Split('/');
                if (split_config?.Length == 5)
                {
                    var case_height = float.Parse(split_config[3], CultureInfo.InvariantCulture);
                    var round_down = Convert.ToInt32(Math.Floor(48f / case_height));
                    double true_round_up = double.Parse(GetCasesPerTier());
                    var cases_per_pallet = round_down * true_round_up + round_down;
                    return cases_per_pallet.ToString();
                }
                return "#VALUE!";
            }
            else
            {
                throw new InvalidDataException("Configuration is empty and as such, cannot be calculated");
            }
        }

        public string GetCasesPerTier()
        {
            var pallet_depth = 48;
            var pallet_width = 40;
            if (!string.IsNullOrEmpty(configuration))
            {
                var split_config = configuration?.Split('/');
                if (split_config?.Length == 5)
                {
                    var case_height = float.Parse(split_config[3], CultureInfo.InvariantCulture);
                    var case_depth = float.Parse(split_config[1], CultureInfo.InvariantCulture);
                    var case_width = float.Parse(split_config[2], CultureInfo.InvariantCulture);
                    float palletdep_divided_by_casedep = pallet_depth / case_depth;
                    float palletdep_divided_by_casewid = pallet_depth / case_width;
                    float palletwid_divided_by_casewid = pallet_width / case_width;
                    float palletwid_divided_by_casedep = pallet_width / case_depth;
                    float round_up1 = palletwid_divided_by_casewid * palletdep_divided_by_casedep;
                    float round_up2 = palletwid_divided_by_casedep * palletdep_divided_by_casewid;
                    double true_round_up = Math.Ceiling(round_up1) >= Math.Ceiling(round_up2) ? Math.Ceiling(round_up1) : Math.Ceiling(round_up2);
                    return true_round_up.ToString();
                }
                return "#VALUE!";
            }
            else
            {
                throw new InvalidDataException("Configuration is empty and as such, cannot be calculated");
            }
        }

        public Dictionary<string, string> GetCalculatedConfigurations()
        {
            var Dict = new Dictionary<string, string>();
            if (!string.IsNullOrEmpty(configuration))
            {
                var split_config = configuration.Split('/')
                    .Select(s => { double i; return double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out i) ? i : (double?)null; })
                    .Where(i => i.HasValue)
                    .Select(i => i!.Value)
                    .ToArray();
                if (split_config.Length == 5)
                {
                    Dict.TryAdd("pieces", split_config[0].ToString());
                    Dict.TryAdd("case_depth", split_config[1].ToString("F4").Replace(',', '.'));
                    Dict.TryAdd("case_width", split_config[2].ToString("F4").Replace(',', '.'));
                    Dict.TryAdd("case_height", split_config[3].ToString("F4").Replace(',', '.'));
                    Dict.TryAdd("case_weight", split_config[4].ToString("F4").Replace(',', '.'));
                    Dict.TryAdd("cases_per_pallet", GetCasesPerPallet());
                    Dict.TryAdd("cases_per_tier", GetCasesPerTier());
                    Dict.TryAdd("pallet_weight", GetPalletWeight().Replace(',', '.'));
                    Dict.TryAdd("pallet_height", GetPalletHeight().Replace(',', '.'));
                    Dict.TryAdd("pallet_width", 40.ToString("F4").Replace(',', '.'));
                    Dict.TryAdd("pallet_depth", 48.ToString("F4").Replace(',', '.'));
                }
                return Dict;
            }
            else
            {
                throw new InvalidDataException("Configuration is empty and as such, cannot be calculated");
            }

        }

        public void TryGenerateItemCode()
        {
            if (owner?.Trim() == "BYD")
            {
                style = style?.Trim();
                color = color?.Trim();
                sizeX = sizeX?.Trim();
                item_code = $"{style} {color} {sizeX}";
            }
            else
            {
                return;
            }
        }

        public void SetConfiguration(string config)
        {
            configuration = config;
        }
    }
}
