namespace ArcherTools_0._0._1.forms.user_controls
{
    partial class MovingContentsModule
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

        private void InitializeTitleSubtitle(string? title, string? subtitle)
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            subt_Label = new Label();
            title_Lbl = new Label();
            bottomButtons_Panel = new Panel();
            return_Btn = new Button();
            runMethod_btn = new Button();
            sidePanel_Settings = new Panel();
            importIcon_picbox = new PictureBox();
            excelImportPictureBox = new PictureBox();
            settingsTitleLabel = new Label();
            ContentsDataGridView = new DataGridView();
            PalletIsDestination_CheckBox = new CheckBox();
            LocationOverride_TxtBox = new TextBox();
            label1 = new Label();
            bottomButtons_Panel.SuspendLayout();
            sidePanel_Settings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)importIcon_picbox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)excelImportPictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ContentsDataGridView).BeginInit();
            SuspendLayout();
            // 
            // subt_Label
            // 
            subt_Label.Dock = DockStyle.Top;
            subt_Label.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            subt_Label.ForeColor = Color.Lavender;
            subt_Label.Location = new Point(0, 35);
            subt_Label.Name = "subt_Label";
            subt_Label.Size = new Size(725, 26);
            subt_Label.TabIndex = 41;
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
            title_Lbl.Size = new Size(725, 35);
            title_Lbl.TabIndex = 40;
            title_Lbl.Text = "Title";
            title_Lbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // bottomButtons_Panel
            // 
            bottomButtons_Panel.Controls.Add(return_Btn);
            bottomButtons_Panel.Controls.Add(runMethod_btn);
            bottomButtons_Panel.Dock = DockStyle.Bottom;
            bottomButtons_Panel.Location = new Point(0, 446);
            bottomButtons_Panel.Name = "bottomButtons_Panel";
            bottomButtons_Panel.Size = new Size(725, 97);
            bottomButtons_Panel.TabIndex = 42;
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
            return_Btn.Location = new Point(69, 38);
            return_Btn.Margin = new Padding(25, 3, 25, 3);
            return_Btn.Name = "return_Btn";
            return_Btn.Size = new Size(70, 27);
            return_Btn.TabIndex = 44;
            return_Btn.Text = "<- Return";
            return_Btn.UseVisualStyleBackColor = false;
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
            runMethod_btn.Location = new Point(323, 38);
            runMethod_btn.Margin = new Padding(25, 3, 25, 3);
            runMethod_btn.Name = "runMethod_btn";
            runMethod_btn.Size = new Size(49, 32);
            runMethod_btn.TabIndex = 44;
            runMethod_btn.Text = "Run";
            runMethod_btn.UseVisualStyleBackColor = false;
            runMethod_btn.Click += runMethod_btn_Click;
            // 
            // sidePanel_Settings
            // 
            sidePanel_Settings.Controls.Add(label1);
            sidePanel_Settings.Controls.Add(LocationOverride_TxtBox);
            sidePanel_Settings.Controls.Add(PalletIsDestination_CheckBox);
            sidePanel_Settings.Controls.Add(importIcon_picbox);
            sidePanel_Settings.Controls.Add(excelImportPictureBox);
            sidePanel_Settings.Controls.Add(settingsTitleLabel);
            sidePanel_Settings.Dock = DockStyle.Right;
            sidePanel_Settings.Location = new Point(586, 61);
            sidePanel_Settings.Name = "sidePanel_Settings";
            sidePanel_Settings.Size = new Size(139, 385);
            sidePanel_Settings.TabIndex = 43;
            // 
            // importIcon_picbox
            // 
            importIcon_picbox.BackColor = Color.Transparent;
            importIcon_picbox.BackgroundImageLayout = ImageLayout.None;
            importIcon_picbox.Enabled = false;
            importIcon_picbox.Image = Properties.Resources.import;
            importIcon_picbox.Location = new Point(10, 362);
            importIcon_picbox.Name = "importIcon_picbox";
            importIcon_picbox.Size = new Size(14, 14);
            importIcon_picbox.SizeMode = PictureBoxSizeMode.StretchImage;
            importIcon_picbox.TabIndex = 46;
            importIcon_picbox.TabStop = false;
            // 
            // excelImportPictureBox
            // 
            excelImportPictureBox.BackColor = Color.Transparent;
            excelImportPictureBox.BackgroundImageLayout = ImageLayout.None;
            excelImportPictureBox.Cursor = Cursors.Hand;
            excelImportPictureBox.Image = Properties.Resources.excel;
            excelImportPictureBox.Location = new Point(0, 365);
            excelImportPictureBox.Name = "excelImportPictureBox";
            excelImportPictureBox.Size = new Size(20, 20);
            excelImportPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            excelImportPictureBox.TabIndex = 47;
            excelImportPictureBox.TabStop = false;
            excelImportPictureBox.Click += excelImportPictureBox_Click;
            // 
            // settingsTitleLabel
            // 
            settingsTitleLabel.Dock = DockStyle.Top;
            settingsTitleLabel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            settingsTitleLabel.ForeColor = Color.Lavender;
            settingsTitleLabel.Location = new Point(0, 0);
            settingsTitleLabel.Name = "settingsTitleLabel";
            settingsTitleLabel.Size = new Size(139, 21);
            settingsTitleLabel.TabIndex = 45;
            settingsTitleLabel.Text = "Settings";
            settingsTitleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ContentsDataGridView
            // 
            ContentsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            ContentsDataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            ContentsDataGridView.BackgroundColor = Color.FromArgb(40, 40, 45);
            ContentsDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(40, 40, 45);
            dataGridViewCellStyle4.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = Color.LightGray;
            dataGridViewCellStyle4.SelectionBackColor = Color.IndianRed;
            dataGridViewCellStyle4.SelectionForeColor = Color.Gold;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            ContentsDataGridView.DefaultCellStyle = dataGridViewCellStyle4;
            ContentsDataGridView.Dock = DockStyle.Bottom;
            ContentsDataGridView.Location = new Point(0, 64);
            ContentsDataGridView.Name = "ContentsDataGridView";
            ContentsDataGridView.Size = new Size(586, 382);
            ContentsDataGridView.TabIndex = 44;
            // 
            // PalletIsDestination_CheckBox
            // 
            PalletIsDestination_CheckBox.AutoEllipsis = true;
            PalletIsDestination_CheckBox.BackColor = Color.Transparent;
            PalletIsDestination_CheckBox.FlatStyle = FlatStyle.Flat;
            PalletIsDestination_CheckBox.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PalletIsDestination_CheckBox.Location = new Point(3, 85);
            PalletIsDestination_CheckBox.Name = "PalletIsDestination_CheckBox";
            PalletIsDestination_CheckBox.Size = new Size(129, 31);
            PalletIsDestination_CheckBox.TabIndex = 48;
            PalletIsDestination_CheckBox.Text = "Pallet column is destination";
            PalletIsDestination_CheckBox.UseVisualStyleBackColor = false;
            // 
            // LocationOverride_TxtBox
            // 
            LocationOverride_TxtBox.BackColor = Color.FromArgb(40, 40, 45);
            LocationOverride_TxtBox.BorderStyle = BorderStyle.FixedSingle;
            LocationOverride_TxtBox.CharacterCasing = CharacterCasing.Upper;
            LocationOverride_TxtBox.ForeColor = Color.LightGray;
            LocationOverride_TxtBox.Location = new Point(2, 56);
            LocationOverride_TxtBox.Name = "LocationOverride_TxtBox";
            LocationOverride_TxtBox.PlaceholderText = "Location";
            LocationOverride_TxtBox.Size = new Size(100, 23);
            LocationOverride_TxtBox.TabIndex = 49;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 38);
            label1.Name = "label1";
            label1.Size = new Size(104, 15);
            label1.TabIndex = 50;
            label1.Text = "Override Location:";
            // 
            // MovingContentsModule
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(36, 42, 54);
            Controls.Add(ContentsDataGridView);
            Controls.Add(sidePanel_Settings);
            Controls.Add(bottomButtons_Panel);
            Controls.Add(subt_Label);
            Controls.Add(title_Lbl);
            ForeColor = Color.LightGray;
            Name = "MovingContentsModule";
            Size = new Size(725, 543);
            bottomButtons_Panel.ResumeLayout(false);
            bottomButtons_Panel.PerformLayout();
            sidePanel_Settings.ResumeLayout(false);
            sidePanel_Settings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)importIcon_picbox).EndInit();
            ((System.ComponentModel.ISupportInitialize)excelImportPictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)ContentsDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label subt_Label;
        private Label title_Lbl;
        private Panel bottomButtons_Panel;
        private Button runMethod_btn;
        private Button return_Btn;
        private Panel sidePanel_Settings;
        private DataGridView ContentsDataGridView;
        private Label settingsTitleLabel;
        private PictureBox importIcon_picbox;
        private PictureBox excelImportPictureBox;
        private Label label1;
        private TextBox LocationOverride_TxtBox;
        private CheckBox PalletIsDestination_CheckBox;
    }
}
