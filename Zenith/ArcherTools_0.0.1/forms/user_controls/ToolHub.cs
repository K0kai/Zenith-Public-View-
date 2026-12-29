using System.Diagnostics;
using System.Reflection;
using ArcherTools_0._0._1.cfg;
using ArcherTools_0._0._1.classes;
using ArcherTools_0._0._1.forms;
using ArcherTools_0._0._1.forms.auxiliary;
using ArcherTools_0._0._1.forms.user_controls;
using ArcherTools_0._0._1.navigation.powerhouse;
using ArcherTools_0._0._1.office;
using ArcherTools_0._0._1.utilities;
using ArcherTools_0._0._1.utilities.handlers;
using InputSimulatorEx;
using static ArcherTools_0._0._1.DirectoryControl;
using static ArcherTools_0._0._1.utilities.FormUtilities;
using Action = System.Action;
using Exception = System.Exception;

namespace ArcherTools_0._0._1
{
    public partial class ToolHub : UserControl
    {
        private MessageManager messageManager;
        public static Version? programVersion = Assembly.GetExecutingAssembly().GetName().Version;
        private PageHandler _pageHandler = PageHandler.GetInstance();
        private ToolHub Instance;
        public static Form? MainForm;
        public static Size ucSize = new Size(400, 536);
        public static bool ContainersDeserialized = false;
        public static bool EmailsDeserialized = false;

        internal static ToolHub? ToolHubUC_Instance { get; set; }

        private void CenterControl(Control control)
        {
            int centerX = (this.ClientSize.Width - control.Width) / 2;
            int centerY = control.Location.Y;
            //int centerY = (this.ClientSize.Height - introlabel.Height) / 2;

            control.Location = new Point(centerX, centerY);
        }

        public ToolHub()
        {
            InitializeComponent();
            messageManager = new MessageManager();
            copyrights.LinkClicked += copyrights_LinkClicked_1;
            this.Load += userControlLoad;
            this.Invalidated += OnInvalidated;
            this.Instance = this;
            ToolHubUC_Instance = this;
            _ = TaskManagerUI.OpenTaskManager();
        }

