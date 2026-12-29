using System.Diagnostics;
using System.Reflection;
using ArcherTools_0._0._1.utilities.extensions;
using ArcherTools_0._0._1.utilities.handlers;
using static ArcherTools_0._0._1.utilities.extensions.Extensions;
using static ArcherTools_0._0._1.utilities.FormUtilities;
namespace ArcherTools_0._0._1.forms.user_controls
{
    public partial class ModulesHub : UserControl
    {
        public static ModulesHub Instance = new ModulesHub();

        public Size FormSize = new Size(1285, 689);
        public Size SizeBeforeAdjustment { get; set; }
        public Point LocationBeforeAdjustment { get; set; }
        public Dictionary<Type, UserControl> Modules { get; private set; } = new Dictionary<Type, UserControl>();

        public ModulesHub()
        {
            InitializeComponent();
            Load += MainStandaloneHubUC_Load;
        }

        private void MainStandaloneHubUC_Load(object? sender, EventArgs e)
        {
            DetectAndInitiateAllMethodModules();
        }

        public void DetectAndInitiateAllMethodModules()
        {
            var ModuleTypes = GetTypesImplementing<IMethodModule>();
            foreach (var type in ModuleTypes)
            {
                try
                {
                    var ModuleInstance = Activator.CreateInstance(type);
                    CreateNewUcPanel(ModuleInstance as IMethodModule);
                    Modules.Add(type, Instance);
                    Debug.WriteLine(type.FullName);
                }
                catch { }
            }
        }

        public async Task AdjustSize()
        {
            while (FindForm() == null)
            {
                await Task.Delay(50);
            }
            var Form = FindForm();
            SizeBeforeAdjustment = Form!.Size;
            LocationBeforeAdjustment = Form!.Location;
            SetPropertySafely(Form, "ClientSize", FormSize);
            var WorkingScreen = Screen.GetWorkingArea(this);
            var NewLocation = new Point(WorkingScreen.Width / 2 - Form?.Width / 2 ?? 0, WorkingScreen.Height - (Form?.Height + (int)Math.Round((decimal)(Form?.Height * 0.15))) ?? 0);
            SetPropertySafely(FindForm(), "Location", NewLocation);
        }

        public void CreateNewUcPanel(IMethodModule uc)
        {
            UserControl? userControl = uc as UserControl;

            if (userControl == null)
                return;

            Panel mainPanel = new Panel();
            {
                mainPanel.Name = userControl.Name;
                mainPanel.Width = UserControl_ListPanel.Size.Width;
                mainPanel.Height = 100;
                mainPanel.Location = new Point(UserControl_ListPanel.Location.X + 5, UserControl_ListPanel.Location.Y + 2);
                mainPanel.BorderStyle = BorderStyle.FixedSingle;
                mainPanel.AutoSize = false;
            }

            Label titleLabel = new Label();
            {
                titleLabel.Text = uc.ModuleName;
                titleLabel.Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold);
                titleLabel.Location = new Point((mainPanel.Width - titleLabel.Width) / 2, 9);
                titleLabel.AutoSize = true;
                titleLabel.ForeColor = Color.LightGray;
                titleLabel.BackColor = Color.Transparent;
            }

            Label categoryLabel = (titleLabel.Clone() as Label)!;
            Debug.WriteLine($"Cloned label: {categoryLabel.Name}");
            categoryLabel.Location = new Point(titleLabel.Location.X + 5, titleLabel.Location.Y + 2);
            categoryLabel.Text = uc.Category;
            categoryLabel.Font = new Font("Segoe UI", 9f);
            mainPanel.Controls.Add(categoryLabel);
            mainPanel.Controls.Add(titleLabel);
            categoryLabel.Dock = DockStyle.Top;
            titleLabel.Dock = DockStyle.Top;


            UserControl_ListPanel.Controls.Add(mainPanel);

            UserControl_DisplayPanel.Refresh();
        }
        private void CenterControl(Control control)
        {
            int centerX = (this.ClientSize.Width - control.Width) / 2;
            int centerY = control.Location.Y;
            //int centerY = (this.ClientSize.Height - introlabel.Height) / 2;

            control.Location = new Point(centerX, centerY);
        }

        private void return_Btn_Click(object sender, EventArgs e)
        {
            var pageHandler = PageHandler.GetInstance();
            SetPropertySafely(FindForm(), "Size", SizeBeforeAdjustment);
            SetPropertySafely(FindForm(), "Location", LocationBeforeAdjustment);
            pageHandler.LoadUserControl(ToolHub.ToolHubUC_Instance ?? new ToolHub());

        }
    }
}
