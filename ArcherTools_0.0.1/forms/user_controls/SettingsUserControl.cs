using System.ComponentModel;
using System.Diagnostics;
using ArcherTools_0._0._1.cfg;
using ArcherTools_0._0._1.classes;
using ArcherTools_0._0._1.forms;
using ArcherTools_0._0._1.forms.user_controls;
using ArcherTools_0._0._1.utilities.handlers;
using static ArcherTools_0._0._1.cfg.ColorPreset;
using static ArcherTools_0._0._1.forms.auxiliary.ControlTagData;
using static ArcherTools_0._0._1.utilities.FormUtilities;
namespace ArcherTools_0._0._1
{
    public partial class SettingsUserControl : UserControl
    {
        public static SettingsUserControl? _instance;
        public static UserConfiguration? TempUserCfg;
        public static BindingList<IColorItem> Presets => Instance.CombinedSerializedWithPresets;
        internal Size FormSize = new Size(450, 470);
        public SettingsUserControl()
        {
            InitializeComponent();
            this.Load += onLoad;


            Toggle_Tooltip.SetToolTip(checkfordefault_checkbox, "Toggles whether the default cfg code should be overwritten in case the required cfg code isn't found during receiving.");
            Toggle_Tooltip.SetToolTip(autocreatecfg_checkbox, "Toggles whether a new config code should be created and configurated in case the required cfg code isn't found during receiving..");

        }

        private void TagAllControlsBelowExpandable()
        {
            int maxHorizontalDistance = 30;
            foreach (Control ctrl in this.panel1.Controls)
            {
                if (ctrl.Name.Contains("Expandable", StringComparison.OrdinalIgnoreCase))
                {
                    Debug.WriteLine("expando");
                    var controlsBelow = this.panel1.Controls
    .Cast<Control>()
    .Where(c => c != ctrl
                 && c.Top >= ctrl.Bottom
                 && Math.Abs(c.Left - ctrl.Left) <= maxHorizontalDistance)
    .ToList();
                    controlsBelow?.ForEach(x => x.Tag = new GeneralControlTagData() { IsBelowExpandableControl = true, ExpandableControl = ctrl });
                    controlsBelow?.ForEach(x => Debug.WriteLine(x.Name));
                }
            }
        }

        private void OffsetAllTaggedBelowExpandable(int offsetY)
        {
            foreach (Control c in this.panel1.Controls
                .Cast<Control>()
                .Where(c => c.Tag is GeneralControlTagData generaltag && generaltag.IsBelowExpandableControl)
                .ToList())
            {
                SetPropertySafely(c, "Location", new Point(c.Location.X, c.Location.Y + offsetY));
            }
        }

        private void MoveAllTaggedBelowExpandable()
        {
            Control? previousControl = null;
            foreach (Control c in this.panel1.Controls
                .Cast<Control>()
                .Where(c => c.Tag is GeneralControlTagData generaltag && generaltag.IsBelowExpandableControl && generaltag.ExpandableControl != null)
                .ToList())
            {
                var generaltag = c.Tag as GeneralControlTagData;
                if (previousControl != null)
                {
                    SetPropertySafely(c, "Location", new Point(c.Location.X, previousControl.Location.Y + previousControl.Size.Height + generaltag!.ExpandableControl!.Size.Height + c.Size.Height));
                    previousControl = c;
                }
                else
                {
                    SetPropertySafely(c, "Location", new Point(c.Location.X, generaltag!.ExpandableControl!.Location.Y + c.Size.Height + generaltag.ExpandableControl.Size.Height));
                    previousControl = c;
                }
            }
        }

