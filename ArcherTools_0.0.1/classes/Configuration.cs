using System.ComponentModel;
using System.Globalization;
using System.Text.Json.Serialization;
using ArcherTools_0._0._1.attributes;

namespace ArcherTools_0._0._1.classes
{
    public class Configuration
    {
        private int _pieces;
        public int Pieces
        {
            get => _pieces;
            set
            {
                if (_pieces != value)
                {
                    _pieces = value;
                    OnPropertyChanged(nameof(Pieces));
                }
            }
        }

        private double _palletWeight;
        public double PalletWeight
        {
            get => _palletWeight;
            set
            {
                if (_palletWeight != value)
                {
                    _palletWeight = value;
                    OnPropertyChanged(nameof(PalletWeight));
                }
            }
        }

        private double _palletHeight;
        public double PalletHeight
        {
            get => _palletHeight;
            set
            {
                if (_palletHeight != value)
                {
                    _palletHeight = value;
                    OnPropertyChanged(nameof(PalletHeight));
                }
            }
        }

        private double _palletWidth;
        public double PalletWidth
        {
            get => _palletWidth;
            set
            {
                if (_palletWidth != value)
                {
                    _palletWidth = value;
                    OnPropertyChanged(nameof(PalletWidth));
                }
            }
        }

        private double _palletDepth;
        public double PalletDepth
        {
            get => _palletDepth;
            set
            {
                if (_palletDepth != value)
                {
                    _palletDepth = value;
                    OnPropertyChanged(nameof(PalletDepth));
                }
            }
        }

        private float _palletCube;
        public float PalletCube
        {
            get => _palletCube;
            set
            {
                if (_palletCube != value)
                {
                    _palletCube = value;
                    OnPropertyChanged(nameof(PalletCube));
                }
            }
        }

        private double _caseDepth;
        public double CaseDepth
        {
            get => _caseDepth;
            set
            {
                if (_caseDepth != value)
                {
                    _caseDepth = value;
                    OnPropertyChanged(nameof(CaseDepth));
                }
            }
        }


        private double _caseWidth;
        public double CaseWidth
        {
            get => _caseWidth;
            set
            {
                if (_caseWidth != value)
                {
                    _caseWidth = value;
                    OnPropertyChanged(nameof(CaseWidth));
                }
            }
        }

        private double _caseHeight;
        public double CaseHeight
        {
            get => _caseHeight;
            set
            {
                if (_caseHeight != value)
                {
                    _caseHeight = value;
                    OnPropertyChanged(nameof(CaseHeight));
                }
            }
        }

        private double _caseWeight;
        public double CaseWeight
        {
            get => _caseWeight;
            set
            {
                if (_caseWeight != value)
                {
                    _caseWeight = value;
                    OnPropertyChanged(nameof(CaseWeight));
                }
            }
        }

        private float _caseCube;
        public float CaseCube
        {
            get => _caseCube;
            set
            {
                if (_caseCube != value)
                {
                    _caseCube = value;
                    OnPropertyChanged(nameof(CaseCube));
                }
            }
        }

        private int _casesPerPallet;
        public int CasesPerPallet
        {
            get => _casesPerPallet;
            set
            {
                if (_casesPerPallet != value)
                {
                    _casesPerPallet = value;
                    OnPropertyChanged(nameof(CasesPerPallet));
                }
            }
        }

        private int _casesPerTier;
        public int CasesPerTier
        {
            get => _casesPerTier;
            set
            {
                if (_casesPerTier != value)
                {
                    _casesPerTier = value;
                    OnPropertyChanged(nameof(CasesPerTier));
                }
            }
        }

        private bool _isDefault;
        public bool IsDefault
        {
            get => _isDefault;
            set
            {
                if (_isDefault != value)
                {
                    _isDefault = value;
                    OnPropertyChanged(nameof(IsDefault));
                }
            }
        }
        [CloneIgnore]
        [JsonIgnore]
        public bool IsValid => (Pieces > 0 || Pieces == -1) && PalletWeight > 0 && PalletHeight > 0 && PalletWidth > 0 && PalletDepth > 0 &&
                             CaseWeight > 0 && CaseHeight > 0 && CaseWidth > 0 && CaseDepth > 0 &&
                             CasesPerPallet > 0 && CasesPerTier > 0;

