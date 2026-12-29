using System.Data;
using System.Diagnostics;
using ArcherTools_0._0._1.cfg;
using ArcherTools_0._0._1.forms.auxiliary;
using static ArcherTools_0._0._1.forms.auxiliary.ControlTagData;
using static ArcherTools_0._0._1.utilities.FormUtilities;

namespace ArcherTools_0._0._1.forms
{
    public partial class ColorCustomizationForm : DraggableFormBase, IColorable
    {
        public static ColorCustomizationForm? Instance { get; set; }
        public static ColorConfig InstanceTempColorConfig { get; set; } = new();
        public Dictionary<Control, ColorDialog> ColorDialogs { get; set; } = new();
        public ColorCustomizationForm()
        {
            InitializeComponent();
            Load += ColorCustomizationForm_Load;
            Instance = this;
        }

        private void ColorCustomizationForm_Load(object? sender, EventArgs e)
        {
            FormClosing += ColorCustomizationForm_FormClosing;

            foreach (Control control in this.Controls)
            {
                AttachDragHandlers(control);
            }
            AttachColorDialogToPicBox();
            ColorPreset.Instance.PropertyChanged += Instance_PropertyChanged;
            if (ColorPreset.Instance.SelectedPreset != null)
            {
                InstanceTempColorConfig = ColorPreset.Instance?.SelectedPreset?.Clone() as ColorConfig;
                DisplayCurrentPresetColors();
            }

            PrintColorConfig(InstanceTempColorConfig);
        }

