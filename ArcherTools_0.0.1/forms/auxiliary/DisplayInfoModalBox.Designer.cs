namespace ArcherTools_0._0._1.forms.auxiliary
{
    partial class DisplayInfoModalBox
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
            pinbox = new PictureBox();
            close_Btn = new Button();
            botomMid_panel = new Panel();
            panel1 = new Panel();
            subt_Label = new Label();
            title_Lbl = new Label();
            ((System.ComponentModel.ISupportInitialize)pinbox).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pinbox
            // 
            pinbox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pinbox.BackColor = Color.Transparent;
            pinbox.Cursor = Cursors.Hand;
            pinbox.Image = Properties.Resources.pin_icon1;
            pinbox.Location = new Point(502, 0);
            pinbox.Name = "pinbox";
            pinbox.Size = new Size(16, 16);
            pinbox.SizeMode = PictureBoxSizeMode.Zoom;
            pinbox.TabIndex = 37;
            pinbox.TabStop = false;
            // 
            // close_Btn
            // 
            close_Btn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            close_Btn.BackColor = Color.FromArgb(184, 44, 95);
            close_Btn.BackgroundImageLayout = ImageLayout.None;
            close_Btn.DialogResult = DialogResult.Cancel;
            close_Btn.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            close_Btn.FlatAppearance.BorderSize = 0;
            close_Btn.FlatStyle = FlatStyle.Flat;
            close_Btn.ForeColor = Color.Lavender;
            close_Btn.Location = new Point(524, 0);
            close_Btn.Name = "close_Btn";
            close_Btn.Size = new Size(22, 23);
            close_Btn.TabIndex = 36;
            close_Btn.Text = "X";
            close_Btn.UseVisualStyleBackColor = false;
            close_Btn.Click += close_Btn_Click;
            // 
            // botomMid_panel
            // 
            botomMid_panel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            botomMid_panel.Dock = DockStyle.Bottom;
            botomMid_panel.Location = new Point(0, 116);
            botomMid_panel.Name = "botomMid_panel";
            botomMid_panel.Size = new Size(546, 184);
            botomMid_panel.TabIndex = 39;
            // 
            // panel1
            // 
            panel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panel1.Controls.Add(subt_Label);
            panel1.Controls.Add(title_Lbl);
            panel1.Controls.Add(close_Btn);
            panel1.Controls.Add(pinbox);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(546, 67);
            panel1.TabIndex = 40;
            // 
            // subt_Label
            // 
            subt_Label.Anchor = AnchorStyles.Top;
            subt_Label.AutoSize = true;
            subt_Label.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            subt_Label.ForeColor = Color.Lavender;
            subt_Label.Location = new Point(241, 39);
            subt_Label.Name = "subt_Label";
            subt_Label.Size = new Size(51, 17);
            subt_Label.TabIndex = 39;
            subt_Label.Text = "Subtitle";
            // 
            // title_Lbl
            // 
            title_Lbl.Anchor = AnchorStyles.Top;
            title_Lbl.AutoSize = true;
            title_Lbl.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            title_Lbl.ForeColor = Color.Lavender;
            title_Lbl.Location = new Point(244, 9);
            title_Lbl.Name = "title_Lbl";
            title_Lbl.Size = new Size(42, 21);
            title_Lbl.TabIndex = 38;
            title_Lbl.Text = "Title";
            // 
            // DisplayInfoModalBox
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.FromArgb(36, 42, 54);
            ClientSize = new Size(546, 300);
            Controls.Add(panel1);
            Controls.Add(botomMid_panel);
            FormBorderStyle = FormBorderStyle.None;
            Name = "DisplayInfoModalBox";
            Text = "DisplayInfoModalBox";
            Load += DisplayInfoModalBox_Load;
            ((System.ComponentModel.ISupportInitialize)pinbox).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pinbox;
        private Button close_Btn;
        private Panel botomMid_panel;
        private Panel panel1;
        private Label subt_Label;
        private Label title_Lbl;
    }
}