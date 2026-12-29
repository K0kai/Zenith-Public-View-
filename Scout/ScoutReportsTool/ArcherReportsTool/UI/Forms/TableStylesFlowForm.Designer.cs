namespace Scout.UI.Forms
{
    partial class TableStylesFlowForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            TopPanel = new Panel();
            TableStylesLbl = new Label();
            LeftPanel = new Panel();
            RightPanel = new Panel();
            BottomPanel = new Panel();
            LoadingBarPanel = new Panel();
            StylesProgBar = new ProgressBar();
            LoadingStatusLbl = new Label();
            TableFlowLayoutPanel = new NoAutoScrollFlowLayoutPanel();
            label1 = new Label();
            TopPanel.SuspendLayout();
            BottomPanel.SuspendLayout();
            LoadingBarPanel.SuspendLayout();
            SuspendLayout();
            // 
            // TopPanel
            // 
            TopPanel.BorderStyle = BorderStyle.FixedSingle;
            TopPanel.Controls.Add(TableStylesLbl);
            TopPanel.Dock = DockStyle.Top;
            TopPanel.Location = new Point(0, 0);
            TopPanel.Name = "TopPanel";
            TopPanel.Size = new Size(584, 51);
            TopPanel.TabIndex = 0;
            // 
            // TableStylesLbl
            // 
            TableStylesLbl.Dock = DockStyle.Top;
            TableStylesLbl.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TableStylesLbl.Location = new Point(0, 0);
            TableStylesLbl.Name = "TableStylesLbl";
            TableStylesLbl.Size = new Size(582, 34);
            TableStylesLbl.TabIndex = 0;
            TableStylesLbl.Text = "Table Styles";
            TableStylesLbl.TextAlign = ContentAlignment.TopCenter;
            // 
            // LeftPanel
            // 
            LeftPanel.BorderStyle = BorderStyle.FixedSingle;
            LeftPanel.Dock = DockStyle.Left;
            LeftPanel.Location = new Point(0, 51);
            LeftPanel.Name = "LeftPanel";
            LeftPanel.Size = new Size(14, 398);
            LeftPanel.TabIndex = 1;
            // 
            // RightPanel
            // 
            RightPanel.BorderStyle = BorderStyle.FixedSingle;
            RightPanel.Dock = DockStyle.Right;
            RightPanel.Location = new Point(562, 51);
            RightPanel.Name = "RightPanel";
            RightPanel.Size = new Size(22, 398);
            RightPanel.TabIndex = 2;
            // 
            // BottomPanel
            // 
            BottomPanel.BorderStyle = BorderStyle.FixedSingle;
            BottomPanel.Controls.Add(LoadingBarPanel);
            BottomPanel.Dock = DockStyle.Bottom;
            BottomPanel.Location = new Point(14, 390);
            BottomPanel.Name = "BottomPanel";
            BottomPanel.Size = new Size(548, 59);
            BottomPanel.TabIndex = 1;
            // 
            // LoadingBarPanel
            // 
            LoadingBarPanel.Anchor = AnchorStyles.Top;
            LoadingBarPanel.Controls.Add(label1);
            LoadingBarPanel.Controls.Add(StylesProgBar);
            LoadingBarPanel.Controls.Add(LoadingStatusLbl);
            LoadingBarPanel.Location = new Point(72, -1);
            LoadingBarPanel.Name = "LoadingBarPanel";
            LoadingBarPanel.Size = new Size(412, 59);
            LoadingBarPanel.TabIndex = 2;
            // 
            // StylesProgBar
            // 
            StylesProgBar.Anchor = AnchorStyles.Top;
            StylesProgBar.ForeColor = Color.LightGray;
            StylesProgBar.Location = new Point(133, 6);
            StylesProgBar.Name = "StylesProgBar";
            StylesProgBar.Size = new Size(169, 23);
            StylesProgBar.TabIndex = 0;
            // 
            // LoadingStatusLbl
            // 
            LoadingStatusLbl.Anchor = AnchorStyles.Top;
            LoadingStatusLbl.Location = new Point(3, 6);
            LoadingStatusLbl.Name = "LoadingStatusLbl";
            LoadingStatusLbl.Size = new Size(127, 23);
            LoadingStatusLbl.TabIndex = 1;
            LoadingStatusLbl.Text = "Loading:";
            // 
            // TableFlowLayoutPanel
            // 
            TableFlowLayoutPanel.AutoScroll = true;
            TableFlowLayoutPanel.Dock = DockStyle.Fill;
            TableFlowLayoutPanel.Location = new Point(14, 51);
            TableFlowLayoutPanel.Name = "TableFlowLayoutPanel";
            TableFlowLayoutPanel.Size = new Size(548, 339);
            TableFlowLayoutPanel.TabIndex = 3;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.ForeColor = Color.IndianRed;
            label1.Location = new Point(3, 32);
            label1.Name = "label1";
            label1.Size = new Size(406, 23);
            label1.TabIndex = 2;
            label1.Text = "If this is your first time, note that this will take a while.";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // TableStylesFlowForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 24, 24);
            ClientSize = new Size(584, 449);
            Controls.Add(TableFlowLayoutPanel);
            Controls.Add(BottomPanel);
            Controls.Add(RightPanel);
            Controls.Add(LeftPanel);
            Controls.Add(TopPanel);
            ForeColor = Color.LightGray;
            FormBorderStyle = FormBorderStyle.None;
            Name = "TableStylesFlowForm";
            Text = "Excel Table Styles";
            TopPanel.ResumeLayout(false);
            BottomPanel.ResumeLayout(false);
            LoadingBarPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel TopPanel;
        private Panel RightPanel;
        private Panel LeftPanel;
        private Panel BottomPanel;
        private Label TableStylesLbl;
        private Label LoadingStatusLbl;
        private ProgressBar StylesProgBar;
        private NoAutoScrollFlowLayoutPanel TableFlowLayoutPanel;
        private Panel LoadingBarPanel;
        private Label label1;
    }
}