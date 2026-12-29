namespace ArcherTools_0._0._1.forms.user_controls
{
    partial class CreateLocationModule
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            sidePanel_Settings = new Panel();
            importIcon_picbox = new PictureBox();
            excelImportPictureBox = new PictureBox();
            settingsTitleLabel = new Label();
            bottomButtons_Panel = new Panel();
            ItemCount_Label = new Label();
            return_Btn = new Button();
            runMethod_btn = new Button();
            subt_Label = new Label();
            title_Lbl = new Label();
            ContentsDataGridView = new DataGridView();
            label1 = new Label();
            sidePanel_Settings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)importIcon_picbox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)excelImportPictureBox).BeginInit();
            bottomButtons_Panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ContentsDataGridView).BeginInit();
            SuspendLayout();
            // 
            // sidePanel_Settings
            // 
            sidePanel_Settings.Controls.Add(label1);
            sidePanel_Settings.Controls.Add(settingsTitleLabel);
            sidePanel_Settings.Dock = DockStyle.Right;
            sidePanel_Settings.Location = new Point(719, 0);
            sidePanel_Settings.Name = "sidePanel_Settings";
            sidePanel_Settings.Size = new Size(183, 405);
            sidePanel_Settings.TabIndex = 47;
            // 
            // importIcon_picbox
            // 
            importIcon_picbox.Anchor = AnchorStyles.Top;
            importIcon_picbox.BackColor = Color.Transparent;
            importIcon_picbox.BackgroundImageLayout = ImageLayout.None;
            importIcon_picbox.Enabled = false;
            importIcon_picbox.Image = Properties.Resources.import;
            importIcon_picbox.Location = new Point(697, 38);
            importIcon_picbox.Name = "importIcon_picbox";
            importIcon_picbox.Size = new Size(14, 14);
            importIcon_picbox.SizeMode = PictureBoxSizeMode.StretchImage;
            importIcon_picbox.TabIndex = 46;
            importIcon_picbox.TabStop = false;
            // 
            // excelImportPictureBox
            // 
            excelImportPictureBox.Anchor = AnchorStyles.Top;
            excelImportPictureBox.BackColor = Color.Transparent;
            excelImportPictureBox.BackgroundImageLayout = ImageLayout.None;
            excelImportPictureBox.Cursor = Cursors.Hand;
            excelImportPictureBox.Image = Properties.Resources.excel;
            excelImportPictureBox.Location = new Point(687, 41);
            excelImportPictureBox.Name = "excelImportPictureBox";
            excelImportPictureBox.Size = new Size(20, 20);
            excelImportPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            excelImportPictureBox.TabIndex = 47;
            excelImportPictureBox.TabStop = false;
            // 
            // settingsTitleLabel
            // 
            settingsTitleLabel.Dock = DockStyle.Top;
            settingsTitleLabel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            settingsTitleLabel.ForeColor = Color.Lavender;
            settingsTitleLabel.Location = new Point(0, 0);
            settingsTitleLabel.Name = "settingsTitleLabel";
            settingsTitleLabel.Size = new Size(183, 21);
            settingsTitleLabel.TabIndex = 45;
            settingsTitleLabel.Text = "Settings";
            settingsTitleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // bottomButtons_Panel
            // 
            bottomButtons_Panel.Controls.Add(ItemCount_Label);
            bottomButtons_Panel.Controls.Add(return_Btn);
            bottomButtons_Panel.Controls.Add(runMethod_btn);
            bottomButtons_Panel.Dock = DockStyle.Bottom;
            bottomButtons_Panel.Location = new Point(0, 405);
            bottomButtons_Panel.Name = "bottomButtons_Panel";
            bottomButtons_Panel.Size = new Size(902, 97);
            bottomButtons_Panel.TabIndex = 46;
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
            // 
            // subt_Label
            // 
            subt_Label.Dock = DockStyle.Top;
            subt_Label.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            subt_Label.ForeColor = Color.Lavender;
            subt_Label.Location = new Point(0, 35);
            subt_Label.Name = "subt_Label";
            subt_Label.Size = new Size(719, 26);
            subt_Label.TabIndex = 49;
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
            title_Lbl.Size = new Size(719, 35);
            title_Lbl.TabIndex = 48;
            title_Lbl.Text = "Title";
            title_Lbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ContentsDataGridView
            // 
            ContentsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            ContentsDataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            ContentsDataGridView.BackgroundColor = Color.FromArgb(40, 40, 45);
            ContentsDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(40, 40, 45);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.LightGray;
            dataGridViewCellStyle2.SelectionBackColor = Color.IndianRed;
            dataGridViewCellStyle2.SelectionForeColor = Color.Gold;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            ContentsDataGridView.DefaultCellStyle = dataGridViewCellStyle2;
            ContentsDataGridView.Dock = DockStyle.Bottom;
            ContentsDataGridView.Location = new Point(0, 64);
            ContentsDataGridView.Name = "ContentsDataGridView";
            ContentsDataGridView.Size = new Size(719, 341);
            ContentsDataGridView.TabIndex = 50;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(73, 80);
            label1.Name = "label1";
            label1.Size = new Size(41, 21);
            label1.TabIndex = 49;
            label1.Text = "TBD";
            // 
            // CreateLocationModule
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(36, 42, 54);
            Controls.Add(importIcon_picbox);
            Controls.Add(excelImportPictureBox);
            Controls.Add(subt_Label);
            Controls.Add(title_Lbl);
            Controls.Add(ContentsDataGridView);
            Controls.Add(sidePanel_Settings);
            Controls.Add(bottomButtons_Panel);
            ForeColor = Color.LightGray;
            Name = "CreateLocationModule";
            Size = new Size(902, 502);
            sidePanel_Settings.ResumeLayout(false);
            sidePanel_Settings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)importIcon_picbox).EndInit();
            ((System.ComponentModel.ISupportInitialize)excelImportPictureBox).EndInit();
            bottomButtons_Panel.ResumeLayout(false);
            bottomButtons_Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ContentsDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel sidePanel_Settings;
        private PictureBox importIcon_picbox;
        private PictureBox excelImportPictureBox;
        private Label settingsTitleLabel;
        private Panel bottomButtons_Panel;
        private Label ItemCount_Label;
        private Button return_Btn;
        private Button runMethod_btn;
        private Label subt_Label;
        private Label title_Lbl;
        private DataGridView ContentsDataGridView;
        private Label label1;
    }
}
