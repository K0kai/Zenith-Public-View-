using ArcherTools_0._0._1.utilities.handlers;
using static ArcherTools_0._0._1.utilities.FormUtilities;

namespace ArcherTools_0._0._1.forms.user_controls
{
    public partial class ModularHubUC : UserControl
    {
        public static ModularHubUC? Instance { get; set; }
        public static Size ThisSize = new Size(434, 400);
        public ModularHubUC()
        {
            InitializeComponent();
            Load += ModularHubUC_Load;

        }

        private void ModularHubUC_FormClosed(object? sender, FormClosedEventArgs e)
        {
            Instance = null;
        }

        private void ModularHubUC_Load(object? sender, EventArgs e)
        {
            Instance = this;
            this.FindForm().FormClosed += ModularHubUC_FormClosed;
            _ = AdjustSize();
        }

        private void configurationstnd_btn_Click(object sender, EventArgs e)
        {
            var _pageHandler = PageHandler.GetInstance();
            var ModularHubUC = new ConfigurationStandaloneUC();
            this.FindForm().Size = ModularHubUC.Size;
            _pageHandler.LoadUserControl(ModularHubUC);
        }

        private void return_Btn_Click(object sender, EventArgs e)
        {
            PageHandler _pageHandler = PageHandler.GetInstance();
            this.FindForm().Size = ToolHub.ucSize;
            _pageHandler.LoadUserControl(ToolHub.ToolHubUC_Instance);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var _pageHandler = PageHandler.GetInstance();
            var StyleStandalone = StyleStandaloneUC.Instance == null ? new StyleStandaloneUC() : StyleStandaloneUC.Instance;
            _pageHandler.LoadUserControl(StyleStandalone);
        }

        private void adjustorder_btn_Click(object sender, EventArgs e)
        {
            var _pageHandler = PageHandler.GetInstance();
            var OrderStandalone = AdjustOrderStandalone.Instance == null ? new AdjustOrderStandalone() : AdjustOrderStandalone.Instance;
            _ = OrderStandalone.AdjustSize();
            _pageHandler.LoadUserControl(OrderStandalone);
        }

        private void moveLocations_btn_Click(object sender, EventArgs e)
        {
            var _pageHandler = PageHandler.GetInstance();
            var MoveStandalone = MovingContentsModule.Instance == null ? new MovingContentsModule("Move Contents Module", "WIP") : MovingContentsModule.Instance;
            _ = MoveStandalone.AdjustSize();
            _pageHandler.LoadUserControl(MoveStandalone);
        }

        private void matchByCartons_btn_Click(object sender, EventArgs e)
        {
            CalculateWaveModule calculateWaveModule = CalculateWaveModule.Instance ?? new CalculateWaveModule("Match by Cartons", "WIP");
            var pageHandler = PageHandler.GetInstance();
            _ = calculateWaveModule.AdjustSize();
            pageHandler.LoadUserControl(calculateWaveModule);
        }

        public async Task AdjustSize()
        {
            while (FindForm() == null)
            {
                await Task.Delay(50);
            }
            SetPropertySafely(FindForm(), "ClientSize", ThisSize);
        }

        private void createLocation_Btn_Click(object sender, EventArgs e)
        {
            CreateLocationModule createLocationModule = CreateLocationModule.Instance ?? new CreateLocationModule("Location Creation Interface", "");
            var pageHandler = PageHandler.GetInstance();
            _ = createLocationModule.AdjustSize();
            pageHandler.LoadUserControl(createLocationModule);
        }

        private void RemoveLocationModule_Btn_Click(object sender, EventArgs e)
        {
            RemoveFromLocationModule createLocationModule = RemoveFromLocationModule.Instance ?? new RemoveFromLocationModule("Item Location Removal Interface", "");
            var pageHandler = PageHandler.GetInstance();
            _ = createLocationModule.AdjustSize();
            pageHandler.LoadUserControl(createLocationModule);
        }
    }
}
