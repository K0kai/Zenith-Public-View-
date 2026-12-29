using System.Collections.Concurrent;
using System.Diagnostics;
using OfficeOpenXml.Table;
using ScoutProfiles.Tables;
using static Scout.Shared.Extensions.FormUtilities;

namespace Scout.UI.Forms
{
    public partial class TableStylesFlowForm : DraggableFormBase
    {
        public static TableStylesFlowForm? Instance { get; set; } = new TableStylesFlowForm();
        public Type InstanceType { get; private set; }

        // one store for all enum types
        private readonly ConcurrentDictionary<Type, object> _enumPanelMaps = new();

        public TableStylesFlowForm()
        {
            InitializeComponent();
            Load += TableStylesFlowForm_Load;
            FormClosed += TableStylesFlowForm_FormClosed;
        }

        private void TableStylesFlowForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            Instance?.Dispose();
            Instance = null;
            Instance = new TableStylesFlowForm();
        }

        private async void TableStylesFlowForm_Load(object? sender, EventArgs e)
        {
            if (InstanceType == typeof(TableStyles))
                _ = LoadDefaultStyles<TableStyles>();
            if (InstanceType == typeof(PivotTableStyles))
                _ = LoadDefaultStyles<PivotTableStyles>();
            AttachDragHandlers(this);
            KeyDown += TableStylesFlowForm_KeyDown;
        }

        private void TableStylesFlowForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        // generic way to get panels for any enum type
        public ConcurrentDictionary<TEnum, Panel> GetPanels<TEnum>() where TEnum : struct, Enum
        {
            return (ConcurrentDictionary<TEnum, Panel>)_enumPanelMaps.GetOrAdd(
                typeof(TEnum),
                _ => new ConcurrentDictionary<TEnum, Panel>()
            );
        }

        // load default enum values into dictionary
        public async Task LoadDefaultStyles<TEnum>() where TEnum : struct, Enum
        {
            var panels = GetPanels<TEnum>();
            var defaultStyles = (TEnum[])Enum.GetValues(typeof(TEnum));

            foreach (var style in defaultStyles)
            {
                panels.TryAdd(style, new Panel());
            }

            await CreateAndAssociatePanels<TEnum>(UseParallelization: false);
        }

        // add a new panel for an enum value
        public void AddStylePanel<TEnum>(TEnum style, Panel panel) where TEnum : struct, Enum
        {
            var panels = GetPanels<TEnum>();

            panels.AddOrUpdate(style, panel, (k, v) => panel);
            InvokeMethodOnPropertySafely(TableFlowLayoutPanel, "Controls", "Add", panel);

        }

        public void ToggleProgressPanelVisibility(bool visible)
        {
            SetPropertySafely(LoadingBarPanel, "Visible", visible);
            SetPropertySafely(StylesProgBar, "Visible", visible);
            SetPropertySafely(LoadingStatusLbl, "Visible", visible);
        }

        // show dialog for TableStyles specifically
        public TEnum? ShowTableStylesForm<TEnum>() where TEnum : struct, Enum
        {
            InstanceType = typeof(TEnum);
            var result = ShowDialog();
            if (result == DialogResult.OK)
            {
                var panels = GetPanels<TEnum>();
                foreach (var kvp in panels)
                {
                    if (kvp.Value.BorderStyle == BorderStyle.Fixed3D)
                        return kvp.Key;
                }
            }
            return null; // Default
        }

        // generic panel creation for any enum type
        public async Task CreateAndAssociatePanels<TEnum>(bool UseParallelization) where TEnum : struct, Enum
        {
            var panels = GetPanels<TEnum>();
            var styles = panels.Keys.ToArray();
            bool isPivot = typeof(TEnum) == typeof(PivotTableStyles);

            ToggleProgressPanelVisibility(true);
            SetPropertySafely(StylesProgBar, "Maximum", styles.Length);
            SetPropertySafely(StylesProgBar, "Value", 0);
            SetPropertySafely(LoadingStatusLbl, "Text", "Loading styles...");

            async Task CreateAssociatedPanel(TEnum style)
            {
                if (!panels.ContainsKey(style))
                {
                    return; // just in case
                }

                SetPropertySafely(LoadingStatusLbl, "Text", $"Loading {style}...");
                string? imagePath = null;
                try
                {
                    imagePath = await TableStylePreview.TryGetStyleFilePathFromFolder(
                        style.ToString(), isPivot, 140, 75);
                    if (string.IsNullOrEmpty(imagePath) || !File.Exists(imagePath))
                        return;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                    Debug.WriteLine("at image getting");
                    Debug.WriteLine(ex.StackTrace);
                    return;
                }

                Image? previewImage = null;
                try
                {
                    using (var tempImage = Image.FromFile(imagePath))
                    {
                        previewImage = new Bitmap(tempImage);
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                    Debug.WriteLine("at image loading");
                    return;
                }

                var panel = new Panel
                {
                    Width = 150,
                    Height = 100,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(10),
                    Name = $"{style}_panel"
                };
                var pictureBox = new PictureBox
                {
                    Image = previewImage,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Dock = DockStyle.Fill,
                    Name = $"{style}_pictureBox"
                };
                var label = new Label
                {
                    Text = style.ToString(),
                    Dock = DockStyle.Bottom,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Name = $"{style}_label"
                };

                void Select()
                {
                    foreach (var kvp in panels)
                        kvp.Value.BorderStyle = BorderStyle.FixedSingle;
                    panel.BorderStyle = BorderStyle.Fixed3D;
                }
                void SelectDoubleClick()
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }

                panel.Click += (s, e) => Select();
                panel.DoubleClick += (s, e) => SelectDoubleClick();
                pictureBox.Click += (s, e) => Select();
                pictureBox.DoubleClick += (s, e) => SelectDoubleClick();
                label.Click += (s, e) => Select();
                label.DoubleClick += (s, e) => SelectDoubleClick();

                panel.Controls.Add(label);
                panel.Controls.Add(pictureBox);

                AddStylePanel(style, panel);
                SetPropertySafely(StylesProgBar, "Value", StylesProgBar.Value + 1);
                SetPropertySafely(LoadingStatusLbl, "Text", "Load Complete!");

            }

            if (!UseParallelization)
            {
                foreach (var style in styles)
                {
                    await CreateAssociatedPanel(style);
                }
            }
            else
            {
                Parallel.ForEach(styles, async style => await CreateAssociatedPanel(style));
            }
            ToggleProgressPanelVisibility(false);


        }
    }
}
