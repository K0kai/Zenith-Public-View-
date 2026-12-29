using ArcherTools_0._0._1.classes.legacy;

namespace ArcherTools_0._0._1.forms.user_controls
{
    partial class StyleStandaloneUC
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
            components = new System.ComponentModel.Container();
            description_Label = new Label();
            title_Label = new Label();
            returnBtn = new Button();
            itemBindingSource = new BindingSource(components);
            label2 = new Label();
            label1 = new Label();
            owner_TxtBox = new TextBox();
            item_Table_dtgrid = new DataGridView();
            begin_Btn = new Button();
            modelItem_TxtBox = new TextBox();
            model_item_lbl = new Label();
            label3 = new Label();
            model_style_txtbox = new TextBox();
            overwriteUpc_checkbox = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)itemBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)item_Table_dtgrid).BeginInit();
            SuspendLayout();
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
            description_Label.Size = new Size(672, 39);
            description_Label.TabIndex = 6;
            description_Label.Text = "Choose only ONE model.";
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
            title_Label.Size = new Size(672, 57);
            title_Label.TabIndex = 5;
            title_Label.Text = "Create Style (Standalone)";
            title_Label.TextAlign = ContentAlignment.MiddleCenter;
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
            returnBtn.Location = new Point(154, 431);
            returnBtn.Margin = new Padding(25, 3, 25, 3);
            returnBtn.Name = "returnBtn";
            returnBtn.Size = new Size(68, 25);
            returnBtn.TabIndex = 20;
            returnBtn.Text = "<- Return";
            returnBtn.UseVisualStyleBackColor = false;
            returnBtn.Click += returnBtn_Click;
            // 
            // itemBindingSource
            // 
            itemBindingSource.DataSource = typeof(LegacyItem);
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.GhostWhite;
            label2.Location = new Point(25, 165);
            label2.Name = "label2";
            label2.Size = new Size(48, 21);
            label2.TabIndex = 22;
            label2.Text = "ObservableItems";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.GhostWhite;
            label1.Location = new Point(25, 103);
            label1.Name = "label1";
            label1.Size = new Size(60, 21);
            label1.TabIndex = 24;
            label1.Text = "Owner:";
            // 
            // owner_TxtBox
            // 
            owner_TxtBox.BackColor = Color.FromArgb(40, 40, 40);
            owner_TxtBox.Cursor = Cursors.IBeam;
            owner_TxtBox.ForeColor = Color.GhostWhite;
            owner_TxtBox.Location = new Point(25, 127);
            owner_TxtBox.Name = "owner_TxtBox";
            owner_TxtBox.PlaceholderText = "(ALL)";
            owner_TxtBox.Size = new Size(100, 23);
            owner_TxtBox.TabIndex = 23;
            // 
            // item_Table_dtgrid
            // 
            item_Table_dtgrid.AllowUserToResizeColumns = false;
            item_Table_dtgrid.AllowUserToResizeRows = false;
            item_Table_dtgrid.BackgroundColor = Color.FromArgb(64, 64, 64);
            item_Table_dtgrid.BorderStyle = BorderStyle.Fixed3D;
            item_Table_dtgrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            item_Table_dtgrid.GridColor = SystemColors.ButtonShadow;
            item_Table_dtgrid.Location = new Point(3, 189);
            item_Table_dtgrid.Name = "item_Table_dtgrid";
            item_Table_dtgrid.RowHeadersVisible = false;
            item_Table_dtgrid.RowHeadersWidth = 30;
            item_Table_dtgrid.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            item_Table_dtgrid.RowTemplate.DefaultCellStyle.BackColor = Color.Black;
            item_Table_dtgrid.RowTemplate.DefaultCellStyle.ForeColor = SystemColors.ButtonHighlight;
            item_Table_dtgrid.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.DarkRed;
            item_Table_dtgrid.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.FromArgb(255, 255, 128);
            item_Table_dtgrid.Size = new Size(665, 236);
            item_Table_dtgrid.TabIndex = 25;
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
            begin_Btn.Location = new Point(443, 431);
            begin_Btn.Margin = new Padding(25, 3, 25, 3);
            begin_Btn.Name = "begin_Btn";
            begin_Btn.Size = new Size(47, 25);
            begin_Btn.TabIndex = 26;
            begin_Btn.Text = "Begin";
            begin_Btn.UseVisualStyleBackColor = false;
            begin_Btn.Click += begin_Btn_Click_1;
            // 
            // modelItem_TxtBox
            // 
            modelItem_TxtBox.BackColor = Color.FromArgb(40, 40, 40);
            modelItem_TxtBox.Cursor = Cursors.IBeam;
            modelItem_TxtBox.ForeColor = Color.GhostWhite;
            modelItem_TxtBox.Location = new Point(188, 127);
            modelItem_TxtBox.Name = "modelItem_TxtBox";
            modelItem_TxtBox.PlaceholderText = "MODEL_ITEM";
            modelItem_TxtBox.Size = new Size(199, 23);
            modelItem_TxtBox.TabIndex = 27;
            // 
            // model_item_lbl
            // 
            model_item_lbl.AutoSize = true;
            model_item_lbl.BackColor = Color.Transparent;
            model_item_lbl.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            model_item_lbl.ForeColor = Color.GhostWhite;
            model_item_lbl.Location = new Point(188, 103);
            model_item_lbl.Name = "model_item_lbl";
            model_item_lbl.Size = new Size(92, 21);
            model_item_lbl.TabIndex = 28;
            model_item_lbl.Text = "Item Model:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.GhostWhite;
            label3.Location = new Point(443, 103);
            label3.Name = "label3";
            label3.Size = new Size(94, 21);
            label3.TabIndex = 30;
            label3.Text = "Style Model:";
            // 
            // model_style_txtbox
            // 
            model_style_txtbox.BackColor = Color.FromArgb(40, 40, 40);
            model_style_txtbox.Cursor = Cursors.IBeam;
            model_style_txtbox.ForeColor = Color.GhostWhite;
            model_style_txtbox.Location = new Point(443, 127);
            model_style_txtbox.Name = "model_style_txtbox";
            model_style_txtbox.PlaceholderText = "MODEL_STYLE";
            model_style_txtbox.Size = new Size(149, 23);
            model_style_txtbox.TabIndex = 29;
            // 
            // overwriteUpc_checkbox
            // 
            overwriteUpc_checkbox.AutoSize = true;
            overwriteUpc_checkbox.ForeColor = Color.WhiteSmoke;
            overwriteUpc_checkbox.Location = new Point(509, 437);
            overwriteUpc_checkbox.Name = "overwriteUpc_checkbox";
            overwriteUpc_checkbox.Size = new Size(125, 19);
            overwriteUpc_checkbox.TabIndex = 31;
            overwriteUpc_checkbox.Text = "Overwrite All UPCs";
            overwriteUpc_checkbox.UseVisualStyleBackColor = true;
            // 
            // StyleStandaloneUC
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            Controls.Add(overwriteUpc_checkbox);
            Controls.Add(label3);
            Controls.Add(model_style_txtbox);
            Controls.Add(model_item_lbl);
            Controls.Add(modelItem_TxtBox);
            Controls.Add(begin_Btn);
            Controls.Add(item_Table_dtgrid);
            Controls.Add(label1);
            Controls.Add(owner_TxtBox);
            Controls.Add(label2);
            Controls.Add(returnBtn);
            Controls.Add(description_Label);
            Controls.Add(title_Label);
            Name = "StyleStandaloneUC";
            Size = new Size(672, 471);
            ((System.ComponentModel.ISupportInitialize)itemBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)item_Table_dtgrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label description_Label;
        private Label title_Label;
        private Button returnBtn;
        private BindingSource itemBindingSource;
        private Label label2;
        private Label label1;
        private TextBox owner_TxtBox;
        private DataGridView item_Table_dtgrid;
        private Button begin_Btn;
        private TextBox modelItem_TxtBox;
        private Label model_item_lbl;
        private Label label3;
        private TextBox model_style_txtbox;
        private CheckBox overwriteUpc_checkbox;
    }
}