        private void onLoad(object sender, EventArgs e)
        {
            _instance = this;
            SetPropertySafely(FindForm(), "Size", FormSize);
            this.FindForm().FormClosing += form_OnClosing;
            presetListExpandable.Height = presetListExpandable.MinimumSize.Height;
            TagAllControlsBelowExpandable();
            // selPreset_lbl.Location = new Point(selPreset_lbl.Location.X, presetList_dropbtn.Location.Y + presetList_dropbtn.Size.Height + presetListExpandable.Size.Height + selPreset_lbl.Size.Height);
            MoveAllTaggedBelowExpandable();
            var toolCfg = UserConfiguration.CurrentUserCfg;
            this.Invalidated += form_Invalidated;
            if (ColorPreset.Instance != null)
                this.presetListExpandable.DataSource = Presets;
            if (toolCfg != null)
            {
                voicelines_checkbtn.Checked = toolCfg.EnableVoiceLines;
                autocreatecfg_checkbox.Checked = toolCfg.AutomaticCreateConfig;
                checkfordefault_checkbox.Checked = toolCfg.OverwriteDefault;

            }
            UpdateImportStatus();
            overlayTip_lbl.Visible = false;
            updateSelectedPreset();
            TempUserCfg = UserConfiguration.CurrentUserCfg?.Clone() as UserConfiguration ?? new();

        }

        private void UpdateImportStatus()
        {
            var ItemClasses = Item.ItemClasses;
            if (ItemClasses == null || ItemClasses.Count == 0)
            {
                ImportItemClassStatusLbl(importClassStatusFake_lbl, "Empty");
            }
            else
            {
                ImportItemClassStatusLbl(importClassStatusFake_lbl, "Fine");
            }
        }

        private void form_OnClosing(object? sender, FormClosingEventArgs e)
        {
            if (_instance != null)
            {
                _instance.Dispose();
                _instance = null;
            }
        }

        private void form_Invalidated(object? sender, EventArgs e)
        {
            UpdateImportStatus();
            updateSelectedPreset();
        }

        private void return_Btn_Click(object? sender, EventArgs e)
        {
            var overwritedefault = checkfordefault_checkbox.Checked;
            var autocreatecfg = autocreatecfg_checkbox.Checked;
            var enablevoicelines = voicelines_checkbtn.Checked;

            TempUserCfg!.OverwriteDefault = overwritedefault;
            TempUserCfg.AutomaticCreateConfig = autocreatecfg;
            TempUserCfg.EnableVoiceLines = enablevoicelines;

            if (UserConfiguration.CurrentUserCfg?.IsConfigurationDifferent(TempUserCfg) ?? true)
            {
                UserConfiguration.CurrentUserCfg = TempUserCfg;
                UserConfiguration.CurrentUserCfg.SerializeCfg();
            }
            PageHandler pageHandler = PageHandler.GetInstance();
            SetPropertySafely(FindForm(), "Size", ToolHub.ucSize);
            pageHandler.LoadUserControl(new ToolHub());
        }

        private void presetList_dropbtn_Click(object? sender, EventArgs e)
        {
            presetDropTimer.Start();
        }

        private void updateSelectedPreset()
        {
            ColorPreset? presetInstance = Instance;
            Presets.ResetBindings();
            if (presetInstance != null && presetInstance.Presets.Count > 0)
            {
                selPreset_lbl.Text = selPreset_lbl.Text.Split(':')[0] += $": {presetInstance.SelectedPreset}";
                Properties.Settings.Default.SelectedPreset = presetInstance.SelectedPreset?.PresetName;
                Properties.Settings.Default.Save();

            }
        }

        private void presetDoubleClick(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (presetListExpandable.SelectedItem != null)
                {
                    if (presetListExpandable.SelectedItem is SerializedPreset serializedPreset)
                    {
                        var PresetInstance = Instance;
                        serializedPreset.Deserialize();
                        PresetInstance?.SetPreset(PresetInstance.Presets.FirstOrDefault(x => x.PresetName == serializedPreset.FileName));
                    }
                    if (presetListExpandable.SelectedItem is ColorConfig presetConfig)
                    {
                        var PresetInstance = Instance;
                        PresetInstance?.SetPreset(presetConfig);
                    }
                    this.Refresh();
                }
            }
        }

