namespace ArcherTools_0._0._1.forms.auxiliary
{
    partial class AutoContainerCreationForm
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

        private void InitializeTitleLabels(string title, string subtitle)
        {
            title_Lbl.Text = title;
            subt_Label.Text = subtitle;
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            topPanel = new Panel();
            close_Btn = new Button();
            pinbox = new PictureBox();
            subt_Label = new Label();
            title_Lbl = new Label();
            containerBoxFlowPanel = new FlowLayoutPanel();
            finalStatus_lbl = new Label();
            topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pinbox).BeginInit();
            SuspendLayout();
            // 
            // topPanel
            // 
            topPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            topPanel.Controls.Add(close_Btn);
            topPanel.Controls.Add(pinbox);
            topPanel.Controls.Add(subt_Label);
            topPanel.Controls.Add(title_Lbl);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(0, 0);
            topPanel.Name = "topPanel";
            topPanel.Size = new Size(419, 67);
            topPanel.TabIndex = 42;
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
            close_Btn.Location = new Point(394, 3);
            close_Btn.Name = "close_Btn";
            close_Btn.Size = new Size(22, 23);
            close_Btn.TabIndex = 36;
            close_Btn.Text = "X";
            close_Btn.UseVisualStyleBackColor = false;
            // 
            // pinbox
            // 
            pinbox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pinbox.BackColor = Color.Transparent;
            pinbox.Cursor = Cursors.Hand;
            pinbox.Image = Properties.Resources.pin_icon1;
            pinbox.Location = new Point(372, 3);
            pinbox.Name = "pinbox";
            pinbox.Size = new Size(16, 16);
            pinbox.SizeMode = PictureBoxSizeMode.Zoom;
            pinbox.TabIndex = 37;
            pinbox.TabStop = false;
            // 
            // subt_Label
            // 
            subt_Label.Dock = DockStyle.Top;
            subt_Label.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            subt_Label.ForeColor = Color.Lavender;
            subt_Label.Location = new Point(0, 26);
            subt_Label.Name = "subt_Label";
            subt_Label.Size = new Size(419, 26);
            subt_Label.TabIndex = 39;
            subt_Label.Text = "Subtitle";
            subt_Label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // title_Lbl
            // 
            title_Lbl.Dock = DockStyle.Top;
            title_Lbl.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            title_Lbl.ForeColor = Color.Lavender;
            title_Lbl.Location = new Point(0, 0);
            title_Lbl.Name = "title_Lbl";
            title_Lbl.Size = new Size(419, 26);
            title_Lbl.TabIndex = 38;
            title_Lbl.Text = "Title";
            title_Lbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // containerBoxFlowPanel
            // 
            containerBoxFlowPanel.AutoScroll = true;
            containerBoxFlowPanel.BorderStyle = BorderStyle.FixedSingle;
            containerBoxFlowPanel.FlowDirection = FlowDirection.TopDown;
            containerBoxFlowPanel.Location = new Point(64, 73);
            containerBoxFlowPanel.Name = "containerBoxFlowPanel";
            containerBoxFlowPanel.Padding = new Padding(70, 5, 70, 10);
            containerBoxFlowPanel.Size = new Size(303, 377);
            containerBoxFlowPanel.TabIndex = 43;
            containerBoxFlowPanel.WrapContents = false;
            // 
            // finalStatus_lbl
            // 
            finalStatus_lbl.Dock = DockStyle.Bottom;
            finalStatus_lbl.Location = new Point(0, 453);
            finalStatus_lbl.Name = "finalStatus_lbl";
            finalStatus_lbl.Size = new Size(419, 29);
            finalStatus_lbl.TabIndex = 44;
            finalStatus_lbl.Text = "label1";
            finalStatus_lbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // AutoContainerCreationForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(36, 42, 54);
            ClientSize = new Size(419, 482);
            Controls.Add(finalStatus_lbl);
            Controls.Add(containerBoxFlowPanel);
            Controls.Add(topPanel);
            ForeColor = Color.LightGray;
            FormBorderStyle = FormBorderStyle.None;
            Name = "AutoContainerCreationForm";
            Text = "AutoContainerCreationForm";
            topPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pinbox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel topPanel;
        private Label subt_Label;
        private Label title_Lbl;
        private Button close_Btn;
        private PictureBox pinbox;
        private FlowLayoutPanel containerBoxFlowPanel;
        private Label finalStatus_lbl;
    }
}