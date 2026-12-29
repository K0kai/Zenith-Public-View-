namespace ArcherTools_0._0._1.forms
{
    partial class PreReceivingGUI_prestart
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            panel1 = new Panel();
            title_Label = new Label();
            textbox_panel = new Panel();
            toggleNum_btn = new CheckBox();
            row_txtbox = new TextBox();
            label6 = new Label();
            cancel_btn = new Button();
            submit_btn = new Button();
            itemcode_txtbox = new TextBox();
            size_txtbox = new TextBox();
            totalpc_txtbox = new TextBox();
            quantity_txtbox = new TextBox();
            color_txtbox = new TextBox();
            desc_txtbox = new TextBox();
            style_txtbox = new TextBox();
            PO_txtBox = new TextBox();
            ErrorProvider = new ErrorProvider(components);
            panel1.SuspendLayout();
            textbox_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ErrorProvider).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.WhiteSmoke;
            label1.Location = new Point(16, 33);
            label1.Name = "label1";
            label1.Size = new Size(46, 15);
            label1.TabIndex = 0;
            label1.Text = "P.O No.";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Left;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.WhiteSmoke;
            label2.Location = new Point(75, 33);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 1;
            label2.Text = "Style No.";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Left;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.WhiteSmoke;
            label3.Location = new Point(144, 33);
            label3.Name = "label3";
            label3.Size = new Size(34, 15);
            label3.TabIndex = 2;
            label3.Text = "Desc";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Left;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.WhiteSmoke;
            label4.Location = new Point(207, 33);
            label4.Name = "label4";
            label4.Size = new Size(36, 15);
            label4.TabIndex = 3;
            label4.Text = "Color";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Left;
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.WhiteSmoke;
            label5.Location = new Point(261, 33);
            label5.Name = "label5";
            label5.Size = new Size(55, 15);
            label5.TabIndex = 4;
            label5.Text = "Quantity";
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Left;
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.WhiteSmoke;
            label7.Location = new Point(324, 33);
            label7.Name = "label7";
            label7.Size = new Size(51, 15);
            label7.TabIndex = 6;
            label7.Text = "Total PC";
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Left;
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.WhiteSmoke;
            label8.Location = new Point(392, 33);
            label8.Name = "label8";
            label8.Size = new Size(30, 15);
            label8.TabIndex = 7;
            label8.Text = "Size";
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Left;
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.WhiteSmoke;
            label9.Location = new Point(441, 33);
            label9.Name = "label9";
            label9.Size = new Size(65, 15);
            label9.TabIndex = 8;
            label9.Text = "Item Code";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(36, 42, 54);
            panel1.Controls.Add(title_Label);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label5);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(526, 48);
            panel1.TabIndex = 9;
            panel1.Paint += panel1_Paint;
            // 
            // title_Label
            // 
            title_Label.Dock = DockStyle.Top;
            title_Label.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            title_Label.ForeColor = Color.Lavender;
            title_Label.Location = new Point(0, 0);
            title_Label.Name = "title_Label";
            title_Label.Size = new Size(526, 21);
            title_Label.TabIndex = 11;
            title_Label.Text = "Columns";
            title_Label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textbox_panel
            // 
            textbox_panel.BackColor = Color.FromArgb(36, 42, 54);
            textbox_panel.Controls.Add(toggleNum_btn);
            textbox_panel.Controls.Add(row_txtbox);
            textbox_panel.Controls.Add(label6);
            textbox_panel.Controls.Add(cancel_btn);
            textbox_panel.Controls.Add(submit_btn);
            textbox_panel.Controls.Add(itemcode_txtbox);
            textbox_panel.Controls.Add(size_txtbox);
            textbox_panel.Controls.Add(totalpc_txtbox);
            textbox_panel.Controls.Add(quantity_txtbox);
            textbox_panel.Controls.Add(color_txtbox);
            textbox_panel.Controls.Add(desc_txtbox);
            textbox_panel.Controls.Add(style_txtbox);
            textbox_panel.Controls.Add(PO_txtBox);
            textbox_panel.Dock = DockStyle.Bottom;
            textbox_panel.Location = new Point(0, 54);
            textbox_panel.Name = "textbox_panel";
            textbox_panel.Size = new Size(526, 111);
            textbox_panel.TabIndex = 10;
            // 
            // toggleNum_btn
            // 
            toggleNum_btn.AutoSize = true;
            toggleNum_btn.ForeColor = SystemColors.ControlLightLight;
            toggleNum_btn.Location = new Point(402, 85);
            toggleNum_btn.Name = "toggleNum_btn";
            toggleNum_btn.Size = new Size(108, 19);
            toggleNum_btn.TabIndex = 20;
            toggleNum_btn.Text = "Numeric Values";
            toggleNum_btn.UseVisualStyleBackColor = true;
            toggleNum_btn.CheckedChanged += toggleNum_btn_CheckedChanged;
            // 
            // row_txtbox
            // 
            row_txtbox.Anchor = AnchorStyles.Left;
            row_txtbox.BackColor = Color.FromArgb(54, 54, 54);
            row_txtbox.BorderStyle = BorderStyle.FixedSingle;
            row_txtbox.ForeColor = Color.WhiteSmoke;
            row_txtbox.Location = new Point(-4, 87);
            row_txtbox.MaxLength = 3;
            row_txtbox.Name = "row_txtbox";
            row_txtbox.Size = new Size(40, 23);
            row_txtbox.TabIndex = 19;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Left;
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.WhiteSmoke;
            label6.Location = new Point(-4, 69);
            label6.Name = "label6";
            label6.Size = new Size(35, 15);
            label6.TabIndex = 12;
            label6.Text = "Row:";
            // 
            // cancel_btn
            // 
            cancel_btn.BackColor = SystemColors.ControlDarkDark;
            cancel_btn.BackgroundImageLayout = ImageLayout.None;
            cancel_btn.Cursor = Cursors.Hand;
            cancel_btn.FlatAppearance.BorderColor = SystemColors.GradientInactiveCaption;
            cancel_btn.FlatAppearance.BorderSize = 0;
            cancel_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(184, 44, 95);
            cancel_btn.FlatStyle = FlatStyle.Flat;
            cancel_btn.ForeColor = SystemColors.ButtonFace;
            cancel_btn.Location = new Point(156, 85);
            cancel_btn.Margin = new Padding(25, 3, 25, 3);
            cancel_btn.Name = "cancel_btn";
            cancel_btn.Size = new Size(59, 23);
            cancel_btn.TabIndex = 18;
            cancel_btn.Text = "Cancel";
            cancel_btn.UseVisualStyleBackColor = false;
            // 
            // submit_btn
            // 
            submit_btn.BackColor = SystemColors.ControlDarkDark;
            submit_btn.BackgroundImageLayout = ImageLayout.None;
            submit_btn.Cursor = Cursors.Hand;
            submit_btn.FlatAppearance.BorderColor = SystemColors.GradientInactiveCaption;
            submit_btn.FlatAppearance.BorderSize = 0;
            submit_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(184, 44, 95);
            submit_btn.FlatStyle = FlatStyle.Flat;
            submit_btn.ForeColor = SystemColors.ButtonFace;
            submit_btn.Location = new Point(295, 85);
            submit_btn.Margin = new Padding(25, 3, 25, 3);
            submit_btn.Name = "submit_btn";
            submit_btn.Size = new Size(56, 23);
            submit_btn.TabIndex = 17;
            submit_btn.Text = "Submit";
            submit_btn.UseVisualStyleBackColor = false;
            submit_btn.Click += submit_btn_Click;
            // 
            // itemcode_txtbox
            // 
            itemcode_txtbox.Anchor = AnchorStyles.Left;
            itemcode_txtbox.BackColor = Color.FromArgb(54, 54, 54);
            itemcode_txtbox.BorderStyle = BorderStyle.FixedSingle;
            itemcode_txtbox.CharacterCasing = CharacterCasing.Upper;
            itemcode_txtbox.ForeColor = Color.WhiteSmoke;
            itemcode_txtbox.Location = new Point(445, 0);
            itemcode_txtbox.MaxLength = 3;
            itemcode_txtbox.Name = "itemcode_txtbox";
            itemcode_txtbox.Size = new Size(45, 23);
            itemcode_txtbox.TabIndex = 16;
            // 
            // size_txtbox
            // 
            size_txtbox.Anchor = AnchorStyles.Left;
            size_txtbox.BackColor = Color.FromArgb(54, 54, 54);
            size_txtbox.BorderStyle = BorderStyle.FixedSingle;
            size_txtbox.CharacterCasing = CharacterCasing.Upper;
            size_txtbox.ForeColor = Color.WhiteSmoke;
            size_txtbox.Location = new Point(385, 0);
            size_txtbox.MaxLength = 3;
            size_txtbox.Name = "size_txtbox";
            size_txtbox.Size = new Size(45, 23);
            size_txtbox.TabIndex = 15;
            // 
            // totalpc_txtbox
            // 
            totalpc_txtbox.Anchor = AnchorStyles.Left;
            totalpc_txtbox.BackColor = Color.FromArgb(54, 54, 54);
            totalpc_txtbox.BorderStyle = BorderStyle.FixedSingle;
            totalpc_txtbox.CharacterCasing = CharacterCasing.Upper;
            totalpc_txtbox.ForeColor = Color.WhiteSmoke;
            totalpc_txtbox.Location = new Point(324, 0);
            totalpc_txtbox.MaxLength = 3;
            totalpc_txtbox.Name = "totalpc_txtbox";
            totalpc_txtbox.Size = new Size(45, 23);
            totalpc_txtbox.TabIndex = 14;
            // 
            // quantity_txtbox
            // 
            quantity_txtbox.Anchor = AnchorStyles.Left;
            quantity_txtbox.BackColor = Color.FromArgb(54, 54, 54);
            quantity_txtbox.BorderStyle = BorderStyle.FixedSingle;
            quantity_txtbox.CharacterCasing = CharacterCasing.Upper;
            quantity_txtbox.ForeColor = Color.WhiteSmoke;
            quantity_txtbox.Location = new Point(263, 0);
            quantity_txtbox.MaxLength = 3;
            quantity_txtbox.Name = "quantity_txtbox";
            quantity_txtbox.Size = new Size(45, 23);
            quantity_txtbox.TabIndex = 13;
            // 
            // color_txtbox
            // 
            color_txtbox.Anchor = AnchorStyles.Left;
            color_txtbox.BackColor = Color.FromArgb(54, 54, 54);
            color_txtbox.BorderStyle = BorderStyle.FixedSingle;
            color_txtbox.CharacterCasing = CharacterCasing.Upper;
            color_txtbox.ForeColor = Color.WhiteSmoke;
            color_txtbox.Location = new Point(203, 0);
            color_txtbox.MaxLength = 3;
            color_txtbox.Name = "color_txtbox";
            color_txtbox.Size = new Size(45, 23);
            color_txtbox.TabIndex = 12;
            // 
            // desc_txtbox
            // 
            desc_txtbox.Anchor = AnchorStyles.Left;
            desc_txtbox.BackColor = Color.FromArgb(54, 54, 54);
            desc_txtbox.BorderStyle = BorderStyle.FixedSingle;
            desc_txtbox.CharacterCasing = CharacterCasing.Upper;
            desc_txtbox.ForeColor = Color.WhiteSmoke;
            desc_txtbox.Location = new Point(142, 0);
            desc_txtbox.MaxLength = 3;
            desc_txtbox.Name = "desc_txtbox";
            desc_txtbox.Size = new Size(46, 23);
            desc_txtbox.TabIndex = 11;
            // 
            // style_txtbox
            // 
            style_txtbox.Anchor = AnchorStyles.Left;
            style_txtbox.BackColor = Color.FromArgb(54, 54, 54);
            style_txtbox.BorderStyle = BorderStyle.FixedSingle;
            style_txtbox.CharacterCasing = CharacterCasing.Upper;
            style_txtbox.ForeColor = Color.WhiteSmoke;
            style_txtbox.Location = new Point(81, 0);
            style_txtbox.MaxLength = 3;
            style_txtbox.Name = "style_txtbox";
            style_txtbox.Size = new Size(46, 23);
            style_txtbox.TabIndex = 10;
            // 
            // PO_txtBox
            // 
            PO_txtBox.Anchor = AnchorStyles.Left;
            PO_txtBox.BackColor = Color.FromArgb(54, 54, 54);
            PO_txtBox.BorderStyle = BorderStyle.FixedSingle;
            PO_txtBox.CharacterCasing = CharacterCasing.Upper;
            PO_txtBox.ForeColor = Color.WhiteSmoke;
            PO_txtBox.Location = new Point(19, 0);
            PO_txtBox.MaxLength = 3;
            PO_txtBox.Name = "PO_txtBox";
            PO_txtBox.Size = new Size(46, 23);
            PO_txtBox.TabIndex = 9;
            // 
            // ErrorProvider
            // 
            ErrorProvider.BlinkRate = 0;
            ErrorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            ErrorProvider.ContainerControl = this;
            // 
            // PreReceivingGUI_prestart
            // 
            AcceptButton = submit_btn;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(36, 42, 54);
            CancelButton = cancel_btn;
            ClientSize = new Size(526, 165);
            Controls.Add(textbox_panel);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "PreReceivingGUI_prestart";
            Text = "Columns";
            Load += PreReceivingGUI_prestart_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            textbox_panel.ResumeLayout(false);
            textbox_panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ErrorProvider).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label7;
        private Label label8;
        private Label label9;
        private Panel panel1;
        private Panel textbox_panel;
        private TextBox PO_txtBox;
        private TextBox itemcode_txtbox;
        private TextBox size_txtbox;
        private TextBox totalpc_txtbox;
        private TextBox quantity_txtbox;
        private TextBox color_txtbox;
        private TextBox desc_txtbox;
        private TextBox style_txtbox;
        private Button submit_btn;
        private Button cancel_btn;
        private Label title_Label;
        private TextBox row_txtbox;
        private Label label6;
        private ErrorProvider ErrorProvider;
        private CheckBox toggleNum_btn;
    }
}