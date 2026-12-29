namespace ArcherTools_0._0._1.forms
{
    partial class EmailProfileUI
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EmailProfileUI));
            panel1 = new Panel();
            run_Btn = new Button();
            label3 = new Label();
            task_ComboBox = new ComboBox();
            body_TextBox = new TextBox();
            subj_TextBox = new TextBox();
            label2 = new Label();
            cc_TextBox = new TextBox();
            label1 = new Label();
            to_TextBox = new TextBox();
            description_Label = new Label();
            title_Label = new Label();
            profiles_ComboBox = new ComboBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(run_Btn);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(task_ComboBox);
            panel1.Controls.Add(body_TextBox);
            panel1.Controls.Add(subj_TextBox);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(cc_TextBox);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(to_TextBox);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 183);
            panel1.Name = "panel1";
            panel1.Size = new Size(633, 410);
            panel1.TabIndex = 0;
            // 
            // run_Btn
            // 
            run_Btn.BackColor = Color.FromArgb(47, 56, 74);
            run_Btn.BackgroundImageLayout = ImageLayout.None;
            run_Btn.Cursor = Cursors.Hand;
            run_Btn.FlatAppearance.BorderColor = Color.FromArgb(184, 44, 95);
            run_Btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(184, 44, 95);
            run_Btn.FlatStyle = FlatStyle.Flat;
            run_Btn.ForeColor = SystemColors.ButtonFace;
            run_Btn.Location = new Point(264, 364);
            run_Btn.Margin = new Padding(25, 3, 25, 3);
            run_Btn.Name = "run_Btn";
            run_Btn.Size = new Size(51, 22);
            run_Btn.TabIndex = 14;
            run_Btn.Text = "Run";
            run_Btn.UseVisualStyleBackColor = false;
            run_Btn.Click += run_BtnClick;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F);
            label3.ForeColor = Color.Lavender;
            label3.Location = new Point(527, 364);
            label3.Name = "label3";
            label3.Size = new Size(103, 17);
            label3.TabIndex = 13;
            label3.Text = "Associated Task:";
            // 
            // task_ComboBox
            // 
            task_ComboBox.BackColor = Color.FromArgb(47, 56, 74);
            task_ComboBox.FlatStyle = FlatStyle.Flat;
            task_ComboBox.ForeColor = Color.Lavender;
            task_ComboBox.FormattingEnabled = true;
            task_ComboBox.ImeMode = ImeMode.NoControl;
            task_ComboBox.Location = new Point(533, 384);
            task_ComboBox.Name = "task_ComboBox";
            task_ComboBox.Size = new Size(88, 23);
            task_ComboBox.TabIndex = 12;
            task_ComboBox.Text = "None";
            // 
            // body_TextBox
            // 
            body_TextBox.BackColor = Color.FromArgb(47, 56, 74);
            body_TextBox.BorderStyle = BorderStyle.FixedSingle;
            body_TextBox.ForeColor = Color.Lavender;
            body_TextBox.Location = new Point(57, 151);
            body_TextBox.Multiline = true;
            body_TextBox.Name = "body_TextBox";
            body_TextBox.PlaceholderText = "Type your message and drop files here";
            body_TextBox.Size = new Size(460, 206);
            body_TextBox.TabIndex = 5;
            // 
            // subj_TextBox
            // 
            subj_TextBox.BackColor = Color.FromArgb(47, 56, 74);
            subj_TextBox.BorderStyle = BorderStyle.FixedSingle;
            subj_TextBox.ForeColor = Color.Lavender;
            subj_TextBox.Location = new Point(57, 101);
            subj_TextBox.Name = "subj_TextBox";
            subj_TextBox.PlaceholderText = "Subject";
            subj_TextBox.Size = new Size(460, 23);
            subj_TextBox.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F);
            label2.ForeColor = Color.Lavender;
            label2.Location = new Point(23, 63);
            label2.Name = "label2";
            label2.Size = new Size(25, 17);
            label2.TabIndex = 3;
            label2.Text = "Cc:";
            // 
            // cc_TextBox
            // 
            cc_TextBox.BackColor = Color.FromArgb(47, 56, 74);
            cc_TextBox.BorderStyle = BorderStyle.FixedSingle;
            cc_TextBox.ForeColor = Color.Lavender;
            cc_TextBox.Location = new Point(57, 61);
            cc_TextBox.Name = "cc_TextBox";
            cc_TextBox.Size = new Size(460, 23);
            cc_TextBox.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F);
            label1.ForeColor = Color.Lavender;
            label1.Location = new Point(23, 20);
            label1.Name = "label1";
            label1.Size = new Size(25, 17);
            label1.TabIndex = 1;
            label1.Text = "To:";
            // 
            // to_TextBox
            // 
            to_TextBox.BackColor = Color.FromArgb(47, 56, 74);
            to_TextBox.BorderStyle = BorderStyle.FixedSingle;
            to_TextBox.ForeColor = Color.Lavender;
            to_TextBox.Location = new Point(57, 18);
            to_TextBox.Name = "to_TextBox";
            to_TextBox.Size = new Size(460, 23);
            to_TextBox.TabIndex = 0;
            // 
            // description_Label
            // 
            description_Label.Dock = DockStyle.Top;
            description_Label.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            description_Label.ForeColor = Color.Lavender;
            description_Label.Location = new Point(0, 72);
            description_Label.Name = "description_Label";
            description_Label.Size = new Size(633, 27);
            description_Label.TabIndex = 10;
            description_Label.Text = "UI For managing and creating email templates";
            description_Label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // title_Label
            // 
            title_Label.Dock = DockStyle.Top;
            title_Label.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            title_Label.ForeColor = Color.FromArgb(184, 44, 95);
            title_Label.Location = new Point(0, 0);
            title_Label.Name = "title_Label";
            title_Label.Size = new Size(633, 72);
            title_Label.TabIndex = 9;
            title_Label.Text = "Email Profiles UI";
            title_Label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // profiles_ComboBox
            // 
            profiles_ComboBox.BackColor = Color.FromArgb(47, 56, 74);
            profiles_ComboBox.FlatStyle = FlatStyle.Flat;
            profiles_ComboBox.ForeColor = Color.Lavender;
            profiles_ComboBox.FormattingEnabled = true;
            profiles_ComboBox.ImeMode = ImeMode.NoControl;
            profiles_ComboBox.Location = new Point(12, 154);
            profiles_ComboBox.Name = "profiles_ComboBox";
            profiles_ComboBox.Size = new Size(121, 23);
            profiles_ComboBox.TabIndex = 11;
            profiles_ComboBox.Text = "Profiles";
            // 
            // EmailProfileUI
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(36, 42, 54);
            ClientSize = new Size(633, 593);
            Controls.Add(profiles_ComboBox);
            Controls.Add(description_Label);
            Controls.Add(title_Label);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "EmailProfileUI";
            Text = "Email Profiles";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TextBox to_TextBox;
        private Label description_Label;
        private Label title_Label;
        private ComboBox profiles_ComboBox;
        private TextBox body_TextBox;
        private TextBox subj_TextBox;
        private Label label2;
        private TextBox cc_TextBox;
        private Label label3;
        private ComboBox task_ComboBox;
        private Button run_Btn;
    }
}