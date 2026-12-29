using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Text;
using ArcherTools_0._0._1.methods.powerhouse;
using ArcherTools_0._0._1.utilities.handlers;
using static ArcherTools_0._0._1.DirectoryControl;
using Item = ArcherTools_0._0._1.classes.Item;

namespace ArcherTools_0._0._1.forms.user_controls
{

    public partial class AdjustOrderStandalone : UserControl
    {
        private bool isAddingNewRow = false;
        public static AdjustOrderStandalone? Instance { get; private set; }
        public static Form? InstanceForm { get; private set; }
        public BindingList<Item> Items { get; private set; } = new();

        private Size FormSize = new Size(700, 540);

        public AdjustOrderStandalone()
        {
            InitializeComponent();
            Load += AdjustOrderStandalone_Load;
            item_Table_dtgrid.DataSource = Items;
            item_Table_dtgrid.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
            item_Table_dtgrid.AllowUserToAddRows = false;
            item_Table_dtgrid.KeyDown += Item_Table_dtgrid_KeyDown;
            begin_Btn.MouseClick += begin_Btn_Click;
            owner_TxtBox.Validating += Owner_TxtBox_Validating;
            item_Table_dtgrid.Invalidated += Item_Table_dtgrid_Invalidated;
            _ = AdjustSize();

            //ObservableItems.AddingNew += OnAddingNewToBindingSource;

        }

        private void Owner_TxtBox_Validating(object? sender, CancelEventArgs e)
        {
            FindForm().Enabled = false;
            foreach (var bindingitem in Items)
            {
                if (!string.IsNullOrEmpty(bindingitem.Style) || !string.IsNullOrEmpty(bindingitem.Color) || !string.IsNullOrEmpty(bindingitem.SizeX))
                {
                    bindingitem.Owner = owner_TxtBox.Text.Trim();
                }
            }
            item_Table_dtgrid.Refresh();
            FindForm().Enabled = true;
        }

        public async Task AdjustSize()
        {
            while (FindForm() == null)
            {
                await Task.Delay(50);
            }
            FindForm().Size = FormSize;
        }

        private void Item_Table_dtgrid_Invalidated(object? sender, InvalidateEventArgs e)
        {
            if (isAddingNewRow)
                return;

            if (Items.Count == 0 || !IsLastRowEmpty())
            {
            }
        }

        private void OnAddingNewToBindingSource(object sender, AddingNewEventArgs e)
        {
            Item item = new Item
            {
                Owner = !string.IsNullOrEmpty(owner_TxtBox.Text.Trim()) ? owner_TxtBox.Text.Trim() : string.Empty,
            };
            e.NewObject = item;
        }

        private void AdjustOrderStandalone_Load(object? sender, EventArgs e)
        {
            Instance = this;
            InstanceForm = FindForm();
            InstanceForm.FormClosed += (s, args) => { Instance = null; InstanceForm = null; }; // Clear instance on form close        
            HideUnwantedColumns();
            Items.AddNew();

        }

