using System.Diagnostics;
using System.Text;
using ArcherTools_0._0._1.classes;
using ArcherTools_0._0._1.classes.legacy;
using ArcherTools_0._0._1.methods.powerhouse;
using ArcherTools_0._0._1.utilities.handlers;
using OfficeOpenXml;
using static ArcherTools_0._0._1.DirectoryControl;

namespace ArcherTools_0._0._1.forms.user_controls
{
    public partial class ConfigurationStandaloneUC : UserControl, IMethodModule
    {
        public string ModuleName => "Item Configuration";

        public string Category => "Inventory, Prereceiving";

        public ConfigurationStandaloneUC()
        {
            InitializeComponent();
            Load += ConfigurationStandaloneUC_Load;
        }

        private void ConfigurationStandaloneUC_Load(object? sender, EventArgs e)
        {
            try
            {
                importbox.BackColor = Color.Transparent;
                importbox.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString() + $"\n{ex.StackTrace}");
            }
        }

        private void return_Click(object sender, EventArgs e)
        {
            var _pageHandler = PageHandler.GetInstance();
            var modularHubUC = new ModularHubUC();
            this.FindForm().Size = ModularHubUC.ThisSize;
            _pageHandler.LoadUserControl(modularHubUC);

        }

        private async void beginBtn_Click(object sender, EventArgs e)
        {
            var itemBox = itemValues_Box;
            var ownerBox = owner_TxtBox;
            var hasParams = false;
            if (itemBox.Lines.Length > 0)
            {
                var Dictionary = new Dictionary<LegacyItem, string>();
                var Items = new List<Item>();
                foreach (var param in Inventory.Params)
                {
                    if (itemBox.Lines.Contains(param))
                    {
                        hasParams = true;
                    }
                }
                if (!hasParams)
                {
                    MessageBox.Show("Lack of params, <create> or <clone> expected", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (!itemBox.Lines.Contains("from") && !itemBox.Lines.Contains("to") && !itemBox.Lines.Contains("create") && itemBox.Lines.Contains("clone"))
                {
                    foreach (var line in itemBox.Lines)
                    {
                        var split_line = line.Split(';');
                        if (split_line.Length == 2)
                        {
                            var item = new LegacyItem(split_line[0].Trim());
                            var cfg_codes = split_line[1].Trim();
                            Dictionary.TryAdd(item, cfg_codes);
                            Debug.WriteLine(Dictionary[item]);
                        }
                    }
                    var CTS = new CancellationTokenSource();
                    Clipboard.Clear();
                    var clonecfgtask = new Task(async () =>
                    {
                        var InventoryTask = new Inventory();
                        await InventoryTask.CloneNewConfigForItems(Dictionary, ownerBox.Text);
                    });
                    clonecfgtask.Start();
                }
                if (!itemBox.Lines.Contains("from") && !itemBox.Lines.Contains("to") && itemBox.Lines.FirstOrDefault(x => x.StartsWith("create")) != null)
                {
                    var charsToRemove = new[] { "P", "C", "S", "p", "c", "s" };
                    List<string> args = new();
                    foreach (var line in itemBox.Lines)
                    {

                        if (line.Contains("create"))
                        {
                            line.Replace("create", "");
                        }
                        if (line.Contains("nodefault"))
                        {
                            if (!args.Contains("nodefault"))
                            {
                                args.Add("nodefault");
                            }
                        }
                    }
                    Clipboard.Clear();
                    Items = ConvertToItems();
                    var createcfgtask = new Task(async () =>
                    {
                        var InventoryTask = new Inventory();
                        await InventoryTask.CreateNewConfigForItems(Items, owner_TxtBox.Text, args.ToArray());
                    });
                    createcfgtask.Start();
                }
                if (itemBox.Lines.Contains("shortage"))
                {
                    Items = ConvertToItems();
                    var InventoryTask = new Inventory();
                    await InventoryTask.AdjustCfgShortagesForItems(Items, owner_TxtBox.Text);
                }
                if (itemBox.Lines.Contains("extraction") && !itemBox.Lines.Contains("styles"))
                {
                    Items = ConvertToItems();
                    CfgExtraction(Items);

                }
                if (itemBox.Lines.Contains("extraction styles"))
                {
                    Debug.WriteLine("yo");
                    Items = ConvertToItems();
                    var InventoryTask = new Inventory();
                    _ = InventoryTask.ExtractItemCodes(Items);
                }

                if (string.IsNullOrEmpty(owner_TxtBox.Text))
                {
                    owner_TxtBox.Text = "(ALL)";
                }



            }


        }

        private void CfgExtraction(List<Item> Items)
        {
            var InventoryTask = new Inventory();
            _ = InventoryTask.ExtractConfigurations(Items);
        }

        private List<Item> ConvertToItems()
        {
            var form = FindForm();
            if (form != null)
                form.Enabled = false;
            var items = new List<Item>();
            if (itemValues_Box.Lines.Length > 0)
            {
                var IsDefault = itemValues_Box.Lines.FirstOrDefault(x => x.Contains("nodefault", StringComparison.OrdinalIgnoreCase)) == null;
                foreach (var Line in itemValues_Box.Lines)
                {
                    Debug.WriteLine(itemValues_Box.Lines.FirstOrDefault(x => x.StartsWith("create", StringComparison.OrdinalIgnoreCase)));
                    if (itemValues_Box.Lines.FirstOrDefault(x => x.StartsWith("create", StringComparison.OrdinalIgnoreCase)) != null || itemValues_Box.Lines.FirstOrDefault(x => x.StartsWith("clone", StringComparison.OrdinalIgnoreCase)) != null || itemValues_Box.Lines.FirstOrDefault(x => x.Contains("create nodefault", StringComparison.OrdinalIgnoreCase)) != null)
                    {
                        if (Line.Contains(";"))
                        {
                            var SplitLine = Line.Split(";", StringSplitOptions.RemoveEmptyEntries);
                            var Item = new Item(SplitLine[0]);
                            if (SplitLine[1].Contains(","))
                            {
                                var SplitSplitLine = SplitLine[1].Split(",", StringSplitOptions.RemoveEmptyEntries);
                                foreach (var splitLine in SplitSplitLine)
                                {
                                    var Cfg = new Configuration(int.Parse(splitLine));
                                    Cfg.CfgOrigin = Configuration.Origin.User;
                                    Item.AddConfiguration(Cfg);
                                }
                                if (Item != null && Item.Configurations != null && Item.Configurations.Count > 0)
                                    Item!.Configurations.FirstOrDefault()!.IsDefault = IsDefault;

                            }
                            else
                            {
                                var Cfg = new Configuration(int.Parse(SplitLine[1]));
                                Cfg.IsDefault = true;
                                Item.AddConfiguration(Cfg);
                            }
                            items.Add(Item);
                        }
                    }
                    else if (itemValues_Box.Lines.Contains("shortage"))
                    {
                        if (Line.Contains(";"))
                        {
                            var SplitLine = Line.Split(";", StringSplitOptions.RemoveEmptyEntries);
                            var Item = new Item(SplitLine[0]);
                            Item.ItemPieces = int.Parse(SplitLine[1]);
                            items.Add(Item);
                        }
                    }
                    else if (itemValues_Box.Lines.Contains("extraction") && !itemValues_Box.Lines.Contains("styles"))
                    {
                        if (!Line.Equals("extraction"))
                        {
                            var Item = new Item(Line);
                            items.Add(Item);
                        }
                    }
                    else if (itemValues_Box.Lines.Contains("extraction styles"))
                    {
                        if (!Line.StartsWith("extraction"))
                        {
                            var Item = new Item();
                            Item.Style = Line;
                            items.Add(Item);
                        }
                    }
                }
            }
            if (form != null)
                form.Enabled = true;
            items.ForEach(p => p.Configurations.ForEach(t => Debug.WriteLine(t.Pieces)));
            return items;
        }

        private void importbox_Click(object sender, EventArgs e)
        {
            OpenFileDialog OFD = new OpenFileDialog();
            OFD.Filter = "Excel Workbook | *.xlsx";
            OFD.InitialDirectory = AppItemFolder;
            OFD.Title = "Import File";
            var OFDResult = OFD.ShowDialog();
            List<string> OverrideLines = new();
            StringBuilder stringBuilder = new();
            if (OFDResult == DialogResult.OK || OFDResult == DialogResult.Yes)
            {
                ExcelPackage.License.SetNonCommercialPersonal("Kokai");
                ExcelPackage excelPackage = new ExcelPackage(new FileInfo(OFD.FileName));
                ExcelWorksheet? FirstWorksheet = excelPackage.Workbook.Worksheets.FirstOrDefault();
                var ItemCodeHeader = 0;
                var TotalPcsHeader = 0;
                for (int i = 1; i <= 100; i++)
                {
                    var current_cell = FirstWorksheet?.Cells[1, i];
                    if (current_cell?.Value != null)
                    {
                        if (current_cell.Value.Equals(nameof(Item.ItemCode)))
                            ItemCodeHeader = i;
                        if (current_cell.Value.Equals(nameof(Item.ItemPieces)))
                            TotalPcsHeader = i;
                    }
                }

                if (ItemCodeHeader == 0 || TotalPcsHeader == 0)
                    return;

                for (int i = 2; i <= FirstWorksheet?.Dimension.End.Row; i++)
                {
                    object? ItemCodeCell = FirstWorksheet?.Cells[i, ItemCodeHeader].Value;
                    object? TotalPcsCell = FirstWorksheet?.Cells[i, TotalPcsHeader].Value;
                    stringBuilder.AppendLine($"{ItemCodeCell} ; {TotalPcsCell}");
                }
                OverrideLines = stringBuilder.ToString().Split(Environment.NewLine.ToCharArray(), StringSplitOptions.RemoveEmptyEntries).ToList();
                itemValues_Box.Lines = OverrideLines.ToArray();
            }
        }
    }
}
