using Scout.Powerhouse;
using Scout.Reports;
using ScoutProfiles.Receiving;

namespace Scout.UI.UserControls
{
    public partial class ReceivingReportsUC : UserControl
    {
        public static ReceivingReportsUC Instance = new();

        private ReceiptsWithCF ReceiptsCfReport = new();

        private ExpectedVsActual ExpectedVsActualReport = new();

        private readonly AllRcvReports AllReports = new();

        public ReceivingReportsUC()
        {
            InitializeComponent();
            BindControls();
            //ExpectedVsActualHeader.Text = $"Expected Vs Actual Received - {ExpectedVsActualReport.ReportType}";
        }

        public void BindControls()
        {
            void AllReportsBind()
            {
                foreach (Control ctrl in AllReports_Panel.Controls)
                {
                    ctrl.DataBindings.Clear();
                }
                All_ReceiptTxtBox.DataBindings.Add("Text", AllReports, nameof(AllReports.RawString));
                All_StartDateCbBox.DataSource = AllReports.SpecifyDate.GetType().GetEnumValues();
                All_EndDateCbBox.DataSource = AllReports.SpecifyDate.GetType().GetEnumValues();
                All_StartDateCbBox.DataBindings.Add("SelectedItem", AllReports, nameof(AllReports.SpecifyDate));
                All_EndDateCbBox.DataBindings.Add("SelectedItem", AllReports, nameof(AllReports.SpecifyDate));

            }
            /*void ReceiptsCFBind()
            {
                foreach (Control ctrl in AllReports_Panel.Controls)
                {
                    ctrl.DataBindings.Clear();
                }
                CF_Owner_Txtbox.DataBindings.Add("Text", ReceiptsCfReport, nameof(ReceiptsCfReport.Owner));
                CF_ReceiptTxtBox.DataBindings.Add("Text", ReceiptsCfReport, nameof(ReceiptsCfReport.Receipt));
                CF_ReleaseTxtBox.DataBindings.Add("Text", ReceiptsCfReport, nameof(ReceiptsCfReport.Release));
                CF_StartDateCbBox.DataSource = ReceiptsCfReport.DateMethod.GetType().GetEnumValues();
                CF_EndDateCbBox.DataSource = ReceiptsCfReport.DateMethod.GetType().GetEnumValues();
                CF_UOMCbBox.DataSource = ReceiptsCfReport.UOM.GetType().GetEnumValues();
                CF_StartDateCbBox.DataBindings.Add("SelectedItem", ReceiptsCfReport, nameof(ReceiptsCfReport.DateMethod));
                CF_EndDateCbBox.DataBindings.Add("SelectedItem", ReceiptsCfReport, nameof(ReceiptsCfReport.DateMethod));
                CF_UOMCbBox.DataBindings.Add("SelectedItem", ReceiptsCfReport, nameof(ReceiptsCfReport.UOM));
            }

            void ExpVsActualBind()
            {
                foreach (Control ctrl in ExpectedVsActualPanel.Controls)
                {
                    ctrl.DataBindings.Clear();
                }
                Exp_ReceiptTxtBox.DataBindings.Add("Text", ExpectedVsActualReport, nameof(ExpectedVsActualReport.Receipt));
                Exp_ReleaseTxtBox.DataBindings.Add("Text", ExpectedVsActualReport, nameof(ExpectedVsActualReport.Release));
                Exp_TypeOfReportCbBox.DataSource = ExpectedVsActualReport.ReportType.GetType().GetEnumValues();
                Exp_TypeOfReportCbBox.DataBindings.Add("SelectedItem", ExpectedVsActualReport, nameof(ExpectedVsActualReport.ReportType));
                ExpectedVsActualReport.PropertyChanged += ExpectedVsActualReport_PropertyChanged;
            }
            ReceiptsCFBind();
            ExpVsActualBind();*/
            AllReportsBind();
        }

        private void ExpectedVsActualReport_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ExpectedVsActualReport.ReportType))
            {
                //ExpectedVsActualHeader.Text = $"Expected Vs Actual Received - {ExpectedVsActualReport.ReportType}";
            }
        }

        public string[]? SelectReportsToMerge(string filter)
        {
            var files = new List<string>();

            var OPD = new OpenFileDialog() { Filter = filter, Multiselect = true, CheckFileExists = true };
            var dr = OPD.ShowDialog();




            if (dr == DialogResult.OK)
                return OPD.FileNames;
            else
                return null;
        }

        private async void AllReportsExtractBtn_Click(object sender, EventArgs e)
        {
            Button? btn = sender as Button;

            if (btn != null)
                btn.Enabled = false;

            try
            {
                await PowerhouseExtractions.ExtractAllReports(AllReports, new CancellationTokenSource());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while extracting All Receiving Reports: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (btn != null)
                    btn.Enabled = true;
            }
        }

        private void ExpVsActExtractBtn_Click(object sender, EventArgs e)
        {
            _ = PowerhouseExtractions.ExtractActualVsRcvd(ExpectedVsActualReport);
        }

        private void MergeReportBtn_Click(object sender, EventArgs e)
        {
            var PWHReports = SelectReportsToMerge("PWH Reports|*.pdf");
            if (PWHReports == null || PWHReports.Length <= 0)
                return;

            var ETReports = SelectReportsToMerge("ET Reports|*.pdf");
            if (ETReports == null || ETReports.Length <= 0)
                return;

            var outputFileName = Path.GetFileNameWithoutExtension(ETReports.FirstOrDefault()!).StartsWith("ET", StringComparison.OrdinalIgnoreCase) ? Path.GetFileNameWithoutExtension(ETReports.FirstOrDefault()) + ".pdf" : "MERGED.pdf";

            ReportMerger.MergePDFs(PWHReports, ETReports, Path.Combine(Path.GetDirectoryName(ETReports.FirstOrDefault())!, outputFileName));

        }

        private void CloseBtn_Click(object sender, EventArgs e)
        {
            Main.Instance?.RevertControlChanges();
        }

        private void All_StartDateMaskedBox_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }
    }
}
