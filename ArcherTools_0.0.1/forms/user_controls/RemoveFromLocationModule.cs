using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ArcherTools_0._0._1.methods.powerhouse;
using ArcherTools_0._0._1.utilities.handlers;
using static ArcherTools_0._0._1.utilities.FormUtilities;

namespace ArcherTools_0._0._1.forms.user_controls
{
    public partial class RemoveFromLocationModule : UserControl, IMethodModule
    {
        public static RemoveFromLocationModule? Instance { get; set; }
        public static Size FormSize { get; set; } = new Size(865, 499);
        public DataTable ContentsDataTable { get; set; } = new DataTable();
        protected RemovalMethod MethodOfRemoval { get; set; } = RemovalMethod.OwnerAndLocation;

        protected enum RemovalMethod
        {
            OwnerAndLocation,
            SpecificItemsAndLocation
        }

        public RemoveFromLocationModule()
        {
            InitializeComponent();
            Load += RemoveFromLocationModule_Load;
            Instance = this;
        }

        public RemoveFromLocationModule(string title, string subtitle) : this()
        {
            InitializeTitleAndSubtitle(title, subtitle);
        }

        private void RemoveFromLocationModule_Load(object? sender, EventArgs e)
        {
            InitializeModule();
            SwitchCtrlView_Btn.Click += SwitchCtrlView_Btn_Click;
        }

        private void SwitchCtrlView_Btn_Click(object? sender, EventArgs e)
        {
            var values = (RemovalMethod[])Enum.GetValues(typeof(RemovalMethod));
            int index = Array.IndexOf(values, MethodOfRemoval);
            index = (index + 1) % values.Length; // wrap around
            MethodOfRemoval = values[index];
            SwitchView(MethodOfRemoval);
        }

        private void SwitchView(RemovalMethod View)
        {
            switch (View)
            {
                case RemovalMethod.OwnerAndLocation:
                    SetPropertySafely(ContentsDataGridView, "Visible", false);
                    SetPropertySafely(GeneralParamsView_Panel, "Visible", true);
                    break;
                case RemovalMethod.SpecificItemsAndLocation:
                    SetPropertySafely(ContentsDataGridView, "Visible", true);
                    SetPropertySafely(GeneralParamsView_Panel, "Visible", false);
                    break;
            }
        }

        private void InitializeModule()
        {
            ContentsDataGridView.DataSource = ContentsDataTable;
            SwitchView(MethodOfRemoval);
        }

        public async Task AdjustSize()
        {
            while (FindForm() == null)
            {
                await Task.Delay(50);
            }
            SetPropertySafely(FindForm(), "ClientSize", FormSize);
        }

        private async void runMethod_btn_Click(object sender, EventArgs e)
        {
            if (MethodOfRemoval == RemovalMethod.OwnerAndLocation)
            {
                var LocationTask = new Location();
                await LocationTask.DeleteItemsFromLocations(GeneralParamsLocation_TxtBox.Text.Trim(), GeneralParamsOwner_TxtBox.Text.Trim());
            }
        }

        private void return_Btn_Click(object sender, EventArgs e)
        {
            var pageHandler = PageHandler.GetInstance();
            var modularHubUC = ModularHubUC.Instance ?? new ModularHubUC();
            pageHandler.LoadUserControl(modularHubUC);
            _ = ModularHubUC.Instance?.AdjustSize();
        }

        public string ModuleName => "Remove From Location";
        public string Category => "Locations";
    }
}
