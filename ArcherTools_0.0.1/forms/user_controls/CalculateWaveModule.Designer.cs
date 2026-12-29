
namespace ArcherTools_0._0._1.forms.user_controls
{
    partial class CalculateWaveModule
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

        #region Component Designer generated code

        private void InitializeTitleAndSubtitle(string title, string subtitle)
        {
            title_Lbl.Text = title;
            subt_Label.Text = subtitle;
        }

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            subt_Label = new Label();
            title_Lbl = new Label();
            sidePanel_Settings = new Panel();
            WaveNum_Lbl = new Label();
            WaveNum_TxtBox = new TextBox();
            allowAddPieces_CheckBox = new CheckBox();
            label1 = new Label();
            calculationMethod_ComboBox = new ComboBox();
            showUnitsAsCartons_CheckBox = new CheckBox();
            owner_Label = new Label();
            Owner_TextBox = new TextBox();
            TotalCartons_Lbl = new Label();
            Cartons_TextBox = new TextBox();
            CreateCfg_CheckBox = new CheckBox();
            waveLocation_Label = new Label();
            WaveLocation_TxtBox = new TextBox();
            importIcon_picbox = new PictureBox();
            excelImportPictureBox = new PictureBox();
            settingsTitleLabel = new Label();
            bottomButtons_Panel = new Panel();
            ItemCount_Label = new Label();
            createCfg_Btn = new Button();
            extractFromPwh_Button = new Button();
            return_Btn = new Button();
            runMethod_btn = new Button();
            ContentsDataGridView = new DataGridView();
            creditLabel = new LinkLabel();
            sidePanel_Settings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)importIcon_picbox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)excelImportPictureBox).BeginInit();
            bottomButtons_Panel.SuspendLayout();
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
            subt_Label.Size = new Size(833, 26);
            subt_Label.TabIndex = 43;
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
            title_Lbl.Size = new Size(833, 35);
            title_Lbl.TabIndex = 42;
            title_Lbl.Text = "Title";
            title_Lbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // sidePanel_Settings
            // 
            sidePanel_Settings.Controls.Add(WaveNum_Lbl);
            sidePanel_Settings.Controls.Add(WaveNum_TxtBox);
            sidePanel_Settings.Controls.Add(allowAddPieces_CheckBox);
            sidePanel_Settings.Controls.Add(label1);
            sidePanel_Settings.Controls.Add(calculationMethod_ComboBox);
            sidePanel_Settings.Controls.Add(showUnitsAsCartons_CheckBox);
            sidePanel_Settings.Controls.Add(owner_Label);
            sidePanel_Settings.Controls.Add(Owner_TextBox);
            sidePanel_Settings.Controls.Add(TotalCartons_Lbl);
            sidePanel_Settings.Controls.Add(Cartons_TextBox);
            sidePanel_Settings.Controls.Add(CreateCfg_CheckBox);
            sidePanel_Settings.Controls.Add(waveLocation_Label);
            sidePanel_Settings.Controls.Add(WaveLocation_TxtBox);
            sidePanel_Settings.Controls.Add(importIcon_picbox);
            sidePanel_Settings.Controls.Add(excelImportPictureBox);
            sidePanel_Settings.Controls.Add(settingsTitleLabel);
            sidePanel_Settings.Dock = DockStyle.Right;
            sidePanel_Settings.Location = new Point(582, 61);
            sidePanel_Settings.Name = "sidePanel_Settings";
            sidePanel_Settings.Size = new Size(251, 402);
            sidePanel_Settings.TabIndex = 45;
            // 
            // WaveNum_Lbl
            // 
            WaveNum_Lbl.AutoSize = true;
            WaveNum_Lbl.Location = new Point(149, 38);
            WaveNum_Lbl.Name = "WaveNum_Lbl";
            WaveNum_Lbl.Size = new Size(86, 15);
            WaveNum_Lbl.TabIndex = 60;
            WaveNum_Lbl.Text = "Wave Number:";
            // 
            // WaveNum_TxtBox
            // 
            WaveNum_TxtBox.BackColor = Color.FromArgb(40, 40, 45);
            WaveNum_TxtBox.BorderStyle = BorderStyle.FixedSingle;
            WaveNum_TxtBox.CharacterCasing = CharacterCasing.Upper;
            WaveNum_TxtBox.ForeColor = Color.LightGray;
            WaveNum_TxtBox.Location = new Point(151, 56);
            WaveNum_TxtBox.Name = "WaveNum_TxtBox";
            WaveNum_TxtBox.PlaceholderText = "Wave Number";
            WaveNum_TxtBox.Size = new Size(100, 23);
            WaveNum_TxtBox.TabIndex = 59;
            // 
            // allowAddPieces_CheckBox
            // 
            allowAddPieces_CheckBox.AutoEllipsis = true;
            allowAddPieces_CheckBox.BackColor = Color.FromArgb(36, 42, 54);
            allowAddPieces_CheckBox.FlatStyle = FlatStyle.Flat;
            allowAddPieces_CheckBox.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            allowAddPieces_CheckBox.Location = new Point(2, 293);
            allowAddPieces_CheckBox.Name = "allowAddPieces_CheckBox";
            allowAddPieces_CheckBox.Size = new Size(129, 40);
            allowAddPieces_CheckBox.TabIndex = 58;
            allowAddPieces_CheckBox.Text = "Allow add pieces when short";
            allowAddPieces_CheckBox.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(70, 338);
            label1.Name = "label1";
            label1.Size = new Size(115, 15);
            label1.TabIndex = 57;
            label1.Text = "Calculation Method:";
            // 
            // calculationMethod_ComboBox
            // 
            calculationMethod_ComboBox.BackColor = Color.FromArgb(40, 40, 45);
            calculationMethod_ComboBox.FlatStyle = FlatStyle.Flat;
            calculationMethod_ComboBox.ForeColor = Color.LightGray;
            calculationMethod_ComboBox.FormattingEnabled = true;
            calculationMethod_ComboBox.Location = new Point(79, 365);
            calculationMethod_ComboBox.Name = "calculationMethod_ComboBox";
            calculationMethod_ComboBox.Size = new Size(90, 23);
            calculationMethod_ComboBox.TabIndex = 56;
            // 
            // showUnitsAsCartons_CheckBox
            // 
            showUnitsAsCartons_CheckBox.AutoEllipsis = true;
            showUnitsAsCartons_CheckBox.BackColor = Color.FromArgb(36, 42, 54);
            showUnitsAsCartons_CheckBox.Checked = true;
            showUnitsAsCartons_CheckBox.CheckState = CheckState.Checked;
            showUnitsAsCartons_CheckBox.FlatStyle = FlatStyle.Flat;
            showUnitsAsCartons_CheckBox.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            showUnitsAsCartons_CheckBox.Location = new Point(2, 258);
            showUnitsAsCartons_CheckBox.Name = "showUnitsAsCartons_CheckBox";
            showUnitsAsCartons_CheckBox.Size = new Size(129, 31);
            showUnitsAsCartons_CheckBox.TabIndex = 55;
            showUnitsAsCartons_CheckBox.Text = "Show units as cartons";
            showUnitsAsCartons_CheckBox.UseVisualStyleBackColor = false;
            // 
            // owner_Label
            // 
            owner_Label.AutoSize = true;
            owner_Label.Location = new Point(-2, 154);
            owner_Label.Name = "owner_Label";
            owner_Label.Size = new Size(45, 15);
            owner_Label.TabIndex = 54;
            owner_Label.Text = "Owner:";
            // 
            // Owner_TextBox
            // 
            Owner_TextBox.BackColor = Color.FromArgb(40, 40, 45);
            Owner_TextBox.BorderStyle = BorderStyle.FixedSingle;
            Owner_TextBox.CharacterCasing = CharacterCasing.Upper;
            Owner_TextBox.ForeColor = Color.LightGray;
            Owner_TextBox.Location = new Point(0, 172);
            Owner_TextBox.Name = "Owner_TextBox";
            Owner_TextBox.PlaceholderText = "Owner";
            Owner_TextBox.Size = new Size(100, 23);
            Owner_TextBox.TabIndex = 53;
            // 
            // TotalCartons_Lbl
            // 
            TotalCartons_Lbl.AutoSize = true;
            TotalCartons_Lbl.Location = new Point(-2, 95);
            TotalCartons_Lbl.Name = "TotalCartons_Lbl";
            TotalCartons_Lbl.Size = new Size(80, 15);
            TotalCartons_Lbl.TabIndex = 52;
            TotalCartons_Lbl.Text = "Total Cartons:";
            // 
            // Cartons_TextBox
            // 
            Cartons_TextBox.BackColor = Color.FromArgb(40, 40, 45);
            Cartons_TextBox.BorderStyle = BorderStyle.FixedSingle;
            Cartons_TextBox.CharacterCasing = CharacterCasing.Upper;
            Cartons_TextBox.ForeColor = Color.LightGray;
            Cartons_TextBox.Location = new Point(0, 113);
            Cartons_TextBox.Name = "Cartons_TextBox";
            Cartons_TextBox.PlaceholderText = "Cartons";
            Cartons_TextBox.Size = new Size(100, 23);
            Cartons_TextBox.TabIndex = 51;
            // 
            // CreateCfg_CheckBox
            // 
            CreateCfg_CheckBox.AutoEllipsis = true;
            CreateCfg_CheckBox.BackColor = Color.FromArgb(36, 42, 54);
            CreateCfg_CheckBox.FlatStyle = FlatStyle.Flat;
            CreateCfg_CheckBox.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CreateCfg_CheckBox.Location = new Point(2, 220);
            CreateCfg_CheckBox.Name = "CreateCfg_CheckBox";
            CreateCfg_CheckBox.Size = new Size(129, 31);
            CreateCfg_CheckBox.TabIndex = 49;
            CreateCfg_CheckBox.Text = "Create Configurations";
            CreateCfg_CheckBox.UseVisualStyleBackColor = false;
            // 
            // waveLocation_Label
            // 
            waveLocation_Label.AutoSize = true;
            waveLocation_Label.Location = new Point(0, 38);
            waveLocation_Label.Name = "waveLocation_Label";
            waveLocation_Label.Size = new Size(88, 15);
            waveLocation_Label.TabIndex = 50;
            waveLocation_Label.Text = "Wave Location:";
            // 
            // WaveLocation_TxtBox
            // 
            WaveLocation_TxtBox.BackColor = Color.FromArgb(40, 40, 45);
            WaveLocation_TxtBox.BorderStyle = BorderStyle.FixedSingle;
            WaveLocation_TxtBox.CharacterCasing = CharacterCasing.Upper;
            WaveLocation_TxtBox.ForeColor = Color.LightGray;
            WaveLocation_TxtBox.Location = new Point(2, 56);
            WaveLocation_TxtBox.Name = "WaveLocation_TxtBox";
            WaveLocation_TxtBox.PlaceholderText = "Location";
            WaveLocation_TxtBox.Size = new Size(100, 23);
            WaveLocation_TxtBox.TabIndex = 49;
            // 
            // importIcon_picbox
            // 
            importIcon_picbox.BackColor = Color.Transparent;
            importIcon_picbox.BackgroundImageLayout = ImageLayout.None;
            importIcon_picbox.Enabled = false;
            importIcon_picbox.Image = Properties.Resources.import;
            importIcon_picbox.Location = new Point(10, 378);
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
            excelImportPictureBox.Location = new Point(0, 381);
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
            settingsTitleLabel.Size = new Size(251, 21);
            settingsTitleLabel.TabIndex = 45;
            settingsTitleLabel.Text = "Settings";
            settingsTitleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // bottomButtons_Panel
            // 
            bottomButtons_Panel.Controls.Add(ItemCount_Label);
            bottomButtons_Panel.Controls.Add(createCfg_Btn);
            bottomButtons_Panel.Controls.Add(extractFromPwh_Button);
            bottomButtons_Panel.Controls.Add(return_Btn);
            bottomButtons_Panel.Controls.Add(runMethod_btn);
            bottomButtons_Panel.Dock = DockStyle.Bottom;
            bottomButtons_Panel.Location = new Point(0, 463);
            bottomButtons_Panel.Name = "bottomButtons_Panel";
            bottomButtons_Panel.Size = new Size(833, 97);
            bottomButtons_Panel.TabIndex = 44;
            // 
            // ItemCount_Label
            // 
            ItemCount_Label.AutoSize = true;
            ItemCount_Label.Location = new Point(156, 0);
            ItemCount_Label.Name = "ItemCount_Label";
            ItemCount_Label.Size = new Size(69, 15);
            ItemCount_Label.TabIndex = 47;
            ItemCount_Label.Text = "Row Count:";
            // 
            // createCfg_Btn
            // 
            createCfg_Btn.AutoSize = true;
            createCfg_Btn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            createCfg_Btn.BackColor = Color.FromArgb(47, 56, 74);
            createCfg_Btn.BackgroundImageLayout = ImageLayout.None;
            createCfg_Btn.Cursor = Cursors.Hand;
            createCfg_Btn.FlatAppearance.BorderColor = Color.FromArgb(150, 54, 54);
            createCfg_Btn.FlatAppearance.MouseOverBackColor = SystemColors.ControlDark;
            createCfg_Btn.FlatStyle = FlatStyle.Flat;
            createCfg_Btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            createCfg_Btn.ForeColor = Color.LightGray;
            createCfg_Btn.Location = new Point(0, 0);
            createCfg_Btn.Margin = new Padding(25, 3, 25, 3);
            createCfg_Btn.Name = "createCfg_Btn";
            createCfg_Btn.Size = new Size(140, 27);
            createCfg_Btn.TabIndex = 46;
            createCfg_Btn.Text = "Create Configurations";
            createCfg_Btn.UseVisualStyleBackColor = false;
            createCfg_Btn.Click += createCfg_Btn_Click;
            // 
            // extractFromPwh_Button
            // 
            extractFromPwh_Button.AutoSize = true;
            extractFromPwh_Button.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            extractFromPwh_Button.BackColor = Color.FromArgb(47, 56, 74);
            extractFromPwh_Button.BackgroundImageLayout = ImageLayout.None;
            extractFromPwh_Button.Cursor = Cursors.Hand;
            extractFromPwh_Button.FlatAppearance.BorderColor = Color.FromArgb(150, 54, 54);
            extractFromPwh_Button.FlatAppearance.MouseOverBackColor = SystemColors.ControlDark;
            extractFromPwh_Button.FlatStyle = FlatStyle.Flat;
            extractFromPwh_Button.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            extractFromPwh_Button.ForeColor = Color.LightGray;
            extractFromPwh_Button.Location = new Point(291, 59);
            extractFromPwh_Button.Margin = new Padding(25, 3, 25, 3);
            extractFromPwh_Button.Name = "extractFromPwh_Button";
            extractFromPwh_Button.Size = new Size(112, 25);
            extractFromPwh_Button.TabIndex = 45;
            extractFromPwh_Button.Text = "Extract From PWH";
            extractFromPwh_Button.UseVisualStyleBackColor = false;
            extractFromPwh_Button.Click += extractFromPwh_ButtonClick;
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
            runMethod_btn.Location = new Point(321, 21);
            runMethod_btn.Margin = new Padding(25, 3, 25, 3);
            runMethod_btn.Name = "runMethod_btn";
            runMethod_btn.Size = new Size(49, 32);
            runMethod_btn.TabIndex = 44;
            runMethod_btn.Text = "Run";
            runMethod_btn.UseVisualStyleBackColor = false;
            runMethod_btn.Click += runMethod_btn_Click;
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
            ContentsDataGridView.Location = new Point(0, 81);
            ContentsDataGridView.Name = "ContentsDataGridView";
            ContentsDataGridView.Size = new Size(582, 382);
            ContentsDataGridView.TabIndex = 46;
            // 
            // creditLabel
            // 
            creditLabel.AutoSize = true;
            creditLabel.Dock = DockStyle.Top;
            creditLabel.Font = new Font("Segoe UI", 7.5F);
            creditLabel.LinkArea = new LinkArea(43, 42);
            creditLabel.LinkColor = Color.FromArgb(255, 128, 128);
            creditLabel.Location = new Point(0, 61);
            creditLabel.Name = "creditLabel";
            creditLabel.Size = new Size(265, 18);
            creditLabel.TabIndex = 47;
            creditLabel.TabStop = true;
            creditLabel.Tag = "https://github.com/mateothomaz";
            creditLabel.Text = "Carton and config calculation formula by:  Mateo Thomaz";
            creditLabel.UseCompatibleTextRendering = true;
            creditLabel.VisitedLinkColor = Color.Firebrick;
            // 
            // CalculateWaveModule
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(36, 42, 54);
            Controls.Add(creditLabel);
            Controls.Add(ContentsDataGridView);
            Controls.Add(sidePanel_Settings);
            Controls.Add(bottomButtons_Panel);
            Controls.Add(subt_Label);
            Controls.Add(title_Lbl);
            ForeColor = Color.LightGray;
            Name = "CalculateWaveModule";
            Size = new Size(833, 560);
            Load += CalculateWaveModule_Load;
            sidePanel_Settings.ResumeLayout(false);
            sidePanel_Settings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)importIcon_picbox).EndInit();
            ((System.ComponentModel.ISupportInitialize)excelImportPictureBox).EndInit();
            bottomButtons_Panel.ResumeLayout(false);
            bottomButtons_Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ContentsDataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label subt_Label;
        private Label title_Lbl;
        private Panel sidePanel_Settings;
        private Label waveLocation_Label;
        private TextBox WaveLocation_TxtBox;
        private PictureBox importIcon_picbox;
        private PictureBox excelImportPictureBox;
        private Label settingsTitleLabel;
        private Panel bottomButtons_Panel;
        private Button return_Btn;
        private Button runMethod_btn;
        private DataGridView ContentsDataGridView;
        private CheckBox CreateCfg_CheckBox;
        private Label TotalCartons_Lbl;
        private TextBox Cartons_TextBox;
        private Button extractFromPwh_Button;
        private Label owner_Label;
        private TextBox Owner_TextBox;
        private LinkLabel creditLabel;
        private Button createCfg_Btn;
        private CheckBox showUnitsAsCartons_CheckBox;
        private Label ItemCount_Label;
        private ComboBox calculationMethod_ComboBox;
        private Label label1;
        private CheckBox allowAddPieces_CheckBox;
        private Label WaveNum_Lbl;
        private TextBox WaveNum_TxtBox;
    }
}
