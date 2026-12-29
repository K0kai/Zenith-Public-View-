namespace ArcherTools_0._0._1.forms.auxiliary
{
    partial class DisplayListModalBox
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DisplayListModalBox));
            topPanel = new Panel();
            subt_Label = new Label();
            title_Lbl = new Label();
            close_Btn = new Button();
            pinbox = new PictureBox();
            objectListBox = new ListBox();
            listbox_Border = new Panel();
            bottomPanel = new Panel();
            topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pinbox).BeginInit();
            listbox_Border.SuspendLayout();
            bottomPanel.SuspendLayout();
            SuspendLayout();
            // 
            // topPanel
            // 
            topPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            topPanel.Controls.Add(subt_Label);
            topPanel.Controls.Add(title_Lbl);
            topPanel.Controls.Add(close_Btn);
            topPanel.Controls.Add(pinbox);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(0, 0);
            topPanel.Name = "topPanel";
            topPanel.Size = new Size(603, 67);
            topPanel.TabIndex = 41;
            // 
            // subt_Label
            // 
            subt_Label.Anchor = AnchorStyles.Top;
            subt_Label.AutoSize = true;
            subt_Label.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            subt_Label.ForeColor = Color.Lavender;
            subt_Label.Location = new Point(273, 30);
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
            title_Lbl.Location = new Point(276, 0);
            title_Lbl.Name = "title_Lbl";
            title_Lbl.Size = new Size(42, 21);
            title_Lbl.TabIndex = 38;
            title_Lbl.Text = "Title";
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
            close_Btn.Location = new Point(581, 1);
            close_Btn.Name = "close_Btn";
            close_Btn.Size = new Size(22, 23);
            close_Btn.TabIndex = 36;
            close_Btn.Text = "X";
            close_Btn.UseVisualStyleBackColor = false;
            close_Btn.Click += close_Btn_Click;
            // 
            // pinbox
            // 
            pinbox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pinbox.BackColor = Color.Transparent;
            pinbox.Cursor = Cursors.Hand;
            pinbox.Image = Properties.Resources.pin_icon1;
            pinbox.Location = new Point(559, 1);
            pinbox.Name = "pinbox";
            pinbox.Size = new Size(16, 16);
            pinbox.SizeMode = PictureBoxSizeMode.Zoom;
            pinbox.TabIndex = 37;
            pinbox.TabStop = false;
            // 
            // objectListBox
            // 
            objectListBox.Anchor = AnchorStyles.Top;
            objectListBox.BackColor = Color.FromArgb(40, 40, 45);
            objectListBox.BorderStyle = BorderStyle.None;
            objectListBox.DrawMode = DrawMode.OwnerDrawVariable;
            objectListBox.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            objectListBox.ForeColor = Color.WhiteSmoke;
            objectListBox.FormattingEnabled = true;
            objectListBox.HorizontalScrollbar = true;
            objectListBox.ItemHeight = 17;
            objectListBox.Location = new Point(3, 3);
            objectListBox.Name = "objectListBox";
            objectListBox.RightToLeft = RightToLeft.No;
            objectListBox.Size = new Size(521, 265);
            objectListBox.TabIndex = 0;
            objectListBox.Paint += ObjectListBox_Paint;
            objectListBox.DrawItem += ObjectListBox_DrawItem;
            objectListBox.MeasureItem += ObjectListBox_MeasureItem;
            objectListBox.MouseDoubleClick += ObjectListBox_MouseDoubleClick;
            // 
            // listbox_Border
            // 
            listbox_Border.Anchor = AnchorStyles.Top;
            listbox_Border.BackColor = Color.FromArgb(64, 64, 64);
            listbox_Border.Controls.Add(objectListBox);
            listbox_Border.Location = new Point(36, 42);
            listbox_Border.Name = "listbox_Border";
            listbox_Border.Size = new Size(528, 272);
            listbox_Border.TabIndex = 42;
            // 
            // bottomPanel
            // 
            bottomPanel.Controls.Add(listbox_Border);
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.Location = new Point(0, 93);
            bottomPanel.Name = "bottomPanel";
            bottomPanel.Size = new Size(603, 360);
            bottomPanel.TabIndex = 43;
            // 
            // DisplayListModalBox
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(36, 42, 54);
            ClientSize = new Size(603, 453);
            Controls.Add(bottomPanel);
            Controls.Add(topPanel);
            ForeColor = Color.LightGray;
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "DisplayListModalBox";
            RightToLeft = RightToLeft.No;
            Text = "Scans List";
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pinbox).EndInit();
            listbox_Border.ResumeLayout(false);
            bottomPanel.ResumeLayout(false);
            ResumeLayout(false);

        }


        #endregion

        private Panel topPanel;
        private Label subt_Label;
        private Label title_Lbl;
        private Button close_Btn;
        private PictureBox pinbox;
        private ListBox objectListBox;
        private Panel listbox_Border;
        private Panel bottomPanel;
    }
}