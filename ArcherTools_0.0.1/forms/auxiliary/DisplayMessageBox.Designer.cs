namespace ArcherTools_0._0._1.forms.auxiliary
{
    partial class DisplayMessageBox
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
            ButtonsFlowPanel = new FlowLayoutPanel();
            offsetPanel = new Panel();
            Icon_PictureBox = new PictureBox();
            title_Lbl = new Label();
            description_Label = new Label();
            offsetPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Icon_PictureBox).BeginInit();
            SuspendLayout();
            // 
            // ButtonsFlowPanel
            // 
            ButtonsFlowPanel.AutoSize = true;
            ButtonsFlowPanel.Dock = DockStyle.Bottom;
            ButtonsFlowPanel.Location = new Point(0, 167);
            ButtonsFlowPanel.Name = "ButtonsFlowPanel";
            ButtonsFlowPanel.Padding = new Padding(50, 13, 50, 15);
            ButtonsFlowPanel.Size = new Size(313, 28);
            ButtonsFlowPanel.TabIndex = 45;
            ButtonsFlowPanel.WrapContents = false;
            // 
            // offsetPanel
            // 
            offsetPanel.Controls.Add(Icon_PictureBox);
            offsetPanel.Dock = DockStyle.Left;
            offsetPanel.Location = new Point(0, 0);
            offsetPanel.Name = "offsetPanel";
            offsetPanel.Size = new Size(37, 167);
            offsetPanel.TabIndex = 46;
            // 
            // Icon_PictureBox
            // 
            Icon_PictureBox.Image = Properties.MessageBoxResources.information;
            Icon_PictureBox.Location = new Point(0, 0);
            Icon_PictureBox.Name = "Icon_PictureBox";
            Icon_PictureBox.Size = new Size(37, 29);
            Icon_PictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            Icon_PictureBox.TabIndex = 48;
            Icon_PictureBox.TabStop = false;
            // 
            // title_Lbl
            // 
            title_Lbl.Dock = DockStyle.Top;
            title_Lbl.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            title_Lbl.ForeColor = Color.Lavender;
            title_Lbl.Location = new Point(37, 0);
            title_Lbl.Name = "title_Lbl";
            title_Lbl.Size = new Size(276, 29);
            title_Lbl.TabIndex = 49;
            title_Lbl.Text = "Title";
            title_Lbl.TextAlign = ContentAlignment.TopCenter;
            // 
            // description_Label
            // 
            description_Label.Dock = DockStyle.Fill;
            description_Label.Location = new Point(37, 29);
            description_Label.Name = "description_Label";
            description_Label.Size = new Size(276, 138);
            description_Label.TabIndex = 50;
            description_Label.Text = "Description";
            // 
            // DisplayMessageBox
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.FromArgb(36, 42, 54);
            ClientSize = new Size(313, 195);
            Controls.Add(description_Label);
            Controls.Add(title_Lbl);
            Controls.Add(offsetPanel);
            Controls.Add(ButtonsFlowPanel);
            ForeColor = Color.LightGray;
            FormBorderStyle = FormBorderStyle.None;
            Name = "DisplayMessageBox";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Message Box";
            offsetPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Icon_PictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private FlowLayoutPanel ButtonsFlowPanel;
        private Panel offsetPanel;
        private PictureBox Icon_PictureBox;
        private Label title_Lbl;
        private Label description_Label;
    }
}