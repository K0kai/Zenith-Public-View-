using System.ComponentModel;
using System.Diagnostics;
using System.Net;
using Scout.Connection;
using Scout.Extensions;
using Scout.Shared.Extensions;
using Scout.UI.UserControls;
using static Scout.Extensions.MathExtension;
using static Scout.Shared.Extensions.FormUtilities;

namespace Scout
{
    public partial class Main : Form, INotifyPropertyChanged
    {
        private List<Control> OriginalControls { get; set; } = [];

        public event PropertyChangedEventHandler? PropertyChanged;

        public static Main? Instance { get; set; }
        private bool _requestAccessValid = true;
        public bool RequestAccessValid
        {
            get => _requestAccessValid;
            set
            {
                if (_requestAccessValid != value)
                {
                    _requestAccessValid = value;
                    PropertyChangedNotify(nameof(RequestAccessValid));
                }
                SetPropertySafely(RequestAccessBtn, "Enabled", value);
                SetPropertySafely(RequestAccessBtn, "Visible", value);
            }
        }
        public Main()
        {
            InitializeComponent();
            Load += Main_Load;
        }

        public void PropertyChangedNotify(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private async Task CheckConnectionToServer()
        {
            var ConnectionLabel = Instance?.ServerConnectionStatusLbl;
            _ = Task.Run(async () =>
            {
                while (true)
                {
                    try
                    {
                        _ = HttpClientHolder.ConfigurateHttpClient();
                        var Status = ServerProperties.Instance.Status;
                        SetPropertySafely(ConnectionLabel, "Text", ConnectionLabel?.Text.Split(':')[0] + $": {Status}");
                    }
                    catch (Exception ex)
                    {
                        SetPropertySafely(ConnectionLabel, "Text", ConnectionLabel?.Text.Split(':')[0] + ": Offline");
                        Debug.WriteLine($"{ex.StackTrace}\n{ex.Message}");
                        RequestAccessValid = true;
                    }
                    ConnectionLabel?.Refresh();
                    await Task.Delay(HttpClientHolder.HeartbeatFrequency);
                }
            });
        }

        private void Main_Load(object? sender, EventArgs e)
        {
            UserControlLoadPanel.Visible = false;
            foreach (Control c in this.Controls)
            {
                OriginalControls.Add(c);
            }
            Resize += Main_Resize;
            Instance = this;
            MakeIconsWhite();
            var Padding = new Padding(ButtonsFlowPanel.Padding.All);
            var PadMath = (int)Math.Floor(this.ClientSize.Width * 0.37);
            Padding.Left = PadMath;
            Padding.Right = PadMath;
            ButtonsFlowPanel.Padding = Padding;
            ServerConnectionStatusLbl.Paint += ServerConnectionStatusLbl_Paint;
            _ = CheckConnectionToServer();
            ResizeEnd += Main_ResizeEnd;

        }

        private void Main_ResizeEnd(object? sender, EventArgs e)
        {
            ServerConnectionStatusLbl.Location = new Point(ServerConnectionStatusLbl.Location.X, BottomPanel.Size.Height - ServerConnectionStatusLbl.Size.Height);
        }

        private void ServerConnectionStatusLbl_Paint(object? sender, PaintEventArgs e)
        {
            Dictionary<string, Color> keyValuePairs = new()
            {
                { "ONLINE", Color.Green },
                { "OFFLINE", Color.Red },
                { "ERROR", Color.Orange }
            };
            Graphics g = e.Graphics;

            int circleDiameter = 10;

            // Draw at (x, y) inside the label
            ServerConnectionStatusLbl.GetControlAspectRatio(out var SvStatWAR, out var SvStatHAR);
            int x = (int)Math.Round((ServerConnectionStatusLbl.Width - circleDiameter) * 0.025f) - (int)Math.Round((SvStatWAR + SvStatHAR) / (decimal)RelativeHundred((uint)(SvStatWAR)));
            int y = (ServerConnectionStatusLbl.Height - circleDiameter) / 2;

            if (ServerConnectionStatusLbl.Text.Split(':').Length >= 1)
            {


                keyValuePairs.TryGetValue(ServerConnectionStatusLbl.Text.Split(':')[1].Trim().ToUpper(), out Color color);
                if (color == Color.Empty)
                {
                    color = Color.Red; // Default color if not found
                }
                using SolidBrush brush = new(color);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.FillEllipse(brush, x, y, circleDiameter, circleDiameter);
            }
            else
            {
                using SolidBrush brush = new(Color.Red);
                g.FillEllipse(brush, x, y, circleDiameter, circleDiameter);
            }
        }


        private void MakeIconsWhite()
        {
            ArcheryPicBox.Image = GraphicsExtensions.ReplaceColorInImage(ArcheryPicBox.Image, Color.Black, Color.White);
            ReportsPicBox.Image = GraphicsExtensions.ReplaceColorInImage(ReportsPicBox.Image, Color.Black, Color.White);
        }

        private void Main_Resize(object? sender, EventArgs e)
        {
            UserControlLoadPanel.Size = new Size(ButtonsFlowPanel.Size.Width, ButtonsFlowPanel.Size.Height);
            UserControlLoadPanel.Location = new Point(ButtonsFlowPanel.Location.X, ButtonsFlowPanel.Location.Y);
        }

        private void ShowUserControl(UserControl uc)
        {
            ButtonsFlowPanel.Visible = false;
            UserControlLoadPanel.Visible = true;
            UserControlLoadPanel.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            this.FindForm()?.Controls.Add(UserControlLoadPanel);
            UserControlLoadPanel.Dock = DockStyle.Fill;
            UserControlLoadPanel.Controls.Add(uc);
            UserControlLoadPanel.BringToFront();
        }

        public void RevertControlChanges()
        {
            ButtonsFlowPanel.Visible = true;
            UserControlLoadPanel.Visible = false;
            UserControlLoadPanel.Controls.Clear();
            UserControlLoadPanel.Dock = DockStyle.None;
        }

        private async void HourlyUserReportBtn_Click(object sender, EventArgs e)
        {
            if (await HttpClientHolder.ValidateAccess(ControlAccess: true) == HttpStatusCode.OK)
                ShowUserControl(UserReportSettingsUC.Instance);
        }



        private async void Control_VisibleChanged(object? sender, EventArgs e)
        {
            var control = (Control?)sender;
            var IsEnabled = control?.Enabled ?? false;
            try
            {
                if (await HttpClientHolder.ValidateAccess() == HttpStatusCode.OK)
                {
                    SetPropertySafely(control, "Visible", IsEnabled);
                }
                else
                {
                    SetPropertySafely(control, "Visible", false);
                }
            }
            catch (Exception)
            {
                SetPropertySafely(control, "Visible", false);
            }
        }

        private async void Control_EnabledChanged(object? sender, EventArgs e)
        {
            var control = (Control?)sender;
            var IsEnabled = control?.Enabled ?? false;
            try
            {
                if (await HttpClientHolder.ValidateAccess() == HttpStatusCode.OK)
                {
                    SetPropertySafely(control, "Enabled", IsEnabled);
                }
                else
                {
                    SetPropertySafely(control, "Enabled", false);
                }
            }
            catch (Exception)
            {
                SetPropertySafely(control, "Enabled", false);
            }
        }

        private static void ShowAuthedControls()
        {
            if (Instance == null)
                return;
            foreach (Control control in Instance.ButtonsFlowPanel.Controls)
            {
                if (control.Tag?.ToString() == "ConnectionRequired")
                {
                    SetPropertySafely(control, "Visible", true);
                    SetPropertySafely(control, "Enabled", true);
                }
            }
        }

        private async void RequestAccessBtn_Click(object sender, EventArgs e)
        {
            if (sender is not Button btn) return;
            try
            {
                SetPropertySafely(btn, "Enabled", false);
                var response = await AuthTokenGenerator.SendTokenValidationRequest();

                if (response == 1)
                {
                    ShowAuthedControls();
                    RequestAccessValid = false;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.StackTrace);
                Debug.WriteLine(ex.Message);
            }
            finally
            {
                SetPropertySafely(btn, "Enabled", true);
            }

        }

        private async void ReceivingReportBtn_Click(object sender, EventArgs e)
        {
            if (await HttpClientHolder.ValidateAccess(ControlAccess: true) == HttpStatusCode.OK)
                ShowUserControl(ReceivingReportsUC.Instance);
        }
    }
}
