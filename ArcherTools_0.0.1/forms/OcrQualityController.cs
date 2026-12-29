using PdfiumViewer;

namespace ArcherTools_0._0._1.forms
{
    public partial class OcrQualityController : Form
    {
        public int DpiX { get; set; }
        public int DpiY { get; set; }
        public double Quality { get; set; }
        public string? PdfPath { get; set; }
        public PdfViewer PdfViewer { get; set; } = new();

        public OcrQualityController(int dpiX = 600, int dpiY = 600, double qualityControl = 3.5, string? pdfSource = null)
        {
            DpiX = dpiX;
            DpiY = dpiY;
            Quality = qualityControl;
            PdfPath = pdfSource;
            InitializeComponent();
            Load += OcrQualityController_Load;
        }

        private void OcrQualityController_Load(object? sender, EventArgs e)
        {
            dpiX_nmricValue.Value = DpiX;
            dpiY_nmricValue.Value = DpiY;
            scalingFactor_txtbox.Text = Quality.ToString();
            pdfViewer_panel.Controls.Add(PdfViewer);
            PdfViewer.Renderer.DisplayRectangleChanged += Renderer_DisplayRectangleChanged;
            PdfViewer.ShowBookmarks = false;
            if (!string.IsNullOrEmpty(PdfPath) && File.Exists(PdfPath) && Path.GetExtension(PdfPath) == ".pdf")
            {
                PdfViewer.Document = PdfDocument.Load(PdfPath);
            }


        }

        private void Renderer_DisplayRectangleChanged(object? sender, EventArgs e)
        {
        }
    }
}
