using System.Diagnostics;
using System.Globalization;
using ArcherTools_0._0._1.controllers;
using ArcherTools_0._0._1.navigation;
using ArcherTools_0._0._1.utilities.handlers;
using static ArcherTools_0._0._1.utilities.FormUtilities;
using static ArcherTools_0._0._1.utilities.PdfUtilities;

namespace ArcherTools_0._0._1.forms.user_controls
{
    public partial class DevToolsUC : UserControl
    {
        internal static DevToolsUC? Instance;
        internal Size FormSize { get; set; } = new Size(428, 364);
        public DevToolsUC()
        {
            InitializeComponent();
            Load += DevToolsUC_Load;

        }

        private void DevToolsUC_Load(object? sender, EventArgs e)
        {
            Instance = this;
        }

        private void return_Btn_Click(object sender, EventArgs e)
        {
            PageHandler _pageHandler = PageHandler.GetInstance();
            SettingsUserControl SUC = SettingsUserControl._instance == null ? new SettingsUserControl() : SettingsUserControl._instance;
            this.FindForm().Size = SUC.FormSize;
            _pageHandler.LoadUserControl(SUC);
        }

        private void mouseSt8track_btn_Click(object sender, EventArgs e)
        {
            var cts = new CancellationTokenSource();
            _ = new MouseTracker().TrackMouse(cts, cts.Token);
            new MouseTrackLabel().Visible = true;
        }

        private void findWord_btn_Click(object sender, EventArgs e)
        {
            try
            {
                SetPropertySafely(FindForm(), "WindowState", FormWindowState.Minimized);
                var textToFind = Instance?.wordToFind_txtbox.Text;
                var threshold = float.Parse(Instance?.smartClickerThreshold_nmr.Text, CultureInfo.InvariantCulture);

                SmartClicker smartClicker = new SmartClicker(threshold);

                _ = smartClicker.TryClickText(textToFind, null, null, null);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"OCR word find failed. {ex.Message}");
            }
            finally
            {
                SetPropertySafely(FindForm(), "WindowState", FormWindowState.Normal);
            }
        }

        private void fromFile_btn_Click(object sender, EventArgs e)
        {
            try
            {
                var OPD = new OpenFileDialog();
                OPD.Filter = "PDF Files|*.pdf|PNG Image|*.png";
                OPD.Multiselect = false;
                OPD.ShowDialog();
                var filename = OPD.FileName;
                var outputPath = Path.GetTempPath();
                var OcrClicker = new OcrClicker();

                if (string.IsNullOrEmpty(filename))
                    return;

                if (Path.GetExtension(filename) == ".pdf")
                {
                    var paths = ConvertPdfToBitmap(filename, RotateFlipType.Rotate270FlipNone);

                    if (paths.Count > 0)
                    {
                        OcrClicker.OcrImage(paths.FirstOrDefault(), Tesseract.PageSegMode.Auto);
                    }
                }
                else if (Path.GetExtension(filename) == ".png")
                {
                    OcrClicker.OcrImage(filename);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"OCR Pdf scan failed. {ex.Message}");
            }
        }
    }
}
