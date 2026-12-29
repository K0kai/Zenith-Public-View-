namespace ArcherTools_0._0._1.forms
{
    partial class ReceivingRulesGUI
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
            description_Label = new Label();
            title_Label = new Label();
            panel1 = new Panel();
            RulesFlowLayoutPanel = new FlowLayoutPanel();
            TestRule = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            textBox2 = new TextBox();
            comboBox1 = new ComboBox();
            panel4 = new Panel();
            textBox1 = new TextBox();
            button1 = new Button();
            panel3 = new Panel();
            InsertRuleBtn = new Button();
            panel1.SuspendLayout();
            RulesFlowLayoutPanel.SuspendLayout();
            TestRule.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // description_Label
            // 
            description_Label.Dock = DockStyle.Top;
            description_Label.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            description_Label.ForeColor = Color.Lavender;
            description_Label.Location = new Point(0, 44);
            description_Label.Name = "description_Label";
            description_Label.Size = new Size(493, 25);
            description_Label.TabIndex = 10;
            description_Label.Text = "Description";
            description_Label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // title_Label
            // 
            title_Label.Dock = DockStyle.Top;
            title_Label.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            title_Label.ForeColor = Color.Lavender;
            title_Label.Location = new Point(0, 0);
            title_Label.Name = "title_Label";
            title_Label.Size = new Size(493, 44);
            title_Label.TabIndex = 9;
            title_Label.Text = "Title";
            title_Label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.AutoScroll = true;
            panel1.Controls.Add(RulesFlowLayoutPanel);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 156);
            panel1.Name = "panel1";
            panel1.Size = new Size(493, 320);
            panel1.TabIndex = 11;
            // 
            // RulesFlowLayoutPanel
            // 
            RulesFlowLayoutPanel.AutoScroll = true;
            RulesFlowLayoutPanel.Controls.Add(TestRule);
            RulesFlowLayoutPanel.Dock = DockStyle.Fill;
            RulesFlowLayoutPanel.FlowDirection = FlowDirection.TopDown;
            RulesFlowLayoutPanel.Location = new Point(0, 0);
            RulesFlowLayoutPanel.Name = "RulesFlowLayoutPanel";
            RulesFlowLayoutPanel.Size = new Size(493, 320);
            RulesFlowLayoutPanel.TabIndex = 0;
            RulesFlowLayoutPanel.WrapContents = false;
            // 
            // TestRule
            // 
            TestRule.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            TestRule.BorderStyle = BorderStyle.FixedSingle;
            TestRule.Controls.Add(flowLayoutPanel1);
            TestRule.Controls.Add(panel4);
            TestRule.Location = new Point(3, 3);
            TestRule.Name = "TestRule";
            TestRule.Size = new Size(487, 180);
            TestRule.TabIndex = 0;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Controls.Add(textBox2);
            flowLayoutPanel1.Controls.Add(comboBox1);
            flowLayoutPanel1.Dock = DockStyle.Bottom;
            flowLayoutPanel1.Location = new Point(0, 32);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(485, 146);
            flowLayoutPanel1.TabIndex = 3;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(3, 3);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 0;
            // 
            // comboBox1
            // 
            comboBox1.BackColor = Color.FromArgb(32, 32, 32);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(109, 3);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 1;
            // 
            // panel4
            // 
            panel4.Controls.Add(textBox1);
            panel4.Controls.Add(button1);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(0, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(485, 26);
            panel4.TabIndex = 2;
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            textBox1.BackColor = Color.FromArgb(36, 42, 54);
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.ForeColor = Color.WhiteSmoke;
            textBox1.Location = new Point(191, 0);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 16);
            textBox1.TabIndex = 1;
            textBox1.Text = "Title";
            textBox1.TextAlign = HorizontalAlignment.Center;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button1.BackColor = Color.Transparent;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.IndianRed;
            button1.Location = new Point(458, 0);
            button1.Name = "button1";
            button1.Size = new Size(28, 25);
            button1.TabIndex = 0;
            button1.Text = "X";
            button1.UseVisualStyleBackColor = false;
            // 
            // panel3
            // 
            panel3.Controls.Add(InsertRuleBtn);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 69);
            panel3.Name = "panel3";
            panel3.Size = new Size(493, 31);
            panel3.TabIndex = 12;
            // 
            // InsertRuleBtn
            // 
            InsertRuleBtn.BackColor = Color.Transparent;
            InsertRuleBtn.FlatStyle = FlatStyle.Flat;
            InsertRuleBtn.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            InsertRuleBtn.ForeColor = Color.DarkSeaGreen;
            InsertRuleBtn.Location = new Point(3, 3);
            InsertRuleBtn.Name = "InsertRuleBtn";
            InsertRuleBtn.Size = new Size(25, 25);
            InsertRuleBtn.TabIndex = 1;
            InsertRuleBtn.Text = "+";
            InsertRuleBtn.TextAlign = ContentAlignment.TopRight;
            InsertRuleBtn.UseVisualStyleBackColor = false;
            InsertRuleBtn.Click += AddRule_Click;
            // 
            // ReceivingRulesGUI
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(36, 42, 54);
            ClientSize = new Size(493, 476);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Controls.Add(description_Label);
            Controls.Add(title_Label);
            ForeColor = Color.WhiteSmoke;
            Name = "ReceivingRulesGUI";
            Text = "Receiving Rules";
            panel1.ResumeLayout(false);
            RulesFlowLayoutPanel.ResumeLayout(false);
            TestRule.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label description_Label;
        private Label title_Label;
        private Panel panel1;
        private FlowLayoutPanel RulesFlowLayoutPanel;
        private Panel TestRule;
        private Button button1;
        private Panel panel3;
        private Button InsertRuleBtn;
        private Panel panel4;
        private TextBox textBox1;
        private FlowLayoutPanel flowLayoutPanel1;
        private TextBox textBox2;
        private ComboBox comboBox1;
    }
}