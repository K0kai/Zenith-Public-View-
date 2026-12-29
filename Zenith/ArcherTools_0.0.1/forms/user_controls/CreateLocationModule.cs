using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ArcherTools_0._0._1.utilities.handlers;
using OfficeOpenXml;
using static ArcherTools_0._0._1.utilities.FormUtilities;

namespace ArcherTools_0._0._1.forms.user_controls
{
    public partial class CreateLocationModule : UserControl, IMethodModule
    {
        public DataTable ContentsDataTable { get; set; } = new DataTable();
        public static CreateLocationModule? Instance { get; set; }

        public string ModuleName => "Location Creation";

        public string Category => "Locations";

        public Size FormSize = new Size(902, 502);

        public CreateLocationModule()
        {
            InitializeComponent();
            Load += CreateLocationModule_Load;
        }

        public CreateLocationModule(string title, string subtitle) : this()
        {
            InitializeTitleAndSubtitle(title, subtitle);
        }

        private void InitializeDataTable()
        {
            var LocationColumn = new DataColumn("Location", typeof(string));
            LocationColumn.Unique = true;
            ContentsDataTable.Columns.Add(LocationColumn);
        }

        private void CreateLocationModule_Load(object? sender, EventArgs e)
        {
            InitializeDataTable();
            ContentsDataGridView.DataSource = ContentsDataTable;
        }

        

        public async Task AdjustSize()
        {
            while (FindForm() == null)
            {
                await Task.Delay(50);
            }
            SetPropertySafely(FindForm(), "ClientSize", FormSize);
        }

        private void return_Btn_Click(object sender, EventArgs e)
        {
            var pageHandler = PageHandler.GetInstance();
            var modularHubUC = ModularHubUC.Instance ?? new ModularHubUC();
            pageHandler.LoadUserControl(modularHubUC);
            _ = ModularHubUC.Instance?.AdjustSize();
        }
    }
}
