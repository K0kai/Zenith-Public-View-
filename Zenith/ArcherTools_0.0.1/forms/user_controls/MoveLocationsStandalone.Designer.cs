namespace ArcherTools_0._0._1.forms.user_controls
{
    partial class MoveLocationsStandalone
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
            description_Label = new Label();
            title_Label = new Label();
            fromLocation_txtbox = new TextBox();
            label1 = new Label();
            label2 = new Label();
            toLocation_txtbox = new TextBox();
            begin_Btn = new Button();
            returnBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)item_Table_dtgrid).BeginInit();
            SuspendLayout();
            // 
            // item_Table_dtgrid
            // 
            item_Table_dtgrid.AllowUserToResizeColumns = false;
            item_Table_dtgrid.AllowUserToResizeRows = false;
            item_Table_dtgrid.Anchor = AnchorStyles.Left;
            item_Table_dtgrid.BackgroundColor = Color.FromArgb(64, 64, 64);
            item_Table_dtgrid.BorderStyle = BorderStyle.Fixed3D;
            item_Table_dtgrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            item_Table_dtgrid.GridColor = SystemColors.ButtonShadow;
            item_Table_dtgrid.Location = new Point(30, 132);
            item_Table_dtgrid.Name = "item_Table_dtgrid";
            item_Table_dtgrid.RowHeadersVisible = false;
            item_Table_dtgrid.RowHeadersWidth = 30;
            item_Table_dtgrid.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            item_Table_dtgrid.RowTemplate.DefaultCellStyle.BackColor = Color.Black;
            item_Table_dtgrid.RowTemplate.DefaultCellStyle.ForeColor = SystemColors.ButtonHighlight;
            item_Table_dtgrid.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.DarkRed;
            item_Table_dtgrid.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.FromArgb(255, 255, 128);
            item_Table_dtgrid.Size = new Size(542, 222);
            item_Table_dtgrid.TabIndex = 28;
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
            description_Label.Size = new Size(606, 39);
            description_Label.TabIndex = 33;
            description_Label.Text = "FUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUCK";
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
            title_Label.Size = new Size(606, 57);
            title_Label.TabIndex = 32;
            title_Label.Text = "Move Locations (Standalone)";
            title_Label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // fromLocation_txtbox
            // 
            fromLocation_txtbox.Anchor = AnchorStyles.Left;
            fromLocation_txtbox.BackColor = Color.FromArgb(40, 40, 40);
            fromLocation_txtbox.Cursor = Cursors.IBeam;
            fromLocation_txtbox.ForeColor = Color.GhostWhite;
            fromLocation_txtbox.Location = new Point(180, 376);
            fromLocation_txtbox.Name = "fromLocation_txtbox";
            fromLocation_txtbox.PlaceholderText = "(ANY)";
            fromLocation_txtbox.Size = new Size(100, 23);
            fromLocation_txtbox.TabIndex = 34;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.GhostWhite;
            label1.Location = new Point(124, 374);
            label1.Name = "label1";
            label1.Size = new Size(50, 21);
            label1.TabIndex = 35;
            label1.Text = "From:";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Left;
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.GhostWhite;
            label2.Location = new Point(347, 374);
            label2.Name = "label2";
            label2.Size = new Size(28, 21);
            label2.TabIndex = 37;
            label2.Text = "To:";
            // 
            // toLocation_txtbox
            // 
            toLocation_txtbox.Anchor = AnchorStyles.Left;
            toLocation_txtbox.BackColor = Color.FromArgb(40, 40, 40);
            toLocation_txtbox.Cursor = Cursors.IBeam;
            toLocation_txtbox.ForeColor = Color.GhostWhite;
            toLocation_txtbox.Location = new Point(381, 374);
            toLocation_txtbox.Name = "toLocation_txtbox";
            toLocation_txtbox.PlaceholderText = "(ANY)";
            toLocation_txtbox.Size = new Size(100, 23);
            toLocation_txtbox.TabIndex = 36;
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
            begin_Btn.Location = new Point(544, 370);
            begin_Btn.Margin = new Padding(25, 3, 25, 3);
            begin_Btn.Name = "begin_Btn";
            begin_Btn.Size = new Size(47, 25);
            begin_Btn.TabIndex = 38;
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
            returnBtn.Location = new Point(11, 372);
            returnBtn.Margin = new Padding(25, 3, 25, 3);
            returnBtn.Name = "returnBtn";
            returnBtn.Size = new Size(68, 25);
            returnBtn.TabIndex = 39;
            returnBtn.Text = "<- Return";
            returnBtn.UseVisualStyleBackColor = false;
            returnBtn.Click += returnBtn_Click;
            // 
            // MoveLocationsStandalone
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            Controls.Add(returnBtn);
            Controls.Add(begin_Btn);
            Controls.Add(label2);
            Controls.Add(toLocation_txtbox);
            Controls.Add(label1);
            Controls.Add(fromLocation_txtbox);
            Controls.Add(description_Label);
            Controls.Add(title_Label);
            Controls.Add(item_Table_dtgrid);
            Name = "MoveLocationsStandalone";
            Size = new Size(606, 406);
            ((System.ComponentModel.ISupportInitialize)item_Table_dtgrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView item_Table_dtgrid;
        private Label description_Label;
        private Label title_Label;
        private TextBox fromLocation_txtbox;
        private Label label1;
        private Label label2;
        private TextBox toLocation_txtbox;
        private Button begin_Btn;
        private Button returnBtn;
    }
}
