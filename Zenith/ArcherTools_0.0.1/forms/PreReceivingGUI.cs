using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.Caching;
using ArcherTools_0._0._1.classes;
using ArcherTools_0._0._1.methods.powerhouse;
using ArcherTools_0._0._1.office;
using ArcherTools_0._0._1.utilities.strings;
using Container = ArcherTools_0._0._1.classes.Container;

namespace ArcherTools_0._0._1.forms
{
    public partial class PreReceivingGUI : Form
    {
        private string _title;
        private string _desc;
        public static PreReceivingGUI? _instance;
        private Point mouseDownLocation;

        internal string imaFilePath = string.Empty;
        internal string bydFilePath = string.Empty;

        private static ConcurrentDictionary<string, int>? excelValueColumns;
        private static int minimumRow;
        public static int MinimumRow { get => minimumRow; set => minimumRow = value; }
        public static ConcurrentDictionary<string, int>? ExcelValueColumns { get => excelValueColumns; set => excelValueColumns = value; }


        public PreReceivingGUI(string title, string desc)
        {

            InitializeComponent();
            _title = title;
            _desc = desc;
            this.Load += onLoad;
        }

        private void close_Btn_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
        }

        private void onLoad(object sender, EventArgs e)
        {
            title_Label.Text = _title;
            description_Label.Text = _desc;
            imaFile_lbl.Text = imaFile_lbl.Text + " Not loaded";
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl.GetType() != typeof(Button) && (ctrl != imaFile_lbl))
                {
                    ctrl.MouseDown += new MouseEventHandler(PreReceivingGUI_MouseDown);
                    ctrl.MouseMove += new MouseEventHandler(PreReceivingGUI_MouseMove);
                }
                if (ctrl.GetType() == typeof(Panel))
                {
                    foreach (Control ctrlInCtrl in ctrl.Controls)
                    {
                        if (ctrlInCtrl.GetType() != typeof(Button))
                        {
                            ctrlInCtrl.MouseDown += new MouseEventHandler(PreReceivingGUI_MouseDown);
                            ctrlInCtrl.MouseMove += new MouseEventHandler(PreReceivingGUI_MouseMove);
                        }
                    }

                }
            }
        }

        private void PreReceivingGUI_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                // Capture the mouse position when the left button is pressed
                mouseDownLocation = e.Location;
            }
        }

        private void PreReceivingGUI_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                // Adjust the form's position based on the mouse movement
                var deltaX = e.X - mouseDownLocation.X;
                var deltaY = e.Y - mouseDownLocation.Y;

                this.Location = new Point(
                    this.Location.X + deltaX,
                    this.Location.Y + deltaY
                );
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Excel Sheet (*.xlsx)|*.xlsx|All Files(*.*)|*.*";
            openFileDialog.FilterIndex = 0;
            openFileDialog.Multiselect = false;
            string filePath;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                filePath = openFileDialog.FileName;
                string status = imaFile_lbl.Text.Split(':')[0] + $": {Path.GetFileName(filePath)}";
                imaFilePath = filePath;
                imaFile_lbl.Text = status;
                try
                {
                    var trycache = MemoryCache.Default.Get("PreRCVPreviousValues");
                    if (trycache != null)
                    {
                        MemoryCache.Default.Remove("PreRCVPreviousValues");
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error removing cache: {ex.Message}");
                }
            }
        }

        internal string CheckForPL(string FilePath, string[] PLWorksheets)
        {
            if (!string.IsNullOrEmpty(FilePath))
            {
                ExcelHandler exHandler = new ExcelHandler(FilePath);
                var worksheets = exHandler.GetWorksheets();
                if (worksheets != null)
                {
                    if (worksheets.Count > 0)
                    {
                        foreach (var worksheet in worksheets)
                        {
                            foreach (var plWorksheet in PLWorksheets)
                            {
                                Debug.WriteLine(Strings.CosineSimilarity(worksheet.Name.ToLower(), plWorksheet));
                                if (Strings.CosineSimilarity(worksheet.Name.ToLower(), plWorksheet) >= 49)
                                {
                                    Debug.WriteLine($"there is {plWorksheet} or similar.\nsimilarity: {Strings.CosineSimilarity(worksheet.Name.ToLower(), plWorksheet)}");
                                    return worksheet.Name;
                                }
                            }
                        }
                    }
                }
            }
            return string.Empty;
        }
        private void imaprercv_Btn_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(imaFilePath))
            {
                ExcelHandler exHandler = new ExcelHandler(imaFilePath);
                var worksheetName = CheckForPL(imaFilePath, new string[] { "detail pl", "detail packing list" });
                if (!string.IsNullOrEmpty(worksheetName))
                {
                    Prereceiving.AccessibleWorksheetName = worksheetName;
                    //ConcurrentBag<string> listToLook = ["Style", "P.O. No", "Description", "Color", "Quantity", "Total PC"];
                    ConcurrentDictionary<string, int> listToLookV2 = new ConcurrentDictionary<string, int>
                    {
                        ["Style"] = 50,
                        ["P.O. No"] = 40,
                        ["Description"] = 40,
                        ["Color"] = 40,
                        ["Quantity"] = 40,
                        ["Total PC"] = 95
                    };
                    var FoundColumnRowPairs = exHandler.SearchWorksheetFor(worksheetName, listToLookV2);
                    var rowList = new List<int>();
                    foreach (var ColumnRowPair in FoundColumnRowPairs)
                    {
                        rowList.Add(ColumnRowPair.Value["row"]);
                    }
                    int minRow = rowList.Count == 0 ? 1 : rowList.Min();
                    PreReceivingGUI_prestart preReceivingGUI_Prestart = new PreReceivingGUI_prestart(FoundColumnRowPairs, imaFilePath);
                    Debug.WriteLine("preshow");
                    preReceivingGUI_Prestart.ShowDialog(this);
                    Debug.WriteLine("aftershow");
                }
            }
        }

        private async void test_btn_Click(object sender, EventArgs e)
        {
            var split_manifest = Path.GetFileName(imaFilePath).Split('-');
            if (SelectedContainer.GetContainerById(split_manifest[1]) == null)
            {
                Container newCtn = new Container(split_manifest[1].Trim(), "IMA", new() { new Release(1) });
                SelectedContainer.AddContainerToList(newCtn);
                SelectedContainer.SelectContainer(newCtn);
            }
            var PreRcvTask = new Prereceiving(Prereceiving.AccessibleFilePath, Prereceiving.AccessibleWorksheetName, "IMA");
            PreRcvTask.ExcelValueColumns = ExcelValueColumns;
            PreRcvTask.MinimumRow = MinimumRow;
            Prereceiving.AccessibleFilePath = string.Empty;
            Prereceiving.AccessibleWorksheetName = string.Empty;
            await PreRcvTask.FillContainerFromPL();

        }

        private void button2_Click(object sender, EventArgs e)
        {
        }

        private void bydprercv_btn_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(bydFilePath))
            {
                ExcelHandler ExHandler = new ExcelHandler(bydFilePath);
                ConcurrentDictionary<string, int> ValuesToLookFor = new ConcurrentDictionary<string, int>()
                {
                    ["Sty#"] = 50,
                    ["CTN"] = 70,
                    ["CODE"] = 70,
                    ["TOTAL"] = 90
                };
                var FoundColumnRowPairs = ExHandler.SearchWorksheetFor("packing list-format", ValuesToLookFor);
                foreach (var ColumnRowPair in FoundColumnRowPairs)
                {
                    Debug.WriteLine(ColumnRowPair.Key + " " + ColumnRowPair.Value["row"] + " " + ColumnRowPair.Value["column"]);
                }
            }
        }

    }
}

