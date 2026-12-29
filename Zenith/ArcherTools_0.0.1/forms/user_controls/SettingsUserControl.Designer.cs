namespace ArcherTools_0._0._1
{
    partial class SettingsUserControl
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
            rcvSet_Btn = new Button();
            pagelabel = new Label();
            label1 = new Label();
            toolsCfg_Panel = new Panel();
            importClassStatusFake_lbl = new Label();
            label4 = new Label();
            itemClasses_OPD = new PictureBox();
            devtools_btn = new Button();
            label3 = new Label();
            invSet_Btn = new Button();
            checkfordefault_checkbox = new CheckBox();
            autocreatecfg_checkbox = new CheckBox();
            panel1 = new Panel();
            customizeColor_Btn = new Button();
            selPreset_lbl = new Label();
            presetListExpandable = new ListBox();
            presetList_dropbtn = new Button();
            voicelines_checkbtn = new CheckBox();
            label2 = new Label();
            return_Btn = new Button();
            presetDropTimer = new System.Windows.Forms.Timer(components);
            overlayTip_lbl = new Label();
            Toggle_Tooltip = new ToolTip(components);
            toolsCfg_Panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)itemClasses_OPD).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // rcvSet_Btn
            // 
            rcvSet_Btn.Anchor = AnchorStyles.Top;
            rcvSet_Btn.BackColor = SystemColors.ControlDarkDark;
            rcvSet_Btn.BackgroundImageLayout = ImageLayout.None;
            rcvSet_Btn.Cursor = Cursors.Hand;
            rcvSet_Btn.FlatAppearance.BorderColor = SystemColors.GradientInactiveCaption;
            rcvSet_Btn.FlatAppearance.BorderSize = 0;
            rcvSet_Btn.FlatAppearance.MouseOverBackColor = Color.Indigo;
            rcvSet_Btn.FlatStyle = FlatStyle.Flat;
            rcvSet_Btn.ForeColor = SystemColors.ButtonFace;
            rcvSet_Btn.Location = new Point(31, 40);
            rcvSet_Btn.Margin = new Padding(25, 3, 25, 3);
            rcvSet_Btn.Name = "rcvSet_Btn";
            rcvSet_Btn.Size = new Size(109, 26);
            rcvSet_Btn.TabIndex = 24;
            rcvSet_Btn.Text = "Set up Receiving";
            rcvSet_Btn.UseVisualStyleBackColor = false;
            // 
            // pagelabel
            // 
            pagelabel.Dock = DockStyle.Top;
            pagelabel.Font = new Font("Franklin Gothic Medium Cond", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            pagelabel.ForeColor = Color.Lavender;
            pagelabel.Location = new Point(0, 0);
            pagelabel.Name = "pagelabel";
            pagelabel.Size = new Size(423, 30);
            pagelabel.TabIndex = 25;
            pagelabel.Text = "Settings";
            pagelabel.TextAlign = ContentAlignment.TopCenter;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            label1.AutoSize = true;
            label1.Font = new Font("Franklin Gothic Medium Cond", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Lavender;
            label1.Location = new Point(61, 0);
            label1.Name = "label1";
            label1.Size = new Size(46, 24);
            label1.TabIndex = 26;
            label1.Text = "Tools";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // toolsCfg_Panel
            // 
            toolsCfg_Panel.Controls.Add(importClassStatusFake_lbl);
            toolsCfg_Panel.Controls.Add(label4);
            toolsCfg_Panel.Controls.Add(itemClasses_OPD);
            toolsCfg_Panel.Controls.Add(devtools_btn);
            toolsCfg_Panel.Controls.Add(label3);
            toolsCfg_Panel.Controls.Add(invSet_Btn);
            toolsCfg_Panel.Controls.Add(checkfordefault_checkbox);
            toolsCfg_Panel.Controls.Add(autocreatecfg_checkbox);
            toolsCfg_Panel.Controls.Add(rcvSet_Btn);
            toolsCfg_Panel.Controls.Add(label1);
            toolsCfg_Panel.Location = new Point(12, 75);
            toolsCfg_Panel.Name = "toolsCfg_Panel";
            toolsCfg_Panel.Size = new Size(168, 357);
            toolsCfg_Panel.TabIndex = 27;
            // 
            // importClassStatusFake_lbl
            // 
            importClassStatusFake_lbl.AutoSize = true;
            importClassStatusFake_lbl.ForeColor = Color.LightGray;
            importClassStatusFake_lbl.Location = new Point(13, 252);
            importClassStatusFake_lbl.Name = "importClassStatusFake_lbl";
            importClassStatusFake_lbl.Size = new Size(81, 15);
            importClassStatusFake_lbl.TabIndex = 37;
            importClassStatusFake_lbl.Text = "Import Status:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.LightGray;
            label4.Location = new Point(2, 228);
            label4.Name = "label4";
            label4.Size = new Size(131, 15);
            label4.TabIndex = 36;
            label4.Text = "Import Item classes file:";
            // 
            // itemClasses_OPD
            // 
            itemClasses_OPD.Cursor = Cursors.Hand;
            itemClasses_OPD.Image = Properties.Resources.icons8_open_folder_32;
            itemClasses_OPD.Location = new Point(139, 226);
            itemClasses_OPD.Name = "itemClasses_OPD";
            itemClasses_OPD.Size = new Size(18, 17);
            itemClasses_OPD.SizeMode = PictureBoxSizeMode.StretchImage;
            itemClasses_OPD.TabIndex = 35;
            itemClasses_OPD.TabStop = false;
            itemClasses_OPD.Click += itemClasses_OPD_Click;
            // 
            // devtools_btn
            // 
            devtools_btn.Anchor = AnchorStyles.Top;
            devtools_btn.BackColor = SystemColors.ControlDarkDark;
            devtools_btn.BackgroundImageLayout = ImageLayout.None;
            devtools_btn.Cursor = Cursors.Hand;
            devtools_btn.FlatAppearance.BorderColor = SystemColors.GradientInactiveCaption;
            devtools_btn.FlatAppearance.BorderSize = 0;
            devtools_btn.FlatAppearance.MouseOverBackColor = Color.Indigo;
            devtools_btn.FlatStyle = FlatStyle.Flat;
            devtools_btn.ForeColor = SystemColors.ButtonFace;
            devtools_btn.Location = new Point(41, 171);
            devtools_btn.Margin = new Padding(25, 3, 25, 3);
            devtools_btn.Name = "devtools_btn";
            devtools_btn.Size = new Size(77, 26);
            devtools_btn.TabIndex = 34;
            devtools_btn.Text = "Dev Tools";
            devtools_btn.UseVisualStyleBackColor = false;
            devtools_btn.Click += devtools_btn_Click;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.ForeColor = Color.WhiteSmoke;
            label3.Location = new Point(6, 112);
            label3.Name = "label3";
            label3.Size = new Size(127, 15);
            label3.TabIndex = 32;
            label3.Text = "------------------------";
            // 
            // invSet_Btn
            // 
            invSet_Btn.Anchor = AnchorStyles.Top;
            invSet_Btn.BackColor = SystemColors.ControlDarkDark;
            invSet_Btn.BackgroundImageLayout = ImageLayout.None;
            invSet_Btn.Cursor = Cursors.Hand;
            invSet_Btn.FlatAppearance.BorderColor = SystemColors.GradientInactiveCaption;
            invSet_Btn.FlatAppearance.BorderSize = 0;
            invSet_Btn.FlatAppearance.MouseOverBackColor = Color.Indigo;
            invSet_Btn.FlatStyle = FlatStyle.Flat;
            invSet_Btn.ForeColor = SystemColors.ButtonFace;
            invSet_Btn.Location = new Point(31, 129);
            invSet_Btn.Margin = new Padding(25, 3, 25, 3);
            invSet_Btn.Name = "invSet_Btn";
            invSet_Btn.Size = new Size(109, 26);
            invSet_Btn.TabIndex = 33;
            invSet_Btn.Text = "Set up Inventory";
            invSet_Btn.UseVisualStyleBackColor = false;
            // 
            // checkfordefault_checkbox
            // 
            checkfordefault_checkbox.AutoSize = true;
            checkfordefault_checkbox.Checked = true;
            checkfordefault_checkbox.CheckState = CheckState.Checked;
            checkfordefault_checkbox.ForeColor = Color.Lavender;
            checkfordefault_checkbox.Location = new Point(13, 94);
            checkfordefault_checkbox.Name = "checkfordefault_checkbox";
            checkfordefault_checkbox.Size = new Size(157, 19);
            checkfordefault_checkbox.TabIndex = 32;
            checkfordefault_checkbox.Text = "Toggle Overwrite Default";
            checkfordefault_checkbox.UseVisualStyleBackColor = true;
            // 
            // autocreatecfg_checkbox
            // 
            autocreatecfg_checkbox.AutoSize = true;
            autocreatecfg_checkbox.Checked = true;
            autocreatecfg_checkbox.CheckState = CheckState.Checked;
            autocreatecfg_checkbox.ForeColor = Color.Lavender;
            autocreatecfg_checkbox.Location = new Point(13, 69);
            autocreatecfg_checkbox.Name = "autocreatecfg_checkbox";
            autocreatecfg_checkbox.Size = new Size(124, 19);
            autocreatecfg_checkbox.TabIndex = 31;
            autocreatecfg_checkbox.Text = "Toggle Create CFG";
            autocreatecfg_checkbox.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(customizeColor_Btn);
            panel1.Controls.Add(selPreset_lbl);
            panel1.Controls.Add(presetListExpandable);
            panel1.Controls.Add(presetList_dropbtn);
            panel1.Controls.Add(voicelines_checkbtn);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(277, 75);
            panel1.MaximumSize = new Size(134, 357);
            panel1.Name = "panel1";
            panel1.Size = new Size(134, 357);
            panel1.TabIndex = 28;
            // 
            // customizeColor_Btn
            // 
            customizeColor_Btn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            customizeColor_Btn.BackColor = SystemColors.ControlDarkDark;
            customizeColor_Btn.BackgroundImageLayout = ImageLayout.None;
            customizeColor_Btn.Cursor = Cursors.Hand;
            customizeColor_Btn.FlatAppearance.BorderColor = SystemColors.GradientInactiveCaption;
            customizeColor_Btn.FlatAppearance.BorderSize = 0;
            customizeColor_Btn.FlatAppearance.MouseOverBackColor = Color.Indigo;
            customizeColor_Btn.FlatStyle = FlatStyle.Flat;
            customizeColor_Btn.ForeColor = SystemColors.ButtonFace;
            customizeColor_Btn.Location = new Point(31, 261);
            customizeColor_Btn.Margin = new Padding(25, 3, 25, 3);
            customizeColor_Btn.Name = "customizeColor_Btn";
            customizeColor_Btn.Size = new Size(78, 26);
            customizeColor_Btn.TabIndex = 37;
            customizeColor_Btn.Tag = "";
            customizeColor_Btn.Text = "Customize";
            customizeColor_Btn.UseVisualStyleBackColor = false;
            customizeColor_Btn.Click += customizeColor_Btn_Click;
            // 
            // selPreset_lbl
            // 
            selPreset_lbl.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            selPreset_lbl.AutoSize = true;
            selPreset_lbl.BackColor = Color.Transparent;
            selPreset_lbl.ForeColor = Color.WhiteSmoke;
            selPreset_lbl.Location = new Point(25, 232);
            selPreset_lbl.Name = "selPreset_lbl";
            selPreset_lbl.Size = new Size(86, 15);
            selPreset_lbl.TabIndex = 31;
            selPreset_lbl.Text = "Selected: None";
            // 
            // presetListExpandable
            // 
            presetListExpandable.BackColor = Color.DimGray;
            presetListExpandable.BorderStyle = BorderStyle.FixedSingle;
            presetListExpandable.ForeColor = SystemColors.Menu;
            presetListExpandable.FormattingEnabled = true;
            presetListExpandable.ItemHeight = 15;
            presetListExpandable.Location = new Point(8, 92);
            presetListExpandable.MaximumSize = new Size(125, 137);
            presetListExpandable.MinimumSize = new Size(1, 1);
            presetListExpandable.Name = "presetListExpandable";
            presetListExpandable.Size = new Size(116, 137);
            presetListExpandable.TabIndex = 30;
            presetListExpandable.MouseDoubleClick += presetDoubleClick;
            // 
            // presetList_dropbtn
            // 
            presetList_dropbtn.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            presetList_dropbtn.BackColor = Color.DimGray;
            presetList_dropbtn.BackgroundImageLayout = ImageLayout.None;
            presetList_dropbtn.Cursor = Cursors.Hand;
            presetList_dropbtn.FlatAppearance.BorderColor = SystemColors.GradientInactiveCaption;
            presetList_dropbtn.FlatAppearance.BorderSize = 0;
            presetList_dropbtn.FlatAppearance.MouseOverBackColor = Color.Indigo;
            presetList_dropbtn.FlatStyle = FlatStyle.Flat;
            presetList_dropbtn.ForeColor = SystemColors.ButtonFace;
            presetList_dropbtn.Location = new Point(8, 65);
            presetList_dropbtn.Margin = new Padding(25, 3, 25, 3);
            presetList_dropbtn.Name = "presetList_dropbtn";
            presetList_dropbtn.Size = new Size(116, 25);
            presetList_dropbtn.TabIndex = 29;
            presetList_dropbtn.Text = "Presets";
            presetList_dropbtn.UseVisualStyleBackColor = false;
            presetList_dropbtn.Click += presetList_dropbtn_Click;
            // 
            // voicelines_checkbtn
            // 
            voicelines_checkbtn.AutoSize = true;
            voicelines_checkbtn.Checked = true;
            voicelines_checkbtn.CheckState = CheckState.Checked;
            voicelines_checkbtn.ForeColor = Color.Lavender;
            voicelines_checkbtn.Location = new Point(8, 40);
            voicelines_checkbtn.Name = "voicelines_checkbtn";
            voicelines_checkbtn.Size = new Size(116, 19);
            voicelines_checkbtn.TabIndex = 28;
            voicelines_checkbtn.Text = "Enable Voicelines";
            voicelines_checkbtn.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            label2.AutoSize = true;
            label2.Font = new Font("Franklin Gothic Medium Cond", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Lavender;
            label2.Location = new Point(34, 0);
            label2.Name = "label2";
            label2.Size = new Size(68, 24);
            label2.TabIndex = 27;
            label2.Text = "Program";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // return_Btn
            // 
            return_Btn.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            return_Btn.BackColor = SystemColors.ControlDarkDark;
            return_Btn.BackgroundImageLayout = ImageLayout.None;
            return_Btn.Cursor = Cursors.Hand;
            return_Btn.FlatAppearance.BorderColor = SystemColors.GradientInactiveCaption;
            return_Btn.FlatAppearance.BorderSize = 0;
            return_Btn.FlatAppearance.MouseOverBackColor = Color.Indigo;
            return_Btn.FlatStyle = FlatStyle.Flat;
            return_Btn.ForeColor = SystemColors.ButtonFace;
            return_Btn.Location = new Point(186, 407);
            return_Btn.Margin = new Padding(25, 3, 25, 3);
            return_Btn.Name = "return_Btn";
            return_Btn.Size = new Size(82, 25);
            return_Btn.TabIndex = 27;
            return_Btn.Text = "Go back";
            return_Btn.UseVisualStyleBackColor = false;
            return_Btn.Click += return_Btn_Click;
            // 
            // presetDropTimer
            // 
            presetDropTimer.Interval = 25;
            presetDropTimer.Tick += presetDropTimer_Tick;
            // 
            // overlayTip_lbl
            // 
            overlayTip_lbl.Dock = DockStyle.Top;
            overlayTip_lbl.Font = new Font("Arial Rounded MT Bold", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            overlayTip_lbl.ForeColor = Color.FromArgb(255, 128, 128);
            overlayTip_lbl.Location = new Point(0, 30);
            overlayTip_lbl.Name = "overlayTip_lbl";
            overlayTip_lbl.Size = new Size(423, 18);
            overlayTip_lbl.TabIndex = 29;
            overlayTip_lbl.Text = "Press \"END\" key to move to next step";
            overlayTip_lbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Toggle_Tooltip
            // 
            Toggle_Tooltip.AutoPopDelay = 5000;
            Toggle_Tooltip.BackColor = SystemColors.GradientActiveCaption;
            Toggle_Tooltip.InitialDelay = 100;
            Toggle_Tooltip.ReshowDelay = 100;
            Toggle_Tooltip.ToolTipIcon = ToolTipIcon.Info;
            Toggle_Tooltip.ToolTipTitle = "What does this do?";
            // 
            // SettingsUserControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            Controls.Add(overlayTip_lbl);
            Controls.Add(return_Btn);
            Controls.Add(panel1);
            Controls.Add(toolsCfg_Panel);
            Controls.Add(pagelabel);
            Name = "SettingsUserControl";
            Size = new Size(423, 444);
            toolsCfg_Panel.ResumeLayout(false);
            toolsCfg_Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)itemClasses_OPD).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button rcvSet_Btn;
        private Label pagelabel;
        private Label label1;
        private Panel toolsCfg_Panel;
        private Panel panel1;
        private Label label2;
        private CheckBox voicelines_checkbtn;
        private Button return_Btn;
        private System.Windows.Forms.Timer presetDropTimer;
        private Button presetList_dropbtn;
        private ListBox presetListExpandable;
        private CheckBox autocreatecfg_checkbox;
        private CheckBox checkfordefault_checkbox;
        private Label overlayTip_lbl;
        private Label selPreset_lbl;
        private Button invSet_Btn;
        private Label label3;
        private Button devtools_btn;
        private ToolTip Toggle_Tooltip;
        private PictureBox itemClasses_OPD;
        private Label label4;
        private Button customizeColor_Btn;
        private Label importClassStatusFake_lbl;
    }
}
