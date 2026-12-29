namespace ArcherTools_0._0._1.forms.user_controls
{
    partial class ConfigurationStandaloneUC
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
            itemValues_Box = new TextBox();
            panel1 = new Panel();
            importbox = new PictureBox();
            returnBtn = new Button();
            beginBtn = new Button();
            label2 = new Label();
            label1 = new Label();
            owner_TxtBox = new TextBox();
            description_Label = new Label();
            title_Label = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)importbox).BeginInit();
            SuspendLayout();
            // 
            // itemValues_Box
            // 
            itemValues_Box.BackColor = Color.FromArgb(40, 40, 40);
            itemValues_Box.Cursor = Cursors.IBeam;
            itemValues_Box.ForeColor = Color.GhostWhite;
            itemValues_Box.Location = new Point(3, 102);
            itemValues_Box.Multiline = true;
            itemValues_Box.Name = "itemValues_Box";
            itemValues_Box.PlaceholderText = "ITEM-CODE ; 24PC,12PC";
            itemValues_Box.ScrollBars = ScrollBars.Vertical;
            itemValues_Box.Size = new Size(345, 193);
            itemValues_Box.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(importbox);
            panel1.Controls.Add(returnBtn);
            panel1.Controls.Add(beginBtn);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(owner_TxtBox);
            panel1.Controls.Add(itemValues_Box);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 153);
            panel1.Name = "panel1";
            panel1.Size = new Size(363, 347);
            panel1.TabIndex = 2;
            // 
            // importbox
            // 
            importbox.BackColor = Color.Transparent;
            importbox.Cursor = Cursors.Hand;
            importbox.Image = Properties.Resources.import;
            importbox.Location = new Point(325, 74);
            importbox.Name = "importbox";
            importbox.Size = new Size(21, 22);
            importbox.SizeMode = PictureBoxSizeMode.StretchImage;
            importbox.TabIndex = 36;
            importbox.TabStop = false;
            importbox.Click += importbox_Click;
            // 
            // returnBtn
            // 
            returnBtn.AutoSize = true;
            returnBtn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            returnBtn.BackColor = SystemColors.ControlDarkDark;
            returnBtn.BackgroundImageLayout = ImageLayout.None;
            returnBtn.Cursor = Cursors.Hand;
            returnBtn.FlatAppearance.BorderColor = SystemColors.GradientInactiveCaption;
            returnBtn.FlatAppearance.BorderSize = 0;
            returnBtn.FlatAppearance.MouseOverBackColor = SystemColors.ControlDark;
            returnBtn.FlatStyle = FlatStyle.Flat;
            returnBtn.ForeColor = SystemColors.ButtonFace;
            returnBtn.Location = new Point(25, 312);
            returnBtn.Margin = new Padding(25, 3, 25, 3);
            returnBtn.Name = "returnBtn";
            returnBtn.Size = new Size(68, 25);
            returnBtn.TabIndex = 19;
            returnBtn.Text = "<- Return";
            returnBtn.UseVisualStyleBackColor = false;
            returnBtn.Click += return_Click;
            // 
            // beginBtn
            // 
            beginBtn.AutoSize = true;
            beginBtn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            beginBtn.BackColor = SystemColors.ControlDarkDark;
            beginBtn.BackgroundImageLayout = ImageLayout.None;
            beginBtn.Cursor = Cursors.Hand;
            beginBtn.FlatAppearance.BorderColor = SystemColors.GradientInactiveCaption;
            beginBtn.FlatAppearance.BorderSize = 0;
            beginBtn.FlatAppearance.MouseOverBackColor = SystemColors.ControlDark;
            beginBtn.FlatStyle = FlatStyle.Flat;
            beginBtn.ForeColor = SystemColors.ButtonFace;
            beginBtn.Location = new Point(143, 312);
            beginBtn.Margin = new Padding(25, 3, 25, 3);
            beginBtn.Name = "beginBtn";
            beginBtn.Size = new Size(47, 25);
            beginBtn.TabIndex = 18;
            beginBtn.Text = "Begin";
            beginBtn.UseVisualStyleBackColor = false;
            beginBtn.Click += beginBtn_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.GhostWhite;
            label2.Location = new Point(3, 77);
            label2.Name = "label2";
            label2.Size = new Size(124, 21);
            label2.TabIndex = 4;
            label2.Text = "Item ; CFG Code:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.GhostWhite;
            label1.Location = new Point(3, 27);
            label1.Name = "label1";
            label1.Size = new Size(60, 21);
            label1.TabIndex = 3;
            label1.Text = "Owner:";
            // 
            // owner_TxtBox
            // 
            owner_TxtBox.BackColor = Color.FromArgb(40, 40, 40);
            owner_TxtBox.Cursor = Cursors.IBeam;
            owner_TxtBox.ForeColor = Color.GhostWhite;
            owner_TxtBox.Location = new Point(3, 51);
            owner_TxtBox.Name = "owner_TxtBox";
            owner_TxtBox.PlaceholderText = "(ALL)";
            owner_TxtBox.Size = new Size(100, 23);
            owner_TxtBox.TabIndex = 2;
            // 
            // description_Label
            // 
            description_Label.AutoEllipsis = true;
            description_Label.BackColor = Color.Transparent;
            description_Label.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            description_Label.ForeColor = Color.Lavender;
            description_Label.Location = new Point(0, 57);
            description_Label.Name = "description_Label";
            description_Label.Size = new Size(363, 39);
            description_Label.TabIndex = 4;
            description_Label.Text = "UNDER DEVELOPMENT";
            description_Label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // title_Label
            // 
            title_Label.BackColor = Color.Transparent;
            title_Label.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            title_Label.ForeColor = Color.Lavender;
            title_Label.Location = new Point(0, 0);
            title_Label.Name = "title_Label";
            title_Label.Size = new Size(363, 57);
            title_Label.TabIndex = 3;
            title_Label.Text = "Create Configuration (Standalone)";
            title_Label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ConfigurationStandaloneUC
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            Controls.Add(panel1);
            Controls.Add(description_Label);
            Controls.Add(title_Label);
            Name = "ConfigurationStandaloneUC";
            Size = new Size(363, 500);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)importbox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TextBox itemValues_Box;
        private Panel panel1;
        private Label label1;
        private TextBox owner_TxtBox;
        private Label label2;
        private Button beginBtn;
        private Label description_Label;
        private Label title_Label;
        private Button returnBtn;
        private PictureBox importbox;
    }
}
