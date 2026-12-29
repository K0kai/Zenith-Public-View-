namespace ArcherTools_0._0._1.forms.user_controls
{
    partial class AdjustOrderStandalone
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
            item_Table_dtgrid = new DataGridView();
            label2 = new Label();
            label1 = new Label();
            owner_TxtBox = new TextBox();
            description_Label = new Label();
            title_Label = new Label();
            begin_Btn = new Button();
            returnBtn = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)item_Table_dtgrid).BeginInit();
            SuspendLayout();
            // 
            // item_Table_dtgrid
            // 
            item_Table_dtgrid.AllowUserToResizeColumns = false;
            item_Table_dtgrid.AllowUserToResizeRows = false;
            item_Table_dtgrid.BackgroundColor = Color.FromArgb(64, 64, 64);
            item_Table_dtgrid.BorderStyle = BorderStyle.Fixed3D;
            item_Table_dtgrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            item_Table_dtgrid.GridColor = SystemColors.ButtonShadow;
            item_Table_dtgrid.Location = new Point(8, 234);
            item_Table_dtgrid.Name = "item_Table_dtgrid";
            item_Table_dtgrid.RowHeadersVisible = false;
            item_Table_dtgrid.RowHeadersWidth = 30;
            item_Table_dtgrid.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            item_Table_dtgrid.RowTemplate.DefaultCellStyle.BackColor = Color.Black;
            item_Table_dtgrid.RowTemplate.DefaultCellStyle.ForeColor = SystemColors.ButtonHighlight;
            item_Table_dtgrid.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.DarkRed;
            item_Table_dtgrid.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.FromArgb(255, 255, 128);
            item_Table_dtgrid.Size = new Size(665, 236);
            item_Table_dtgrid.TabIndex = 27;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.GhostWhite;
            label2.Location = new Point(30, 210);
            label2.Name = "label2";
            label2.Size = new Size(48, 21);
            label2.TabIndex = 26;
            label2.Text = "ObservableItems";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.GhostWhite;
            label1.Location = new Point(30, 141);
            label1.Name = "label1";
            label1.Size = new Size(60, 21);
            label1.TabIndex = 29;
            label1.Text = "Owner:";
            // 
            // owner_TxtBox
            // 
            owner_TxtBox.BackColor = Color.FromArgb(40, 40, 40);
            owner_TxtBox.Cursor = Cursors.IBeam;
            owner_TxtBox.ForeColor = Color.GhostWhite;
            owner_TxtBox.Location = new Point(30, 165);
            owner_TxtBox.Name = "owner_TxtBox";
            owner_TxtBox.PlaceholderText = "(ALL)";
            owner_TxtBox.Size = new Size(100, 23);
            owner_TxtBox.TabIndex = 28;
            // 
            // description_Label
            // 
            description_Label.AutoEllipsis = true;
            description_Label.BackColor = Color.Transparent;
            description_Label.Dock = DockStyle.Top;
            description_Label.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            description_Label.ForeColor = Color.Lavender;
            description_Label.Location = new Point(0, 57);
            description_Label.Name = "description_Label";
            description_Label.Size = new Size(684, 39);
            description_Label.TabIndex = 31;
            description_Label.Text = "Fuck my life";
            description_Label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // title_Label
            // 
            title_Label.BackColor = Color.Transparent;
            title_Label.Dock = DockStyle.Top;
            title_Label.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            title_Label.ForeColor = Color.Lavender;
            title_Label.Location = new Point(0, 0);
            title_Label.Name = "title_Label";
            title_Label.Size = new Size(684, 57);
            title_Label.TabIndex = 30;
            title_Label.Text = "Adjust Order (Standalone)";
            title_Label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // begin_Btn
            // 
            begin_Btn.Anchor = AnchorStyles.None;
            begin_Btn.AutoSize = true;
            begin_Btn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            begin_Btn.BackColor = SystemColors.ControlDarkDark;
            begin_Btn.BackgroundImageLayout = ImageLayout.None;
            begin_Btn.Cursor = Cursors.Hand;
            begin_Btn.FlatAppearance.BorderColor = SystemColors.GradientInactiveCaption;
            begin_Btn.FlatAppearance.BorderSize = 0;
            begin_Btn.FlatAppearance.MouseOverBackColor = SystemColors.ControlDark;
            begin_Btn.FlatStyle = FlatStyle.Flat;
            begin_Btn.ForeColor = SystemColors.ButtonFace;
            begin_Btn.Location = new Point(460, 487);
            begin_Btn.Margin = new Padding(25, 3, 25, 3);
            begin_Btn.Name = "begin_Btn";
            begin_Btn.Size = new Size(47, 25);
            begin_Btn.TabIndex = 33;
            begin_Btn.Text = "Begin";
            begin_Btn.UseVisualStyleBackColor = false;
            // 
            // returnBtn
            // 
            returnBtn.Anchor = AnchorStyles.None;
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
            returnBtn.Location = new Point(171, 487);
            returnBtn.Margin = new Padding(25, 3, 25, 3);
            returnBtn.Name = "returnBtn";
            returnBtn.Size = new Size(68, 25);
            returnBtn.TabIndex = 32;
            returnBtn.Text = "<- Return";
            returnBtn.UseVisualStyleBackColor = false;
            returnBtn.Click += returnBtn_Click;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.None;
            button1.AutoSize = true;
            button1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button1.BackColor = SystemColors.ControlDarkDark;
            button1.BackgroundImageLayout = ImageLayout.None;
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderColor = SystemColors.GradientInactiveCaption;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseOverBackColor = SystemColors.ControlDark;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = SystemColors.ButtonFace;
            button1.Location = new Point(303, 487);
            button1.Margin = new Padding(25, 3, 25, 3);
            button1.Name = "button1";
            button1.Size = new Size(84, 25);
            button1.TabIndex = 34;
            button1.Text = "Save as Excel";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // AdjustOrderStandalone
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            Controls.Add(button1);
            Controls.Add(begin_Btn);
            Controls.Add(returnBtn);
            Controls.Add(description_Label);
            Controls.Add(title_Label);
            Controls.Add(label1);
            Controls.Add(owner_TxtBox);
            Controls.Add(item_Table_dtgrid);
            Controls.Add(label2);
            Name = "AdjustOrderStandalone";
            Size = new Size(684, 527);
            ((System.ComponentModel.ISupportInitialize)item_Table_dtgrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView item_Table_dtgrid;
        private Label label2;
        private Label label1;
        private TextBox owner_TxtBox;
        private Label description_Label;
        private Label title_Label;
        private Button begin_Btn;
        private Button returnBtn;
        private Button button1;
    }
}
