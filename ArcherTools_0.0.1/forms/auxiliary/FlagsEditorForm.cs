namespace ArcherTools_0._0._1.forms
{
    public partial class FlagsEditorForm : Form
    {
        private readonly Dictionary<string, bool> _flags;
        public Dictionary<string, bool> Flags => _flags;
        private readonly Dictionary<string, CheckBox> _checkBoxes = new();

        public FlagsEditorForm(Dictionary<string, bool> flags)
        {
            _flags = flags;

            Text = "Edit Flags";
            Size = new Size(300, 250);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            AutoSize = true;

            InitializeComponents();
            ApplyDarkMode(this);
        }

        private void InitializeComponents()
        {
            var mainPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(10),
                ColumnCount = 1,
                AutoSize = true,
                RowCount = _flags.Count + 1
            };

            foreach (var kv in _flags)
            {
                var flow = new FlowLayoutPanel
                {
                    FlowDirection = FlowDirection.LeftToRight,
                    AutoSize = true,
                    Margin = new Padding(0, 5, 0, 5)
                };

                var label = new Label
                {
                    Text = kv.Key,
                    Width = 150,
                    ForeColor = Color.White,
                    TextAlign = ContentAlignment.MiddleLeft
                };

                var checkBox = new CheckBox
                {
                    Checked = kv.Value,
                    AutoSize = true
                };

                _checkBoxes[kv.Key] = checkBox;

                flow.Controls.Add(label);
                flow.Controls.Add(checkBox);

                mainPanel.Controls.Add(flow);
            }

            var buttonsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 10, 0, 0),
                Height = 40
            };

            var okButton = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Width = 80
            };

            var cancelButton = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Width = 80
            };

            buttonsPanel.Controls.Add(okButton);
            buttonsPanel.Controls.Add(cancelButton);

            Controls.Add(mainPanel);
            Controls.Add(buttonsPanel);

            AcceptButton = okButton;
            CancelButton = cancelButton;

            FormClosing += (s, e) =>
            {
                if (DialogResult == DialogResult.OK)
                {
                    foreach (var kv in _checkBoxes)
                    {
                        _flags[kv.Key] = kv.Value.Checked;
                    }
                }
            };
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

                if (child is CheckBox cb)
                {
                    cb.FlatStyle = FlatStyle.Flat;
                }
            }
        }
    }
}
