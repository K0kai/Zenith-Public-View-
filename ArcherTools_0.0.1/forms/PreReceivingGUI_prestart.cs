using System.Collections.Concurrent;
using System.Data;
using System.Runtime.Caching;
using ArcherTools_0._0._1.methods.powerhouse;
using ArcherTools_0._0._1.office;

namespace ArcherTools_0._0._1.forms
{
    public partial class PreReceivingGUI_prestart : Form
    {
        public static Dictionary<string, Dictionary<string, int>> StaticColumnList { get; set; } = new();
        private Dictionary<string, Dictionary<string, int>>? ColumnList { get; set; } = new Dictionary<string, Dictionary<string, int>>();
        private string? LogName { get; set; }
        public string? FilePath { get; set; }
        private static ObjectCache Cache = MemoryCache.Default;
        public PreReceivingGUI_prestart(string filePath)
        {
            filePath = filePath.Trim();
            InitializeComponent();
        }

        public PreReceivingGUI_prestart(Dictionary<string, Dictionary<string, int>> columnList, string filePath)
        {
            InitializeComponent();
            ColumnList = columnList;
            Task.Run(() =>
            {
                InitializeAutoDetectedValues();
            });
            FilePath = filePath.Trim();
        }
        private void AsyncControlTextUpdate(Control control, string text)
        {
            if (control.InvokeRequired)
            {
                control.Invoke((MethodInvoker)delegate
                {
                    control.Text = text;
                });
            }
            else
            {
                control.Text = text;
            }
        }

        private bool InitializeCacheValues()
        {
            var cache = Cache.Get("PreRCVPreviousValues") as Dictionary<string, int>;
            if (cache != null && cache.Count > 0)
            {
                PO_txtBox.Text = cache["P.O"].ToString();
                style_txtbox.Text = cache["Style"].ToString();
                desc_txtbox.Text = cache["Description"].ToString();
                color_txtbox.Text = cache["Color"].ToString();
                quantity_txtbox.Text = cache["Quantity"].ToString();
                totalpc_txtbox.Text = cache["Total PC"].ToString();
                size_txtbox.Text = cache["Size"].ToString();
                itemcode_txtbox.Text = cache["Item Code"].ToString();
                row_txtbox.Text = cache["Row"].ToString();
                return true;
            }
            return false;
        }

        private async void InitializeAutoDetectedValues()
        {
            if (InitializeCacheValues())
                return;

            if (ColumnList.Count > 0)
            {
                foreach (var txtbox in this.textbox_panel.Controls.OfType<TextBox>())
                {
                    foreach (var column in ColumnList)
                    {
                        switch (column.Key)
                        {
                            case "Style":
                                AsyncControlTextUpdate(style_txtbox, ExcelHandler.ExcelColNumsToLetter(column.Value["column"]));
                                break;
                            case "P.O No":
                                AsyncControlTextUpdate(PO_txtBox, ExcelHandler.ExcelColNumsToLetter(column.Value["column"]));
                                break;
                            case "P.O. No":
                                AsyncControlTextUpdate(PO_txtBox, ExcelHandler.ExcelColNumsToLetter(column.Value["column"]));
                                break;
                            case "Color":
                                AsyncControlTextUpdate(color_txtbox, ExcelHandler.ExcelColNumsToLetter(column.Value["column"]));
                                break;
                            case "Quantity":
                                AsyncControlTextUpdate(quantity_txtbox, ExcelHandler.ExcelColNumsToLetter(column.Value["column"]));
                                break;
                            case "Total PC":
                                AsyncControlTextUpdate(totalpc_txtbox, ExcelHandler.ExcelColNumsToLetter(column.Value["column"]));
                                break;
                            case "Description":
                                AsyncControlTextUpdate(desc_txtbox, ExcelHandler.ExcelColNumsToLetter(column.Value["column"]));
                                break;
                            default:
                                AsyncControlTextUpdate(txtbox, string.Empty);
                                break;
                        }

                    }
                }
                List<int> columnValues = ColumnList.Values
    .Where(innerDict => innerDict.ContainsKey("row"))
    .Select(innerDict => innerDict["row"])
    .ToList();
                AsyncControlTextUpdate(row_txtbox, columnValues.Min(x => (x + 1).ToString()));
            }
        }

        private void submit_btn_Click(object sender, EventArgs e)
        {
            bool AllClear = true;
            ErrorProvider.Clear();
            foreach (var txtbox in textbox_panel.Controls.OfType<TextBox>())
            {
                if (string.IsNullOrEmpty(txtbox.Text))
                {
                    ErrorProvider.SetError(txtbox, "Required Field");
                    AllClear = false;
                }
                if (!int.TryParse(txtbox.Text, out int value))
                {
                    txtbox.Text = ExcelHandler.ExcelColLettersToNum(txtbox.Text).ToString();
                    continue;
                }
            }
            if (AllClear)
            {
                ConcurrentDictionary<string, int> ValueColumnPairs = new ConcurrentDictionary<string, int>
                {
                    ["P.O"] = int.Parse(PO_txtBox.Text),
                    ["Style"] = int.Parse(style_txtbox.Text),
                    ["Description"] = int.Parse(desc_txtbox.Text),
                    ["Color"] = int.Parse(color_txtbox.Text),
                    ["Quantity"] = int.Parse(quantity_txtbox.Text),
                    ["Total PC"] = int.Parse(totalpc_txtbox.Text),
                    ["Size"] = int.Parse(size_txtbox.Text),
                    ["Item Code"] = int.Parse(itemcode_txtbox.Text),
                    ["Row"] = int.Parse(row_txtbox.Text),
                };
                if (ValueColumnPairs.Values.Contains(0))
                {
                    foreach (var txtbox in textbox_panel.Controls.OfType<TextBox>())
                    {
                        if (string.IsNullOrEmpty(txtbox.Text) || txtbox.Text.Contains("0"))
                        {
                            ErrorProvider.SetError(txtbox, "Required Field");
                            AllClear = false;
                        }

                    }
                    return;
                }
                Cache.Set("PreRCVPreviousValues", ValueColumnPairs.ToDictionary(), new CacheItemPolicy() { AbsoluteExpiration = DateTimeOffset.Now.AddMinutes(60) });
                PreReceivingGUI.MinimumRow = int.Parse(row_txtbox.Text);
                PreReceivingGUI.ExcelValueColumns = new ConcurrentDictionary<string, int>(ValueColumnPairs);
                Prereceiving.AccessibleFilePath = FilePath;
                this.Close();
            }
        }

        private void toggleNum_btn_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox? checkbox = sender as CheckBox;

            if (checkbox == null)
                return;

            if (checkbox.Checked)
            {
                foreach (var txtbox in textbox_panel.Controls.OfType<TextBox>().Select(txt => txt).Where(txtname => txtname.Name != "row_txtbox").ToList())
                {
                    int value = 0;
                    var parseResult = int.TryParse(txtbox.Text, out value);
                    txtbox.Text = !parseResult ? ExcelHandler.ExcelColLettersToNum(txtbox.Text).ToString() : value.ToString();
                }
            }
            else
            {
                foreach (var txtbox in textbox_panel.Controls.OfType<TextBox>().Select(txt => txt).Where(txtname => txtname.Name != "row_txtbox").ToList())
                {
                    int value = 0;
                    var parseResult = int.TryParse(txtbox.Text, out value);
                    txtbox.Text = parseResult ? ExcelHandler.ExcelColNumsToLetter(value).ToString() : txtbox.Text;
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void PreReceivingGUI_prestart_Load(object sender, EventArgs e)
        {

        }
    }
}
