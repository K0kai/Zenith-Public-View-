namespace ArcherTools_0._0._1.forms.user_controls
{
    partial class RemoveFromLocationModule
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        private void InitializeTitleAndSubtitle(string title, string subtitle)
        {
            title_Lbl.Text = title;
            subt_Label.Text = subtitle;
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            subt_Label = new Label();
            title_Lbl = new Label();
            ContentsDataGridView = new DataGridView();
            sidePanel_Settings = new Panel();
            label1 = new Label();
            SwitchCtrlView_Btn = new Button();
            settingsTitleLabel = new Label();
            importIcon_picbox = new PictureBox();
            excelImportPictureBox = new PictureBox();
            bottomButtons_Panel = new Panel();
            ItemCount_Label = new Label();
            return_Btn = new Button();
            runMethod_btn = new Button();
            panel1 = new Panel();
            GeneralParamsView_Panel = new FlowLayoutPanel();
            GeneralParamsOwner_Lbl = new Label();
            GeneralParamsOwner_TxtBox = new TextBox();
            GeneralParamsLocation_Lbl = new Label();
            GeneralParamsLocation_TxtBox = new TextBox();
            ((System.ComponentModel.ISupportInitialize)ContentsDataGridView).BeginInit();
            sidePanel_Settings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)importIcon_picbox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)excelImportPictureBox).BeginInit();
            bottomButtons_Panel.SuspendLayout();
            panel1.SuspendLayout();
            GeneralParamsView_Panel.SuspendLayout();
            SuspendLayout();
            // 
            // subt_Label
            // 
            subt_Label.Dock = DockStyle.Bottom;
            subt_Label.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            subt_Label.ForeColor = Color.Lavender;
            subt_Label.Location = new Point(0, 32);
            subt_Label.Name = "subt_Label";
            subt_Label.Size = new Size(704, 26);
            subt_Label.TabIndex = 54;
            subt_Label.Text = "Subtitle";
            subt_Label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // title_Lbl
            // 
            title_Lbl.Dock = DockStyle.Top;
            title_Lbl.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            title_Lbl.ForeColor = Color.Lavender;
            title_Lbl.Location = new Point(0, 0);
            title_Lbl.Name = "title_Lbl";
            title_Lbl.Size = new Size(704, 21);
            title_Lbl.TabIndex = 53;
            title_Lbl.Text = "Title";
            title_Lbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ContentsDataGridView
            // 
            ContentsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            ContentsDataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            ContentsDataGridView.BackgroundColor = Color.FromArgb(40, 40, 45);
            ContentsDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(40, 40, 45);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.LightGray;
            dataGridViewCellStyle1.SelectionBackColor = Color.IndianRed;
            dataGridViewCellStyle1.SelectionForeColor = Color.Gold;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            ContentsDataGridView.DefaultCellStyle = dataGridViewCellStyle1;
            ContentsDataGridView.Dock = DockStyle.Bottom;
            ContentsDataGridView.Location = new Point(0, 64);
            ContentsDataGridView.Name = "ContentsDataGridView";
            ContentsDataGridView.Size = new Size(704, 338);
            ContentsDataGridView.TabIndex = 55;
            // 
            // sidePanel_Settings
            // 
            sidePanel_Settings.Controls.Add(label1);
            sidePanel_Settings.Controls.Add(SwitchCtrlView_Btn);
            sidePanel_Settings.Controls.Add(settingsTitleLabel);
            sidePanel_Settings.Dock = DockStyle.Right;
            sidePanel_Settings.Location = new Point(704, 0);
            sidePanel_Settings.Name = "sidePanel_Settings";
            sidePanel_Settings.Size = new Size(161, 402);
            sidePanel_Settings.TabIndex = 52;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(62, 82);
            label1.Name = "label1";
            label1.Size = new Size(41, 21);
            label1.TabIndex = 48;
            label1.Text = "TBD";
            // 
            // SwitchCtrlView_Btn
            // 
            SwitchCtrlView_Btn.AutoSize = true;
            SwitchCtrlView_Btn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            SwitchCtrlView_Btn.BackColor = Color.FromArgb(47, 56, 74);
            SwitchCtrlView_Btn.BackgroundImageLayout = ImageLayout.None;
            SwitchCtrlView_Btn.Cursor = Cursors.Hand;
            SwitchCtrlView_Btn.FlatAppearance.BorderColor = Color.FromArgb(150, 54, 54);
            SwitchCtrlView_Btn.FlatAppearance.MouseOverBackColor = SystemColors.ControlDark;
            SwitchCtrlView_Btn.FlatStyle = FlatStyle.Flat;
            SwitchCtrlView_Btn.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            SwitchCtrlView_Btn.ForeColor = Color.LightGray;
            SwitchCtrlView_Btn.Location = new Point(42, 371);
            SwitchCtrlView_Btn.Margin = new Padding(25, 3, 25, 3);
            SwitchCtrlView_Btn.Name = "SwitchCtrlView_Btn";
            SwitchCtrlView_Btn.Size = new Size(81, 25);
            SwitchCtrlView_Btn.TabIndex = 48;
            SwitchCtrlView_Btn.Text = "Switch View";
            SwitchCtrlView_Btn.UseVisualStyleBackColor = false;
            // 
            // settingsTitleLabel
            // 
            settingsTitleLabel.Dock = DockStyle.Top;
            settingsTitleLabel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            settingsTitleLabel.ForeColor = Color.Lavender;
            settingsTitleLabel.Location = new Point(0, 0);
            settingsTitleLabel.Name = "settingsTitleLabel";
            settingsTitleLabel.Size = new Size(161, 21);
            settingsTitleLabel.TabIndex = 45;
            settingsTitleLabel.Text = "Settings";
            settingsTitleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // importIcon_picbox
            // 
            importIcon_picbox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            importIcon_picbox.BackColor = Color.Transparent;
            importIcon_picbox.BackgroundImageLayout = ImageLayout.None;
            importIcon_picbox.Enabled = false;
            importIcon_picbox.Image = Properties.Resources.import;
            importIcon_picbox.Location = new Point(690, 41);
            importIcon_picbox.Name = "importIcon_picbox";
            importIcon_picbox.Size = new Size(14, 14);
            importIcon_picbox.SizeMode = PictureBoxSizeMode.StretchImage;
            importIcon_picbox.TabIndex = 46;
            importIcon_picbox.TabStop = false;
            // 
            // excelImportPictureBox
            // 
            excelImportPictureBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            excelImportPictureBox.BackColor = Color.Transparent;
            excelImportPictureBox.BackgroundImageLayout = ImageLayout.None;
            excelImportPictureBox.Cursor = Cursors.Hand;
            excelImportPictureBox.Image = Properties.Resources.excel;
            excelImportPictureBox.Location = new Point(680, 44);
            excelImportPictureBox.Name = "excelImportPictureBox";
            excelImportPictureBox.Size = new Size(20, 20);
            excelImportPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            excelImportPictureBox.TabIndex = 47;
            excelImportPictureBox.TabStop = false;
            // 
            // bottomButtons_Panel
            // 
            bottomButtons_Panel.Controls.Add(ItemCount_Label);
            bottomButtons_Panel.Controls.Add(return_Btn);
            bottomButtons_Panel.Controls.Add(runMethod_btn);
            bottomButtons_Panel.Dock = DockStyle.Bottom;
            bottomButtons_Panel.Location = new Point(0, 402);
            bottomButtons_Panel.Name = "bottomButtons_Panel";
            bottomButtons_Panel.Size = new Size(865, 97);
            bottomButtons_Panel.TabIndex = 51;
            // 
            // ItemCount_Label
            // 
            ItemCount_Label.AutoSize = true;
            ItemCount_Label.Location = new Point(156, 1);
            ItemCount_Label.Name = "ItemCount_Label";
            ItemCount_Label.Size = new Size(69, 15);
            ItemCount_Label.TabIndex = 47;
            ItemCount_Label.Text = "Row Count:";
            // 
            // return_Btn
            // 
            return_Btn.AutoSize = true;
            return_Btn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            return_Btn.BackColor = Color.FromArgb(47, 56, 74);
            return_Btn.BackgroundImageLayout = ImageLayout.None;
            return_Btn.Cursor = Cursors.Hand;
            return_Btn.FlatAppearance.BorderColor = Color.FromArgb(150, 54, 54);
            return_Btn.FlatAppearance.MouseOverBackColor = SystemColors.ControlDark;
            return_Btn.FlatStyle = FlatStyle.Flat;
            return_Btn.ForeColor = Color.LightGray;
            return_Btn.Location = new Point(0, 70);
            return_Btn.Margin = new Padding(25, 3, 25, 3);
            return_Btn.Name = "return_Btn";
            return_Btn.Size = new Size(70, 27);
            return_Btn.TabIndex = 44;
            return_Btn.Text = "<- Return";
            return_Btn.UseVisualStyleBackColor = false;
            return_Btn.Click += return_Btn_Click;
            // 
            // runMethod_btn
            // 
            runMethod_btn.AutoSize = true;
            runMethod_btn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            runMethod_btn.BackColor = Color.FromArgb(47, 56, 74);
            runMethod_btn.BackgroundImageLayout = ImageLayout.None;
            runMethod_btn.Cursor = Cursors.Hand;
            runMethod_btn.FlatAppearance.BorderColor = Color.FromArgb(150, 54, 54);
            runMethod_btn.FlatAppearance.MouseOverBackColor = SystemColors.ControlDark;
            runMethod_btn.FlatStyle = FlatStyle.Flat;
            runMethod_btn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            runMethod_btn.ForeColor = Color.LightGray;
            runMethod_btn.Location = new Point(326, 31);
            runMethod_btn.Margin = new Padding(25, 3, 25, 3);
            runMethod_btn.Name = "runMethod_btn";
            runMethod_btn.Size = new Size(49, 32);
            runMethod_btn.TabIndex = 44;
            runMethod_btn.Text = "Run";
            runMethod_btn.UseVisualStyleBackColor = false;
            runMethod_btn.Click += runMethod_btn_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(importIcon_picbox);
            panel1.Controls.Add(excelImportPictureBox);
            panel1.Controls.Add(subt_Label);
            panel1.Controls.Add(title_Lbl);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(704, 58);
            panel1.TabIndex = 56;
            // 
            // GeneralParamsView_Panel
            // 
            GeneralParamsView_Panel.Controls.Add(GeneralParamsOwner_Lbl);
            GeneralParamsView_Panel.Controls.Add(GeneralParamsOwner_TxtBox);
            GeneralParamsView_Panel.Controls.Add(GeneralParamsLocation_Lbl);
            GeneralParamsView_Panel.Controls.Add(GeneralParamsLocation_TxtBox);
            GeneralParamsView_Panel.FlowDirection = FlowDirection.TopDown;
            GeneralParamsView_Panel.Location = new Point(0, 64);
            GeneralParamsView_Panel.Name = "GeneralParamsView_Panel";
            GeneralParamsView_Panel.Padding = new Padding(5, 10, 5, 10);
            GeneralParamsView_Panel.Size = new Size(704, 338);
            GeneralParamsView_Panel.TabIndex = 57;
            // 
            // GeneralParamsOwner_Lbl
            // 
            GeneralParamsOwner_Lbl.AutoSize = true;
            GeneralParamsOwner_Lbl.Location = new Point(5, 20);
            GeneralParamsOwner_Lbl.Margin = new Padding(0, 10, 30, 10);
            GeneralParamsOwner_Lbl.Name = "GeneralParamsOwner_Lbl";
            GeneralParamsOwner_Lbl.Size = new Size(45, 15);
            GeneralParamsOwner_Lbl.TabIndex = 54;
            GeneralParamsOwner_Lbl.Text = "Owner:";
            // 
            // GeneralParamsOwner_TxtBox
            // 
            GeneralParamsOwner_TxtBox.BackColor = Color.FromArgb(40, 40, 45);
            GeneralParamsOwner_TxtBox.BorderStyle = BorderStyle.FixedSingle;
            GeneralParamsOwner_TxtBox.CharacterCasing = CharacterCasing.Upper;
            GeneralParamsOwner_TxtBox.ForeColor = Color.LightGray;
            GeneralParamsOwner_TxtBox.Location = new Point(5, 55);
            GeneralParamsOwner_TxtBox.Margin = new Padding(0, 10, 30, 10);
            GeneralParamsOwner_TxtBox.Name = "GeneralParamsOwner_TxtBox";
            GeneralParamsOwner_TxtBox.PlaceholderText = "Owner";
            GeneralParamsOwner_TxtBox.Size = new Size(100, 23);
            GeneralParamsOwner_TxtBox.TabIndex = 53;
            // 
            // GeneralParamsLocation_Lbl
            // 
            GeneralParamsLocation_Lbl.AutoSize = true;
            GeneralParamsLocation_Lbl.Location = new Point(5, 98);
            GeneralParamsLocation_Lbl.Margin = new Padding(0, 10, 30, 10);
            GeneralParamsLocation_Lbl.Name = "GeneralParamsLocation_Lbl";
            GeneralParamsLocation_Lbl.Size = new Size(56, 15);
            GeneralParamsLocation_Lbl.TabIndex = 56;
            GeneralParamsLocation_Lbl.Text = "Location:";
            // 
            // GeneralParamsLocation_TxtBox
            // 
            GeneralParamsLocation_TxtBox.BackColor = Color.FromArgb(40, 40, 45);
            GeneralParamsLocation_TxtBox.BorderStyle = BorderStyle.FixedSingle;
            GeneralParamsLocation_TxtBox.CharacterCasing = CharacterCasing.Upper;
            GeneralParamsLocation_TxtBox.ForeColor = Color.LightGray;
            GeneralParamsLocation_TxtBox.Location = new Point(5, 133);
            GeneralParamsLocation_TxtBox.Margin = new Padding(0, 10, 30, 10);
            GeneralParamsLocation_TxtBox.Name = "GeneralParamsLocation_TxtBox";
            GeneralParamsLocation_TxtBox.PlaceholderText = "Location";
            GeneralParamsLocation_TxtBox.Size = new Size(100, 23);
            GeneralParamsLocation_TxtBox.TabIndex = 55;
            // 
            // RemoveFromLocationModule
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(36, 42, 54);
            Controls.Add(GeneralParamsView_Panel);
            Controls.Add(panel1);
            Controls.Add(ContentsDataGridView);
            Controls.Add(sidePanel_Settings);
            Controls.Add(bottomButtons_Panel);
            ForeColor = Color.LightGray;
            Name = "RemoveFromLocationModule";
            Size = new Size(865, 499);
            ((System.ComponentModel.ISupportInitialize)ContentsDataGridView).EndInit();
            sidePanel_Settings.ResumeLayout(false);
            sidePanel_Settings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)importIcon_picbox).EndInit();
            ((System.ComponentModel.ISupportInitialize)excelImportPictureBox).EndInit();
            bottomButtons_Panel.ResumeLayout(false);
            bottomButtons_Panel.PerformLayout();
            panel1.ResumeLayout(false);
            GeneralParamsView_Panel.ResumeLayout(false);
            GeneralParamsView_Panel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label subt_Label;
        private Label title_Lbl;
        private DataGridView ContentsDataGridView;
        private Panel sidePanel_Settings;
        private PictureBox importIcon_picbox;
        private PictureBox excelImportPictureBox;
        private Label settingsTitleLabel;
        private Panel bottomButtons_Panel;
        private Label ItemCount_Label;
        private Button return_Btn;
        private Button runMethod_btn;
        private Button SwitchCtrlView_Btn;
        private Panel panel1;
        private Label label1;
        private FlowLayoutPanel GeneralParamsView_Panel;
        private Label GeneralParamsOwner_Lbl;
        private TextBox GeneralParamsOwner_TxtBox;
        private Label GeneralParamsLocation_Lbl;
        private TextBox GeneralParamsLocation_TxtBox;
    }
}
