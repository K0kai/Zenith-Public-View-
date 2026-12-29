using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using OfficeOpenXml;

namespace ArcherTools_0._0._1.classes
{

    [JsonSerializable(typeof(Item))]
    public class Item : ICloneable
    {
        public static Dictionary<string, List<string>>? ItemClasses = new Dictionary<string, List<string>>();
        public static List<string> InventoryTypes = new List<string>();

        private int _line;
        public int Line
        {
            get => _line;
            set
            {
                if (_line != value)
                {
                    _line = value;
                    OnPropertyChanged(nameof(Line));
                }
            }
        }
        private string? _itemClass;
        public string? ItemClass { get => _itemClass; set { if (_itemClass != value) { _itemClass = value; OnPropertyChanged(nameof(ItemClass)); } } }
        private string? _inventoryType = "1";
        public string? InventoryType { get => _inventoryType; set { if (_inventoryType != value) { _inventoryType = value; OnPropertyChanged(nameof(InventoryType)); } } }
        private string? _po;
        public string? Po
        {
            get => _po;
            set
            {
                if (_po != value)
                {
                    _po = value;
                    OnPropertyChanged(nameof(Po));
                }
            }
        }

        private List<Configuration> _configurations = new();
        public List<Configuration> Configurations
        {
            get => _configurations;
            set
            {
                if (_configurations != value)
                {
                    _configurations = value;
                    OnPropertyChanged(nameof(Configurations));
                }
            }
        }

        private int _itemPieces;
        public int ItemPieces
        {
            get => _itemPieces;
            set
            {
                if (_itemPieces != value)
                {
                    _itemPieces = value;
                    OnPropertyChanged(nameof(ItemPieces));
                }
            }
        }


        private string? _style;
        public string? Style
        {
            get => _style;
            set
            {
                if (_style != value)
                {
                    _style = value;
                    OnPropertyChanged(nameof(Style));
                }
            }
        }

        private string? _color;
        public string? Color
        {
            get => _color;
            set
            {
                if (_color != value)
                {
                    _color = value;
                    OnPropertyChanged(nameof(Color));
                }
            }
        }

        private string? _sizeX;
        public string? SizeX
        {
            get => _sizeX;
            set
            {
                if (_sizeX != value)
                {
                    _sizeX = value;
                    OnPropertyChanged(nameof(SizeX));
                }
            }
        }

        private string? _sizeY;
        public string? SizeY
        {
            get => _sizeY;
            set
            {
                if (_sizeY != value)
                {
                    _sizeY = value;
                    OnPropertyChanged(nameof(SizeY));
                }
            }
        }

        private string? _upc1;
        public string? Upc1
        {
            get => _upc1;
            set
            {
                if (_upc1 != value)
                {
                    _upc1 = value;
                    OnPropertyChanged(nameof(Upc1));
                }
            }
        }

        private string? _upc2;
        public string? Upc2
        {
            get => _upc2;
            set
            {
                if (_upc2 != value)
                {
                    _upc2 = value;
                    OnPropertyChanged(nameof(Upc2));
                }
            }
        }

        private string? _description;
        public string? Description
        {
            get => _description;
            set
            {
                if (_description != value)
                {
                    _description = value;
                    OnPropertyChanged(nameof(Description));
                }
            }
        }

        private string? _itemCode;
        public string? ItemCode
        {
            get => _itemCode;
            set
            {
                if (value != null && value.Length > 30)
                    throw new ArgumentException("ItemCode cannot be longer than 30 characters.");

                if (_itemCode != value)
                {
                    _itemCode = value;
                    OnPropertyChanged(nameof(ItemCode));
                }
            }
        }

        private string? _owner;

        public string? Owner
        {
            get => _owner;
            set
            {
                if (_owner != value)
                {
                    _owner = value;
                    OnPropertyChanged(nameof(Owner));
                }
            }
        }

        private Dictionary<string, bool> _flags = new() { { "was_received", false }, { "is_valid", false } };
        public Dictionary<string, bool> Flags
        {
            get => _flags;
            set
            {
                if (_flags != value)
                {
                    _flags = value;
                    OnPropertyChanged(nameof(Flags));
                }
            }
        }


        public event PropertyChangedEventHandler? PropertyChanged;

        public Item()
        {
            Configurations = new();
        }

        public Item(string itemcode)
        {
            ItemCode = itemcode;
        }

        public Item(string owner, string itemcode)
        {
            Owner = owner;
            ItemCode = itemcode;
        }

        public void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void TryGenerateItemCode()
        {
            if (Owner?.Trim() == "BYD" && !string.IsNullOrEmpty(Style) && !string.IsNullOrEmpty(Color) && !string.IsNullOrEmpty(SizeX))
            {
                Style = Style?.Trim();
                Color = Color?.Trim();
                SizeX = SizeX?.Trim();
                ItemCode = $"{Style} {Color} {SizeX}";
            }
            if (Owner?.Trim() == "IMA" && !string.IsNullOrEmpty(Style) && !string.IsNullOrEmpty(Color) && !string.IsNullOrEmpty(SizeX))
            {
                Style = Style?.Trim();
                Color = Color?.Trim();
                SizeX = SizeX?.Trim();
                ItemCode = $"{Style} {Color} {SizeX}";
            }
            else
            {
                return;
            }
        }

        public void AddConfiguration(int pieces, string configuration)
        {
            if (Configurations == null)
            {
                Configurations = new List<Configuration>();
            }
            var existingConfig = Configurations.FirstOrDefault(c => c.Pieces == pieces);
            if (existingConfig != null)
            {
                existingConfig.CalculateConfigurations(configuration);
                OnPropertyChanged(nameof(Configurations));
            }
            else
            {
                Configurations.Add(new Configuration(configuration));
                OnPropertyChanged(nameof(Configurations));
            }
            ValidateItem();
        }

