using System.Collections.Concurrent;
using System.Data;
using ArcherTools_0._0._1.cfg;
using ArcherTools_0._0._1.classes;
using static ArcherTools_0._0._1.DirectoryControl;
namespace ArcherTools_0._0._1.forms
{
    public partial class ItemDumpingGUI : Form
    {
        private string _title;
        private string _description;
        private int _lines;
        private Point mouseDownLocation;
        internal static string? previousText;
        internal static Form? sendToCtnForm;


        public ItemDumpingGUI(string title, string desc)
        {
            InitializeComponent();
            this.BackColor = ToolHub.MainForm.BackColor;
            title_Label.TextChanged += labelTextChanged;
            description_Label.TextChanged -= labelTextChanged;
            _title = title;
            _description = desc;

            this.MouseDown += new MouseEventHandler(ItemDumpGUI_MouseDown);
            this.MouseMove += new MouseEventHandler(ItemDumpGUI_MouseMove);
            this.Load += onLoad;
            this.FormClosed += onClose;

            this.itemValues_Box.TextChanged += textBoxChanged;
            this.itemValues_Box.MouseClick += textBoxSelectionChangedClick;
            this.itemValues_Box.KeyUp += textBoxSelectionChangedKeyPress;
            this.itemValues_Box.KeyDown += ItemValues_Box_KeyDown1;
            centerLabels();


        }

        private void ItemValues_Box_KeyDown1(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.BeginInvoke(new Action(() =>
                {
                    ProcessTextBoxLines();
                }));
            }
            if (e.Control && e.KeyCode == Keys.D1)
            {
                var lines = itemValues_Box.Lines;
                var selectedLineIndex = itemValues_Box.GetLineFromCharIndex(itemValues_Box.SelectionStart);

                if (selectedLineIndex >= 0)
                {
                    string lastLine = lines[selectedLineIndex];

                    if (string.IsNullOrEmpty(lastLine))
                        return;

                    // Find the last slash and get everything before it (including the slash)
                    int lastSlashIndex = lastLine.LastIndexOf('/');
                    var linesList = itemValues_Box.Lines.ToList();
                    if (lastSlashIndex > -1)
                    {
                        string partial = lastLine.Substring(0, lastSlashIndex + 1);
                        if (selectedLineIndex < linesList.Count)
                        {
                            linesList.Insert(selectedLineIndex + 1, partial);
                        }
                        itemValues_Box.Lines = linesList.ToArray();
                        int newLineCharIndex = itemValues_Box.GetFirstCharIndexFromLine(selectedLineIndex + 1);
                        int lineLength = itemValues_Box.Lines[selectedLineIndex + 1].Length;
                        itemValues_Box.SelectionStart = newLineCharIndex + lineLength;
                        itemValues_Box.SelectionLength = 0;
                    }
                }
            }
        }
        /// <summary>
        /// Finds keywords in the text box lines and applies the correct functions to them
        /// </summary>
        private void ProcessTextBoxLines()
        {
            var lines = itemValues_Box.Lines;
            var result = new List<string>();
            var commandProcessed = false;
            foreach (var line in lines)
            {
                var trimmed = line.Trim();


                var index = trimmed.IndexOf('>');
                if (index > 0)
                {
                    commandProcessed = true;
                    var valuePart = trimmed.Substring(0, index).Trim();
                    var numberPart = trimmed.Substring(index + 1).Trim();

                    if (int.TryParse(numberPart, out int count))
                    {
                        for (int i = 0; i < count; i++)
                        {
                            result.Add(valuePart);
                        }
                    }
                    else
                    {
                        result.Add(trimmed);
                    }

                }
                else
                {
                    result.Add(trimmed);
                }
            }
            itemValues_Box.Lines = result.ToArray();
            if (commandProcessed)
                itemValues_Box.SelectionStart = itemValues_Box.Text.Length;
        }