        private void Item_Table_dtgrid_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.C)
            {
                CopySelectedCellsToClipboard();
                e.Handled = true;
            }
            else if (e.Control && e.KeyCode == Keys.V)
            {
                PasteClipboardData();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Delete)
            {
                EraseSelectedCells();
                e.Handled = true;
            }
        }

        private void HideUnwantedColumns()
        {
            item_Table_dtgrid.Columns["Line"].Visible = false;
            item_Table_dtgrid.Columns["Upc1"].Visible = false;
            item_Table_dtgrid.Columns["Upc2"].Visible = false;
            item_Table_dtgrid.Columns["Po"].Visible = false;
            item_Table_dtgrid.Columns["SizeY"].Visible = false;
            item_Table_dtgrid.Columns["Flags"].Visible = false;
            item_Table_dtgrid.Columns["Description"].Visible = false;
            item_Table_dtgrid.Columns["Owner"].Visible = false;
            item_Table_dtgrid.Columns["ItemClass"].Visible = false;
            item_Table_dtgrid.Columns["InventoryType"].Visible = false;
            item_Table_dtgrid.Columns["ItemCode"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
        }

        private void returnBtn_Click(object sender, EventArgs e)
        {
            var _pageHandler = PageHandler.GetInstance();
            var modularHubUC = new ModularHubUC();
            this.FindForm().Size = ModularHubUC.ThisSize;
            _pageHandler.LoadUserControl(modularHubUC);
        }

        private void begin_Btn_Click(object sender, EventArgs e)
        {
            if (InstanceForm != null)
                InstanceForm.Enabled = false;
            Debug.WriteLine("Beginning order adjustment now...");
            Thread.Sleep(3000);
            var CTS = new CancellationTokenSource();
            var owner = string.IsNullOrEmpty(owner_TxtBox.Text.Trim()) ? string.Empty : owner_TxtBox.Text.Trim();

            if (string.IsNullOrEmpty(owner))
            {

                MessageBox.Show("Owner field cannot be empty.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (InstanceForm != null)
                    InstanceForm.Enabled = true;
                return;
            }
            List<Item> SplitList = new();
            foreach (var item in Items)
            {
                item.Owner = owner;
                var item_is_valid = EmptyFieldsOwnerCheck(item);
                if (!item_is_valid)
                {
                    InstanceForm.Enabled = true;
                    return;
                }
                var clonedItem = item.Clone();
                if (string.IsNullOrEmpty(clonedItem.ItemCode))
                {
                    clonedItem.TryGenerateItemCode();
                }
                SplitList.Add(clonedItem.Clone());

            }
            Task.Run(async () =>
            {
                var WavingTask = new Waving();
                await WavingTask.ManualAdjustmentOfToPickItems(SplitList);
            });
            InstanceForm.Enabled = true;
        }

        private void EraseSelectedCells()
        {
            if (InstanceForm != null)
                InstanceForm.Enabled = false;
            var selectedCells = item_Table_dtgrid.SelectedCells.Cast<DataGridViewCell>().ToList();
            foreach (var cell in selectedCells)
            {
                cell.Value = null;
            }
            if (InstanceForm != null)
                InstanceForm.Enabled = true;
        }

        private void CopySelectedCellsToClipboard()
        {
            var sb = new StringBuilder();

            var selectedCells = item_Table_dtgrid.SelectedCells.Cast<DataGridViewCell>().ToList();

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

        private void PasteClipboardData()
        {
            if (!Clipboard.ContainsText())
                return;

            var clipboardText = Clipboard.GetText();

            // Check if clipboard contains multiple cells (tabs or newlines)
            bool isMultiCell = clipboardText.Contains('\t') || clipboardText.Contains('\n') || clipboardText.Contains('\r');

            if (!isMultiCell)
            {
                // Single value paste — paste into all selected cells
                var selectedCells = item_Table_dtgrid.SelectedCells.Cast<DataGridViewCell>().ToList();

                foreach (var cell in selectedCells)
                {
                    if (cell.RowIndex >= Items.Count)
                    {
                        // Add rows if needed
                        while (Items.Count <= cell.RowIndex)
                            Items.Add(new Item());
                    }

                    var propName = item_Table_dtgrid.Columns[cell.ColumnIndex].DataPropertyName;
                    if (string.IsNullOrEmpty(propName))
                        continue;

                    var prop = typeof(Item).GetProperty(propName);
                    if (prop == null || !prop.CanWrite)
                        continue;

                    try
                    {
                        object convertedValue = Convert.ChangeType(clipboardText, prop.PropertyType);
                        prop.SetValue(Items[cell.RowIndex], convertedValue);
                    }
                    catch
                    {
                        // ignore errors
                    }
                }
            }
            else
            {
                // Multi-cell paste — paste starting at current cell (original behavior)
                var lines = clipboardText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
                if (lines.Length == 0)
                    return;

                int startRow = item_Table_dtgrid.CurrentCell?.RowIndex ?? 0;
                int startCol = item_Table_dtgrid.CurrentCell?.ColumnIndex ?? 0;

                List<string[]> pastedData = new List<string[]>();
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;
                    pastedData.Add(line.Split('\t'));
                }

                int requiredRows = startRow + pastedData.Count;
                while (Items.Count < requiredRows)
                {
                    Items.Add(new Item());
                }

                for (int i = 0; i < pastedData.Count; i++)
                {
                    var rowValues = pastedData[i];
                    int currentRow = startRow + i;

                    for (int j = 0; j < rowValues.Length; j++)
                    {
                        int currentCol = startCol + j;
                        if (currentCol >= item_Table_dtgrid.ColumnCount)
                            break;

                        var propName = item_Table_dtgrid.Columns[currentCol].DataPropertyName;
                        if (string.IsNullOrEmpty(propName))
                            continue;

                        var prop = typeof(Item).GetProperty(propName);
                        if (prop == null || !prop.CanWrite)
                            continue;

                        string value = rowValues[j];
                        try
                        {
                            object convertedValue = Convert.ChangeType(value, prop.PropertyType);
                            prop.SetValue(Items[currentRow], convertedValue);
                        }
                        catch
                        {
                            // ignore errors
                        }
                    }
                }
            }

            item_Table_dtgrid.Refresh();
        }

        private bool EmptyFieldsOwnerCheck(Item? Item)
        {
            if (string.IsNullOrEmpty(Item?.Owner))
            {
                MessageBox.Show("Owner field for some items are missing.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (string.IsNullOrEmpty(Item.Style) && string.IsNullOrEmpty(Item.Color) && string.IsNullOrEmpty(Item.SizeX))
                return true;
            if (string.IsNullOrEmpty(Item.Style) || string.IsNullOrEmpty(Item.Color) || string.IsNullOrEmpty(Item.SizeX))
            {
                if (Item.Owner.Equals("BYD", StringComparison.CurrentCultureIgnoreCase))
                {
                    if (string.IsNullOrEmpty(Item.ItemCode))
                    {
                        MessageBox.Show("For BYD if no item code is provived, then the fields Style, Color and SizeX are required.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
                else
                {
                    if (string.IsNullOrEmpty(Item.ItemCode))
                    {
                        MessageBox.Show("Item code field for some items are missing.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
            return true;
        }

        private bool IsLastRowEmpty()
        {
            if (Items.Count == 0)
                return false;

            var last = Items[Items.Count - 1];
            var props = typeof(Item).GetProperties();

            foreach (var p in props)
            {
                if (p.PropertyType.IsClass && p.PropertyType != typeof(string))
                    continue; // Skip nested objects

                var val = p.GetValue(last);
                if (val != null)
                {
                    if (p.PropertyType == typeof(string) && !string.IsNullOrEmpty((string)val))
                        return false;
                    else if (p.PropertyType.IsValueType && !val.Equals(Activator.CreateInstance(p.PropertyType)))
                        return false;
                }
            }

            return true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var local_list = Items.ToList();
            local_list.ForEach(p => p.TryGenerateItemCode());
            local_list.RemoveAll(n => n.ItemCode == null);
            SaveFileDialog SFD = new SaveFileDialog();
            SFD.InitialDirectory = AppItemFolder;
            SFD.Title = "Save File";
            SFD.Filter = "Excel Workbook | *.xlsx";
            var DialogResult = SFD.ShowDialog();
            if (DialogResult == DialogResult.OK || DialogResult == DialogResult.Yes)
            {
                Item.ConvertItemListToExcel(local_list, Path.Combine(AppItemFolder, $"{Path.GetFileNameWithoutExtension(SFD.FileName)}.xlsx"));
            }

        }
    }
}