        public Origin? CfgOrigin { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            if (propertyName.Equals(nameof(PalletHeight)) || propertyName.Equals(nameof(PalletWidth)) || propertyName.Equals(nameof(PalletDepth)))
                CalculatePalletCube();
            if (propertyName.Equals(nameof(CaseHeight)) || propertyName.Equals(nameof(CaseWidth)) || propertyName.Equals(nameof(CaseDepth)))
                CalculateCaseCube();
        }

        public enum Origin
        {
            Program,
            Powerhouse,
            User
        }

        public Configuration() { }

        public Configuration(string formatted_cfg)
        {
            formatted_cfg = formatted_cfg.Replace(';', '.');
            if (formatted_cfg.Split('/').Length == 5)
            {
                CalculateConfigurations(formatted_cfg);
            }
        }

        public Configuration(Configuration existingConfig)
        {
            Pieces = existingConfig.Pieces;
            PalletWeight = existingConfig.PalletWeight;
            PalletHeight = existingConfig.PalletHeight;
            PalletWidth = existingConfig.PalletWidth;
            PalletDepth = existingConfig.PalletDepth;
            PalletCube = existingConfig.PalletCube;
            CaseWeight = existingConfig.CaseWeight;
            CaseHeight = existingConfig.CaseHeight;
            CaseWidth = existingConfig.CaseWidth;
            CaseDepth = existingConfig.CaseDepth;
            CaseCube = existingConfig.CaseCube;
            CasesPerPallet = existingConfig.CasesPerPallet;
            CasesPerTier = existingConfig.CasesPerTier;

        }

        public Configuration(int pieces, double palletWeight, double palletHeight, double palletWidth, double palletDepth, float palletCube, double caseWeight, double caseHeight, double caseWidth, double caseDepth, float caseCube, int casesPerPallet, int casesPerTier)
        {
            Pieces = pieces;
            PalletWeight = palletWeight;
            PalletHeight = palletHeight;
            PalletWidth = palletWidth;
            PalletDepth = palletDepth;
            PalletCube = palletCube;
            CaseWeight = caseWeight;
            CaseHeight = caseHeight;
            CaseWidth = caseWidth;
            CaseDepth = caseDepth;
            CaseCube = caseCube;
            CasesPerPallet = casesPerPallet;
            CasesPerTier = casesPerTier;
        }

        public Configuration(int pieces)
        {
            Pieces = pieces;
        }

        public double GetPalletWeight(string configuration)
        {
            if (!string.IsNullOrEmpty(configuration))
            {
                var split_config = configuration?.Split('/');
                if (split_config?.Length == 5)
                {
                    var casesPerPallet = GetCasesPerPallet(configuration);
                    var palletWeight = Convert.ToInt32(float.Parse(split_config[4], CultureInfo.InvariantCulture) * (float)casesPerPallet);
                    return palletWeight;
                }
                return 0.0;
            }
            else
            {
                throw new InvalidDataException("Configuration is empty and as such, cannot be calculated");
            }
        }

        public double GetPalletWeight()
        {

            var casesPerPallet = GetCasesPerPallet();
            var palletWeight = Convert.ToInt32(CaseWeight * (float)casesPerPallet);
            return palletWeight;

        }

        public void Clear()
        {
            Pieces = 0;
            PalletWeight = 0.0;
            PalletHeight = 0.0;
            PalletWidth = 0.0;
            PalletDepth = 0.0;
            PalletCube = 0.0f;
            CaseWeight = 0.0;
            CaseHeight = 0.0;
            CaseWidth = 0.0;
            CaseDepth = 0.0;
            CaseCube = 0.0f;
            CasesPerPallet = 0;
            CasesPerTier = 0;
        }

