namespace ArcherTools_0._0._1.forms.auxiliary
{
    public partial class DisplayInfoModalBox : Form
    {
        public string DisplayTitle { get; set; }
        public string DisplaySubtitle { get; set; }

        public DisplayInfoModalBox(string displayTitle, string displaySubtitle)
        {
            InitializeComponent();
            DisplayTitle = displayTitle;
            DisplaySubtitle = displaySubtitle;
            Load += DisplayInfoModalBox_Load;
        }

        private void DisplayInfoModalBox_Load(object sender, EventArgs e)
        {
            title_Lbl.Text = DisplayTitle;
            subt_Label.Text = DisplaySubtitle;
        }

        private void close_Btn_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel; // Set the dialog result to Cancel
            this.Close();
            this.Dispose();
        }
    }
}