        private void OnFormClosing(object? sender, EventArgs e)
        {
            Form? form = Instance.FindForm();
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

        private void userControlLoad(object? sender, EventArgs e)
        {
            MainForm = this.FindForm();
            if (MainForm != null)
            {
                MainForm.FormBorderStyle = FormBorderStyle.Sizable;
                this.pagelabel.Text = $"Zenith v{programVersion}";
                MainForm.Size = ucSize;
                //_mainForm.Size = Properties.Settings.Default.ToolHubSize;
                ucSize = MainForm.Size;
                Debug.WriteLine(MainForm.Size);
            }
            this.Cursor = Cursors.Default;
            preRcv_tooltip.SetToolTip(prercv_Btn, "Session under construction and currently unusable.");
            try
            {
                try
                {
                    if (!File.Exists(CfgFilepath))
                    {
                        UserConfiguration.CreateNewCfgFile();
                    }
                    else
                    {
                        if (!UserConfiguration.Deserialized)
                            UserConfiguration.DeserializeCfg();
                    }
                }
                catch (Exception ex)
                {
                    DisplayMessageBox.Show($"Failed to parse user configuration file\n{ex.Message}", "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                }

                SetPropertySafely(introlabel, "Text", messageManager.RandomizeMessage());
                introlabel.Click += introlabel_Click;
                CenterControl(introlabel);
                CenterControl(pagelabel);

                ColorConfig.GenerateDefaults();
                ColorPreset.Instance?.IdentifySerializedPresets();
                if (!string.IsNullOrEmpty(Properties.Settings.Default.SelectedPreset) && (ColorPreset.Instance?.PresetExists(Properties.Settings.Default.SelectedPreset) ?? false))
                {
                    ColorPreset.Instance?.SetPreset(Properties.Settings.Default.SelectedPreset);
                }
                else
                {
                    ColorPreset.Instance?.SetPreset("Zenith");
                }
                try
                {
                    if (!ContainersDeserialized)
                    {
                        PowerHouseMovement.InitializeResources();
                        Item.LoadItemClassesFromJSON();
                        _ = SelectedContainer.DeserializeAllContainers();
                        Task.Run(async () =>
                        {
                            var receiveBtn = ToolHubUC_Instance?.receiveBtn;
                            SetPropertySafely(receiveBtn, "Enabled", false);
                            while (!SelectedContainer.InitDeserializated)
                            {
                                await Task.Delay(75);
                            }
                            SetPropertySafely(receiveBtn, "Enabled", true);
                            ContainersDeserialized = true;

                        });

                    }
                    if (!EmailsDeserialized)
                    {
                        _ = EmailProfile.DeserializeAllProfiles();
                        Task.Run(async () =>
                        {
                            var emailProfilebtn = ToolHubUC_Instance?.emailProfile_btn;
                            SetPropertySafely(emailProfilebtn, "Enabled", false);

                            while (!EmailProfile.InitDeserialized)
                            {
                                await Task.Delay(75);
                            }

                            SetPropertySafely(emailProfilebtn, "Enabled", true);
                            EmailsDeserialized = true;
                        });
                        _ = EmailProfile.InitializeDefaultEmailProfiles();
                    }
                }
                catch (Exception ex)
                {
                    DisplayMessageBox.Show($"Failed during deserialization of containers and email profiles\n{ex.Message}", "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                    Debug.WriteLine(ex.StackTrace);
                }

            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to deserialize ConfigData: {ex.ToString()}");
            }
            Properties.Settings.Default.SettingChanging += Default_SettingChanging;
            MainForm.FormClosing += OnFormClosing;
        }

        private void Default_SettingChanging(object sender, System.Configuration.SettingChangingEventArgs e)
        {
            if (e.SettingName == (nameof(Item.ItemClasses) + "FilePath"))
            {
                Item.LoadItemClassesFromJSON();
            }
        }

        private void OnInvalidated(object? sender, EventArgs e)
        {
            if (Instance != null) { return; }
            SetPropertySafely(introlabel, "Text", messageManager.RandomizeMessage());
            CenterControl(introlabel);
            copyrights.LinkVisited = false;
        }

        private void copyrights_LinkClicked_1(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                VisitLink();
            }
            catch (Exception ex)
            {
                DisplayMessageBox.Show("Unable to open the link " + ex, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        /*
         private void MouseEnterBtn(object sender, EventArgs e)
         {
             if (sender is Button button)
             {
                 button.ForeColor = Color.Black;
             }
         }
        */

        /*
         private void MouseLeaveBtn(object sender, EventArgs e)
         {
             if (sender is Button button)
             {
                 button.ForeColor = Color.White;
             }
         }
        */

        private void introlabel_Click(object? sender, EventArgs e)
        {
            if (introlabel != null)
            {
                SetPropertySafely(introlabel, "Text", messageManager.RandomizeMessage());
                CenterControl((Control?)sender);
            }
        }

        private void receiveBtn_Click_1(object? sender, EventArgs e)
        {
            if (ReceivingGUI.GetInstance() == null)
            {
                ReceivingGUI rcvGUI = new ReceivingGUI("Receiving Main GUI", "Available Options:");
                rcvGUI.Show();
            }
            else
            {
                ReceivingGUI.GetInstance()?.Focus();
            }
        }        

        private void settings_Btn_Click(object? sender, EventArgs e)
        {
            _pageHandler.LoadUserControl(new SettingsUserControl());
        }

        private async void TestButton_Click(object? sender, EventArgs e)
        {
            if (!Debugger.IsAttached)
                return;

            PowerHouseMovement PwhNavigator = new PowerHouseMovement();
            var ips = new InputSimulator();
            await PwhNavigator.TravelTo(PowerHouseMovement.CommonPwhWindows.HistorySearch, new Point(125, 50), 0.8);

        }     

        private void prercv_Btn_Click(object? sender, EventArgs e)
        {
            PreReceivingGUI rcvGUI = new PreReceivingGUI("Pre-Receiving Main GUI", "Available Options:");
            SetPropertySafely(MainForm, "Visible", false);
            rcvGUI.ShowDialog(this);
            SetPropertySafely(MainForm, "Visible", true);
        }

        private void methods_Btn_Click(object? sender, EventArgs e)
        {
            foreach (Control control in ToolsListPanel.Controls)
            {
                control.Visible = true;
            }
            methods_Btn.Visible = false;
            ToolsListPanel.Padding = new Padding(50, 0, 50, 0);
            CenterControl(ToolsListPanel);

        }

        private void return_Btn_Click(object? sender, EventArgs e)
        {
            foreach (Control control in ToolsListPanel.Controls)
            {
                SetPropertySafely(control, "Visible", false);
            }
            SetPropertySafely(methods_Btn, "Visible", true);
            SetPropertySafely(return_Btn, "Visible", false);
            SetPropertySafely(settings_Btn, "Visible", true);
            SetPropertySafely(ToolsListPanel, "Padding", new Padding(0, 0, 0, 0));
            CenterControl(ToolsListPanel);

        }

        private void ToolHub_SizeChanged(object? sender, EventArgs e)
        {
            CenterControl(ToolsListPanel);
        }

        private void modulars_btn_Click(object? sender, EventArgs e)
        {
            var modularHubUC = new ModularHubUC();
            SetPropertySafely(MainForm, "Size", ModularHubUC.ThisSize);
            _pageHandler.LoadUserControl(modularHubUC);
        }

        private void emailProfile_btn_Click(object? sender, EventArgs e)
        {
            EmailProfileUI emailProfileUI = EmailProfileUI.Instance ?? new EmailProfileUI();
            if (EmailProfileUI.Instance == null)
            {
                emailProfileUI.Show();
            }
            else
            {
                EmailProfileUI.Instance.Focus();
            }
        }
    }
}




