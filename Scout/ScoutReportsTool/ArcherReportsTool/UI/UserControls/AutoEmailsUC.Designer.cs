namespace Scout.UI.UserControls
{
    partial class AutoEmailsUC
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

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            TopPanel = new Panel();
            HeaderLbl = new Label();
            BottomPanel = new Panel();
            LeftPanel = new Panel();
            RightPanel = new Panel();
            ReceiptsCFPanel = new Scout.UI.Forms.NoAutoScrollablePanel();
            ET_RemoveFileBtn = new Button();
            ET_UploadFileBtn = new Button();
            ET_FilesUploadedLbl = new Label();
            ET_BodyTxtBox = new TextBox();
            ET_BodyLbl = new Label();
            textBox1 = new TextBox();
            ET_SubjectLbl = new Label();
            ET_CcTxtBox = new TextBox();
            ET_ToTxtBox = new TextBox();
            ET_CcLbl = new Label();
            ET_ToLbl = new Label();
            ETEmailHeader = new Label();
            EmailTemplatesFlowLayout = new Scout.UI.Forms.NoAutoScrollFlowLayoutPanel();
            TopPanel.SuspendLayout();
            ReceiptsCFPanel.SuspendLayout();
            EmailTemplatesFlowLayout.SuspendLayout();
            SuspendLayout();
            // 
            // TopPanel
            // 
            TopPanel.Controls.Add(HeaderLbl);
            TopPanel.Dock = DockStyle.Top;
            TopPanel.Location = new Point(0, 0);
            TopPanel.Name = "TopPanel";
            TopPanel.Size = new Size(522, 47);
            TopPanel.TabIndex = 0;
            // 
            // HeaderLbl
            // 
            HeaderLbl.BackColor = Color.Transparent;
            HeaderLbl.Dock = DockStyle.Top;
            HeaderLbl.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            HeaderLbl.ForeColor = Color.WhiteSmoke;
            HeaderLbl.Location = new Point(0, 0);
            HeaderLbl.Name = "HeaderLbl";
            HeaderLbl.Size = new Size(522, 28);
            HeaderLbl.TabIndex = 3;
            HeaderLbl.Text = "Auto Emails";
            HeaderLbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // BottomPanel
            // 
            BottomPanel.Dock = DockStyle.Bottom;
            BottomPanel.Location = new Point(0, 465);
            BottomPanel.Name = "BottomPanel";
            BottomPanel.Size = new Size(522, 47);
            BottomPanel.TabIndex = 1;
            // 
            // LeftPanel
            // 
            LeftPanel.Dock = DockStyle.Left;
            LeftPanel.Location = new Point(0, 47);
            LeftPanel.Name = "LeftPanel";
            LeftPanel.Size = new Size(29, 418);
            LeftPanel.TabIndex = 2;
            // 
            // RightPanel
            // 
            RightPanel.Dock = DockStyle.Right;
            RightPanel.Location = new Point(493, 47);
            RightPanel.Name = "RightPanel";
            RightPanel.Size = new Size(29, 418);
            RightPanel.TabIndex = 3;
            // 
            // ReceiptsCFPanel
            // 
            ReceiptsCFPanel.AutoScroll = true;
            ReceiptsCFPanel.Controls.Add(ET_RemoveFileBtn);
            ReceiptsCFPanel.Controls.Add(ET_UploadFileBtn);
            ReceiptsCFPanel.Controls.Add(ET_FilesUploadedLbl);
            ReceiptsCFPanel.Controls.Add(ET_BodyTxtBox);
            ReceiptsCFPanel.Controls.Add(ET_BodyLbl);
            ReceiptsCFPanel.Controls.Add(textBox1);
            ReceiptsCFPanel.Controls.Add(ET_SubjectLbl);
            ReceiptsCFPanel.Controls.Add(ET_CcTxtBox);
            ReceiptsCFPanel.Controls.Add(ET_ToTxtBox);
            ReceiptsCFPanel.Controls.Add(ET_CcLbl);
            ReceiptsCFPanel.Controls.Add(ET_ToLbl);
            ReceiptsCFPanel.Controls.Add(ETEmailHeader);
            ReceiptsCFPanel.Location = new Point(6, 3);
            ReceiptsCFPanel.Margin = new Padding(0, 3, 0, 0);
            ReceiptsCFPanel.Name = "ReceiptsCFPanel";
            ReceiptsCFPanel.Size = new Size(445, 720);
            ReceiptsCFPanel.TabIndex = 6;
            // 
            // ET_RemoveFileBtn
            // 
            ET_RemoveFileBtn.Anchor = AnchorStyles.Top;
            ET_RemoveFileBtn.AutoSize = true;
            ET_RemoveFileBtn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ET_RemoveFileBtn.FlatAppearance.BorderColor = Color.FromArgb(255, 128, 128);
            ET_RemoveFileBtn.FlatStyle = FlatStyle.Flat;
            ET_RemoveFileBtn.ForeColor = Color.LightGray;
            ET_RemoveFileBtn.Location = new Point(314, 556);
            ET_RemoveFileBtn.Margin = new Padding(3, 0, 3, 15);
            ET_RemoveFileBtn.Name = "ET_RemoveFileBtn";
            ET_RemoveFileBtn.Size = new Size(83, 27);
            ET_RemoveFileBtn.TabIndex = 25;
            ET_RemoveFileBtn.Text = "Remove File";
            ET_RemoveFileBtn.UseVisualStyleBackColor = true;
            // 
            // ET_UploadFileBtn
            // 
            ET_UploadFileBtn.Anchor = AnchorStyles.Top;
            ET_UploadFileBtn.AutoSize = true;
            ET_UploadFileBtn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ET_UploadFileBtn.FlatAppearance.BorderColor = Color.FromArgb(128, 255, 128);
            ET_UploadFileBtn.FlatStyle = FlatStyle.Flat;
            ET_UploadFileBtn.Location = new Point(70, 556);
            ET_UploadFileBtn.Margin = new Padding(3, 0, 3, 15);
            ET_UploadFileBtn.Name = "ET_UploadFileBtn";
            ET_UploadFileBtn.Size = new Size(78, 27);
            ET_UploadFileBtn.TabIndex = 24;
            ET_UploadFileBtn.Text = "Upload File";
            ET_UploadFileBtn.UseVisualStyleBackColor = true;
            // 
            // ET_FilesUploadedLbl
            // 
            ET_FilesUploadedLbl.AutoSize = true;
            ET_FilesUploadedLbl.Dock = DockStyle.Bottom;
            ET_FilesUploadedLbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ET_FilesUploadedLbl.Location = new Point(0, 705);
            ET_FilesUploadedLbl.Name = "ET_FilesUploadedLbl";
            ET_FilesUploadedLbl.Size = new Size(90, 15);
            ET_FilesUploadedLbl.TabIndex = 23;
            ET_FilesUploadedLbl.Text = "Files Uploaded:";
            // 
            // ET_BodyTxtBox
            // 
            ET_BodyTxtBox.BackColor = Color.FromArgb(36, 36, 36);
            ET_BodyTxtBox.BorderStyle = BorderStyle.FixedSingle;
            ET_BodyTxtBox.CharacterCasing = CharacterCasing.Upper;
            ET_BodyTxtBox.ForeColor = Color.LightGray;
            ET_BodyTxtBox.Location = new Point(70, 345);
            ET_BodyTxtBox.Multiline = true;
            ET_BodyTxtBox.Name = "ET_BodyTxtBox";
            ET_BodyTxtBox.ScrollBars = ScrollBars.Vertical;
            ET_BodyTxtBox.Size = new Size(327, 172);
            ET_BodyTxtBox.TabIndex = 22;
            // 
            // ET_BodyLbl
            // 
            ET_BodyLbl.AutoSize = true;
            ET_BodyLbl.Font = new Font("Segoe UI", 11F);
            ET_BodyLbl.Location = new Point(3, 345);
            ET_BodyLbl.Name = "ET_BodyLbl";
            ET_BodyLbl.Size = new Size(46, 20);
            ET_BodyLbl.TabIndex = 21;
            ET_BodyLbl.Text = "Body:";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(36, 36, 36);
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.CharacterCasing = CharacterCasing.Upper;
            textBox1.ForeColor = Color.LightGray;
            textBox1.Location = new Point(70, 281);
            textBox1.Name = "textBox1";
            textBox1.ScrollBars = ScrollBars.Vertical;
            textBox1.Size = new Size(327, 23);
            textBox1.TabIndex = 20;
            // 
            // ET_SubjectLbl
            // 
            ET_SubjectLbl.AutoSize = true;
            ET_SubjectLbl.Font = new Font("Segoe UI", 11F);
            ET_SubjectLbl.Location = new Point(3, 281);
            ET_SubjectLbl.Name = "ET_SubjectLbl";
            ET_SubjectLbl.Size = new Size(61, 20);
            ET_SubjectLbl.TabIndex = 19;
            ET_SubjectLbl.Text = "Subject:";
            // 
            // ET_CcTxtBox
            // 
            ET_CcTxtBox.BackColor = Color.FromArgb(36, 36, 36);
            ET_CcTxtBox.BorderStyle = BorderStyle.FixedSingle;
            ET_CcTxtBox.CharacterCasing = CharacterCasing.Upper;
            ET_CcTxtBox.ForeColor = Color.LightGray;
            ET_CcTxtBox.Location = new Point(68, 170);
            ET_CcTxtBox.Multiline = true;
            ET_CcTxtBox.Name = "ET_CcTxtBox";
            ET_CcTxtBox.ScrollBars = ScrollBars.Vertical;
            ET_CcTxtBox.Size = new Size(291, 88);
            ET_CcTxtBox.TabIndex = 18;
            // 
            // ET_ToTxtBox
            // 
            ET_ToTxtBox.BackColor = Color.FromArgb(36, 36, 36);
            ET_ToTxtBox.BorderStyle = BorderStyle.FixedSingle;
            ET_ToTxtBox.CharacterCasing = CharacterCasing.Upper;
            ET_ToTxtBox.ForeColor = Color.LightGray;
            ET_ToTxtBox.Location = new Point(68, 48);
            ET_ToTxtBox.Multiline = true;
            ET_ToTxtBox.Name = "ET_ToTxtBox";
            ET_ToTxtBox.ScrollBars = ScrollBars.Vertical;
            ET_ToTxtBox.Size = new Size(291, 88);
            ET_ToTxtBox.TabIndex = 17;
            // 
            // ET_CcLbl
            // 
            ET_CcLbl.AutoSize = true;
            ET_CcLbl.Font = new Font("Segoe UI", 11F);
            ET_CcLbl.Location = new Point(3, 168);
            ET_CcLbl.Name = "ET_CcLbl";
            ET_CcLbl.Size = new Size(28, 20);
            ET_CcLbl.TabIndex = 16;
            ET_CcLbl.Text = "Cc:";
            // 
            // ET_ToLbl
            // 
            ET_ToLbl.AutoSize = true;
            ET_ToLbl.Font = new Font("Segoe UI", 11F);
            ET_ToLbl.Location = new Point(3, 46);
            ET_ToLbl.Name = "ET_ToLbl";
            ET_ToLbl.Size = new Size(28, 20);
            ET_ToLbl.TabIndex = 15;
            ET_ToLbl.Text = "To:";
            // 
            // ETEmailHeader
            // 
            ETEmailHeader.BackColor = Color.Transparent;
            ETEmailHeader.Dock = DockStyle.Top;
            ETEmailHeader.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ETEmailHeader.ForeColor = Color.WhiteSmoke;
            ETEmailHeader.Location = new Point(0, 0);
            ETEmailHeader.Name = "ETEmailHeader";
            ETEmailHeader.Size = new Size(445, 30);
            ETEmailHeader.TabIndex = 14;
            ETEmailHeader.Text = "ET Report Email";
            ETEmailHeader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // EmailTemplatesFlowLayout
            // 
            EmailTemplatesFlowLayout.AutoScroll = true;
            EmailTemplatesFlowLayout.Controls.Add(ReceiptsCFPanel);
            EmailTemplatesFlowLayout.Dock = DockStyle.Fill;
            EmailTemplatesFlowLayout.FlowDirection = FlowDirection.TopDown;
            EmailTemplatesFlowLayout.Location = new Point(29, 47);
            EmailTemplatesFlowLayout.Name = "EmailTemplatesFlowLayout";
            EmailTemplatesFlowLayout.Padding = new Padding(6, 0, 0, 0);
            EmailTemplatesFlowLayout.Size = new Size(464, 418);
            EmailTemplatesFlowLayout.TabIndex = 7;
            // 
            // AutoEmailsUC
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(EmailTemplatesFlowLayout);
            Controls.Add(RightPanel);
            Controls.Add(LeftPanel);
            Controls.Add(BottomPanel);
            Controls.Add(TopPanel);
            ForeColor = Color.LightGray;
            Name = "AutoEmailsUC";
            Size = new Size(522, 512);
            TopPanel.ResumeLayout(false);
            ReceiptsCFPanel.ResumeLayout(false);
            ReceiptsCFPanel.PerformLayout();
            EmailTemplatesFlowLayout.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel TopPanel;
        private Panel BottomPanel;
        private Panel LeftPanel;
        private Panel RightPanel;
        private Label HeaderLbl;
        private Forms.NoAutoScrollablePanel ReceiptsCFPanel;
        private Label ET_CcLbl;
        private Label ET_ToLbl;
        private Label ETEmailHeader;
        private TextBox textBox1;
        private Label ET_SubjectLbl;
        private TextBox ET_CcTxtBox;
        private TextBox ET_ToTxtBox;
        private Forms.NoAutoScrollFlowLayoutPanel EmailTemplatesFlowLayout;
        private Label ET_FilesUploadedLbl;
        private TextBox ET_BodyTxtBox;
        private Label ET_BodyLbl;
        private Button ET_RemoveFileBtn;
        private Button ET_UploadFileBtn;
    }
}
