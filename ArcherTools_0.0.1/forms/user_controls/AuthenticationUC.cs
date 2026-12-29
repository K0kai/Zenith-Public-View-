using System.Diagnostics;
using ArcherTools_0._0._1.connection;
using ArcherTools_0._0._1.utilities.auth;
using ArcherTools_0._0._1.utilities.handlers;
using static ArcherTools_0._0._1.utilities.FormUtilities;

namespace ArcherTools_0._0._1.forms.user_controls
{
    public partial class AuthenticationUC : UserControl
    {
        private static bool AwaitingAuthentication = false;
        internal static AuthenticationUC? Instance = null;
        internal static CancellationTokenSource CTS = new CancellationTokenSource();
        internal static Form? MainForm = null;
        public AuthenticationUC()
        {
            InitializeComponent();
            this.Load += AuthenticationUC_Load;

        }

        private async void AuthenticationUC_Load(object? sender, EventArgs e)
        {
            this.FindForm().Size = new Size(378, 363);
            this.Disposed += (s, e) =>
            {
                CTS.Cancel();
                CTS.Dispose();
            };
            this.server_Status_lbl.Paint += server_status_Lbl_Paint;
            Instance = this;
            MainForm = this.FindForm();
            var FakeToolHub = new ToolHub();
            copyrights.Text = FakeToolHub.copyrights.Text;
            copyrights.LinkArea = FakeToolHub.copyrights.LinkArea;
            if (Properties.Settings.Default.MainFormLocation != new Point(0, 0))
            {
                //MainForm.Location = Properties.Settings.Default.ToolHubLocation;
            }
            MainForm.FormClosing += OnFormClosing;
            _ = Task.Run(async () =>
            {
                await CheckConnectionToServer(CTS.Token);
            });
            if (Properties.Settings.Default.MainFormMaximised)
            {
                if (Properties.Settings.Default.MainFormLocation != new Point(0, 0))
                    MainForm.Location = Properties.Settings.Default.MainFormLocation;
                else
                {
                    var ScreenSize = Screen.PrimaryScreen?.Bounds.Width / 2;
                    var ScreenHeight = Screen.PrimaryScreen?.Bounds.Height / 2;
                    SetPropertySafely(MainForm, "Location", new Point(ScreenSize - MainForm.Size.Width / 2 ?? 0, ScreenHeight - MainForm.Size.Height / 2 ?? 0));
                }
                MainForm.WindowState = FormWindowState.Maximized;
            }
            else if (Properties.Settings.Default.MainFormMinimised)
            {
                if (Properties.Settings.Default.MainFormLocation != new Point(0, 0))
                    MainForm.Location = Properties.Settings.Default.MainFormLocation;
                else
                {
                    var ScreenSize = Screen.PrimaryScreen?.Bounds.Width / 2;
                    var ScreenHeight = Screen.PrimaryScreen?.Bounds.Height / 2;
                    SetPropertySafely(MainForm, "Location", new Point(ScreenSize - MainForm.Size.Width / 2 ?? 0, ScreenHeight - MainForm.Size.Height / 2 ?? 0));
                }
                MainForm.WindowState = FormWindowState.Minimized;
            }
            else
            {
                if (Properties.Settings.Default.MainFormLocation != new Point(0, 0))
                    MainForm.Location = Properties.Settings.Default.MainFormLocation;
                else
                {
                    var ScreenSize = Screen.PrimaryScreen?.Bounds.Width / 2;
                    var ScreenHeight = Screen.PrimaryScreen?.Bounds.Height / 2;
                    SetPropertySafely(MainForm, "Location", new Point(ScreenSize - MainForm.Size.Width / 2 ?? 0, ScreenHeight - MainForm.Size.Height / 2 ?? 0));
                }
            }
            MainForm.WindowState = FormWindowState.Normal;
            MainForm.BringToFront();
            MainForm.Activate();



        }

        private void server_status_Lbl_Paint(object sender, PaintEventArgs e)
        {
            Dictionary<string, Color> keyValuePairs = new Dictionary<string, Color>
            {
                { "ONLINE", Color.Green },
                { "OFFLINE", Color.Red },
                { "ERROR", Color.Orange }
            };
            Graphics g = e.Graphics;

            int circleDiameter = 10;

            // Draw at (x, y) inside the label
            int x = server_Status_lbl.Width - circleDiameter - 5;
            int y = (server_Status_lbl.Height - circleDiameter) / 2;

            if (server_Status_lbl.Text.Split(':').Length >= 1)
            {


                keyValuePairs.TryGetValue(server_Status_lbl.Text.Split(':')[1].Trim(), out Color color);
                if (color == Color.Empty)
                {
                    color = Color.Red; // Default color if not found
                }
                using (SolidBrush brush = new SolidBrush(color))
                {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.FillEllipse(brush, x, y, circleDiameter, circleDiameter);
                }
            }
            else
            {
                using (SolidBrush brush = new SolidBrush(Color.Red))
                {
                    g.FillEllipse(brush, x, y, circleDiameter, circleDiameter);
                }
            }
        }

        /*private void server_status_Lbl_Paint(object sender, PaintEventArgs e)
        {
            Dictionary<string, Color> keyValuePairs = new Dictionary<string, Color>
    {
        { "ONLINE", Color.Green },
        { "Server Offline", Color.Red },
        { "Server Unreachable", Color.Orange }
    };
            Graphics g = e.Graphics;

            int circleDiameter = 10;

            // Draw at (x, y) inside the label
            int x = server_Status_lbl.Width - circleDiameter - 5;
            int y = (server_Status_lbl.Height - circleDiameter) / 2;

            using (SolidBrush brush = new SolidBrush(Color.Green))
            {
                g.FillEllipse(brush, x, y, circleDiameter, circleDiameter);
            }
        }
        */