        private void Instance_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ColorPreset.Instance.SelectedPreset))
            {
                InstanceTempColorConfig = ColorPreset.Instance.SelectedPreset.Clone() as ColorConfig;
                DisplayCurrentPresetColors();
            }
        }

        private void AttachColorDialogToPicBox()
        {
            int verticalTolerance = 5;
            int horizontalMaxDistance = 30;
            foreach (var control in middlePanel.Controls)
            {
                if (control is PictureBox pictureBox)
                {
                    if (pictureBox.Name.Contains("Color", StringComparison.OrdinalIgnoreCase))
                    {
                        ColorDialog newDialog = new ColorDialog();
                        newDialog.AnyColor = true;
                        newDialog.FullOpen = true;
                        ColorDialogs.TryAdd(pictureBox, newDialog);
                        pictureBox.Click += ColorPicBox_Click;
                        var CustomColorTag = new ColorCustomTagData(false, newDialog);

                        foreach (Label label in middlePanel.Controls.OfType<Label>())
                        {
                            int horizontalDistance = label.Left - pictureBox.Right;
                            if (horizontalDistance >= 0 && horizontalDistance <= horizontalMaxDistance)
                            {
                                bool verticallyAligned =
                Math.Abs(label.Top - pictureBox.Top) <= verticalTolerance ||
                Math.Abs((label.Top + label.Height) - (pictureBox.Top + pictureBox.Height)) <= verticalTolerance;

                                if (verticallyAligned)
                                {
                                    Debug.WriteLine("LABEL");
                                    label.Tag = CustomColorTag;
                                    break;
                                }

                            }
                        }
                    }
                }
            }
        }

        private void ColorCustomizationForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            Instance?.Dispose(Disposing);
            Instance = null;
        }

        private void ColorPicBox_Click(object? sender, EventArgs e)
        {
            ShowColorDialog(sender as Control);
        }

        public void ShowColorDialog(Control sender)
        {
            var cDr = ColorDialogs[sender].ShowDialog();
            if (cDr == DialogResult.OK || cDr == DialogResult.Yes)
            {
                var colorCfgProperties = InstanceTempColorConfig.GetType().GetProperties();
                foreach (var property in colorCfgProperties)
                {
                    if (sender.Name.Contains(property.Name, StringComparison.OrdinalIgnoreCase))
                    {
                        var NormalizeLanguage = NormalizeLanguageToProgram(sender.Name);
                        var GetDict = property.GetValue(InstanceTempColorConfig) as Dictionary<string, Color?>;
                        if (GetDict != null)
                            GetDict[ColorConfig.NormalLanguageToProgram[NormalizeLanguage]] = ColorDialogs[sender].Color;
                        property.SetValue(InstanceTempColorConfig, GetDict);
                        break;
                    }
                }
            }
            var label = middlePanel.Controls.OfType<Label>().FirstOrDefault(x => (x.Tag as ColorCustomTagData)?.AssociatedColorDialog == ColorDialogs[sender]);
            SetPropertySafely(label, "ForeColor", ColorDialogs[sender].Color);
            label?.Refresh();
            Debug.WriteLine(label?.Name);
            //PrintColorConfig(InstanceTempColorConfig);
        }

        private void PrintColorConfig(ColorConfig CFG)
        {
            var properties = CFG.GetType().GetProperties().Where(x => x.PropertyType == typeof(Dictionary<string, Color?>));
            foreach (var property in properties)
            {
                var dict = property.GetValue(CFG) as Dictionary<string, Color?>;
                if (dict != null)
                {
                    foreach (var kvp in dict)
                    {
                        Debug.WriteLine($"{kvp.Key} - {kvp.Value.ToString()}");
                    }
                }
                else
                {
                    Debug.WriteLine("null dicts");
                }
            }
        }

        private void DisplayCurrentPresetColors()
        {
            foreach (var cD in ColorDialogs)
            {
                var colorCfgProp = InstanceTempColorConfig.GetType().GetProperties();
                foreach (var prop in colorCfgProp)
                {
                    if (cD.Key.Name.Contains(prop.Name, StringComparison.OrdinalIgnoreCase))
                    {
                        var dict = prop.GetValue(InstanceTempColorConfig) as Dictionary<string, Color?>;
                        var NormalizeLanguage = NormalizeLanguageToProgram(cD.Key.Name);
                        if (dict?.ContainsKey(ColorConfig.NormalLanguageToProgram[NormalizeLanguage]) ?? false)
                        {
                            dict.TryGetValue(ColorConfig.NormalLanguageToProgram[NormalizeLanguage], out var color);
                            if (color != null)
                                cD.Value.Color = (Color)color;
                            var label = middlePanel.Controls.OfType<Label>().FirstOrDefault(x => (x.Tag as ColorCustomTagData)?.AssociatedColorDialog == cD.Value);
                            SetPropertySafely(label, "ForeColor", cD.Value.Color);
                        }
                    }
                }
            }
        }

        public string? NormalizeLanguageToProgram(string language)
        {
            if (!string.IsNullOrEmpty(language))
            {
                if (language.Contains("Bkg", StringComparison.OrdinalIgnoreCase) || language.Contains("Bkground"))
                {
                    return "Background Color";
                }
                if (language.Contains("Fore", StringComparison.OrdinalIgnoreCase))
                {
                    return "Text Color";
                }
                if (language.Contains("BorderColor", StringComparison.OrdinalIgnoreCase))
                {
                    return "Border Color";
                }

            }
            return string.Empty;
        }

        public void ApplyColorPreset(ColorPreset preset)
        {
            throw new NotImplementedException();
        }

        private void saveColorCfg_Btn_Click(object sender, EventArgs e)
        {
            var dibf = DynamicInputBoxForm.Show("Preset Name", new List<string>() { "Name" }, new List<string>() { ColorPreset.Instance?.SelectedPreset?.ToString() });

            if (dibf.DialogResult == DialogResult.OK || dibf.DialogResult == DialogResult.Yes)
            {
                if (ColorPreset.Instance.Presets.FirstOrDefault(x => x.PresetName.Trim().ToLowerInvariant() == dibf.Values[0].ToLowerInvariant().Trim() && x.ReadOnly) != null)
                {
                    MessageBox.Show($"The preset {dibf.Values[0].Trim()} already exists and is a read-only system preset.", "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                    return;
                }

                ColorConfig? Preset = InstanceTempColorConfig.Clone() as ColorConfig;
                if (Preset != null)
                    Preset.PresetName = dibf.Values[0];
                ColorPreset.Instance.Presets.Add(Preset);
                ColorPreset.Instance.SetPreset(Preset);
                Preset?.SerializeToFileAsync(Preset.FilePath);
            }

        }

        private void close_Btn_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel; // Set the dialog result to Cancel
            this.Close();
            this.Dispose();
        }
    }
}
