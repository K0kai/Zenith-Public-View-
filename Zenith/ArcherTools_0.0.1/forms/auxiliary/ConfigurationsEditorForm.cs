using Configuration = ArcherTools_0._0._1.classes.Configuration;

namespace ArcherTools_0._0._1.forms.auxiliary
{
    public partial class ConfigurationsEditorForm : Form
    {
        private readonly List<Configuration> _originalConfigurations;
        private readonly BindingSource _bindingSource = new();
        private DataGridView? _dataGridView;

        public List<Configuration> EditedConfigurations { get; private set; } = new();

        public ConfigurationsEditorForm(List<Configuration> configurations)
        {
            _originalConfigurations = configurations;
            Text = "Edit Configurations";
            Size = new Size(600, 400);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            InitializeComponents();
            if (Properties.Settings.Default.SelectedPreset == "Zenith")
            {
                ApplyDarkMode(this);
            }
            this.Load += ConfigurationsEditorForm_Load;
        }

        private void ConfigurationsEditorForm_Load(object? sender, EventArgs e)
        {
            HideSpecificColumns();
        }

        private void InitializeComponents()
        {
            _bindingSource.DataSource = new List<Configuration>(_originalConfigurations);

            _dataGridView = new DataGridView
            {
                Dock = DockStyle.Fill,
                DataSource = _bindingSource,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = true,
                AllowUserToDeleteRows = true,
                BackgroundColor = Color.FromArgb(30, 30, 30),
                GridColor = Color.Gray,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            var okButton = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Dock = DockStyle.Right,
                Width = 100
            };

            var cancelButton = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Dock = DockStyle.Right,
                Width = 100
            };

            var bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                Padding = new Padding(10),
            };

            bottomPanel.Controls.Add(cancelButton);
            bottomPanel.Controls.Add(okButton);

            Controls.Add(_dataGridView);
            Controls.Add(bottomPanel);

            AcceptButton = okButton;
            CancelButton = cancelButton;

            FormClosing += (s, e) =>
            {
                if (DialogResult == DialogResult.OK)
                {
                    EditedConfigurations = new List<Configuration>();
                    foreach (var item in _bindingSource.List)
                    {
                        if (item is Configuration config)
                            EditedConfigurations.Add(config);
                    }
                }
            };

        }

        private void HideSpecificColumns()
        {
            foreach (DataGridViewColumn column in _dataGridView.Columns)
            {
                if (column.Name.Contains("Pallet", StringComparison.OrdinalIgnoreCase) || column.Name.Contains("Cube", StringComparison.OrdinalIgnoreCase) || column.Name.Contains("Tier", StringComparison.OrdinalIgnoreCase) || column.Name.Contains("Origin", StringComparison.OrdinalIgnoreCase))
                {
                    column.Visible = false;
                }
            }
        }

        private void ApplyDarkMode(Control control)
        {
            control.BackColor = Color.FromArgb(30, 30, 30);
            control.ForeColor = Color.White;

            foreach (Control child in control.Controls)
            {
                ApplyDarkMode(child);

                if (child is Button btn)
                {
                    btn.BackColor = Color.FromArgb(45, 45, 45);
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderColor = Color.Gray;
                }

                if (child is DataGridView dgv)
                {
                    dgv.EnableHeadersVisualStyles = false;
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dgv.DefaultCellStyle.BackColor = Color.FromArgb(40, 40, 40);
                    dgv.DefaultCellStyle.ForeColor = Color.White;
                    dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(70, 70, 70);
                    dgv.DefaultCellStyle.SelectionForeColor = Color.White;
                }
            }
        }
    }
}