        bool expand = false;
        private void presetDropTimer_Tick(object? sender, EventArgs e)
        {

            if (!expand)
            {
                presetListExpandable.Height += 15;
                OffsetAllTaggedBelowExpandable(14);
                if (presetListExpandable.Height >= presetListExpandable.MaximumSize.Height)
                {
                    presetListExpandable.Height = presetListExpandable.MaximumSize.Height;
                    presetDropTimer.Stop();
                    expand = true;
                }
            }
            else
            {
                presetListExpandable.Height -= 15;
                OffsetAllTaggedBelowExpandable(-14);
                if (presetListExpandable.Height <= presetListExpandable.MinimumSize.Height)
                {
                    presetListExpandable.Height = presetListExpandable.MinimumSize.Height;
                    presetDropTimer.Stop();
                    expand = false;
                }
            }
        }

        private void devtools_btn_Click(object? sender, EventArgs e)
        {
            PageHandler _pageHandler = PageHandler.GetInstance();
            DevToolsUC devtoolsuc = DevToolsUC.Instance == null ? new DevToolsUC() : DevToolsUC.Instance;
            SetPropertySafely(_instance?.FindForm(), "ClientSize", devtoolsuc.FormSize);
            _pageHandler.LoadUserControl(devtoolsuc);
        }

        private void itemClasses_OPD_Click(object? sender, EventArgs e)
        {
            var OPD = new OpenFileDialog();
            OPD.Filter = "Item class JSON (*.json)| *.json";
            OPD.Multiselect = false;
            OPD.Title = "LOAD ITEM CLASS .JSON";
            OPD.ShowDialog();
            if (!string.IsNullOrEmpty(OPD.FileName))
            {
                if (Path.GetExtension(OPD.FileName) != ".json")
                {
                    MessageBox.Show("Only .JSON files are allowed", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ImportItemClassStatusLbl(importClassStatusFake_lbl, "Fail");
                    return;
                }
                Properties.Settings.Default.ItemClassesFilePath = OPD.FileName;
                Properties.Settings.Default.Save();
                ImportItemClassStatusLbl(importClassStatusFake_lbl, "Fine");
            }
        }

        private void ImportItemClassStatusLbl(Label label, string status)
        {
            try
            {
                var existingLbl = label.Parent?.Controls.Find("ImportStatusTrue_lbl", true);
                label.Parent?.Controls.Remove(existingLbl.FirstOrDefault());
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error while attempting to delete importstatuslbl, likely that it didn't exist\n{ex.Message}");
            }

            var newLbl = new Label
            {
                Font = label.Font,
                BackColor = label.BackColor,
                Name = "ImportStatusTrue_lbl",
                AutoSize = true,
                Text = status ?? "",
                Location = new Point(label.Location.X + label.Width, label.Location.Y),
                ForeColor = Color.DarkGray,
                Tag = new LabelTagData(isColorable: false)

            };
            var EmptyColor = Color.DarkGray;
            var FineColor = Color.LightGreen;
            var FailColor = Color.IndianRed;
            if (!string.IsNullOrEmpty(status))
            {
                switch (status.ToLowerInvariant())
                {
                    case "fine":
                        newLbl.ForeColor = FineColor;
                        break;
                    case "fail":
                        newLbl.ForeColor = FailColor;
                        break;
                    default:
                        newLbl.ForeColor = EmptyColor;
                        break;
                }
            }
            else
            {
                newLbl.ForeColor = EmptyColor;
            }
            label.Parent?.Controls.Add(newLbl);
        }

        private void customizeColor_Btn_Click(object sender, EventArgs e)
        {
            if (ColorCustomizationForm.Instance == null)
            {
                ColorCustomizationForm customizationForm = new ColorCustomizationForm();
                customizationForm.Show();
            }
            else
            {
                ColorCustomizationForm.Instance.Focus();
            }
        }
    }
}
