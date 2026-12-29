namespace Scout.UI.Forms
{
    public partial class AssignContainerToETForm : Form
    {
        public Dictionary<string, string> ETContainerMap = [];
        public IEnumerable<string> ETFiles { get; set; } = [];
        public AssignContainerToETForm()
        {
            InitializeComponent();
        }

        public void CreatePanelForET(string ETFile)
        {
            NoAutoScrollFlowLayoutPanel MainPanel = new NoAutoScrollFlowLayoutPanel()
            {
                Name = $"{ETFile}_MainPanel",
                Text = $"{(Path.IsPathFullyQualified(ETFile) ? Path.GetFileNameWithoutExtension(ETFile) : ETFile)}:",
                Font = new Font("Segoe UI", 11),
                Padding = new Padding(20, 30, 0, 0)
            };
        }
    }
}
