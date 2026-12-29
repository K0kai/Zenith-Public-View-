namespace ArcherTools_0._0._1.forms.user_controls
{
    partial class DevToolsUC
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
            panel1 = new Panel();
            smartClickerThreshold_nmr = new TextBox();
            findWord_btn = new Button();
            wordToFind_txtbox = new TextBox();
            label2 = new Label();
            return_Btn = new Button();
            mouseSt8track_btn = new Button();
            label1 = new Label();
            label3 = new Label();
            fromFile_btn = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(fromFile_btn);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(smartClickerThreshold_nmr);
            panel1.Controls.Add(findWord_btn);
            panel1.Controls.Add(wordToFind_txtbox);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(return_Btn);
            panel1.Controls.Add(mouseSt8track_btn);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 113);
            panel1.Name = "panel1";
            panel1.Size = new Size(428, 251);
            panel1.TabIndex = 0;
            // 
            // smartClickerThreshold_nmr
            // 
            smartClickerThreshold_nmr.BackColor = Color.FromArgb(54, 54, 54);
            smartClickerThreshold_nmr.BorderStyle = BorderStyle.FixedSingle;
            smartClickerThreshold_nmr.ForeColor = Color.LightGray;
            smartClickerThreshold_nmr.Location = new Point(92, 87);
            smartClickerThreshold_nmr.Name = "smartClickerThreshold_nmr";
            smartClickerThreshold_nmr.PlaceholderText = "0.75";
            smartClickerThreshold_nmr.Size = new Size(43, 23);
            smartClickerThreshold_nmr.TabIndex = 34;
            // 
            // findWord_btn
            // 
            findWord_btn.Anchor = AnchorStyles.None;
            findWord_btn.AutoSize = true;
            findWord_btn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            findWord_btn.BackColor = SystemColors.ControlDarkDark;
            findWord_btn.BackgroundImageLayout = ImageLayout.None;
            findWord_btn.Cursor = Cursors.Hand;
            findWord_btn.FlatAppearance.BorderColor = SystemColors.GradientInactiveCaption;
            findWord_btn.FlatAppearance.BorderSize = 0;
            findWord_btn.FlatAppearance.MouseOverBackColor = Color.Indigo;
            findWord_btn.FlatStyle = FlatStyle.Flat;
            findWord_btn.ForeColor = SystemColors.ButtonFace;
            findWord_btn.Location = new Point(103, 116);
            findWord_btn.Margin = new Padding(25, 3, 25, 3);
            findWord_btn.Name = "findWord_btn";
            findWord_btn.Size = new Size(40, 25);
            findWord_btn.TabIndex = 33;
            findWord_btn.Text = "Find";
            findWord_btn.UseVisualStyleBackColor = false;
            findWord_btn.Click += findWord_btn_Click;
            // 
            // wordToFind_txtbox
            // 
            wordToFind_txtbox.BackColor = Color.FromArgb(54, 54, 54);
            wordToFind_txtbox.BorderStyle = BorderStyle.FixedSingle;
            wordToFind_txtbox.ForeColor = Color.LightGray;
            wordToFind_txtbox.Location = new Point(9, 87);
            wordToFind_txtbox.Name = "wordToFind_txtbox";
            wordToFind_txtbox.PlaceholderText = "Word to find";
            wordToFind_txtbox.Size = new Size(77, 23);
            wordToFind_txtbox.TabIndex = 31;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.WhiteSmoke;
            label2.Location = new Point(9, 64);
            label2.Name = "label2";
            label2.Size = new Size(126, 20);
            label2.TabIndex = 30;
            label2.Text = "Smart Clicker Test";
            // 
            // return_Btn
            // 
            return_Btn.Anchor = AnchorStyles.None;
            return_Btn.BackColor = SystemColors.ControlDarkDark;
            return_Btn.BackgroundImageLayout = ImageLayout.None;
            return_Btn.Cursor = Cursors.Hand;
            return_Btn.FlatAppearance.BorderColor = SystemColors.GradientInactiveCaption;
            return_Btn.FlatAppearance.BorderSize = 0;
            return_Btn.FlatAppearance.MouseOverBackColor = Color.Indigo;
            return_Btn.FlatStyle = FlatStyle.Flat;
            return_Btn.ForeColor = SystemColors.ButtonFace;
            return_Btn.Location = new Point(174, 213);
            return_Btn.Margin = new Padding(25, 3, 25, 3);
            return_Btn.Name = "return_Btn";
            return_Btn.Size = new Size(85, 25);
            return_Btn.TabIndex = 28;
            return_Btn.Text = "Go back";
            return_Btn.UseVisualStyleBackColor = false;
            return_Btn.Click += return_Btn_Click;
            // 
            // mouseSt8track_btn
            // 
            mouseSt8track_btn.Anchor = AnchorStyles.None;
            mouseSt8track_btn.BackColor = SystemColors.ControlDarkDark;
            mouseSt8track_btn.BackgroundImageLayout = ImageLayout.None;
            mouseSt8track_btn.Cursor = Cursors.Hand;
            mouseSt8track_btn.FlatAppearance.BorderColor = SystemColors.GradientInactiveCaption;
            mouseSt8track_btn.FlatAppearance.BorderSize = 0;
            mouseSt8track_btn.FlatAppearance.MouseOverBackColor = Color.Indigo;
            mouseSt8track_btn.FlatStyle = FlatStyle.Flat;
            mouseSt8track_btn.ForeColor = SystemColors.ButtonFace;
            mouseSt8track_btn.Location = new Point(9, 12);
            mouseSt8track_btn.Margin = new Padding(25, 3, 25, 3);
            mouseSt8track_btn.Name = "mouseSt8track_btn";
            mouseSt8track_btn.Size = new Size(93, 38);
            mouseSt8track_btn.TabIndex = 29;
            mouseSt8track_btn.Text = "Mouse State Tracking";
            mouseSt8track_btn.UseVisualStyleBackColor = false;
            mouseSt8track_btn.Click += mouseSt8track_btn_Click;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Lavender;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(428, 38);
            label1.TabIndex = 1;
            label1.Text = "Dev Tools";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.WhiteSmoke;
            label3.Location = new Point(9, 153);
            label3.Name = "label3";
            label3.Size = new Size(132, 20);
            label3.TabIndex = 35;
            label3.Text = "Text from PDF Test";
            // 
            // fromFile_btn
            // 
            fromFile_btn.Anchor = AnchorStyles.None;
            fromFile_btn.AutoSize = true;
            fromFile_btn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            fromFile_btn.BackColor = SystemColors.ControlDarkDark;
            fromFile_btn.BackgroundImageLayout = ImageLayout.None;
            fromFile_btn.Cursor = Cursors.Hand;
            fromFile_btn.FlatAppearance.BorderColor = SystemColors.GradientInactiveCaption;
            fromFile_btn.FlatAppearance.BorderSize = 0;
            fromFile_btn.FlatAppearance.MouseOverBackColor = Color.Indigo;
            fromFile_btn.FlatStyle = FlatStyle.Flat;
            fromFile_btn.ForeColor = SystemColors.ButtonFace;
            fromFile_btn.Location = new Point(36, 187);
            fromFile_btn.Margin = new Padding(25, 3, 25, 3);
            fromFile_btn.Name = "fromFile_btn";
            fromFile_btn.Size = new Size(66, 25);
            fromFile_btn.TabIndex = 36;
            fromFile_btn.Text = "From File";
            fromFile_btn.UseVisualStyleBackColor = false;
            fromFile_btn.Click += fromFile_btn_Click;
            // 
            // DevToolsUC
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            Controls.Add(label1);
            Controls.Add(panel1);
            ForeColor = Color.LightGray;
            Name = "DevToolsUC";
            Size = new Size(428, 364);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Button mouseSt8track_btn;
        private Button return_Btn;
        private TextBox wordToFind_txtbox;
        private Label label2;
        private Button findWord_btn;
        private TextBox smartClickerThreshold_nmr;
        private Label label3;
        private Button fromFile_btn;
    }
}
