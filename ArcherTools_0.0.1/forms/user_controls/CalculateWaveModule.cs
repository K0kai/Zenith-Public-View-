using System.Data;
using System.Diagnostics;
using System.Text;
using System.Windows.Forms;
using ArcherTools_0._0._1.cfg;
using ArcherTools_0._0._1.classes;
using ArcherTools_0._0._1.enums;
using ArcherTools_0._0._1.forms.auxiliary;
using ArcherTools_0._0._1.methods.powerhouse;
using ArcherTools_0._0._1.utilities.extensions;
using ArcherTools_0._0._1.utilities.handlers;
using ArcherTools_0._0._1.utilities.strings;
using OfficeOpenXml;
using static ArcherTools_0._0._1.methods.powerhouse.Waves;
using static ArcherTools_0._0._1.utilities.FormUtilities;
using Exception = System.Exception;

namespace ArcherTools_0._0._1.forms.user_controls
{
    public partial class CalculateWaveModule : UserControl, IMethodModule
    {

        public static CalculateWaveModule? Instance { get; set; }
        public Size FormSize { get; set; } = new Size(767, 560);
        public DataTable ContentsDataTable { get; set; } = new DataTable();
        public static HashSet<string> EssentialColumns { get; set; } = new HashSet<string>();
        public IEnumerable<Item> ContentsAsItems { get; set; } = new List<Item>();
        public CalculationMethod ClosingMethod { get; set; }

        public CalculateWaveModule()
        {
            InitializeComponent();
        }

        public CalculateWaveModule(string moduleName, string moduleSubtitle) : this()
        {
            InitializeTitleAndSubtitle(moduleName, moduleSubtitle);
        }

        public string ModuleName => "Wave Calculation";

        public string Category => "Waves";

        private void CalculateWaveModule_Load(object sender, EventArgs e)
        {
            Cartons_TextBox.LostFocus += Cartons_TextBox_LostFocus;
            InitializeEssentialColumns();
            ContentsDataGridView.DataSource = ContentsDataTable;
            ContentsDataGridView.Refresh();
            creditLabel.LinkClicked += CreditLabel_LinkClicked;
            ContentsDataGridView.RowsAdded += ContentsDataGridView_RowsAdded;
            ContentsDataGridView.RowsRemoved += ContentsDataGridView_RowsRemoved;
            ContentsDataGridView.CellValueChanged += ContentsDataGridView_CellValueChanged;
            showUnitsAsCartons_CheckBox.CheckedChanged += ShowUnitsAsCartons_CheckedChange;
            ContentsDataGridView.KeyDown += ContentsTable_KeyDown;
            _ = AdjustSize();
            LoadCalculationComboBox();
            Instance = this;
        }

        private void InitializeEssentialColumns()
        {
            List<DataColumn> essentialColumnsToAdd = new List<DataColumn>();
            var ItemColumn = new DataColumn("Item", typeof(string));
            var ToPickColumn = new DataColumn("To Pick");
            var InventoryTypeColumn = new DataColumn("Inventory Type", typeof(string));
            InventoryTypeColumn.DefaultValue = 1.ToString();
            essentialColumnsToAdd.Add(ItemColumn);
            essentialColumnsToAdd.Add(ToPickColumn);
            essentialColumnsToAdd.Add(InventoryTypeColumn);
            foreach (var col in essentialColumnsToAdd)
            {
                if (!ContentsDataTable.Columns.Contains(col.ColumnName))
                {
                    ContentsDataTable.Columns.Add(col);
                }
                EssentialColumns.Add(col.ColumnName);
            }
        }
           

        private void ShowUnitsAsCartons_CheckedChange(object? sender, EventArgs e)
        {
            TriggerCalculation();
        }

