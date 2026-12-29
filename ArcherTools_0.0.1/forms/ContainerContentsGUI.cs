using System.Collections.ObjectModel;
using System.ComponentModel;
using ArcherTools_0._0._1.classes;
using ArcherTools_0._0._1.forms.auxiliary;

namespace ArcherTools_0._0._1.forms
{
    public partial class ContainerContentsGUI : Form
    {
        private classes.Container container;
        private static BindingList<DisplayItem>? displayItems;
        private static ObservableCollection<Item>? realItems;
        private Release? release;

        public ContainerContentsGUI(classes.Container _container)
        {
            InitializeComponent();
            container = _container;
            release = SelectedContainer.SelectedRelease;
            this.Load += ViewContainerGUI_Load;
            this.FormClosed += ViewContainerGUI_FormClosed;
            this.Text = $"{container.GetContainerId()}-{container.GetSpecifiedRelease(release).ReleaseToString()}-{container.GetOwner()}";
            lineCfg_DtGridView.CellDoubleClick += LineCfg_DtGridView_CellDoubleClick;
            lineCfg_DtGridView.CellMouseClick += LineCfg_DtGridView_CellMouseClick;
            lineCfg_DtGridView.KeyDown += LineCfg_DtGridView_KeyDown;
        }

        private void LineCfg_DtGridView_KeyDown(object? sender, KeyEventArgs e)
        {
            if ((e.Modifiers == Keys.Control && e.KeyCode == Keys.Delete))
            {
                this.Enabled = false;

                if (displayItems != null)
                {
                    // Get distinct row indices from selected cells
                    var selectedIndices = lineCfg_DtGridView.SelectedCells
                        .Cast<DataGridViewCell>()
                        .Select(cell => cell.RowIndex)
                        .Distinct()
                        .OrderByDescending(i => i)
                        .ToList();

                    foreach (var index in selectedIndices)
                    {
                        if (index >= 0 && index < displayItems.Count)
                        {
                            var displayItem = displayItems[index];
                            displayItems.RemoveAt(index);
                            realItems?.Remove(displayItem.Source);
                        }
                    }
                }

                this.Enabled = true;
                e.Handled = true;
            }

        }

        private void LineCfg_DtGridView_CellMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var colName = lineCfg_DtGridView.Columns[e.ColumnIndex].Name;
                var displayItem = lineCfg_DtGridView.Rows[e.RowIndex].DataBoundItem as DisplayItem;
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    if (colName == "Configurations")
                    {
                        lineCfg_DtGridView.ClearSelection();
                        lineCfg_DtGridView.CurrentCell = lineCfg_DtGridView.Rows[e.RowIndex].Cells[e.ColumnIndex];
                        lineCfg_DtGridView.Rows[e.RowIndex].Cells[e.ColumnIndex].Selected = true;
                        ContentsMenuStrip.Show(Cursor.Position);
                    }
                }

            }
        }

        private void LineCfg_DtGridView_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var colName = lineCfg_DtGridView.Columns[e.ColumnIndex].Name;
                var displayItem = lineCfg_DtGridView.Rows[e.RowIndex].DataBoundItem as DisplayItem;

                if (colName == "Flags")
                {
                    var flagsEditor = new FlagsEditorForm(displayItem?.Source.Flags);
                    flagsEditor.Focus();
                    flagsEditor.TopMost = true;
                    flagsEditor.ShowDialog(this);
                    displayItem.Source.Flags = flagsEditor.Flags;
                    lineCfg_DtGridView.Refresh();
                }
                else if (colName == "Configurations")
                {
                    var configurationsEditor = new ConfigurationsEditorForm(displayItem?.Source.Configurations);
                    configurationsEditor.Focus();
                    configurationsEditor.TopMost = true;
                    configurationsEditor.ShowDialog(this);
                    if (configurationsEditor.DialogResult == DialogResult.OK)
                    {
                        displayItem.Source.Configurations = configurationsEditor.EditedConfigurations;
                    }
                    lineCfg_DtGridView.Refresh();
                }
            }
        }

        private void ViewContainerGUI_FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (SelectedContainer.ValidateSelectedContainerAndRelease() == 0)
            {
                var release = SelectedContainer.Container?.GetSpecifiedRelease(SelectedContainer.SelectedRelease);
                var items = release?.ObservableItems;
                if (items?.Count > 0)
                {
                    foreach (var item in items)
                    {
                        foreach (var cfg in item.Configurations)
                        {
                            cfg.CalculateConfigurations();
                        }

                    }
                }
                release?.CalculateReceivingProgress();
                release?.GetTotalSize();
                ContainerListGUI.Instance?.UpdateAll();
            }
        }

        private void ViewContainerGUI_Load(object? sender, EventArgs e)
        {

            this.title_Label.Text = title_Label.Text.Split(':')[0] + $":\n{container.ToString()}-{release?.ReleaseToString()}";
            lineCfg_DtGridView.AllowUserToAddRows = false;
            /*var lineList = GetLines();
            var configList = GetConfigurations();
            var lineColumn = new DataColumn("Lines");
            lineColumn.ColumnName = "Lines";
            var configColumn = new DataColumn("Configs");
            configColumn.ColumnName = "Configs";
            var dataTable = new DataTable("Lines_Configs_tbl");
            dataTable.Columns.Add(lineColumn);
            dataTable.Columns.Add(configColumn);
            
            Debug.WriteLine(configList.Count);
            for (int i = 0; i < lineList.Count; i++)
            {
                int line = i < lineList.Count ? lineList[i] : -999;
                string config = i < configList.Count ? configList[i] : string.Empty;

                dataTable.Rows.Add(line, config);
            }
            */
            realItems = release?.ObservableItems;
            displayItems = DisplayItem.ToBindingDisplayItems(realItems);
            lineCfg_DtGridView.DataSource = displayItems;
            displayItems.ListChanged += DisplayItems_ListChanged;
        }

        private void DisplayItems_ListChanged(object? sender, ListChangedEventArgs e)
        {
        }

        private static List<int>? GetLines()
        {
            if (SelectedContainer.ValidateSelectedContainerAndRelease() == 0)
            {
                List<int>? Lines = SelectedContainer.Container?.GetSpecifiedRelease(SelectedContainer.SelectedRelease)?.ObservableItems?.Select(l => l.Line).ToList();
                return Lines;
            }
            else
            {
                return null;
            }
        }

        private static List<List<Configuration>>? GetConfigurations()
        {
            if (SelectedContainer.ValidateSelectedContainerAndRelease() == 0)
            {
                var Configs = SelectedContainer.Container?.GetSpecifiedRelease(SelectedContainer.SelectedRelease).ObservableItems.Select(c => c.Configurations).ToList();
                return Configs;
            }
            else
            {
                return null;
            }
        }

        private void fullToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var SelectedRow = lineCfg_DtGridView.CurrentRow;
            if (SelectedRow != null)
            {
                Configuration? boundConfig = SelectedRow.DataBoundItem as Configuration;
                var the_string = string.Empty;
                if (boundConfig != null)
                {
                    foreach (var kvp in boundConfig?.GetAsStrings()!)
                    {
                        the_string += kvp.Key + ": " + kvp.Value + " ";
                    }
                    the_string += " ";
                    Clipboard.SetText(the_string);
                }
            }
        }
    }
}
