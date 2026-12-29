namespace Scout
{
    partial class Main
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            TopPanel = new Panel();
            UserControlLoadPanel = new Panel();
            ReportsPicBox = new PictureBox();
            ArcheryPicBox = new PictureBox();
            label1 = new Label();
            LeftPanel = new Panel();
            RightPanel = new Panel();
            BottomPanel = new Panel();
            ServerConnectionStatusLbl = new Label();
            ButtonsFlowPanel = new FlowLayoutPanel();
            RequestAccessBtn = new Button();
            UserReportBtn = new Button();
            ReceivingReportBtn = new Button();
            EmailsBtn = new Button();
            TopPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ReportsPicBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ArcheryPicBox).BeginInit();
            BottomPanel.SuspendLayout();
            ButtonsFlowPanel.SuspendLayout();
            SuspendLayout();
            // 
            // TopPanel
            // 
            TopPanel.BackColor = Color.Transparent;
            TopPanel.Controls.Add(UserControlLoadPanel);
            TopPanel.Controls.Add(ReportsPicBox);
            TopPanel.Controls.Add(ArcheryPicBox);
            TopPanel.Controls.Add(label1);
            TopPanel.Dock = DockStyle.Top;
            TopPanel.Location = new Point(0, 0);
            TopPanel.Name = "TopPanel";
            TopPanel.Size = new Size(499, 100);
            TopPanel.TabIndex = 0;
            // 
            // UserControlLoadPanel
            // 
            UserControlLoadPanel.Location = new Point(10, 100);
            UserControlLoadPanel.Name = "UserControlLoadPanel";
            UserControlLoadPanel.Size = new Size(477, 405);
            UserControlLoadPanel.TabIndex = 2;
            // 
            // ReportsPicBox
            // 
            ReportsPicBox.Anchor = AnchorStyles.Top;
            ReportsPicBox.Image = Resources.IconResources.Report_Icon;
            ReportsPicBox.Location = new Point(249, 44);
            ReportsPicBox.Name = "ReportsPicBox";
            ReportsPicBox.Size = new Size(29, 23);
            ReportsPicBox.SizeMode = PictureBoxSizeMode.Zoom;
            ReportsPicBox.TabIndex = 2;
            ReportsPicBox.TabStop = false;
            // 
            // ArcheryPicBox
            // 
            ArcheryPicBox.Anchor = AnchorStyles.Top;
            ArcheryPicBox.Image = Resources.IconResources.Archery_Icon;
            ArcheryPicBox.Location = new Point(218, 12);
            ArcheryPicBox.Name = "ArcheryPicBox";
            ArcheryPicBox.Size = new Size(48, 46);
            ArcheryPicBox.SizeMode = PictureBoxSizeMode.Zoom;
            ArcheryPicBox.TabIndex = 1;
            ArcheryPicBox.TabStop = false;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.WhiteSmoke;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(499, 58);
            label1.TabIndex = 0;
            label1.Text = "A r c h e r                 R e p o r t s";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LeftPanel
            // 
            LeftPanel.Dock = DockStyle.Left;
            LeftPanel.Location = new Point(0, 100);
            LeftPanel.Name = "LeftPanel";
            LeftPanel.Size = new Size(10, 531);
            LeftPanel.TabIndex = 1;
            // 
            // RightPanel
            // 
            RightPanel.Dock = DockStyle.Right;
            RightPanel.Location = new Point(489, 100);
            RightPanel.Name = "RightPanel";
            RightPanel.Size = new Size(10, 531);
            RightPanel.TabIndex = 2;
            // 
            // BottomPanel
            // 
            BottomPanel.Controls.Add(ServerConnectionStatusLbl);
            BottomPanel.Dock = DockStyle.Bottom;
            BottomPanel.Location = new Point(10, 600);
            BottomPanel.Name = "BottomPanel";
            BottomPanel.Size = new Size(479, 31);
            BottomPanel.TabIndex = 1;
            // 
            // ServerConnectionStatusLbl
            // 
            ServerConnectionStatusLbl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            ServerConnectionStatusLbl.Font = new Font("Segoe UI", 9F, FontStyle.Underline, GraphicsUnit.Point, 0);
            ServerConnectionStatusLbl.Location = new Point(155, 13);
            ServerConnectionStatusLbl.Name = "ServerConnectionStatusLbl";
            ServerConnectionStatusLbl.Size = new Size(189, 18);
            ServerConnectionStatusLbl.TabIndex = 2;
            ServerConnectionStatusLbl.Text = "Server Connection: Offline";
            ServerConnectionStatusLbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ButtonsFlowPanel
            // 
            ButtonsFlowPanel.Anchor = AnchorStyles.Top;
            ButtonsFlowPanel.Controls.Add(RequestAccessBtn);
            ButtonsFlowPanel.Controls.Add(UserReportBtn);
            ButtonsFlowPanel.Controls.Add(ReceivingReportBtn);
            ButtonsFlowPanel.Controls.Add(EmailsBtn);
            ButtonsFlowPanel.FlowDirection = FlowDirection.TopDown;
            ButtonsFlowPanel.Location = new Point(10, 100);
            ButtonsFlowPanel.Name = "ButtonsFlowPanel";
            ButtonsFlowPanel.Padding = new Padding(190, 25, 190, 50);
            ButtonsFlowPanel.Size = new Size(477, 497);
            ButtonsFlowPanel.TabIndex = 3;
            // 
            // RequestAccessBtn
            // 
            RequestAccessBtn.AutoSize = true;
            RequestAccessBtn.FlatStyle = FlatStyle.Flat;
            RequestAccessBtn.Location = new Point(193, 25);
            RequestAccessBtn.Margin = new Padding(3, 0, 3, 15);
            RequestAccessBtn.Name = "RequestAccessBtn";
            RequestAccessBtn.Size = new Size(100, 27);
            RequestAccessBtn.TabIndex = 0;
            RequestAccessBtn.Text = "Request Access";
            RequestAccessBtn.UseVisualStyleBackColor = true;
            RequestAccessBtn.Click += RequestAccessBtn_Click;
            // 
            // UserReportBtn
            // 
            UserReportBtn.AutoSize = true;
            UserReportBtn.Enabled = false;
            UserReportBtn.FlatStyle = FlatStyle.Flat;
            UserReportBtn.Location = new Point(193, 70);
            UserReportBtn.Margin = new Padding(3, 3, 3, 15);
            UserReportBtn.Name = "UserReportBtn";
            UserReportBtn.Size = new Size(100, 27);
            UserReportBtn.TabIndex = 1;
            UserReportBtn.Tag = "ConnectionRequired";
            UserReportBtn.Text = "User Report";
            UserReportBtn.UseVisualStyleBackColor = true;
            UserReportBtn.Visible = false;
            UserReportBtn.Click += HourlyUserReportBtn_Click;
            // 
            // ReceivingReportBtn
            // 
            ReceivingReportBtn.AutoSize = true;
            ReceivingReportBtn.Enabled = false;
            ReceivingReportBtn.FlatStyle = FlatStyle.Flat;
            ReceivingReportBtn.Location = new Point(193, 115);
            ReceivingReportBtn.Margin = new Padding(3, 3, 3, 15);
            ReceivingReportBtn.Name = "ReceivingReportBtn";
            ReceivingReportBtn.Size = new Size(108, 27);
            ReceivingReportBtn.TabIndex = 2;
            ReceivingReportBtn.Tag = "ConnectionRequired";
            ReceivingReportBtn.Text = "Receiving Report";
            ReceivingReportBtn.UseVisualStyleBackColor = true;
            ReceivingReportBtn.Visible = false;
            ReceivingReportBtn.Click += ReceivingReportBtn_Click;
            // 
            // EmailsBtn
            // 
            EmailsBtn.AutoSize = true;
            EmailsBtn.Enabled = false;
            EmailsBtn.FlatStyle = FlatStyle.Flat;
            EmailsBtn.Location = new Point(193, 160);
            EmailsBtn.Margin = new Padding(3, 3, 3, 15);
            EmailsBtn.Name = "EmailsBtn";
            EmailsBtn.Size = new Size(100, 27);
            EmailsBtn.TabIndex = 3;
            EmailsBtn.Tag = "ConnectionRequired";
            EmailsBtn.Text = "Email";
            EmailsBtn.UseVisualStyleBackColor = true;
            EmailsBtn.Visible = false;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 24, 24);
            ClientSize = new Size(499, 631);
            Controls.Add(BottomPanel);
            Controls.Add(ButtonsFlowPanel);
            Controls.Add(RightPanel);
            Controls.Add(LeftPanel);
            Controls.Add(TopPanel);
            ForeColor = Color.LightGray;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Main";
            Text = "Scout";
            TopPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)ReportsPicBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)ArcheryPicBox).EndInit();
            BottomPanel.ResumeLayout(false);
            ButtonsFlowPanel.ResumeLayout(false);
            ButtonsFlowPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel TopPanel;
        private Panel LeftPanel;
        private Label label1;
        private Panel RightPanel;
        private Panel BottomPanel;
        private FlowLayoutPanel ButtonsFlowPanel;
        private PictureBox ReportsPicBox;
        private PictureBox ArcheryPicBox;
        private Button RequestAccessBtn;
        private Button UserReportBtn;
        private Panel UserControlLoadPanel;
        private Label ServerConnectionStatusLbl;
        private Button ReceivingReportBtn;
        private Button EmailsBtn;
    }
}
