namespace ArcherTools_0._0._1.forms.auxiliary
{
    public class DynamicInputBoxForm : Form
    {
        private List<TextBox> boxes = new List<TextBox>();
        private List<string> _boxNames;
        private Button okButton;
        private Button cancelButton;
        private List<string> userInputs = new List<string>();
        private bool _preventDefault;
        public List<string> UserInputs => userInputs;



        public class CustomDialogResult<T>
        {
            public List<T> Values { get; set; } = new();
            public DialogResult DialogResult { get; set; }

            public CustomDialogResult(List<T> values, DialogResult dialogResult)
            {
                Values = values;
                DialogResult = dialogResult;
            }

            public CustomDialogResult() { }
        }

        /// <summary>
        /// Initializes a dynamic input box form with all the attributes
        /// </summary>
        /// <param name="prompt"></param>
        /// <param name="boxNames"></param>
        /// <param name="presetValues"></param>
        /// <param name="preventDefault"></param>
        public DynamicInputBoxForm(string prompt, List<string> boxNames, List<string>? presetValues = null, bool preventDefault = false)
        {
            boxes = new List<TextBox>();
            int numberOfBoxes = boxNames.Count;
            int numberOfPresetValues = presetValues != null ? presetValues.Count : 0;
            userInputs = new List<string>();
            _boxNames = boxNames;
            _preventDefault = preventDefault;

            BackColor = ToolHub.MainForm.BackColor;
            Text = "Input";
            ClientSize = new Size(300, 40 + 60 * numberOfBoxes);
            TopMost = true;

            var promptLabel = new Label
            {
                ForeColor = ToolHub.MainForm.ForeColor,
                Text = prompt,
                Location = new Point(10, 10),
                Size = new Size(260, 20),
                AutoSize = true,
            };
            Controls.Add(promptLabel);

            for (int i = 0; i < numberOfBoxes; i++)
            {
                var textBox = new TextBox()
                {
                    Text = string.Empty,
                    PlaceholderText = boxNames[i],
                    Location = new Point(10, 40 + i * 30),
                    Width = 260
                };
                if (numberOfBoxes == numberOfPresetValues)
                {
                    textBox.Text = string.IsNullOrEmpty(presetValues?[i]) ? textBox.Text : presetValues?[i];
                }

                boxes.Add(textBox);
                Controls.Add(textBox);
            }

            okButton = new Button
            {
                ForeColor = ToolHub.MainForm.ForeColor,
                Text = "OK",
                Location = new Point(200, 40 + numberOfBoxes * 30)
            };
            okButton.Click += OkButton_Click;
            Controls.Add(okButton);

            cancelButton = new Button
            {
                ForeColor = ToolHub.MainForm.ForeColor,
                Text = "Cancel",
                Location = new Point(120, 40 + numberOfBoxes * 30)
            };
            cancelButton.Click += CancelButton_Click;
            Controls.Add(cancelButton);
            StartPosition = FormStartPosition.CenterParent;
            CancelButton = cancelButton;
            AcceptButton = okButton;

        }

        private void OkButton_Click(object sender, EventArgs e)
        {
            foreach (var textBox in boxes)
            {
                if (_preventDefault)
                {
                    if (!_boxNames.Contains(textBox.Text))
                        userInputs.Add(textBox.Text);
                }
                else
                {
                    userInputs.Add(textBox.Text);
                }
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            foreach (var textBox in boxes)
            {
                if (_preventDefault)
                {
                    if (!_boxNames.Contains(textBox.Text))
                        userInputs.Add(textBox.Text);
                }
                else
                {
                    userInputs.Add(textBox.Text);
                }
            }
            DialogResult = DialogResult.Cancel;
            Close();
        }

        public static CustomDialogResult<string> Show(string prompt, List<string> numberOfInputs, List<string>? presetValues = null, bool preventDefault = false)
        {
            using (var inputBox = new DynamicInputBoxForm(prompt, numberOfInputs, presetValues, preventDefault))
            {
                if (inputBox.ShowDialog() == DialogResult.OK)
                {
                    return new CustomDialogResult<string>() { Values = inputBox.UserInputs, DialogResult = DialogResult.OK };
                }
                else
                {
                    return new CustomDialogResult<string>() { Values = inputBox.UserInputs, DialogResult = DialogResult.Cancel };
                }
            }
        }

    }
}