        private void OnFormClosing(object sender, EventArgs e)
        {
            Form? form = Instance?.FindForm();
            if (form != null && Instance != null)
            {
                if (form?.WindowState == FormWindowState.Maximized)
                {
                    Properties.Settings.Default.MainFormLocation = form.RestoreBounds.Location;
                    Properties.Settings.Default.MainFormMaximised = true;
                    Properties.Settings.Default.MainFormMinimised = false;
                }
                else if (form?.WindowState == FormWindowState.Normal)
                {
                    Properties.Settings.Default.MainFormLocation = form.Location;
                    Properties.Settings.Default.MainFormMaximised = false;
                    Properties.Settings.Default.MainFormMinimised = false;
                }
                else
                {
                    Properties.Settings.Default.MainFormLocation = form.RestoreBounds.Location;
                    Properties.Settings.Default.MainFormMaximised = false;
                    Properties.Settings.Default.MainFormMinimised = true;
                }
                Properties.Settings.Default.Save();
            }
        }
        private async void auth_btn_Click(object sender, EventArgs e)
        {
            if (!AwaitingAuthentication)
            {
#pragma warning disable CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
                Task.Run(async () =>
                {
                    try
                    {
                        AwaitingAuthentication = true;
                        SetPropertySafely(statuslabel, "Text", statuslabel.Text.Split(':')[0] + ": Requested.");
                        TcpRequestSender authRequestSender = new TcpRequestSender();                        
                        /*if (await AuthTokenManager.SendTokenValidationRequest() == 1)
                        {
                            PageHandler pagehandler = PageHandler.GetInstance();
                            this.Invoke(() =>
                            {
                                if (ToolHub.ToolHubUC_Instance != null)
                                {
                                    CTS.Cancel();
                                    pagehandler.LoadUserControl(ToolHub.ToolHubUC_Instance);
                                }
                                else
                                {
                                    CTS.Cancel();
                                    pagehandler.LoadUserControl(new ToolHub());
                                }
                            });
                            Task.Run(() =>
                            {
                                AuthSessionManager.CheckValidityTask(authRequestSender);
                            });

                        }
                        else if (response.Equals("SERVER_OFFLINE"))
                        {
                            AwaitingAuthentication = false;
                            SetPropertySafely(statuslabel, "Text", statuslabel.Text.Split(':')[0] +
                                    (response.Equals("SERVER_OFFLINE") ? ": Server unreachable." : ": Denied."));
                        }
                        else
                        {
                            AwaitingAuthentication = false;
                            SetPropertySafely(statuslabel, "Text", statuslabel.Text.Split(':')[0] + ": Denied.");
                        }*/
                        switch (await AuthTokenManager.SendTokenValidationRequest())
                        {
                            case 1:
                                PageHandler pagehandler = PageHandler.GetInstance();
                                this.Invoke(() =>
                                {
                                    if (ToolHub.ToolHubUC_Instance != null)
                                    {
                                        CTS.Cancel();
                                        pagehandler.LoadUserControl(ToolHub.ToolHubUC_Instance);
                                    }
                                    else
                                    {
                                        CTS.Cancel();
                                        pagehandler.LoadUserControl(new ToolHub());
                                    }
                                });
                                break;
                            case 0:
                                AwaitingAuthentication = false;
                                SetPropertySafely(statuslabel, "Text", statuslabel.Text.Split(':')[0] + ": Denied.");
                                break;
                            case -1:
                                AwaitingAuthentication = false;
                                SetPropertySafely(statuslabel, "Text", statuslabel.Text.Split(':')[0] +
                                        ("Server unreachable."));
                                break;

                        }
                    }
                    catch (Exception ex)
                    {
                        AwaitingAuthentication = false;
                        SetPropertySafely(statuslabel, "Text", statuslabel.Text.Split(':')[0] + ": Error.");
                        Debug.WriteLine(ex.StackTrace);
                    }
                });
#pragma warning restore CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
            }
        }

        private static async Task CheckConnectionToServer(CancellationToken CT)
        {
            _ = HttpClientHolder.ConfigurateHttpClient();
            SetPropertySafely(Instance?.server_Status_lbl, "Text", Instance?.server_Status_lbl.Text.Split(':')[0] + ": PROFILING...");

            while (!CT.IsCancellationRequested)
            {
                try
                {
                    var response = await HttpClientHolder.GetStatus();
                    var statusString = response.Equals("UNKNOWN", StringComparison.OrdinalIgnoreCase) ? "OFFLINE" : response;
                    SetPropertySafely(Instance?.server_Status_lbl, "Text", Instance?.server_Status_lbl.Text.Split(':')[0] + ": " + statusString.ToUpper());
                    Instance?.FindForm()?.Invalidate();
                }
                catch (Exception)
                {
                    SetPropertySafely(Instance?.server_Status_lbl, "Text", Instance?.server_Status_lbl.Text.Split(':')[0] + ": OFFLINE");
                    Instance?.FindForm()?.Invalidate();
                    
                }
                await Task.Delay(60000);

            }
        }

        private void copyrights_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                VisitLink();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open the link " + ex, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void VisitLink()
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = "https://github.com/K0kai";
            psi.UseShellExecute = true;
            Process.Start(psi);
            copyrights.LinkVisited = true;

        }
    }
}
