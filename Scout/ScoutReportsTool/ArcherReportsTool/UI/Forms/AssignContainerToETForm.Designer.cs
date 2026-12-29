namespace Scout.UI.Forms
{
    partial class AssignContainerToETForm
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
            RightPanel = new Panel();
            LeftPanel = new Panel();
            BottomPanel = new Panel();
            TopPanel = new Panel();
            HeaderLbl = new Label();
            ETListFlowLayout = new NoAutoScrollFlowLayoutPanel();
            noAutoScrollFlowLayoutPanel1 = new NoAutoScrollFlowLayoutPanel();
            ET_Template = new Label();
            textBox1 = new TextBox();
            TopPanel.SuspendLayout();
            ETListFlowLayout.SuspendLayout();
            noAutoScrollFlowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // RightPanel
            // 
            RightPanel.Dock = DockStyle.Right;
            RightPanel.Location = new Point(513, 47);
            RightPanel.Name = "RightPanel";
            RightPanel.Size = new Size(29, 348);
            RightPanel.TabIndex = 7;
            // 
            // LeftPanel
            // 
            LeftPanel.Dock = DockStyle.Left;
            LeftPanel.Location = new Point(0, 47);
            LeftPanel.Name = "LeftPanel";
            LeftPanel.Size = new Size(29, 348);
            LeftPanel.TabIndex = 6;
            // 
            // BottomPanel
            // 
            BottomPanel.Dock = DockStyle.Bottom;
            BottomPanel.Location = new Point(0, 395);
            BottomPanel.Name = "BottomPanel";
            BottomPanel.Size = new Size(542, 47);
            BottomPanel.TabIndex = 5;
            // 
            // TopPanel
            // 
            TopPanel.Controls.Add(HeaderLbl);
            TopPanel.Dock = DockStyle.Top;
            TopPanel.Location = new Point(0, 0);
            TopPanel.Name = "TopPanel";
            TopPanel.Size = new Size(542, 47);
            TopPanel.TabIndex = 4;
            // 
            // HeaderLbl
            // 
            HeaderLbl.BackColor = Color.Transparent;
            HeaderLbl.Dock = DockStyle.Top;
            HeaderLbl.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            HeaderLbl.ForeColor = Color.WhiteSmoke;
            HeaderLbl.Location = new Point(0, 0);
            HeaderLbl.Name = "HeaderLbl";
            HeaderLbl.Size = new Size(542, 28);
            HeaderLbl.TabIndex = 3;
            HeaderLbl.Text = "Assign a container to each ET";
            HeaderLbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ETListFlowLayout
            // 
            ETListFlowLayout.Controls.Add(noAutoScrollFlowLayoutPanel1);
            ETListFlowLayout.Dock = DockStyle.Fill;
            ETListFlowLayout.Location = new Point(29, 47);
            ETListFlowLayout.Name = "ETListFlowLayout";
            ETListFlowLayout.Size = new Size(484, 348);
            ETListFlowLayout.TabIndex = 8;
            // 
            // noAutoScrollFlowLayoutPanel1
            // 
            noAutoScrollFlowLayoutPanel1.Controls.Add(ET_Template);
            noAutoScrollFlowLayoutPanel1.Controls.Add(textBox1);
            noAutoScrollFlowLayoutPanel1.Location = new Point(3, 3);
            noAutoScrollFlowLayoutPanel1.Name = "noAutoScrollFlowLayoutPanel1";
            noAutoScrollFlowLayoutPanel1.Padding = new Padding(20, 30, 0, 0);
            noAutoScrollFlowLayoutPanel1.Size = new Size(481, 81);
            noAutoScrollFlowLayoutPanel1.TabIndex = 0;
            // 
            // ET_Template
            // 
            ET_Template.AutoSize = true;
            ET_Template.Font = new Font("Segoe UI", 11F);
            ET_Template.Location = new Point(23, 30);
            ET_Template.Name = "ET_Template";
            ET_Template.Padding = new Padding(0, 0, 30, 0);
            ET_Template.Size = new Size(111, 20);
            ET_Template.TabIndex = 22;
            ET_Template.Text = "ET# 22222:";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(36, 36, 36);
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.CharacterCasing = CharacterCasing.Upper;
            textBox1.ForeColor = Color.LightGray;
            textBox1.Location = new Point(140, 33);
            textBox1.Name = "textBox1";
            textBox1.ScrollBars = ScrollBars.Vertical;
            textBox1.Size = new Size(124, 23);
            textBox1.TabIndex = 23;
            // 
            // AssignContainerToETForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 24, 24);
            ClientSize = new Size(542, 442);
            Controls.Add(ETListFlowLayout);
            Controls.Add(RightPanel);
            Controls.Add(LeftPanel);
            Controls.Add(BottomPanel);
            Controls.Add(TopPanel);
            ForeColor = Color.LightGray;
            FormBorderStyle = FormBorderStyle.None;
            Name = "AssignContainerToETForm";
            Text = "Assign a container to this ET";
            TopPanel.ResumeLayout(false);
            ETListFlowLayout.ResumeLayout(false);
            noAutoScrollFlowLayoutPanel1.ResumeLayout(false);
            noAutoScrollFlowLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel RightPanel;
        private Panel LeftPanel;
        private Panel BottomPanel;
        private Panel TopPanel;
        private Label HeaderLbl;
        private NoAutoScrollFlowLayoutPanel ETListFlowLayout;
        private NoAutoScrollFlowLayoutPanel noAutoScrollFlowLayoutPanel1;
        private Label ET_Template;
        private TextBox textBox1;
    }
}