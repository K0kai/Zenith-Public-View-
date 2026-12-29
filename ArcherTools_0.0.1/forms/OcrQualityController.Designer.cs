namespace ArcherTools_0._0._1.forms
{
    partial class OcrQualityController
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
            subt_Label = new Label();
            title_Lbl = new Label();
            settingsctrl_panel = new Panel();
            panel2 = new Panel();
            applyCfg_btn = new Button();
            scalingFactor_txtbox = new TextBox();
            scaleFactor_lbl = new Label();
            dpiY_nmricValue = new NumericUpDown();
            dpiY_lbl = new Label();
            dpiX_nmricValue = new NumericUpDown();
            dpiX_lbl = new Label();
            pdfViewer_panel = new Panel();
            settingsctrl_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dpiY_nmricValue).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dpiX_nmricValue).BeginInit();
            SuspendLayout();
            // 
            // subt_Label
            // 
            subt_Label.Anchor = AnchorStyles.Top;
            subt_Label.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            subt_Label.ForeColor = Color.Lavender;
            subt_Label.Location = new Point(0, 38);
            subt_Label.Name = "subt_Label";
            subt_Label.Size = new Size(756, 26);
            subt_Label.TabIndex = 41;
            subt_Label.Text = "Subtitle";
            subt_Label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // title_Lbl
            // 
            title_Lbl.Anchor = AnchorStyles.Top;
            title_Lbl.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            title_Lbl.ForeColor = Color.Lavender;
            title_Lbl.Location = new Point(0, 0);
            title_Lbl.Name = "title_Lbl";
            title_Lbl.Size = new Size(756, 38);
            title_Lbl.TabIndex = 40;
            title_Lbl.Text = "Title";
            title_Lbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // settingsctrl_panel
            // 
            settingsctrl_panel.Controls.Add(panel2);
            settingsctrl_panel.Controls.Add(applyCfg_btn);
            settingsctrl_panel.Controls.Add(scalingFactor_txtbox);
            settingsctrl_panel.Controls.Add(scaleFactor_lbl);
            settingsctrl_panel.Controls.Add(dpiY_nmricValue);
            settingsctrl_panel.Controls.Add(dpiY_lbl);
            settingsctrl_panel.Controls.Add(dpiX_nmricValue);
            settingsctrl_panel.Controls.Add(dpiX_lbl);
            settingsctrl_panel.Dock = DockStyle.Right;
            settingsctrl_panel.Location = new Point(593, 0);
            settingsctrl_panel.Name = "settingsctrl_panel";
            settingsctrl_panel.Size = new Size(163, 545);
            settingsctrl_panel.TabIndex = 43;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(150, 54, 54);
            panel2.Location = new Point(3, 173);
            panel2.Name = "panel2";
            panel2.Size = new Size(163, 2);
            panel2.TabIndex = 19;
            // 
            // applyCfg_btn
            // 
            applyCfg_btn.AutoSize = true;
            applyCfg_btn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            applyCfg_btn.BackColor = Color.FromArgb(47, 56, 74);
            applyCfg_btn.BackgroundImageLayout = ImageLayout.None;
            applyCfg_btn.Cursor = Cursors.Hand;
            applyCfg_btn.FlatAppearance.BorderColor = Color.FromArgb(150, 54, 54);
            applyCfg_btn.FlatAppearance.MouseOverBackColor = SystemColors.ControlDark;
            applyCfg_btn.FlatStyle = FlatStyle.Flat;
            applyCfg_btn.ForeColor = Color.LightGray;
            applyCfg_btn.Location = new Point(59, 192);
            applyCfg_btn.Margin = new Padding(25, 3, 25, 3);
            applyCfg_btn.Name = "applyCfg_btn";
            applyCfg_btn.Size = new Size(50, 27);
            applyCfg_btn.TabIndex = 18;
            applyCfg_btn.Text = "Apply";
            applyCfg_btn.UseVisualStyleBackColor = false;
            // 
            // scalingFactor_txtbox
            // 
            scalingFactor_txtbox.BackColor = Color.FromArgb(52, 52, 52);
            scalingFactor_txtbox.BorderStyle = BorderStyle.FixedSingle;
            scalingFactor_txtbox.ForeColor = Color.LightGray;
            scalingFactor_txtbox.Location = new Point(60, 135);
            scalingFactor_txtbox.Name = "scalingFactor_txtbox";
            scalingFactor_txtbox.PlaceholderText = "3.5";
            scalingFactor_txtbox.Size = new Size(49, 23);
            scalingFactor_txtbox.TabIndex = 5;
            // 
            // scaleFactor_lbl
            // 
            scaleFactor_lbl.AutoSize = true;
            scaleFactor_lbl.Location = new Point(45, 117);
            scaleFactor_lbl.Name = "scaleFactor_lbl";
            scaleFactor_lbl.Size = new Size(84, 15);
            scaleFactor_lbl.TabIndex = 4;
            scaleFactor_lbl.Text = "Scaling Factor:";
            // 
            // dpiY_nmricValue
            // 
            dpiY_nmricValue.BackColor = Color.FromArgb(52, 52, 52);
            dpiY_nmricValue.BorderStyle = BorderStyle.FixedSingle;
            dpiY_nmricValue.ForeColor = Color.LightGray;
            dpiY_nmricValue.Location = new Point(91, 72);
            dpiY_nmricValue.Maximum = new decimal(new int[] { 1200, 0, 0, 0 });
            dpiY_nmricValue.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            dpiY_nmricValue.Name = "dpiY_nmricValue";
            dpiY_nmricValue.Size = new Size(48, 23);
            dpiY_nmricValue.TabIndex = 3;
            dpiY_nmricValue.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // dpiY_lbl
            // 
            dpiY_lbl.AutoSize = true;
            dpiY_lbl.Location = new Point(91, 54);
            dpiY_lbl.Name = "dpiY_lbl";
            dpiY_lbl.Size = new Size(38, 15);
            dpiY_lbl.TabIndex = 2;
            dpiY_lbl.Text = "Dpi Y:";
            // 
            // dpiX_nmricValue
            // 
            dpiX_nmricValue.BackColor = Color.FromArgb(52, 52, 52);
            dpiX_nmricValue.BorderStyle = BorderStyle.FixedSingle;
            dpiX_nmricValue.ForeColor = Color.LightGray;
            dpiX_nmricValue.Location = new Point(19, 72);
            dpiX_nmricValue.Maximum = new decimal(new int[] { 1200, 0, 0, 0 });
            dpiX_nmricValue.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            dpiX_nmricValue.Name = "dpiX_nmricValue";
            dpiX_nmricValue.Size = new Size(48, 23);
            dpiX_nmricValue.TabIndex = 1;
            dpiX_nmricValue.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // dpiX_lbl
            // 
            dpiX_lbl.AutoSize = true;
            dpiX_lbl.Location = new Point(19, 54);
            dpiX_lbl.Name = "dpiX_lbl";
            dpiX_lbl.Size = new Size(38, 15);
            dpiX_lbl.TabIndex = 0;
            dpiX_lbl.Text = "Dpi X:";
            // 
            // pdfViewer_panel
            // 
            pdfViewer_panel.Dock = DockStyle.Bottom;
            pdfViewer_panel.Location = new Point(0, 64);
            pdfViewer_panel.Name = "pdfViewer_panel";
            pdfViewer_panel.Size = new Size(593, 481);
            pdfViewer_panel.TabIndex = 44;
            // 
            // OcrQualityController
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 42, 54);
            ClientSize = new Size(756, 545);
            Controls.Add(pdfViewer_panel);
            Controls.Add(settingsctrl_panel);
            Controls.Add(subt_Label);
            Controls.Add(title_Lbl);
            ForeColor = Color.LightGray;
            FormBorderStyle = FormBorderStyle.SizableToolWindow;
            MaximumSize = new Size(1280, 720);
            Name = "OcrQualityController";
            Text = "Ocr Quality Controller";
            settingsctrl_panel.ResumeLayout(false);
            settingsctrl_panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dpiY_nmricValue).EndInit();
            ((System.ComponentModel.ISupportInitialize)dpiX_nmricValue).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label subt_Label;
        private Label title_Lbl;
        private Panel settingsctrl_panel;
        private Label dpiX_lbl;
        private NumericUpDown dpiX_nmricValue;
        private NumericUpDown dpiY_nmricValue;
        private Label dpiY_lbl;
        private TextBox scalingFactor_txtbox;
        private Label scaleFactor_lbl;
        private Panel panel2;
        private Button applyCfg_btn;
        private Panel pdfViewer_panel;
    }
}