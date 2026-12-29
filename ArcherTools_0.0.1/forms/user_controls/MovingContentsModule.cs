using System.Data;
using System.Diagnostics;
using ArcherTools_0._0._1.enums;
using ArcherTools_0._0._1.methods.powerhouse;
using OfficeOpenXml;
using static ArcherTools_0._0._1.utilities.FormUtilities;

namespace ArcherTools_0._0._1.forms.user_controls
{
    public partial class MovingContentsModule : UserControl, IMethodModule
    {
        public static MovingContentsModule? Instance { get; set; }
        public Size FormSize { get; set; } = new Size(725, 543);
        public DataTable? ContentsDataTable { get; set; }
        public MovingContentsModule(string? title = null, string? subtitle = null)
        {
            InitializeComponent();
            if (!string.IsNullOrEmpty(title) && !string.IsNullOrEmpty(subtitle))
            {
                InitializeTitleSubtitle(title, subtitle);
            }
            Load += MovingContentsModule_Load;
        }

        private void MovingContentsModule_Load(object? sender, EventArgs e)
        {
            Instance = this;
        }

        public string ModuleName => "Contents Move";
        public string Category => "Inventory";

        public void ImportExcelToDataGridView(string filePath, DataGridView dataGridView)
        {
            ExcelPackage.License.SetNonCommercialPersonal("Kokai");

            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                var worksheet = package.Workbook.Worksheets[0];
                var dt = new DataTable();

                foreach (var firstRowCell in worksheet.Cells[1, 1, 1, worksheet.Dimension.End.Column])
                {
                    var normalizedHeader = SheetTranslatorSemiEnum.GetColumnName(firstRowCell.Text.Trim(), null, true) ?? firstRowCell.Text;
                    dt.Columns.Add(normalizedHeader);
                }

                for (int rowNum = 2; rowNum <= worksheet.Dimension.End.Row; rowNum++)
                {
                    var wsRow = worksheet.Cells[rowNum, 1, rowNum, worksheet.Dimension.End.Column];
                    var row = dt.NewRow();

                    int i = 0;
                    foreach (var cell in wsRow)
                    {
                        row[i++] = cell.Text;
                    }

                    dt.Rows.Add(row);

                }

                ContentsDataTable = dt;
                dataGridView.DataSource = ContentsDataTable;
            }
        }

        public async Task AdjustSize()
        {
            while (FindForm() == null)
            {
                await Task.Delay(50);
            }
            SetPropertySafely(FindForm(), "ClientSize", FormSize);
        }

        private void excelImportPictureBox_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Excel Files|*.xlsx";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    ImportExcelToDataGridView(ofd.FileName, Instance?.ContentsDataGridView);
                }
            }
        }

        private void runMethod_btn_Click(object sender, EventArgs e)
        {
            string? OverrideLocation = LocationOverride_TxtBox.Text.Trim();
            Inventory.InventoryMoveSettings Settings = PalletIsDestination_CheckBox.Checked ? Inventory.InventoryMoveSettings.PalletIsDestination : Inventory.InventoryMoveSettings.None;

            Thread workThread = new Thread(async () =>
            {
                SetPropertySafely(sender as Button, "Enabled", false);
                try
                {
                    var InventoryTask = new Inventory();
                    _ = await InventoryTask.MoveLocationsForContents(DataTableContents: ContentsDataTable, Settings: Settings, OverrideLocation: OverrideLocation);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"{ex.Message} during running move locations");
                }
                SetPropertySafely(sender as Button, "Enabled", true);
            });
            workThread.Start();
        }
    }
}