        public void LoadCalculationComboBox()
        {
            calculationMethod_ComboBox.DataSource = Enum.GetValues(typeof(Waves.CalculationMethod));
            calculationMethod_ComboBox.SelectedIndex = 0; // Default to the first item
            calculationMethod_ComboBox.SelectedIndexChanged += CalculationMethod_ComboBox_SelectedIndexChanged;
            calculationMethod_ComboBox.Refresh();
        }

        private void CalculationMethod_ComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ClosingMethod = (Waves.CalculationMethod)calculationMethod_ComboBox.SelectedItem!;
            TriggerCalculation();
        }

        private void ContentsDataGridView_RowsRemoved(object? sender, DataGridViewRowsRemovedEventArgs e)
        {
            UpdateContentCountLabel();
        }

        private void ContentsDataGridView_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            UpdateContentCountLabel();
        }

        private void ContentsDataGridView_RowsAdded(object? sender, DataGridViewRowsAddedEventArgs e)
        {
            UpdateContentCountLabel();
        }

        private void UpdateContentCountLabel()
        {
            var RowCountLabel = ItemCount_Label;
            if (ContentsDataGridView.Rows.Count > 0)
            {
                SetPropertySafely(RowCountLabel, "Text", $"Items: {(ContentsDataGridView.AllowUserToAddRows ? ContentsDataGridView.Rows.Count - 1 : ContentsDataGridView.Rows.Count)}");
                SetPropertySafely(RowCountLabel, "ForeColor", ColorPreset.Instance.SelectedPreset?.LabelColors["ForeColor"] ?? Color.LightGray);
            }
            else
            {
                SetPropertySafely(RowCountLabel, "Text", "No items added.");
                SetPropertySafely(RowCountLabel, "ForeColor", Color.Red);
            }
        }

        private void CreditLabel_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            void VisitLink()
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = $"{creditLabel.Tag}";
                psi.UseShellExecute = true;
                Process.Start(psi);
                creditLabel.LinkVisited = true;
            }

            try
            {
                VisitLink();
            }
            catch (Exception ex)
            {
                DisplayMessageBox.Show("Unable to open the link " + ex, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TriggerCalculation()
        {
            if (int.TryParse(Cartons_TextBox.Text, out int cartons))
            {
                Cartons_TextBox.Text = cartons.ToString();
                if (cartons >= 5)
                {
                    CalculateConfigurations();
                    try
                    {
                        ConvertDataTableToItems();
                    }
                    catch (Exception ex)
                    {
                        DisplayMessageBox.Show($"Caught fatal exception while parsing the table\n{ex.StackTrace}", "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    foreach (var item in ContentsAsItems)
                    {
                        Debug.WriteLine($"{item.ItemCode}, {item.Configurations.FirstOrDefault()?.Pieces}, {item.ItemPieces}");
                    }
                }
            }
            else
            {
                Cartons_TextBox.Text = "0";
                var redText = Color.FromArgb(255, 0, 0);
                _ = FlashLabel(TotalCartons_Lbl, redText);
            }
        }

        private void Cartons_TextBox_LostFocus(object? sender, EventArgs e)
        {
            TriggerCalculation();
        }

        private async Task FlashLabel(Label label, Color flashColor)
        {
            var originalTextColor = label.ForeColor;
            for (int i = 0; i < 3; i++)
            {
                SetPropertySafely(label, "ForeColor", flashColor);
                await Task.Delay(500);
                SetPropertySafely(label, "ForeColor", originalTextColor);
                await Task.Delay(500);
            }
        }

        private bool ValidateSettings(bool LocationRequired = false, bool OwnerRequired = false, bool WaveNumberRequired = false)
        {
            var AreSettingsValid = true;
            if (ContentsDataTable == null || ContentsDataTable.Rows.Count == 0)
            {
                DisplayMessageBox.Show("Please add data before proceeding.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AreSettingsValid = false;
            }

            if (OwnerRequired && string.IsNullOrWhiteSpace(Owner_TextBox.Text))
            {
                Task.Run(() =>
                {
                    var redText = Color.FromArgb(255, 0, 0);
                    _ = FlashLabel(owner_Label, redText);
                    return Task.CompletedTask;
                });
                AreSettingsValid = false;
            }
            else
            {
                SetPropertySafely(owner_Label, "ForeColor", ColorPreset.Instance.SelectedPreset?.LabelColors["ForeColor"]);
            }

            if (WaveNumberRequired && string.IsNullOrWhiteSpace(WaveNum_TxtBox.Text) && !int.TryParse(WaveNum_TxtBox.Text, out var dump))
            {
                Task.Run(() =>
                {
                    var redText = Color.FromArgb(255, 0, 0);
                    _ = FlashLabel(WaveNum_Lbl, redText);
                    return Task.CompletedTask;
                });
                AreSettingsValid = false;
            }
            else
            {
                SetPropertySafely(WaveNum_Lbl, "ForeColor", ColorPreset.Instance.SelectedPreset?.LabelColors["ForeColor"]);
            }

            if ((LocationRequired) && string.IsNullOrWhiteSpace(WaveLocation_TxtBox.Text))
            {
                Task.Run(() =>
                {
                    var redText = Color.FromArgb(255, 0, 0);
                    _ = FlashLabel(waveLocation_Label, redText);
                    return Task.CompletedTask;
                });
                AreSettingsValid = false;
            }
            else
            {
                SetPropertySafely(waveLocation_Label, "ForeColor", ColorPreset.Instance.SelectedPreset?.LabelColors["ForeColor"]);
            }
            return AreSettingsValid;
        }

        private void ConvertDataTableToItems()
        {
            ContentsAsItems = ContentsDataTable.AsEnumerable()
    .SelectMany(row =>
    {
        var itemCode = row.Field<string>("Item")?.Trim();
        var toPick = row.Field<string>("To Pick");
        var owner = Owner_TextBox.Text.Trim();

        var config1 = row.Field<string>("Configuration 1")?.Split('*')[0].StripStringsFromNumber() ?? 0;
        var units1 = ClosingMethod == CalculationMethod.Cartons ? (row.Field<string>("Configuration 1")?.Split('*')[1].StripStringsFromNumber() ?? 0) : 0;

        var items = new List<Item>();
        var intToPick = 0;
        int.TryParse(toPick, out intToPick);

        // Always add the first configuration
        items.Add(new Item
        {
            ItemCode = itemCode,
            ItemPieces = intToPick == units1 ? intToPick : units1,
            Configurations = new List<Configuration>
            {
                new Configuration { Pieces = config1 }
            },
            Owner = owner
        });

        // If there's a second configuration, add a duplicate item
        if (ContentsDataTable.Columns.Contains("Configuration 2"))
        {
            var raw2 = row.Field<string>("Configuration 2");
            if (!string.IsNullOrWhiteSpace(raw2))
            {
                var config2 = raw2.Split('*')[0].StripStringsFromNumber();
                var units2 = raw2.Split('*')[1].StripStringsFromNumber();

                items.Add(new Item
                {
                    ItemCode = itemCode,
                    ItemPieces = intToPick == units2 ? intToPick : units2,
                    Configurations = new List<Configuration>
                    {
                        new Configuration { Pieces = config2 }
                    },
                    Owner = owner
                });
            }
        }

        return items;
    })
    .ToList();

        }

        private void CalculateConfigurations()
        {
            int.TryParse(Cartons_TextBox.Text, out int TotalCartons);
            if (ClosingMethod == CalculationMethod.Cartons)
            {
                var ItemCountWithQntyAboveZero = 0;
                var ItemCount = ContentsDataTable?.Rows.Count;

                for (int row = 0; row < ContentsDataTable?.Rows.Count; row++)
                {
                    if (int.TryParse(ContentsDataTable.Rows[row]["To Pick"].ToString(), out int intToPick) && intToPick > 0)
                    {
                        ItemCountWithQntyAboveZero++;
                    }
                }

                if (TotalCartons < 5)
                {
                    DisplayMessageBox.Show("Total cartons cannot be below 5", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (TotalCartons == 5 && TotalCartons > ItemCountWithQntyAboveZero)
                {
                    DisplayMessageBox.Show("Total cartons cannot be greater than items with quantity above zero.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (TotalCartons < ItemCountWithQntyAboveZero)
                {
                    DisplayMessageBox.Show("Total cartons cannot be lesser than items with quantity above zero.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (ItemCountWithQntyAboveZero == 0)
                {
                    DisplayMessageBox.Show("No items with quantity above zero to calculate.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (ItemCount == null || ItemCount == 0)
                {
                    DisplayMessageBox.Show("No items to calculate.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (ContentsDataTable != null)
                {
                    var TotalQuantity = ContentsDataTable.AsEnumerable()
        .Sum(row => int.TryParse(row.Field<string>("To Pick"), out var val) ? val : 0);

                    if (ContentsDataTable.Columns.Contains("Configuration 1"))
                        ContentsDataTable.Columns.Remove("Configuration 1");

                    if (ContentsDataTable.Columns.Contains("Configuration 2"))
                        ContentsDataTable.Columns.Remove("Configuration 2");

                    if (ContentsDataTable.Columns.Contains("Cartons Per Item"))
                        ContentsDataTable.Columns.Remove("Cartons Per Item");

                    if (!ContentsDataTable.Columns.Contains("Configuration 1"))
                    {
                        ContentsDataTable.Columns.Add("Configuration 1", typeof(string));
                        DataColumn? column = ContentsDataTable.Columns["Configuration 1"];

                    }

                    if (!ContentsDataTable.Columns.Contains("Configuration 2"))
                    {
                        ContentsDataTable.Columns.Add("Configuration 2", typeof(string));
                        DataColumn? column = ContentsDataTable.Columns["Configuration 2"];
                    }

                    if (!ContentsDataTable.Columns.Contains("Cartons Per Item"))
                    {
                        ContentsDataTable.Columns.Add("Cartons Per Item", typeof(int));
                        DataColumn? column = ContentsDataTable.Columns["Cartons Per Item"];
                    }

                    for (int row = 0; row < ContentsDataTable.Rows.Count; row++)
                    {
                        var itemQuantity = int.TryParse(ContentsDataTable.Rows[row]["To Pick"].ToString(), out int itQnty) ? itQnty : 0;
                        var CartonsPerItem = Math.Max(1, (int)Math.Round(TotalCartons * ((double)itemQuantity / TotalQuantity)));
                        ContentsDataTable.Rows[row]["Cartons Per Item"] = CartonsPerItem;
                    }
                    while (true)
                    {
                        var Difference = TotalCartons - ContentsDataTable.AsEnumerable()
                            .Sum(row => row.Field<int>("Cartons Per Item"));

                        Debug.WriteLine($"Difference: {Difference}");

                        if (Difference == 0)
                            break;

                        for (int row = 0; row < ContentsDataTable.Rows.Count; row++)
                        {
                            if ((int)ContentsDataTable.Rows[row]["Cartons Per Item"] > 0)
                            {
                                var CartonsPerItem = (int)ContentsDataTable.Rows[row]["Cartons Per Item"];

                                Debug.WriteLine($"Row: {row}, Cartons Per Item: {CartonsPerItem}, Difference: {Difference}");

                                if (Difference < 0)
                                {
                                    if (CartonsPerItem > 1)
                                    {
                                        ContentsDataTable.Rows[row]["Cartons Per Item"] = CartonsPerItem - 1;
                                    }
                                }
                                else if (Difference > 0 && CartonsPerItem > 1)
                                {
                                    ContentsDataTable.Rows[row]["Cartons Per Item"] = CartonsPerItem + 1;
                                }
                                else if (Difference == 0)
                                    break;

                                Difference = TotalCartons - ContentsDataTable.AsEnumerable()
                           .Sum(row => row.Field<int>("Cartons Per Item"));

                            }
                        }
                    }

                    for (int row = 0; row < ContentsDataTable.Rows.Count; row++)
                    {
                        var itemQuantity = int.TryParse(ContentsDataTable.Rows[row]["To Pick"].ToString(), out int itQnty) ? itQnty : 0;
                        var CartonsPerItem = (int)ContentsDataTable.Rows[row]["Cartons Per Item"];
                        DistributeConfigurations(itemQuantity, CartonsPerItem, row);
                    }

                    if (ContentsDataTable.AsEnumerable().Select(row => row.Field<string>("Configuration 2")).Any(config => !string.IsNullOrEmpty(config)))
                    {

                    }
                    else
                    {
                        ContentsDataTable.Columns.Remove("Configuration 2");
                    }

                    void DistributeConfigurations(int Quantity, int Cartons, int RowIndex)
                    {
                        var Base = Quantity / Cartons;
                        var Remainder = Quantity % Cartons;
                        var UnitsAsCartons = showUnitsAsCartons_CheckBox.Checked;
                        if (ContentsDataTable == null)
                            return;

                        if (Remainder == 0)
                        {
                            ContentsDataTable.Rows[RowIndex]["Configuration 1"] = $"{Base}PC * {(!UnitsAsCartons ? ((Cartons - Remainder) * Base) : Cartons - Remainder)} {(!UnitsAsCartons ? "units" : "cartons")}";
                            ContentsDataTable.Rows[RowIndex]["Configuration 2"] = string.Empty;
                        }
                        else
                        {
                            ContentsDataTable.Rows[RowIndex]["Configuration 1"] = $"{Base}PC * {(!UnitsAsCartons ? ((Cartons - Remainder) * Base) : Cartons - Remainder)} {(!UnitsAsCartons ? "units" : "cartons")}";
                            ContentsDataTable.Rows[RowIndex]["Configuration 2"] = $"{Base + 1}PC * {(!UnitsAsCartons ? (Remainder * (Base + 1)) : Remainder)} {(!UnitsAsCartons ? "units" : "cartons")}";
                        }
                    }
                }
            }
            else if (ClosingMethod == CalculationMethod.Pieces)
            {
                if (ContentsDataTable.Columns.Contains("Configuration 2"))
                    ContentsDataTable.Columns.Remove("Configuration 2");

                if (ContentsDataTable.Columns.Contains("Cartons Per Item"))
                    ContentsDataTable.Columns.Remove("Cartons Per Item");

                if (!ContentsDataTable.Columns.Contains("Configuration 1"))
                    ContentsDataTable.Columns.Add("Configuration 1");

                ContentsDataTable.Columns.Add("Cartons Per Item", typeof(int));

                for (int row = 0; row < ContentsDataTable.Rows.Count; row++)
                {
                    var ToPick = ContentsDataTable.Rows[row]["To Pick"];
                    ContentsDataTable.Rows[row]["Configuration 1"] = $"1PC * {ToPick}";
                    ContentsDataTable.Rows[row]["Cartons Per Item"] = ToPick; // Default to 1 carton per item
                }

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

        public void ImportExcelToDataGridView(string filePath, DataGridView dataGridView)
        {
            ExcelPackage.License.SetNonCommercialPersonal("Kokai");

            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                var worksheet = package.Workbook.Worksheets[0];
                var dt = new DataTable();
                var NonEmptyColumn = 0;
                var ColumnIt = 1;
                foreach (var firstRowCell in worksheet.Cells[1, 1, 1, worksheet.Dimension.End.Column])
                {
                    var cellText = firstRowCell.Text.Trim();
                    var cellBelowHeader = worksheet.Cells[Row: 2, Col: ColumnIt];
                    var textBelowHeader = cellBelowHeader.Text.Trim();
                    if (!string.IsNullOrWhiteSpace(cellText))
                    {
                        switch (cellText)
                        {
                            case "total_cartons":
                                var intParseRes = int.TryParse(textBelowHeader, out var intCell);
                                if (!intParseRes)
                                {
                                    _ = FlashLabel(TotalCartons_Lbl, Color.Red);
                                }
                                else
                                {
                                    Cartons_TextBox.Text = intCell.ToString();
                                }
                                break;
                            case "wave_location":
                                WaveLocation_TxtBox.Text = textBelowHeader;
                                break;
                            case "owner":
                                Owner_TextBox.Text = textBelowHeader;
                                break;
                            case "wave_number":
                                intParseRes = int.TryParse(textBelowHeader, out intCell);
                                if (!intParseRes)
                                {
                                    _ = FlashLabel(WaveNum_Lbl, Color.Red);
                                }
                                else
                                {
                                    WaveNum_TxtBox.Text = intCell.ToString();
                                }
                                break;
                            case "allow_pcs_short":
                                allowAddPieces_CheckBox.Checked = cellBelowHeader.Value as bool? ?? false;
                                break;
                            default:
                                var normalizedHeader = SheetTranslatorSemiEnum.GetColumnName(cellText, null, true) ?? cellText;
                                dt.Columns.Add(normalizedHeader);
                                break;
                        }

                        NonEmptyColumn++;
                    }
                    ColumnIt++;

                }

                if (NonEmptyColumn == 0)
                    return;

                for (int rowNum = 2; rowNum <= worksheet.Dimension.End.Row; rowNum++)
                {
                    var wsRow = worksheet.Cells[rowNum, 1, rowNum, NonEmptyColumn + 1];
                    var row = dt.NewRow();

                    int i = 0;
                    foreach (var cell in wsRow)
                    {
                        try
                        {
                            row[i++] = cell.Text;
                        }
                        catch (Exception)
                        {

                        }
                    }

                    dt.Rows.Add(row);

                }

                ContentsDataTable = dt;
                RemoveAllEmptyColumns(ContentsDataTable);
                InitializeEssentialColumns();
                dataGridView.DataSource = ContentsDataTable;
            }
        }

        // Checks if a column in a DataTable contains only empty or null values and deletes it if so.
        private void RemoveAllEmptyColumns(DataTable table)
        {
            if (table == null) return;
            // Collect column names to remove (avoid modifying collection while iterating)
            var columnsToRemove = new List<string>();
            foreach (DataColumn col in table.Columns)
            {
                bool allEmpty = table.AsEnumerable()
                    .All(row => string.IsNullOrWhiteSpace(row[col.ColumnName]?.ToString()));
                if (allEmpty)
                {
                    columnsToRemove.Add(col.ColumnName);
                }
            }
            foreach (var colName in columnsToRemove)
            {
                if (!EssentialColumns.Contains(colName))
                {
                    Debug.WriteLine(EssentialColumns.FirstOrDefault(x => x == colName));
                    Debug.WriteLine(colName);
                    table.Columns.Remove(colName);
                }
            }
        }

        private void AddAndFillOwnerColumn()
        {
            var Owner = Owner_TextBox.Text.Trim();
            if (!string.IsNullOrWhiteSpace(Owner) && !ContentsDataTable.Columns.Contains("Owner"))
            {
                ContentsDataTable.Columns.Add("Owner", typeof(string));
                foreach (DataRow row in ContentsDataTable.Rows)
                {
                    row["Owner"] = Owner;
                }
            }
            else if (string.IsNullOrWhiteSpace(Owner) && ContentsDataTable.Columns.Contains("Owner"))
            {
                ContentsDataTable.Columns.Remove("Owner");
            }
            else if (!string.IsNullOrWhiteSpace(Owner) && ContentsDataTable.Columns.Contains("Owner"))
            {
                foreach (DataRow row in ContentsDataTable.Rows)
                {
                    row["Owner"] = Owner;
                }
            }
            ContentsDataGridView.Columns["Owner"].Visible = false; // Hide the Owner column in the DataGridView
        }

        private void runMethod_btn_Click(object sender, EventArgs e)
        {
            var ValidationSuccessful = ValidateSettings(LocationRequired: true, OwnerRequired: true, WaveNumberRequired: true);

            if (!ValidationSuccessful)
                return;

            AddAndFillOwnerColumn();
            var WaveOptions = new AdjustWaveOptions() { AllowAddMorePieces = allowAddPieces_CheckBox.Checked, UnitsAsCartons = showUnitsAsCartons_CheckBox.Checked, CalculationMethod = ClosingMethod };
            var waveTask = new Waves();
            _ = waveTask.AdjustWaveForCalculation(ContentsDataTable, WaveLocation_TxtBox.Text.Trim(), WaveOptions, int.Parse(WaveNum_TxtBox.Text.Trim()));
        }

        public void HighlightRow(int rowIndex)
        {
            ContentsDataGridView.HighlightRow(rowIndex);
        }

        private async void extractFromPwh_ButtonClick(object sender, EventArgs e)
        {
            Waves waveTask = new Waves();
            var result = await waveTask.ExtractContentsFromPWH();
            if (result != null && result.Count > 0)
            {
                foreach (var item in result)
                {
                    ContentsDataTable.Rows.Add(item.ItemCode, item.ItemPieces);
                }
            }
            this.FindForm()?.Activate();
        }

        private void return_Btn_Click(object sender, EventArgs e)
        {
            var pageHandler = PageHandler.GetInstance();
            var modularHubUC = ModularHubUC.Instance ?? new ModularHubUC();
            pageHandler.LoadUserControl(modularHubUC);
            _ = ModularHubUC.Instance?.AdjustSize();

        }



        private async void createCfg_Btn_Click(object sender, EventArgs e)
        {
            Waves waveTask = new Waves();
            if (ValidateSettings())
            {
                ConvertDataTableToItems();
                var createResult = await waveTask.CreateConfigurationsForWave(ContentsAsItems);
                if (createResult == ReturnCodeEnum.ReturnCode.Success)
                    DisplayMessageBox.Show("Success", "Configurations created successfully.", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            }
            else
            {
                DisplayMessageBox.Show("Please ensure all required fields are filled correctly.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }


        }
        private void ContentsTable_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.C)
            {
                CopySelectedCellsToClipboard(ContentsDataGridView);
                e.Handled = true;
            }
            else if (e.Control && e.KeyCode == Keys.V)
            {
                PasteClipboardData(ContentsDataGridView);
                e.Handled = true;
            }
        }

        private void CopySelectedCellsToClipboard(DataGridView dgv)
        {
            var sb = new StringBuilder();

            var selectedCells = dgv.SelectedCells.Cast<DataGridViewCell>().ToList();

            // Group by rows, then sort columns inside each row
            var rows = selectedCells.GroupBy(c => c.RowIndex).OrderBy(g => g.Key);
            if (rows.Count() > 1)
            {
                foreach (var rowGroup in rows)
                {
                    var cells = rowGroup.OrderBy(c => c.ColumnIndex);
                    var values = cells.Select(c => c.Value?.ToString() ?? "");
                    sb.AppendLine(string.Join("\t", values));
                    Clipboard.SetText(sb.ToString());
                }
            }
            else
            {
                foreach (var rowGroup in rows)
                {
                    var cells = rowGroup.OrderBy(c => c.ColumnIndex);
                    var value = cells?.FirstOrDefault()?.Value?.ToString();
                    sb.AppendLine(value);
                    Clipboard.SetText(sb.ToString().Trim());
                }
            }
            try
            {
                Clipboard.SetText(sb.ToString().Trim());
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        private void PasteClipboardData(DataGridView dgv)
        {
            if (!Clipboard.ContainsText())
                return;

            var clipboardText = Clipboard.GetText().Trim();

            //"M16960M-SS G0022 10\t5\r\n"
            //"M16960M-SS G0022 10\r\nM16960M-SS G0022 12\r\n"
            //"M16960M-SS G0022 10\t5\r\nM16960M-SS G0022 12\t5\r\nM16960M-SS G0022 14\t5\r\nM16960M-SS G0022 16\t5\r\n"
            //"157\tM16960M-SS G0022 10\t5\r\n158\tM16960M-SS G0022 12\t5\r\n159\tM16960M-SS G0022 14\t5\r\n160\tM16960M-SS G0022 16\t5\r\n"

            // Check if clipboard contains multiple cells (tabs or newlines)

            List<DataGridViewCell> SelectedCells = ContentsDataGridView.SelectedCells.Cast<DataGridViewCell>().ToList();

            if (SelectedCells != null && SelectedCells.Count > 0)
            {

                var lines = clipboardText.Split("\r\n");

                if (lines.Length == 0)
                    return;

                
                var trueSelectionWidth = SelectedCells.Select(c => c.ColumnIndex).Distinct().Count();
                var selectionWidth = trueSelectionWidth - 1;

                var copiedTextWidth = clipboardText.Substring(0, clipboardText.IndexOf("\r\n") == -1 ? clipboardText.Length : clipboardText.IndexOf("\r\n")).Count(c => c == '\t');
                var trueSelectionLength = SelectedCells.Select(c => c.RowIndex).Distinct().Count();
                var selectionLength = trueSelectionLength - 1;
                Debug.WriteLine($"{copiedTextWidth} copied width | {selectionWidth} selection width");
                Debug.WriteLine($"{lines.Length} lines");

                if (copiedTextWidth > selectionWidth)
                {
                    DisplayMessageBox.Show("Error", "Pasted text is wider than the current selection", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                }

                var startRow = SelectedCells.Count < 50 ? SelectedCells.Select(x => x.RowIndex).Min() : SelectedCells.AsParallel().Select(x => x.RowIndex).Min();
                var startCol = SelectedCells.Count < 50 ? SelectedCells.Select(x => x.ColumnIndex).Min() : SelectedCells.AsParallel().Select(x => x.ColumnIndex).Min();

                Debug.WriteLine($"{lines.Length} copied length | {trueSelectionLength} selection length");

                var overrideLengthSelection = (trueSelectionLength >= lines.Length) ? trueSelectionLength : lines.Length;

                while (ContentsDataTable.Rows.Count - startRow < overrideLengthSelection)
                    ContentsDataTable.Rows.Add();

                for (int i = 0; i < overrideLengthSelection; i++)
                {
                    var lineLimit = i;

                    if (lineLimit >= lines.Length)
                        lineLimit = 0;

                    var values = lines[lineLimit].Split('\t');

                    var selectionOrValueLength = selectionWidth > copiedTextWidth ? selectionWidth + 1 : values.Length;
                    var overrideWidthSelection = selectionWidth > copiedTextWidth;

                    for (int j = 0; j < selectionOrValueLength; j++)
                    {
                        var valueLimit = j;

                        if (valueLimit >= values.Length)
                        {
                            valueLimit = 0;
                        }
                        Debug.WriteLine($"{startRow + i} vs {ContentsDataTable.Rows.Count}");
                        Debug.WriteLine($"col: {startCol + j}");
                        try
                        {
                            ContentsDataTable.Rows[startRow + i][startCol + j] = values[valueLimit];
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine(ex.StackTrace);
                            Debug.WriteLine(ex.Message);
                        }
                    }
                }

            }

        }

        private void excelImportPictureBox_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Excel Files|*.xlsx";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    ImportExcelToDataGridView(ofd.FileName, ContentsDataGridView);
                }
            }
        }
    }
}