        public void CalculateCaseCube()
        {
            // Serves to convert to the value you see in powerhouse, like 13 * 15 * 22 = 4290/1728 = 2.482638889
            int CubicConstant = 1728;
            if (CaseHeight != 0 && CaseWidth != 0 && CaseDepth != 0)
                CaseCube = (float)(CaseHeight * CaseWidth * CaseDepth) / CubicConstant;
        }

        public void CalculatePalletCube()
        {
            // Serves to convert to the value you see in powerhouse, like 13 * 15 * 22 = 4290/1728 = 2.482638889
            int CubicConstant = 1728;
            if (PalletWidth != 0 && PalletHeight != 0 && PalletDepth != 0)
                PalletCube = (float)(PalletHeight * PalletWidth * PalletDepth) / CubicConstant;
        }

        public double GetPalletHeight(string configuration)
        {
            if (!string.IsNullOrEmpty(configuration))
            {
                var split_config = configuration?.Split('/');
                if (split_config?.Length == 5)
                {
                    var caseHeight = double.Parse(split_config[3]);
                    var palletHeight = (48 / caseHeight) * caseHeight + 4;
                    return palletHeight;
                }
                return 0.0;
            }
            else
            {
                throw new InvalidDataException("Configuration is empty and as such, cannot be calculated");
            }
        }

        public double GetPalletHeight()
        {

            var caseHeight = CaseHeight;
            var palletHeight = (48 / caseHeight) * caseHeight + 4;
            return palletHeight;

        }

        public int GetCasesPerPallet(string configuration)
        {
            if (!string.IsNullOrEmpty(configuration))
            {
                var split_config = configuration?.Split('/');
                if (split_config?.Length == 5)
                {
                    var caseHeight = float.Parse(split_config[3], CultureInfo.InvariantCulture);
                    var roundDown = Convert.ToInt32(Math.Floor(48f / caseHeight));
                    double trueRoundUp = GetCasesPerTier(configuration);
                    var casesPerPallet = (roundDown * trueRoundUp) + roundDown;
                    return (int)casesPerPallet;
                }
                return 0;
            }
            else
            {
                throw new InvalidDataException("Configuration is empty and as such, cannot be calculated");
            }
        }

        public int GetCasesPerPallet()
        {
            var roundDown = Convert.ToInt32(Math.Floor(48f / CaseHeight));
            double trueRoundUp = CasesPerTier;
            var casesPerPallet = (roundDown * trueRoundUp) + roundDown;
            return (int)casesPerPallet;
        }
        // Other possible breakpoint for receiving because of the changes
        public Dictionary<string, string> GetAsStrings()
        {
            Dictionary<string, string> Dict = new();
            Dict.TryAdd("pieces", Pieces.ToString());
            Dict.TryAdd("case_depth", CaseDepth.ToString("F4", CultureInfo.InvariantCulture));
            Dict.TryAdd("case_width", CaseWidth.ToString("F4", CultureInfo.InvariantCulture));
            Dict.TryAdd("case_height", CaseHeight.ToString("F4", CultureInfo.InvariantCulture));
            Dict.TryAdd("case_weight", CaseWeight.ToString("F4", CultureInfo.InvariantCulture));
            Dict.TryAdd("cases_per_pallet", CasesPerPallet.ToString());
            Dict.TryAdd("cases_per_tier", CasesPerTier.ToString());
            Dict.TryAdd("pallet_weight", PalletWeight.ToString("F4", CultureInfo.InvariantCulture));
            Dict.TryAdd("pallet_height", PalletHeight.ToString("F4", CultureInfo.InvariantCulture));
            Dict.TryAdd("pallet_width", PalletWidth.ToString("F4", CultureInfo.InvariantCulture));
            Dict.TryAdd("pallet_depth", PalletDepth.ToString("F4", CultureInfo.InvariantCulture));
            return Dict;
        }

