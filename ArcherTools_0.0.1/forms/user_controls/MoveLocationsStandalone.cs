using System.ComponentModel;
using ArcherTools_0._0._1.classes;
using ArcherTools_0._0._1.utilities.handlers;

namespace ArcherTools_0._0._1.forms.user_controls
{
    public partial class MoveLocationsStandalone : UserControl
    {
        public static MoveLocationsStandalone Instance = new MoveLocationsStandalone();
        public static Form? InstanceForm { get; private set; }
        private Size FormSize = new Size(615, 440);
        public BindingList<Item> Items = new BindingList<Item>();
        public MoveLocationsStandalone()
        {
            InitializeComponent();
            item_Table_dtgrid.DataSource = Items;
            Load += MoveLocationsStandalone_Load;
        }

        private void MoveLocationsStandalone_Load(object? sender, EventArgs e)
        {
            HideUnwantedColumns();
        }

        private void HideUnwantedColumns()
        {
            item_Table_dtgrid.Columns[nameof(Item.Line)].Visible = false;
            item_Table_dtgrid.Columns[nameof(Item.Upc1)].Visible = false;
            item_Table_dtgrid.Columns[nameof(Item.Upc2)].Visible = false;
            item_Table_dtgrid.Columns[nameof(Item.Po)].Visible = false;
            item_Table_dtgrid.Columns[nameof(Item.SizeY)].Visible = false;
            item_Table_dtgrid.Columns[nameof(Item.Flags)].Visible = false;
            item_Table_dtgrid.Columns[nameof(Item.Description)].Visible = false;
            item_Table_dtgrid.Columns[nameof(Item.Owner)].Visible = false;
            item_Table_dtgrid.Columns[nameof(Item.ItemCode)].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
        }

        public async Task AdjustSize()
        {
            while (FindForm() == null)
            {
                await Task.Delay(50);
            }
            FindForm().Size = FormSize;
        }

        private void returnBtn_Click(object sender, EventArgs e)
        {
            var _pageHandler = PageHandler.GetInstance();
            var modularHubUC = new ModularHubUC();
            this.FindForm().Size = ModularHubUC.ThisSize;
            _pageHandler.LoadUserControl(modularHubUC);
        }
    }
}
