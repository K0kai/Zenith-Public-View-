using System.ComponentModel;
using System.Diagnostics;
using ArcherTools_0._0._1.classes.legacy;
using ArcherTools_0._0._1.methods.powerhouse;
using ArcherTools_0._0._1.utilities;
using ArcherTools_0._0._1.utilities.handlers;

namespace ArcherTools_0._0._1.forms.user_controls
{
    public partial class StyleStandaloneUC : UserControl
    {

        private static Size ThisUCSize = new Size(700, 500);
        internal static StyleStandaloneUC? Instance = null;
        internal static BindingSource ItemBS = new BindingSource();
        internal static BindingList<LegacyItem> ItemList = new();


        public StyleStandaloneUC()
        {
            InitializeComponent();
            this.Load += StyleStandaloneUC_Load;
        }

        private void StyleStandaloneUC_Load(object? sender, EventArgs e)
        {
            this.FindForm().Size = ThisUCSize;
            ItemBS.DataSource = ItemList;
            item_Table_dtgrid.DataSource = ItemBS;
            item_Table_dtgrid.Columns["line"].Visible = false;
            item_Table_dtgrid.Columns["WasConfigurated"].Visible = false;
            item_Table_dtgrid.Columns["owner"].Visible = false;
            item_Table_dtgrid.Columns["pieces"].Visible = false;
            item_Table_dtgrid.Columns["configuration"].Visible = false;
            item_Table_dtgrid.Columns["po"].Visible = false;
            item_Table_dtgrid.Columns["total_pieces"].Visible = false;
            item_Table_dtgrid.KeyDown += Item_Table_dtgrid_KeyDown;
            owner_TxtBox.Text = Instance?.owner_TxtBox.Text;
            modelItem_TxtBox.Text = Instance?.modelItem_TxtBox.Text;
            item_Table_dtgrid.CellEndEdit += Item_Table_dtgrid_CellEndEdit;
            this.begin_Btn.Click += Begin_Btn_Click;
        }