        public int GetCasesPerTier(string configuration)
        {
            var palletDepth = 48;
            var palletWidth = 40;
            if (!string.IsNullOrEmpty(configuration))
            {
                var split_config = configuration?.Split('/');
                if (split_config?.Length == 5)
                {
                    var caseHeight = float.Parse(split_config[3], CultureInfo.InvariantCulture);
                    var caseDepth = float.Parse(split_config[1], CultureInfo.InvariantCulture);
                    var caseWidth = float.Parse(split_config[2], CultureInfo.InvariantCulture);

                    float palletDepByCaseDep = palletDepth / caseDepth;
                    float palletDepByCaseWid = palletDepth / caseWidth;
                    float palletWidByCaseWid = palletWidth / caseWidth;
                    float palletWidByCaseDep = palletWidth / caseDepth;

                    float roundUp1 = palletWidByCaseWid * palletDepByCaseDep;
                    float roundUp2 = palletWidByCaseDep * palletDepByCaseWid;

                    double trueRoundUp = Math.Ceiling(roundUp1) >= Math.Ceiling(roundUp2) ? Math.Ceiling(roundUp1) : Math.Ceiling(roundUp2);
                    return (int)trueRoundUp;
                }
                return 0;
            }
            else
            {
                throw new InvalidDataException("Configuration is empty and as such, cannot be calculated");
            }
        }

        public int GetCasesPerTier()
        {
            var palletDepth = 48;
            var palletWidth = 40;


            var caseHeight = (float)CaseHeight;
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

        public void CalculateConfigurations(string configuration)
        {
            if (!string.IsNullOrEmpty(configuration))
            {
                var split_config = configuration.Split('/')
                    .Select(s =>
                    {
                        double i;
                        return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out i) ? i : (double?)null;
                    })
                    .Where(i => i.HasValue)
                    .Select(i => i!.Value)
                    .ToArray();

                if (split_config.Length == 5)
                {
                    Pieces = (int)split_config[0];
                    CaseDepth = (uint)split_config[1];
                    CaseWidth = (uint)split_config[2];
                    CaseHeight = (uint)split_config[3];
                    CaseWeight = (uint)split_config[4];
                    CasesPerPallet = GetCasesPerPallet(configuration);
                    CasesPerTier = GetCasesPerTier(configuration);
                    PalletWeight = GetPalletWeight(configuration);
                    PalletHeight = GetPalletHeight(configuration);
                    PalletWidth = 40;
                    PalletDepth = 48;
                }
            }
            else
            {
                throw new InvalidDataException("Configuration is empty and as such, cannot be calculated");
            }
        }

        public void CalculateConfigurations()
        {
            if (CaseDepth != 0 && CaseHeight != 0 && CaseWeight != 0 && CaseWidth != 0)
            {
                CasesPerTier = GetCasesPerTier();
                CasesPerPallet = GetCasesPerPallet();
                PalletWeight = GetPalletWeight();
                PalletHeight = GetPalletHeight();
                PalletWidth = 40;
                PalletDepth = 48;
            }
        }

        public override string? ToString()
        {
            return $"{Pieces}/{CaseDepth.ToString(CultureInfo.InvariantCulture)}/{CaseWidth.ToString(CultureInfo.InvariantCulture)}/{CaseHeight.ToString(CultureInfo.InvariantCulture)}/{CaseWeight.ToString(CultureInfo.InvariantCulture)}";
        }

        public Configuration Clone()
        {
            return new Configuration
            {
                Pieces = this.Pieces,
                PalletWeight = this.PalletWeight,
                PalletHeight = this.PalletHeight,
                PalletWidth = this.PalletWidth,
                PalletDepth = this.PalletDepth,
                PalletCube = this.PalletCube,
                CaseDepth = this.CaseDepth,
                CaseWidth = this.CaseWidth,
                CaseHeight = this.CaseHeight,
                CaseWeight = this.CaseWeight,
                CaseCube = this.CaseCube,
                CasesPerPallet = this.CasesPerPallet,
                CasesPerTier = this.CasesPerTier,
                IsDefault = this.IsDefault
            };
        }
    }
}