        private void ItemValues_Box_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.D1)
            {
                var lines = GetNonEmptyLines();
                if (lines.Count > 0)
                {
                    string lastLine = lines[^1];

                    int lastSlashIndex = lastLine.LastIndexOf('/');
                    if (lastSlashIndex > -1)
                    {
                        string partial = lastLine.Substring(0, lastSlashIndex + 1);
                        itemValues_Box.AppendText(Environment.NewLine + partial);
                    }
                }
            }
        }

        private List<string> GetNonEmptyLines()
        {
            var NonEmptyLines = new List<string>();
            foreach (var line in itemValues_Box.Lines)
            {
                if (!string.IsNullOrEmpty(line))
                {
                    NonEmptyLines.Add(line);
                }
            }
            return NonEmptyLines;
        }

        private void onClose(object sender, EventArgs e)
        {
            previousText = itemValues_Box.Text;
        }
        private void onLoad(object sender, EventArgs e)
        {
            title_Label.Text = _title;
            description_Label.Text = _description;
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl.GetType() != typeof(Button) && ctrl.GetType() != typeof(TextBox))
                {
                    ctrl.MouseDown += new MouseEventHandler(ItemDumpGUI_MouseDown);
                    ctrl.MouseMove += new MouseEventHandler(ItemDumpGUI_MouseMove);
                }
                if (ctrl.GetType() == typeof(Panel))
                {
                    foreach (Control ctrlInCtrl in ctrl.Controls)
                    {
                        if (ctrlInCtrl.GetType() != typeof(Button) && ctrlInCtrl.GetType() != typeof(TextBox))
                        {
                            ctrlInCtrl.MouseDown += new MouseEventHandler(ItemDumpGUI_MouseDown);
                            ctrlInCtrl.MouseMove += new MouseEventHandler(ItemDumpGUI_MouseMove);
                        }
                    }

                }
            }
            if (previousText != null)
            {
                itemValues_Box.Text = previousText;
            }
        }


        private void labelTextChanged(object sender, EventArgs e)
        {
            centerLabels();
        }
        private void centerLabels()
        {
            title_Label.Location = new Point(this.Width / 2, title_Label.Location.Y);
            description_Label.Location = new Point(this.Width / 2, description_Label.Location.Y);

        }

        private void ItemDumpGUI_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                // Capture the mouse position when the left button is pressed
                mouseDownLocation = e.Location;
            }
        }

        private int getSelectedLine()
        {
            var currentLine = itemValues_Box.GetLineFromCharIndex(itemValues_Box.SelectionStart);
            return currentLine;
        }

        private void textBoxSelectionChangedClick(object sender, EventArgs e)
        {
            selectedLn_Label.Text = $"Selected Line: {getSelectedLine() + 1}";
        }

        private void textBoxSelectionChangedKeyPress(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down)
            {
                selectedLn_Label.Text = $"Selected Line: {getSelectedLine() + 1}";
            }
        }



        private void ItemDumpGUI_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                // Adjust the form's position based on the mouse movement
                var deltaX = e.X - mouseDownLocation.X;
                var deltaY = e.Y - mouseDownLocation.Y;

                this.Location = new Point(
                    this.Location.X + deltaX,
                    this.Location.Y + deltaY
                );
            }
        }

        private void close_Btn_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
        }

        private void textBoxChanged(object sender, EventArgs e)
        {
            var count = 0;
            _lines = 0;
            var textBox = sender as TextBox;
            string[]? lines = textBox?.Lines;
            List<String> cleanLines = lines.Where(s => !string.IsNullOrEmpty(s)).ToList();
            foreach (string line in cleanLines)
            {
                count++;
                _lines++;
            }
            this.lines_label.Text = $"Lines: {count}";
            this.selectedLn_Label.Text = $"Selected Line: {getSelectedLine() + 1}";

        }

        private List<String> itemSeparation()
        {
            string[] lines = this.itemValues_Box.Lines;
            List<String> cleanLines = lines.Where(s => !string.IsNullOrEmpty(s)).ToList();
            return cleanLines;
        }

        private List<int> createListFromCount<T>(List<T> list)
        {
            var count = list.Count + 1;
            List<int> newList = new List<int>();
            for (int i = 1; i < count; i++)
            {
                newList.Add(i);
            }
            return newList;
        }

        private void sendToCtn_btn_Click(object sender, EventArgs e)
        {
            ColorConfig? currentPreset = ColorPreset.Instance?.SelectedPreset;
            if (currentPreset != null)
            {
                Form selectCtnForm = new Form();
                selectCtnForm.StartPosition = FormStartPosition.CenterParent;
                selectCtnForm.BackColor = ActiveForm.BackColor;
                selectCtnForm.Size = new Size(250, 100);
                selectCtnForm.FormBorderStyle = FormBorderStyle.None;
                selectCtnForm.Name = "Pick a Container";
                selectCtnForm.TopMost = true;

                Label title = new Label();
                title.Name = "title_Lbl";
                title.BackColor = Color.Transparent;
                title.ForeColor = ActiveForm.Controls.Find("title_Label", true).FirstOrDefault().ForeColor;
                title.Text = "Choose the Container:";
                title.Dock = DockStyle.Top;
                title.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                title.AutoSize = false;
                title.TextAlign = ContentAlignment.MiddleCenter;

                ComboBox ctnComboBox = new ComboBox();
                ctnComboBox.Name = "container_ComboBox";
                ctnComboBox.Size = new Size(115, 20);
                ctnComboBox.Location = new Point((int)Math.Round(selectCtnForm.Size.Width * 0.2), (int)Math.Round(selectCtnForm.Size.Height * 0.3));
                ctnComboBox.FlatStyle = FlatStyle.Flat;
                BindingSource ctnBs = new BindingSource();
                ctnBs.DataSource = SelectedContainer.AllContainers;
                ctnComboBox.DataSource = ctnBs;

                ComboBox releaseComboBox = new ComboBox();
                releaseComboBox.Name = "release_ComboBox";
                releaseComboBox.Size = new Size(49, 23);
                releaseComboBox.Location = new Point(ctnComboBox.Location.X, (int)Math.Round(ctnComboBox.Location.Y * 2.2));
                releaseComboBox.FlatStyle = FlatStyle.Flat;

                Button cancelBtn = new Button();
                cancelBtn.Text = "Cancel";
                cancelBtn.Name = "cancel_Btn";
                cancelBtn.AutoSize = true;
                cancelBtn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                cancelBtn.BackColor = ActiveForm.Controls.Find("sendToCtn_btn", true).FirstOrDefault().BackColor;
                cancelBtn.FlatStyle = FlatStyle.Flat;
                cancelBtn.FlatAppearance.BorderColor = (ActiveForm.Controls.Find("sendToCtn_btn", true).FirstOrDefault() as Button).FlatAppearance.BorderColor;
                cancelBtn.ForeColor = ActiveForm.Controls.Find("sendToCtn_btn", true).FirstOrDefault().ForeColor;
                cancelBtn.FlatAppearance.MouseOverBackColor = Color.IndianRed;
                cancelBtn.Location = new Point(selectCtnForm.Location.X + (int)Math.Round(selectCtnForm.Size.Width * 0.5), selectCtnForm.Height - cancelBtn.Height);

                Button okBtn = new Button();
                okBtn.Text = "Ok";
                okBtn.Name = "ok_Btn";
                okBtn.AutoSize = true;
                okBtn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                okBtn.BackColor = ActiveForm.Controls.Find("sendToCtn_btn", true).FirstOrDefault().BackColor;
                okBtn.FlatStyle = FlatStyle.Flat;
                okBtn.FlatAppearance.BorderColor = (ActiveForm.Controls.Find("sendToCtn_btn", true).FirstOrDefault() as Button).FlatAppearance.BorderColor;
                okBtn.ForeColor = ActiveForm.Controls.Find("sendToCtn_btn", true).FirstOrDefault().ForeColor;
                okBtn.FlatAppearance.MouseOverBackColor = Color.DarkOliveGreen;
                okBtn.Location = new Point((int)Math.Round(cancelBtn.Location.X * 1.5), cancelBtn.Location.Y);

                selectCtnForm.Controls.Add(ctnComboBox);
                selectCtnForm.Controls.Add(releaseComboBox);
                selectCtnForm.Controls.Add(title);
                selectCtnForm.Controls.Add(cancelBtn);
                selectCtnForm.Controls.Add(okBtn);
                selectCtnForm.AcceptButton = okBtn;
                selectCtnForm.CancelButton = cancelBtn;

                selectCtnForm.Load += SelectCtnForm_Load;
                selectCtnForm.Invalidated += SelectCtnForm_Invalidated;
                selectCtnForm.FormClosed += SelectCtnForm_FormClosed;
                ctnComboBox.SelectionChangeCommitted += CtnComboBox_SelectionChangeCommitted;
                releaseComboBox.SelectionChangeCommitted += ReleaseComboBox_SelectionChangeCommitted;
                okBtn.Click += OkBtn_Click;
                cancelBtn.Click += CancelBtn_Click;
                SelectedContainer.StaticPropertyChanged += Container_StaticPropertyChanged;


                sendToCtnForm = selectCtnForm;
                DialogResult dr = selectCtnForm.ShowDialog();

                if (dr == DialogResult.OK)
                {
                    EnsureFolderExists();
                    var configs = new ConcurrentDictionary<int, string>();
                    var Configs = itemSeparation();
                    var Lines = createListFromCount(Configs);

                    var selectedContainer = SelectedContainer.Container;
                    var selectedRelease = selectedContainer?.GetSpecifiedRelease(SelectedContainer.SelectedRelease);

                    if (selectedRelease?.GetItemsWithConfigurations().Count > 0)
                    {
                        Form overrideForm = new Form();
                        overrideForm.StartPosition = FormStartPosition.CenterParent;
                        overrideForm.BackColor = ActiveForm.BackColor;
                        overrideForm.Size = new Size(292, 138);
                        overrideForm.FormBorderStyle = FormBorderStyle.None;
                        overrideForm.Name = "Warning";
                        overrideForm.TopMost = true;

                        Label overrideTitle = new Label();
                        overrideTitle.Name = "title_Lbl";
                        overrideTitle.BackColor = Color.Transparent;
                        overrideTitle.ForeColor = ActiveForm.Controls.Find("title_Label", true).FirstOrDefault().ForeColor;
                        overrideTitle.Text = "Warning";
                        overrideTitle.Dock = DockStyle.Top;
                        overrideTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                        overrideTitle.AutoSize = false;
                        overrideTitle.TextAlign = ContentAlignment.MiddleCenter;

                        Label overrideDescription = new Label();
                        overrideDescription.Name = "description_lbl";
                        overrideDescription.BackColor = Color.Transparent;
                        overrideDescription.ForeColor = ActiveForm.Controls.Find("title_Label", true).FirstOrDefault().ForeColor;
                        overrideDescription.Size = new Size(292, 50);
                        overrideDescription.Text = "This container already has items." +
                            "Would you like to add to them or override them?";
                        overrideDescription.Location = new Point(overrideTitle.Location.X + 20, overrideTitle.Location.Y + 20);
                        overrideDescription.Dock = DockStyle.Top;
                        overrideDescription.Font = new Font("Segoe UI", 8, FontStyle.Bold);
                        overrideDescription.TextAlign = ContentAlignment.MiddleLeft;
                        overrideTitle.AutoSize = false;

                        Button overrideCancel = new Button();
                        overrideCancel.Text = "Override";
                        overrideCancel.Name = "override_Btn";
                        overrideCancel.AutoSize = true;
                        overrideCancel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                        overrideCancel.BackColor = ActiveForm.Controls.Find("sendToCtn_btn", true).FirstOrDefault().BackColor;
                        overrideCancel.FlatStyle = FlatStyle.Flat;
                        overrideCancel.FlatAppearance.BorderColor = (ActiveForm.Controls.Find("sendToCtn_btn", true).FirstOrDefault() as Button).FlatAppearance.BorderColor;
                        overrideCancel.ForeColor = ActiveForm.Controls.Find("title_Label", true).FirstOrDefault().ForeColor;
                        overrideCancel.FlatAppearance.MouseOverBackColor = Color.IndianRed;
                        overrideCancel.Location = new Point(195, 103);

                        Button overrideOk = new Button();
                        overrideOk.Text = "Add";
                        overrideOk.Name = "add_Btn";
                        overrideOk.AutoSize = true;
                        overrideOk.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                        overrideOk.BackColor = ActiveForm.Controls.Find("sendToCtn_btn", true).FirstOrDefault().BackColor;
                        overrideOk.FlatStyle = FlatStyle.Flat;
                        overrideOk.FlatAppearance.BorderColor = (ActiveForm.Controls.Find("sendToCtn_btn", true).FirstOrDefault() as Button).FlatAppearance.BorderColor;
                        overrideOk.ForeColor = ActiveForm.Controls.Find("title_Label", true).FirstOrDefault().ForeColor;
                        overrideOk.FlatAppearance.MouseOverBackColor = Color.DarkOliveGreen;
                        overrideOk.Location = new Point(25, 103);

                        Button closeBtn = new Button();
                        closeBtn.Text = "X";
                        closeBtn.Name = "close_Btn";
                        closeBtn.Size = new Size(22, 23);
                        closeBtn.Location = new Point(overrideForm.Size.Width - closeBtn.Size.Width, 0);
                        closeBtn.FlatStyle = FlatStyle.Flat;
                        closeBtn.FlatAppearance.BorderSize = 0;
                        closeBtn.ForeColor = Color.WhiteSmoke;
                        closeBtn.BackColor = Color.FromArgb(184, 44, 95);


                        overrideForm.Controls.Add(overrideDescription);
                        overrideForm.Controls.Add(overrideTitle);
                        overrideForm.Controls.Add(overrideCancel);
                        overrideForm.Controls.Add(overrideOk);
                        overrideForm.Controls.Add(closeBtn);
                        closeBtn.BringToFront();

                        closeBtn.Click += CloseBtn_Click;

                        overrideOk.Click += Override_AddClick;
                        overrideCancel.Click += Override_OverrideClick;


                        overrideForm.ShowDialog();
                    }
                    else
                    {

                        for (int i = 0; i < Lines.Count; i++)
                        {
                            var line = i < Lines.Count ? Lines[i] : -999;
                            var config = i < Configs.Count ? Configs[i] : string.Empty;

                            configs.AddOrUpdate(line, config, (key, oldValue) => oldValue = config);
                        }
                        SelectedContainer.Container?.GetSpecifiedRelease(SelectedContainer.SelectedRelease).AttachConfiguration(configs, Configuration.Origin.User);
                    }
                }
            }

        }

        private void Override_OverrideClick(object? sender, EventArgs e)
        {
            Button? senderAsBtn = sender as Button;

            var selectedContainer = SelectedContainer.Container;
            var selectedRelease = selectedContainer?.GetSpecifiedRelease(SelectedContainer.SelectedRelease);


            EnsureFolderExists();
            selectedRelease?.ClearAllItems();
            var configs = new ConcurrentDictionary<int, string>();
            var Configs = itemSeparation();
            var Lines = createListFromCount(Configs);

            for (int i = 0; i < Lines.Count; i++)
            {
                var line = i < Lines.Count ? Lines[i] : -999;
                var config = i < Configs.Count ? Configs[i] : string.Empty;

                configs.AddOrUpdate(line, config, (key, oldValue) => oldValue = config);
            }

            SelectedContainer.Container?.GetSpecifiedRelease(SelectedContainer.SelectedRelease).AttachConfiguration(configs, Configuration.Origin.User);
            if (senderAsBtn != null && senderAsBtn.FindForm() != null)
            {
                senderAsBtn.FindForm()!.DialogResult = DialogResult.OK;
                senderAsBtn.FindForm()!.Close();
            }
        }

        private void Override_AddClick(object? sender, EventArgs e)
        {
            Button? senderAsBtn = sender as Button;

            var selectedContainer = SelectedContainer.Container;
            var selectedRelease = selectedContainer?.GetSpecifiedRelease(SelectedContainer.SelectedRelease);

            if (selectedRelease == null)
            {
                MessageBox.Show("No release selected", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            EnsureFolderExists();
            var configs = new ConcurrentDictionary<int, string>();
            var Configs = itemSeparation();
            var Lines = createListFromCount(Configs);

            var LastExistingLine = selectedRelease.ObservableItems.Select(l => l.Line).ToList().Max();
            for (int i = 0; i < Lines.Count; i++)
            {
                var line = i < Lines.Count ? Lines[i] + LastExistingLine : -999;
                var config = i < Configs.Count ? Configs[i] : string.Empty;

                configs.TryAdd(line, config);
            }

            SelectedContainer.Container?.GetSpecifiedRelease(SelectedContainer.SelectedRelease).AttachConfiguration(configs, Configuration.Origin.User);
            senderAsBtn.FindForm().DialogResult = DialogResult.OK;
            senderAsBtn.FindForm().Close();
        }

        private void CloseBtn_Click(object? sender, EventArgs e)
        {
            Button? senderAsBtn = sender as Button;
            if (senderAsBtn != null)
            {
                senderAsBtn.FindForm().DialogResult = DialogResult.Cancel;
                senderAsBtn.FindForm().Close();
            }
        }

        private void ReleaseComboBox_SelectionChangeCommitted(object? sender, EventArgs e)
        {
            SelectedContainer.SelectRelease((sender as ComboBox).SelectedItem);
        }

        private void CancelBtn_Click(object? sender, EventArgs e)
        {
            var form = (sender as Button).FindForm();
            form.DialogResult = DialogResult.Cancel;
            form.Close();
        }

        private void CtnComboBox_SelectionChangeCommitted(object? sender, EventArgs e)
        {
            SelectedContainer.SelectContainer((classes.Container)(sender as ComboBox).SelectedItem);
            UpdateSelectedRelease(sendToCtnForm.Controls.Find("release_ComboBox", true).FirstOrDefault() as ComboBox);

        }

        private void SelectCtnForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            sendToCtnForm.Close();
            sendToCtnForm.Dispose();
            sendToCtnForm = null;
        }

        private void SelectCtnForm_Invalidated(object? sender, InvalidateEventArgs e)
        {
            var CurrentContainer = SelectedContainer.Container;
            var CurrentRelease = SelectedContainer.SelectedRelease;
            Form thisForm = (sender as Form);
            if (CurrentContainer != null)
            {
                UpdateSelectedCtn(thisForm.Controls.Find("container_ComboBox", true).FirstOrDefault() as ComboBox);
                if (CurrentRelease != null)
                {

                    UpdateSelectedRelease(thisForm.Controls.Find("release_ComboBox", true).FirstOrDefault() as ComboBox);
                }
            }
        }

        private void Container_StaticPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            var CurrentContainer = SelectedContainer.Container;
            var CurrentRelease = SelectedContainer.SelectedRelease;
            Form? thisForm = sendToCtnForm;
            if (CurrentContainer != null && thisForm != null)
            {
                if (e.PropertyName == "Container")
                {
                    UpdateSelectedCtn(thisForm.Controls.Find("container_ComboBox", true).FirstOrDefault() as ComboBox);
                    UpdateSelectedRelease(thisForm.Controls.Find("release_ComboBox", true).FirstOrDefault() as ComboBox);
                }
            }
        }

        private void SelectCtnForm_Load(object? sender, EventArgs e)
        {
            (sender as Form).Invalidate();
        }

        private static void UpdateSelectedCtn(ComboBox cbBox)
        {
            cbBox.SelectedItem = SelectedContainer.Container;
            cbBox.SelectedIndex = cbBox.Items.IndexOf(cbBox.SelectedItem);
        }

        private static void UpdateSelectedRelease(ComboBox cbBox)
        {
            var bs = new BindingSource();
            bs.DataSource = SelectedContainer.Container?.GetReleases();
            cbBox = sendToCtnForm.Controls.Find("release_ComboBox", true).FirstOrDefault() as ComboBox;
            cbBox.DataSource = bs;
            cbBox.SelectedItem = SelectedContainer.SelectedRelease;
            cbBox.SelectedIndex = cbBox.Items.IndexOf(cbBox.SelectedItem);
        }
        private void OkBtn_Click(object? sender, EventArgs e)
        {
            Form thisForm = (sender as Control).FindForm();
            // ComboBox ctnCbBox = thisForm.Controls.Find("container_ComboBox", true).FirstOrDefault() as ComboBox;
            var CurrentContainer = SelectedContainer.Container;
            var CurrentRelease = SelectedContainer.SelectedRelease;
            if (CurrentContainer != null && CurrentRelease != null)
            {
                if (SelectedContainer.ValidateSelectedContainerAndRelease() != 0)
                {
                    MessageBox.Show($"Container: {CurrentContainer} Release: {CurrentRelease} don't match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    thisForm.DialogResult = DialogResult.OK;
                    thisForm.Close();
                    thisForm.Dispose();
                }
            }
        }
    }
}