        private void Item_Table_dtgrid_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Modifiers == Keys.Control)
            {
                if (e.KeyCode == Keys.V)
                {
                    if (item_Table_dtgrid.SelectedCells.Count > 0)
                    {
                        var clipboardText = ClipboardHelper.GetClipboardData();
                        var rows = clipboardText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                        var values = rows.Select(r => r.Split('\t')).ToArray();

                        var selectedCells = item_Table_dtgrid.SelectedCells
                            .Cast<DataGridViewCell>()
                            .OrderBy(c => c.RowIndex)
                            .ThenBy(c => c.ColumnIndex)
                            .ToList();

                        var selectedCols = selectedCells.Select(c => c.ColumnIndex).Distinct().OrderBy(c => c).ToList();
                        var selectedRows = selectedCells.Select(c => c.RowIndex).Distinct().OrderBy(c => c).ToList();

                        // Case 1: Single value in clipboard, spread to all selected cells
                        if (values.Length == 1 && values[0].Length == 1)
                        {
                            string singleValue = values[0][0];
                            foreach (var cell in selectedCells)
                            {
                                if (!cell.ReadOnly)
                                    item_Table_dtgrid.CurrentCell = cell;
                                item_Table_dtgrid.BeginEdit(true);
                                item_Table_dtgrid.CurrentCell.Value = singleValue;
                                item_Table_dtgrid.EndEdit();
                            }
                        }
                        // Case 2: One column copied (multi-row), and one row selected per column in the grid → spread vertically down, alternating columns
                        else if (values[0].Length == 1 && values.Length > 1 && selectedCols.Count > 1)
                        {
                            // Check if only one row is selected per column
                            var colRowMap = selectedCells
                                .GroupBy(c => c.ColumnIndex)
                                .ToDictionary(g => g.Key, g => g.Select(c => c.RowIndex).Distinct().OrderBy(r => r).ToList());

                            bool isOneRowPerCol = colRowMap.All(kvp => kvp.Value.Count == 1);

                            if (isOneRowPerCol)
                            {
                                int valueIndex = 0;
                                while (valueIndex < values.Length)
                                {
                                    foreach (var col in selectedCols)
                                    {
                                        if (valueIndex >= values.Length) break;

                                        int baseRow = colRowMap[col][0] + (valueIndex / selectedCols.Count);

                                        if (baseRow < item_Table_dtgrid.RowCount && col < item_Table_dtgrid.ColumnCount)
                                        {
                                            var cell = item_Table_dtgrid.Rows[baseRow].Cells[col];
                                            if (!cell.ReadOnly)
                                                item_Table_dtgrid.CurrentCell = cell;
                                            item_Table_dtgrid.BeginEdit(true);
                                            item_Table_dtgrid.CurrentCell.Value = values[valueIndex][0];
                                            item_Table_dtgrid.EndEdit();
                                        }

                                        valueIndex++;
                                    }
                                }
                            }
                            else
                            {
                                // Fallback: Paste column data to all selected rows and columns
                                for (int i = 0; i < selectedRows.Count && i < values.Length; i++)
                                {
                                    foreach (var col in selectedCols)
                                    {
                                        int rowIndex = selectedRows[i];
                                        if (rowIndex < item_Table_dtgrid.RowCount && col < item_Table_dtgrid.ColumnCount)
                                        {
                                            var cell = item_Table_dtgrid.Rows[rowIndex].Cells[col];
                                            if (!cell.ReadOnly)
                                                item_Table_dtgrid.CurrentCell = cell;
                                            item_Table_dtgrid.BeginEdit(true);
                                            item_Table_dtgrid.CurrentCell.Value = values[i][0];
                                            item_Table_dtgrid.EndEdit();
                                        }
                                    }
                                }
                            }
                        }
                        // Case 3: Grid paste (multiple rows and columns) → like Excel
                        else
                        {
                            var anchorCell = selectedCells.First();
                            int startRow = anchorCell.RowIndex;
                            int startCol = anchorCell.ColumnIndex;

                            for (int i = 0; i < values.Length; i++)
                            {
                                for (int j = 0; j < values[i].Length; j++)
                                {
                                    int rowIndex = startRow + i;
                                    int colIndex = startCol + j;

                                    if (rowIndex < item_Table_dtgrid.RowCount && colIndex < item_Table_dtgrid.ColumnCount)
                                    {
                                        var cell = item_Table_dtgrid.Rows[rowIndex].Cells[colIndex];
                                        if (!cell.ReadOnly)
                                            item_Table_dtgrid.CurrentCell = cell;
                                        item_Table_dtgrid.BeginEdit(true);
                                        item_Table_dtgrid.CurrentCell.Value = values[i][j];
                                        item_Table_dtgrid.EndEdit();
                                    }
                                }
                            }
                        }
                    }
                }
                if (e.KeyCode == Keys.C)
                {
                    var data = string.Empty;
                    Debug.WriteLine(item_Table_dtgrid.SelectedCells.Count);
                    if (item_Table_dtgrid.SelectedCells.Count > 0)
                    {
                        foreach (DataGridViewCell cell in item_Table_dtgrid.SelectedCells)
                        {
                            if (cell.Value != null)
                            {
                                data = data + cell.Value + " ";
                                Debug.WriteLine(data);

                            }
                        }

                        ClipboardHelper.SetClipboardData(data);
                    }
                }
            }
            else
            {
                if (e.KeyCode == Keys.Delete)
                {
                    if (item_Table_dtgrid.SelectedCells.Count > 0)
                    {
                        foreach (DataGridViewCell cell in item_Table_dtgrid.SelectedCells)
                        {
                            if (cell.Value != null)
                            {
                                cell.Value = null;
                            }
                        }
                    }
                }
            }
            e.Handled = true;
        }

        private void Begin_Btn_Click(object? sender, EventArgs e)
        {

        }

        private void Item_Table_dtgrid_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {

        }

        private void returnBtn_Click(object sender, EventArgs e)
        {
            var _pageHandler = PageHandler.GetInstance();
            var modularHubUC = new ModularHubUC();
            this.FindForm().Size = ModularHubUC.ThisSize;
            _pageHandler.LoadUserControl(modularHubUC);
        }

        private void begin_Btn_Click_1(object sender, EventArgs e)
        {
            Debug.WriteLine("Beginning style creation now...");
            Thread.Sleep(3000);
            var CTS = new CancellationTokenSource();
            var owner = string.IsNullOrEmpty(owner_TxtBox.Text.Trim()) ? string.Empty : owner_TxtBox.Text.Trim();
            var model_item = string.IsNullOrEmpty(modelItem_TxtBox.Text.Trim()) ? string.Empty : modelItem_TxtBox.Text.Trim();
            var model_style = string.IsNullOrEmpty(model_style_txtbox.Text.Trim()) ? string.Empty : model_style_txtbox.Text.Trim();
            var data_to_send = string.IsNullOrEmpty(model_item) ? model_style : model_item;
            if (string.IsNullOrEmpty(owner))
            {
                MessageBox.Show("Owner does not have a value, not allowed.", "Forbbiden Action", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(model_item) && string.IsNullOrEmpty(model_style))
            {
                MessageBox.Show("Model item and style do not have values. This is not allowed, choose one", "Forbbiden Action", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (!string.IsNullOrEmpty(model_item) && !string.IsNullOrEmpty(model_style))
            {
                MessageBox.Show("Model item and style both have values. This is not allowed, choose one", "Forbbiden Action", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            foreach (var item in ItemList)
            {
                item.owner = owner;
                item.TryGenerateItemCode();
            }
            Task.Run(async () =>
            {
                var InventoryTask = new Inventory();
                await InventoryTask.CloneNewStyle(ItemList.ToList(), owner_TxtBox.Text.Trim(), data_to_send, overwriteUpc_checkbox.Checked);
            });
        }



    }
}
