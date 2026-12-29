namespace Scout.UI.UserControls
{
    partial class ReceivingReportsUC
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
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            panel5 = new Panel();
            MergeReportBtn = new Button();
            panel2 = new Panel();
            CloseBtn = new Button();
            HeaderLbl = new Label();
            panel3 = new Panel();
            panel4 = new Panel();
            AllReports_Panel = new Scout.UI.Forms.NoAutoScrollablePanel();
            ReceiptsCfExtractBtn = new Button();
            AllReportsHeader = new Label();
            All_ReceiptTxtBox = new TextBox();
            label5 = new Label();
            All_StartDateMaskedBox = new MaskedTextBox();
            All_EndDateMaskBox = new MaskedTextBox();
            All_EndDateCbBox = new ComboBox();
            All_StartDateCbBox = new ComboBox();
            label2 = new Label();
            label1 = new Label();
            noAutoScrollFlowLayoutPanel1 = new Scout.UI.Forms.NoAutoScrollFlowLayoutPanel();
            receiptsWithCFBindingSource = new BindingSource(components);
            panel1.SuspendLayout();
            panel5.SuspendLayout();
            panel2.SuspendLayout();
            AllReports_Panel.SuspendLayout();
            noAutoScrollFlowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)receiptsWithCFBindingSource).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(panel5);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 437);
            panel1.Name = "panel1";
            panel1.Size = new Size(477, 61);
            panel1.TabIndex = 1;
            // 
            // panel5
            // 
            panel5.Controls.Add(MergeReportBtn);
            panel5.Dock = DockStyle.Bottom;
            panel5.Location = new Point(0, 31);
            panel5.Name = "panel5";
            panel5.Size = new Size(477, 30);
            panel5.TabIndex = 4;
            // 
            // MergeReportBtn
            // 
            MergeReportBtn.Anchor = AnchorStyles.Top;
            MergeReportBtn.AutoSize = true;
            MergeReportBtn.FlatStyle = FlatStyle.Flat;
            MergeReportBtn.Location = new Point(198, 0);
            MergeReportBtn.Margin = new Padding(3, 0, 3, 15);
            MergeReportBtn.Name = "MergeReportBtn";
            MergeReportBtn.Size = new Size(91, 27);
            MergeReportBtn.TabIndex = 2;
            MergeReportBtn.Text = "Merge Report";
            MergeReportBtn.UseVisualStyleBackColor = true;
            MergeReportBtn.Click += MergeReportBtn_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(CloseBtn);
            panel2.Controls.Add(HeaderLbl);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(477, 59);
            panel2.TabIndex = 2;
            // 
            // CloseBtn
            // 
            CloseBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            CloseBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(192, 0, 0);
            CloseBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 128, 128);
            CloseBtn.FlatStyle = FlatStyle.Flat;
            CloseBtn.Font = new Font("Showcard Gothic", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CloseBtn.Location = new Point(452, 0);
            CloseBtn.Name = "CloseBtn";
            CloseBtn.Size = new Size(25, 27);
            CloseBtn.TabIndex = 3;
            CloseBtn.Text = "X";
            CloseBtn.UseVisualStyleBackColor = true;
            CloseBtn.Click += CloseBtn_Click;
            // 
            // HeaderLbl
            // 
            HeaderLbl.BackColor = Color.Transparent;
            HeaderLbl.Dock = DockStyle.Top;
            HeaderLbl.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            HeaderLbl.ForeColor = Color.WhiteSmoke;
            HeaderLbl.Location = new Point(0, 0);
            HeaderLbl.Name = "HeaderLbl";
            HeaderLbl.Size = new Size(477, 28);
            HeaderLbl.TabIndex = 2;
            HeaderLbl.Text = "Receiving  Reports";
            HeaderLbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel3
            // 
            panel3.Dock = DockStyle.Right;
            panel3.Location = new Point(453, 59);
            panel3.Name = "panel3";
            panel3.Size = new Size(24, 378);
            panel3.TabIndex = 3;
            // 
            // panel4
            // 
            panel4.Dock = DockStyle.Left;
            panel4.Location = new Point(0, 59);
            panel4.Name = "panel4";
            panel4.Size = new Size(22, 378);
            panel4.TabIndex = 4;
            // 
            // AllReports_Panel
            // 
            AllReports_Panel.Controls.Add(ReceiptsCfExtractBtn);
            AllReports_Panel.Controls.Add(AllReportsHeader);
            AllReports_Panel.Controls.Add(All_ReceiptTxtBox);
            AllReports_Panel.Controls.Add(label5);
            AllReports_Panel.Controls.Add(All_StartDateMaskedBox);
            AllReports_Panel.Controls.Add(All_EndDateMaskBox);
            AllReports_Panel.Controls.Add(All_EndDateCbBox);
            AllReports_Panel.Controls.Add(All_StartDateCbBox);
            AllReports_Panel.Controls.Add(label2);
            AllReports_Panel.Controls.Add(label1);
            AllReports_Panel.Location = new Point(6, 3);
            AllReports_Panel.Name = "AllReports_Panel";
            AllReports_Panel.Size = new Size(419, 267);
            AllReports_Panel.TabIndex = 5;
            // 
            // ReceiptsCfExtractBtn
            // 
            ReceiptsCfExtractBtn.Anchor = AnchorStyles.Top;
            ReceiptsCfExtractBtn.AutoSize = true;
            ReceiptsCfExtractBtn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ReceiptsCfExtractBtn.FlatStyle = FlatStyle.Flat;
            ReceiptsCfExtractBtn.Location = new Point(365, 240);
            ReceiptsCfExtractBtn.Margin = new Padding(3, 0, 3, 15);
            ReceiptsCfExtractBtn.Name = "ReceiptsCfExtractBtn";
            ReceiptsCfExtractBtn.Size = new Size(54, 27);
            ReceiptsCfExtractBtn.TabIndex = 15;
            ReceiptsCfExtractBtn.Text = "Extract";
            ReceiptsCfExtractBtn.UseVisualStyleBackColor = true;
            ReceiptsCfExtractBtn.Click += AllReportsExtractBtn_Click;
            // 
            // AllReportsHeader
            // 
            AllReportsHeader.BackColor = Color.Transparent;
            AllReportsHeader.Dock = DockStyle.Top;
            AllReportsHeader.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AllReportsHeader.ForeColor = Color.WhiteSmoke;
            AllReportsHeader.Location = new Point(0, 0);
            AllReportsHeader.Name = "AllReportsHeader";
            AllReportsHeader.Size = new Size(419, 30);
            AllReportsHeader.TabIndex = 14;
            AllReportsHeader.Text = "RECEIPTS CF + CASES + PIECES";
            AllReportsHeader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // All_ReceiptTxtBox
            // 
            All_ReceiptTxtBox.BackColor = Color.FromArgb(36, 36, 36);
            All_ReceiptTxtBox.BorderStyle = BorderStyle.None;
            All_ReceiptTxtBox.CharacterCasing = CharacterCasing.Upper;
            All_ReceiptTxtBox.ForeColor = Color.LightGray;
            All_ReceiptTxtBox.Location = new Point(3, 111);
            All_ReceiptTxtBox.Multiline = true;
            All_ReceiptTxtBox.Name = "All_ReceiptTxtBox";
            All_ReceiptTxtBox.PlaceholderText = "FORMAT: RECEIPT-RELEASE";
            All_ReceiptTxtBox.Size = new Size(190, 153);
            All_ReceiptTxtBox.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(59, 93);
            label5.Name = "label5";
            label5.Size = new Size(58, 15);
            label5.TabIndex = 10;
            label5.Text = "Receipts:";
            // 
            // All_StartDateMaskedBox
            // 
            All_StartDateMaskedBox.BackColor = Color.FromArgb(28, 28, 28);
            All_StartDateMaskedBox.Culture = new System.Globalization.CultureInfo("en-US");
            All_StartDateMaskedBox.ForeColor = Color.LightGray;
            All_StartDateMaskedBox.Location = new Point(318, 65);
            All_StartDateMaskedBox.Mask = "00/00/0000";
            All_StartDateMaskedBox.Name = "All_StartDateMaskedBox";
            All_StartDateMaskedBox.Size = new Size(89, 23);
            All_StartDateMaskedBox.TabIndex = 5;
            All_StartDateMaskedBox.TextAlign = HorizontalAlignment.Center;
            All_StartDateMaskedBox.ValidatingType = typeof(DateTime);
            // 
            // All_EndDateMaskBox
            // 
            All_EndDateMaskBox.BackColor = Color.FromArgb(28, 28, 28);
            All_EndDateMaskBox.Culture = new System.Globalization.CultureInfo("en-US");
            All_EndDateMaskBox.ForeColor = Color.LightGray;
            All_EndDateMaskBox.Location = new Point(318, 108);
            All_EndDateMaskBox.Mask = "00/00/0000";
            All_EndDateMaskBox.Name = "All_EndDateMaskBox";
            All_EndDateMaskBox.Size = new Size(89, 23);
            All_EndDateMaskBox.TabIndex = 4;
            All_EndDateMaskBox.TextAlign = HorizontalAlignment.Center;
            All_EndDateMaskBox.ValidatingType = typeof(DateTime);
            // 
            // All_EndDateCbBox
            // 
            All_EndDateCbBox.BackColor = Color.FromArgb(28, 28, 28);
            All_EndDateCbBox.ForeColor = Color.LightGray;
            All_EndDateCbBox.FormattingEnabled = true;
            All_EndDateCbBox.Location = new Point(239, 107);
            All_EndDateCbBox.Name = "All_EndDateCbBox";
            All_EndDateCbBox.Size = new Size(73, 23);
            All_EndDateCbBox.TabIndex = 3;
            // 
            // All_StartDateCbBox
            // 
            All_StartDateCbBox.BackColor = Color.FromArgb(28, 28, 28);
            All_StartDateCbBox.ForeColor = Color.LightGray;
            All_StartDateCbBox.FormattingEnabled = true;
            All_StartDateCbBox.Location = new Point(239, 68);
            All_StartDateCbBox.Name = "All_StartDateCbBox";
            All_StartDateCbBox.Size = new Size(73, 23);
            All_StartDateCbBox.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(207, 107);
            label2.Name = "label2";
            label2.Size = new Size(30, 15);
            label2.TabIndex = 1;
            label2.Text = "End:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(199, 71);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 0;
            label1.Text = "Start:";
            // 
            // noAutoScrollFlowLayoutPanel1
            // 
            noAutoScrollFlowLayoutPanel1.AutoScroll = true;
            noAutoScrollFlowLayoutPanel1.Controls.Add(AllReports_Panel);
            noAutoScrollFlowLayoutPanel1.Dock = DockStyle.Fill;
            noAutoScrollFlowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            noAutoScrollFlowLayoutPanel1.Location = new Point(22, 59);
            noAutoScrollFlowLayoutPanel1.Name = "noAutoScrollFlowLayoutPanel1";
            noAutoScrollFlowLayoutPanel1.Padding = new Padding(3, 0, 0, 0);
            noAutoScrollFlowLayoutPanel1.Size = new Size(431, 378);
            noAutoScrollFlowLayoutPanel1.TabIndex = 6;
            noAutoScrollFlowLayoutPanel1.WrapContents = false;
            // 
            // receiptsWithCFBindingSource
            // 
            receiptsWithCFBindingSource.DataSource = typeof(ScoutProfiles.Receiving.ReceiptsWithCF);
            // 
            // ReceivingReportsUC
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(noAutoScrollFlowLayoutPanel1);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            ForeColor = Color.LightGray;
            Name = "ReceivingReportsUC";
            Size = new Size(477, 498);
            panel1.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel2.ResumeLayout(false);
            AllReports_Panel.ResumeLayout(false);
            AllReports_Panel.PerformLayout();
            noAutoScrollFlowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)receiptsWithCFBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private Label HeaderLbl;
        private Panel panel5;
        private Button MergeReportBtn;
        private Forms.NoAutoScrollablePanel AllReports_Panel;
        private MaskedTextBox All_EndDateMaskBox;
        private ComboBox All_EndDateCbBox;
        private ComboBox All_StartDateCbBox;
        private Label label2;
        private Label label1;
        private MaskedTextBox All_StartDateMaskedBox;
        private TextBox All_ReceiptTxtBox;
        private Label label5;
        private Forms.NoAutoScrollFlowLayoutPanel noAutoScrollFlowLayoutPanel1;
        private Label AllReportsHeader;
        private Button CloseBtn;
        private Button ReceiptsCfExtractBtn;
        private BindingSource receiptsWithCFBindingSource;
    }
}
