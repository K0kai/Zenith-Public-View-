namespace ArcherTools_0._0._1.forms
{
    partial class ReceivingGUI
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReceivingGUI));
            close_Btn = new Button();
            viewCtn_Timer = new System.Windows.Forms.Timer(components);
            overlayTip_lbl = new Label();
            startscript_Btn = new Button();
            status_Label = new Label();
            viewCtn_btn = new Button();
            panel1 = new Panel();
            cleanExcel_Btn = new Button();
            itemToExcel_Btn = new Button();
            description_Label = new Label();
            title_Label = new Label();
            rcvProgress_pgBar = new ProgressBar();
            receivingClock = new System.Windows.Forms.Timer(components);
            panel2 = new Panel();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            expected_time_lbl = new Label();
            elapsed_time_lbl = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            putaway_Btn = new Button();
            pinbox = new PictureBox();
            RcvRules_Btn = new Button();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pinbox).BeginInit();
            SuspendLayout();
            // 
            // close_Btn
            // 
            close_Btn.BackColor = Color.FromArgb(184, 44, 95);
            close_Btn.BackgroundImageLayout = ImageLayout.None;
            close_Btn.DialogResult = DialogResult.Cancel;
            close_Btn.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            close_Btn.FlatAppearance.BorderSize = 0;
            close_Btn.FlatStyle = FlatStyle.Flat;
            close_Btn.ForeColor = Color.Lavender;
            close_Btn.Location = new Point(362, 0);
            close_Btn.Name = "close_Btn";
            close_Btn.Size = new Size(22, 23);
            close_Btn.TabIndex = 4;
            close_Btn.Text = "X";
            close_Btn.UseVisualStyleBackColor = false;
            close_Btn.Click += close_Btn_Click;
            // 
            // overlayTip_lbl
            // 
            overlayTip_lbl.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            overlayTip_lbl.ForeColor = Color.FromArgb(255, 128, 128);
            overlayTip_lbl.Location = new Point(0, 19);
            overlayTip_lbl.Name = "overlayTip_lbl";
            overlayTip_lbl.Size = new Size(384, 27);
            overlayTip_lbl.TabIndex = 30;
            overlayTip_lbl.Text = "Press \"END\" key to stop at any moment";
            overlayTip_lbl.TextAlign = ContentAlignment.MiddleCenter;
            overlayTip_lbl.Click += overlayTip_lbl_Click;
            // 
            // startscript_Btn
            // 
            startscript_Btn.BackColor = Color.FromArgb(47, 56, 74);
            startscript_Btn.BackgroundImageLayout = ImageLayout.None;
            startscript_Btn.Cursor = Cursors.Hand;
            startscript_Btn.FlatAppearance.BorderColor = Color.FromArgb(150, 54, 54);
            startscript_Btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(150, 54, 54);
            startscript_Btn.FlatStyle = FlatStyle.Flat;
            startscript_Btn.ForeColor = Color.LightGray;
            startscript_Btn.Location = new Point(115, 33);
            startscript_Btn.Margin = new Padding(25, 3, 25, 3);
            startscript_Btn.Name = "startscript_Btn";
            startscript_Btn.Size = new Size(159, 39);
            startscript_Btn.TabIndex = 5;
            startscript_Btn.Text = "Begin Configuration";
            startscript_Btn.UseVisualStyleBackColor = false;
            startscript_Btn.Click += startscript_Btn_Click;
            // 
            // status_Label
            // 
            status_Label.AutoEllipsis = true;
            status_Label.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            status_Label.ForeColor = Color.Lavender;
            status_Label.Location = new Point(0, 0);
            status_Label.Name = "status_Label";
            status_Label.Size = new Size(383, 19);
            status_Label.TabIndex = 9;
            status_Label.Text = "Status: Waiting...";
            status_Label.TextAlign = ContentAlignment.BottomCenter;
            // 
            // viewCtn_btn
            // 
            viewCtn_btn.BackColor = Color.FromArgb(47, 56, 74);
            viewCtn_btn.BackgroundImageLayout = ImageLayout.None;
            viewCtn_btn.Cursor = Cursors.Hand;
            viewCtn_btn.FlatAppearance.BorderColor = SystemColors.GradientInactiveCaption;
            viewCtn_btn.FlatAppearance.BorderSize = 0;
            viewCtn_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(150, 54, 54);
            viewCtn_btn.FlatStyle = FlatStyle.Flat;
            viewCtn_btn.ForeColor = Color.LightGray;
            viewCtn_btn.Location = new Point(115, 78);
            viewCtn_btn.Margin = new Padding(25, 3, 25, 3);
            viewCtn_btn.Name = "viewCtn_btn";
            viewCtn_btn.Size = new Size(159, 22);
            viewCtn_btn.TabIndex = 10;
            viewCtn_btn.Text = "View Containers";
            viewCtn_btn.UseVisualStyleBackColor = false;
            viewCtn_btn.Click += viewCtn_btn_Click;
            // 
            // panel1
            // 
            panel1.AutoSize = true;
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 501);
            panel1.Name = "panel1";
            panel1.Size = new Size(385, 0);
            panel1.TabIndex = 6;
            // 
            // cleanExcel_Btn
            // 
            cleanExcel_Btn.BackColor = Color.FromArgb(47, 56, 74);
            cleanExcel_Btn.BackgroundImageLayout = ImageLayout.None;
            cleanExcel_Btn.Cursor = Cursors.Hand;
            cleanExcel_Btn.FlatAppearance.BorderColor = SystemColors.GradientInactiveCaption;
            cleanExcel_Btn.FlatAppearance.BorderSize = 0;
            cleanExcel_Btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(150, 54, 54);
            cleanExcel_Btn.FlatStyle = FlatStyle.Flat;
            cleanExcel_Btn.ForeColor = Color.LightGray;
            cleanExcel_Btn.Location = new Point(115, 174);
            cleanExcel_Btn.Margin = new Padding(25, 3, 25, 3);
            cleanExcel_Btn.Name = "cleanExcel_Btn";
            cleanExcel_Btn.Size = new Size(159, 28);
            cleanExcel_Btn.TabIndex = 7;
            cleanExcel_Btn.Text = "Clean Excel";
            cleanExcel_Btn.UseVisualStyleBackColor = false;
            cleanExcel_Btn.Visible = false;
            // 
            // itemToExcel_Btn
            // 
            itemToExcel_Btn.BackColor = Color.FromArgb(47, 56, 74);
            itemToExcel_Btn.BackgroundImageLayout = ImageLayout.None;
            itemToExcel_Btn.Cursor = Cursors.Hand;
            itemToExcel_Btn.FlatAppearance.BorderColor = SystemColors.GradientInactiveCaption;
            itemToExcel_Btn.FlatAppearance.BorderSize = 0;
            itemToExcel_Btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(150, 54, 54);
            itemToExcel_Btn.FlatStyle = FlatStyle.Flat;
            itemToExcel_Btn.ForeColor = Color.LightGray;
            itemToExcel_Btn.Location = new Point(115, 106);
            itemToExcel_Btn.Margin = new Padding(25, 3, 25, 3);
            itemToExcel_Btn.Name = "itemToExcel_Btn";
            itemToExcel_Btn.Size = new Size(159, 28);
            itemToExcel_Btn.TabIndex = 6;
            itemToExcel_Btn.Text = "Send Items";
            itemToExcel_Btn.UseVisualStyleBackColor = false;
            itemToExcel_Btn.Click += itemToExcel_Btn_Click;
            // 
            // description_Label
            // 
            description_Label.Dock = DockStyle.Top;
            description_Label.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            description_Label.ForeColor = Color.Lavender;
            description_Label.Location = new Point(0, 44);
            description_Label.Name = "description_Label";
            description_Label.Size = new Size(385, 28);
            description_Label.TabIndex = 8;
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
            title_Label.Size = new Size(385, 44);
            title_Label.TabIndex = 7;
            title_Label.Text = "Title";
            title_Label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // rcvProgress_pgBar
            // 
            rcvProgress_pgBar.ForeColor = Color.IndianRed;
            rcvProgress_pgBar.Location = new Point(89, 49);
            rcvProgress_pgBar.Name = "rcvProgress_pgBar";
            rcvProgress_pgBar.Size = new Size(204, 23);
            rcvProgress_pgBar.Style = ProgressBarStyle.Continuous;
            rcvProgress_pgBar.TabIndex = 31;
            // 
            // receivingClock
            // 
            receivingClock.Tick += receivingClock_Tick;
            // 
            // panel2
            // 
            panel2.Controls.Add(overlayTip_lbl);
            panel2.Controls.Add(status_Label);
            panel2.Controls.Add(pictureBox2);
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(expected_time_lbl);
            panel2.Controls.Add(elapsed_time_lbl);
            panel2.Controls.Add(rcvProgress_pgBar);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 368);
            panel2.Name = "panel2";
            panel2.Size = new Size(385, 133);
            panel2.TabIndex = 32;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(124, 108);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(15, 15);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 34;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(124, 84);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(15, 15);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 33;
            pictureBox1.TabStop = false;
            // 
            // expected_time_lbl
            // 
            expected_time_lbl.AutoSize = true;
            expected_time_lbl.ForeColor = Color.WhiteSmoke;
            expected_time_lbl.Location = new Point(145, 108);
            expected_time_lbl.Name = "expected_time_lbl";
            expected_time_lbl.Size = new Size(123, 15);
            expected_time_lbl.TabIndex = 32;
            expected_time_lbl.Text = "Expected Completion:";
            // 
            // elapsed_time_lbl
            // 
            elapsed_time_lbl.AutoSize = true;
            elapsed_time_lbl.ForeColor = Color.WhiteSmoke;
            elapsed_time_lbl.ImageAlign = ContentAlignment.MiddleLeft;
            elapsed_time_lbl.Location = new Point(145, 84);
            elapsed_time_lbl.Name = "elapsed_time_lbl";
            elapsed_time_lbl.Size = new Size(80, 15);
            elapsed_time_lbl.TabIndex = 31;
            elapsed_time_lbl.Text = "Time Elapsed:";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoSize = true;
            flowLayoutPanel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanel1.Controls.Add(startscript_Btn);
            flowLayoutPanel1.Controls.Add(viewCtn_btn);
            flowLayoutPanel1.Controls.Add(itemToExcel_Btn);
            flowLayoutPanel1.Controls.Add(RcvRules_Btn);
            flowLayoutPanel1.Controls.Add(cleanExcel_Btn);
            flowLayoutPanel1.Controls.Add(putaway_Btn);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(0, 72);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(90, 30, 90, 30);
            flowLayoutPanel1.Size = new Size(385, 296);
            flowLayoutPanel1.TabIndex = 33;
            // 
            // putaway_Btn
            // 
            putaway_Btn.AllowDrop = true;
            putaway_Btn.BackColor = Color.FromArgb(47, 56, 74);
            putaway_Btn.BackgroundImageLayout = ImageLayout.None;
            putaway_Btn.Cursor = Cursors.Hand;
            putaway_Btn.FlatAppearance.BorderColor = Color.FromArgb(150, 54, 54);
            putaway_Btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(150, 54, 54);
            putaway_Btn.FlatStyle = FlatStyle.Flat;
            putaway_Btn.ForeColor = Color.LightGray;
            putaway_Btn.Location = new Point(115, 208);
            putaway_Btn.Margin = new Padding(25, 3, 25, 3);
            putaway_Btn.Name = "putaway_Btn";
            putaway_Btn.Size = new Size(159, 25);
            putaway_Btn.TabIndex = 11;
            putaway_Btn.Text = "Putaway Report";
            putaway_Btn.UseVisualStyleBackColor = false;
            putaway_Btn.Click += putaway_Btn_Click;
            // 
            // pinbox
            // 
            pinbox.BackColor = Color.Transparent;
            pinbox.Cursor = Cursors.Hand;
            pinbox.Image = Properties.Resources.pin_icon1;
            pinbox.Location = new Point(340, 0);
            pinbox.Name = "pinbox";
            pinbox.Size = new Size(16, 16);
            pinbox.SizeMode = PictureBoxSizeMode.Zoom;
            pinbox.TabIndex = 35;
            pinbox.TabStop = false;
            pinbox.Click += pinbox_Click;
            // 
            // RcvRules_Btn
            // 
            RcvRules_Btn.BackColor = Color.FromArgb(47, 56, 74);
            RcvRules_Btn.BackgroundImageLayout = ImageLayout.None;
            RcvRules_Btn.Cursor = Cursors.Hand;
            RcvRules_Btn.FlatAppearance.BorderColor = SystemColors.GradientInactiveCaption;
            RcvRules_Btn.FlatAppearance.BorderSize = 0;
            RcvRules_Btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(150, 54, 54);
            RcvRules_Btn.FlatStyle = FlatStyle.Flat;
            RcvRules_Btn.ForeColor = Color.LightGray;
            RcvRules_Btn.Location = new Point(115, 140);
            RcvRules_Btn.Margin = new Padding(25, 3, 25, 3);
            RcvRules_Btn.Name = "RcvRules_Btn";
            RcvRules_Btn.Size = new Size(159, 28);
            RcvRules_Btn.TabIndex = 12;
            RcvRules_Btn.Text = "Receiving Rules";
            RcvRules_Btn.UseVisualStyleBackColor = false;
            RcvRules_Btn.Click += RcvRules_Btn_Click;
            // 
            // ReceivingGUI
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.FromArgb(36, 42, 54);
            CancelButton = close_Btn;
            ClientSize = new Size(385, 501);
            Controls.Add(pinbox);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(panel2);
            Controls.Add(close_Btn);
            Controls.Add(description_Label);
            Controls.Add(title_Label);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ReceivingGUI";
            StartPosition = FormStartPosition.CenterParent;
            Text = "ReceivingGUI";
            TopMost = true;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pinbox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button close_Btn;
        private System.Windows.Forms.Timer viewCtn_Timer;
        internal Label overlayTip_lbl;
        private Button startscript_Btn;
        private Label status_Label;
        private Button viewCtn_btn;
        private Panel panel1;
        private Label description_Label;
        private Label title_Label;
        private ProgressBar rcvProgress_pgBar;
        private Panel panel2;
        private Label elapsed_time_lbl;
        private Label expected_time_lbl;
        public System.Windows.Forms.Timer receivingClock;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Button cleanExcel_Btn;
        private Button itemToExcel_Btn;
        private FlowLayoutPanel flowLayoutPanel1;
        private PictureBox pinbox;
        private Button putaway_Btn;
        private Button RcvRules_Btn;
    }
}