        public void AddConfiguration(Configuration configuration)
        {
            if (Configurations == null)
            {
                Configurations = new List<Configuration>();
            }
            var existingConfig = Configurations.FirstOrDefault(c => c.Pieces == configuration.Pieces);
            if (existingConfig != null)
            {
                existingConfig.CalculateConfigurations(configuration.ToString());
                OnPropertyChanged(nameof(Configurations));
            }
            else
            {
                Configurations.Add(configuration);
                OnPropertyChanged(nameof(Configurations));
            }
            ValidateItem();
        }

        public Configuration GetConfiguration(int pieces = 0)
        {
            if (Configurations != null)
            {
                if (Configurations.Count == 0)
                {
                    Configurations.Add(new Configuration());
                }
            }
            else
            {
                Configurations = new();
            }
            if (pieces == 0)
            {
                var existingConfig = Configurations.FirstOrDefault();
                return existingConfig ?? new Configuration();
            }
            else
            {
                var existingConfig = Configurations.FirstOrDefault(c => c.Pieces == pieces);
                return existingConfig ?? new Configuration();
            }
        }

        public Configuration GetFirstValidConfiguration()
        {
            var existingConfig = Configurations.FirstOrDefault(c => c.Pieces > 0);
            return existingConfig ?? new Configuration();
        }

        public void ValidateItem()
        {
            var default_count = 0;
            if (Configurations != null && Configurations.Count > 0)
            {
                foreach (var config in Configurations)
                {
                    if (config.Pieces == 0)
                    {
                        Flags["is_valid"] = false;
                        return;
                    }
                    else
                    {
                        Flags["is_valid"] = true;
                    }
                    if (config.IsDefault)
                    {
                        default_count++;
                    }
                }

            }
        }

        public void ClearAllConfigurations()
        {
            if (Configurations != null)
            {
                foreach (var config in Configurations)
                {
                    config.Clear();
                    Flags["is_valid"] = false;
                }
            }
        }

        public bool GetFlag(string flag)
        {
            if (Flags == null)
            {
                Flags = new Dictionary<string, bool>();
            }
            if (flag.Equals("is_valid", StringComparison.OrdinalIgnoreCase))
            {
                ValidateItem();
            }
            if (Flags.ContainsKey(flag))
            {
                return Flags[flag];
            }
            else
            {
                Flags.Add(flag, false);
                return false;
            }
        }

        public void SetFlag(string flag, bool value)
        {
            if (Flags == null)
            {
                Flags = new Dictionary<string, bool>();
                OnPropertyChanged(nameof(Flags));
            }
            if (Flags.ContainsKey(flag))
            {
                Flags[flag] = value;
                OnPropertyChanged(nameof(Flags));
            }
            else
            {
                Flags.Add(flag, value);
                OnPropertyChanged(nameof(Flags));
            }
        }

        public override string? ToString()
        {
            if (ItemCode == null)
            {
                const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
                var random = new Random();
                ItemCode = new string(Enumerable.Repeat(chars, 10)
                                            .Select(s => s[random.Next(10)]).ToArray());
                return ItemCode;
            }
            else
            {
                return ItemCode;
            }
        }

        public Item Clone()
        {
            return new Item
            {
                Line = this.Line,
                Po = this.Po,
                ItemPieces = this.ItemPieces,
                Style = this.Style,
                Color = this.Color,
                SizeX = this.SizeX,
                SizeY = this.SizeY,
                Upc1 = this.Upc1,
                Upc2 = this.Upc2,
                Description = this.Description,
                ItemCode = this.ItemCode,
                Owner = this.Owner,
                Flags = this.Flags != null
                    ? new Dictionary<string, bool>(this.Flags) // Dictionary clone (shallow copy is enough for bool values)
                    : new Dictionary<string, bool>(),

                Configurations = this.Configurations != null
                    ? this.Configurations.Select(c => c.Clone()).ToList() // Deep clone the list + elements
                    : new List<Configuration>()
            };
        }

        public static void LoadItemClassesFromJSON()
        {
            try
            {
                var FilePath = Properties.Settings.Default.ItemClassesFilePath;
                if (FilePath == null) return;
                if (File.Exists(FilePath))
                {
                    var jsonString = File.ReadAllText(FilePath);
                    var jsonObject = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(jsonString);
                    ItemClasses = jsonObject;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error happened during the loading of Item Classes.\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void ConvertItemListToExcel(List<Item> Items, string FilePath)
        {
            ExcelPackage.License.SetNonCommercialPersonal("Kokai");
            ExcelPackage excelPackage = new ExcelPackage();
            ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets.Add("ObservableItems");
            var ItemProperties = typeof(Item).GetProperties();
            var PropColumnCounter = 1;
            foreach (var Property in ItemProperties)
            {
                worksheet.Cells[1, PropColumnCounter].Value = Property.Name;
                PropColumnCounter++;
            }
            var RowCounter = 2;
            foreach (var Item in Items)
            {
                PropColumnCounter = 1;
                foreach (var Property in ItemProperties)
                {
                    var value = Property.GetValue(Item);
                    if (value is List<Configuration> configurations)
                    {
                        worksheet.Cells[RowCounter, PropColumnCounter].Value = string.Join(", ", configurations.Select(c => c.ToString()));
                    }
                    else
                    {
                        worksheet.Cells[RowCounter, PropColumnCounter].Value = value;
                    }
                    PropColumnCounter++;
                }

                RowCounter++;
            }
            // Save the Excel file
            worksheet.Cells.AutoFitColumns();
            try
            {
                excelPackage.SaveAs(new FileInfo(FilePath));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        object ICloneable.Clone()
        {
            return Clone();
        }
    }

}
