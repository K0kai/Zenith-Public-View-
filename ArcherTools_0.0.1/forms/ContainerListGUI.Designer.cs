namespace ArcherTools_0._0._1.forms
{
    partial class ContainerListGUI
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ContainerListGUI));
            title_Label = new Label();
            panel1 = new Panel();
            viewContents_btn = new Button();
            obsolete_Tooltip = new ToolTip(components);
            success_Tooltip = new ToolTip(components);
            containerMenuStrip = new ContextMenuStrip(components);
            propertiesToolStripMenuItem = new ToolStripMenuItem();
            renameToolStripMenuItem1 = new ToolStripMenuItem();
            clearToolStripMenuItem1 = new ToolStripMenuItem();
            itemsToolStripMenuItem1 = new ToolStripMenuItem();
            configurationsToolStripMenuItem1 = new ToolStripMenuItem();
            invalidConfigurationsToolStripMenuItem = new ToolStripMenuItem();
            markAsToolStripMenuItem1 = new ToolStripMenuItem();
            completeToolStripMenuItem = new ToolStripMenuItem();
            incompleteToolStripMenuItem = new ToolStripMenuItem();
            standbyToolStripMenuItem = new ToolStripMenuItem();
            configurationsToolStripMenuItem = new ToolStripMenuItem();
            getFormattedConfigurationsToolStripMenuItem1 = new ToolStripMenuItem();
            getRawConfigurationsToolStripMenuItem = new ToolStripMenuItem();
            attachScanToolStripMenuItem = new ToolStripMenuItem();
            fromScansToolStripMenuItem = new ToolStripMenuItem();
            fromSelectionToolStripMenuItem = new ToolStripMenuItem();
            deleteToolStripMenuItem = new ToolStripMenuItem();
            DropdownTimer = new System.Windows.Forms.Timer(components);
            containerList_listbox = new ListBox();
            selectCtn_lbl = new Label();
            addCtn_btn = new Button();
            delCtn_btn = new Button();
            panel3 = new Panel();
            owner_Lbl = new Label();
            scanDocument_lbl = new Label();
            filter_panel = new Panel();
            filter_TxtBox = new TextBox();
            filter_lbl = new Label();
            getEmail_btn = new Button();
            generateReport_Btn = new Button();
            progress_lbl = new Label();
            size_lbl = new Label();
            status_lbl = new Label();
            release_cbbox = new ComboBox();
            release_lbl = new Label();
            panel2 = new Panel();
            pictureBox1 = new PictureBox();
            importCtn_picbox = new PictureBox();
            FilterInfo_ToolTip = new ToolTip(components);
            closeContainerToolStripMenuItem = new ToolStripMenuItem();
            panel1.SuspendLayout();
            containerMenuStrip.SuspendLayout();
            panel3.SuspendLayout();
            filter_panel.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)importCtn_picbox).BeginInit();
            SuspendLayout();
            // 
            // title_Label
            // 
            title_Label.Dock = DockStyle.Top;
            title_Label.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            title_Label.ForeColor = Color.Lavender;
            title_Label.Location = new Point(0, 0);
            title_Label.Name = "title_Label";
            title_Label.Size = new Size(384, 27);
            title_Label.TabIndex = 8;
            title_Label.Text = "Title";
            title_Label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.Controls.Add(viewContents_btn);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 354);
            panel1.Name = "panel1";
            panel1.Size = new Size(384, 49);
            panel1.TabIndex = 10;
            // 
            // viewContents_btn
            // 
            viewContents_btn.AutoSize = true;
            viewContents_btn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            viewContents_btn.BackColor = Color.FromArgb(47, 56, 74);
            viewContents_btn.BackgroundImageLayout = ImageLayout.None;
            viewContents_btn.Cursor = Cursors.Hand;
            viewContents_btn.FlatAppearance.BorderColor = Color.FromArgb(150, 54, 54);
            viewContents_btn.FlatAppearance.MouseOverBackColor = SystemColors.ControlDark;
            viewContents_btn.FlatStyle = FlatStyle.Flat;
            viewContents_btn.ForeColor = Color.LightGray;
            viewContents_btn.Location = new Point(3, 16);
            viewContents_btn.Margin = new Padding(25, 3, 25, 3);
            viewContents_btn.Name = "viewContents_btn";
            viewContents_btn.Size = new Size(95, 27);
            viewContents_btn.TabIndex = 15;
            viewContents_btn.Text = "View Contents";
            viewContents_btn.UseVisualStyleBackColor = false;
            viewContents_btn.Click += viewCfg_btn_Click;
            // 
            // obsolete_Tooltip
            // 
            obsolete_Tooltip.AutomaticDelay = 250;
            obsolete_Tooltip.ToolTipIcon = ToolTipIcon.Warning;
            obsolete_Tooltip.ToolTipTitle = "Attention";
            // 
            // success_Tooltip
            // 
            success_Tooltip.AutomaticDelay = 100;
            success_Tooltip.ToolTipIcon = ToolTipIcon.Info;
            success_Tooltip.ToolTipTitle = "Success";
            // 
            // containerMenuStrip
            // 
            containerMenuStrip.BackColor = Color.FromArgb(48, 48, 48);
            containerMenuStrip.Items.AddRange(new ToolStripItem[] { propertiesToolStripMenuItem, deleteToolStripMenuItem });
            containerMenuStrip.Name = "containerMenuStrip";
            containerMenuStrip.RenderMode = ToolStripRenderMode.Professional;
            containerMenuStrip.Size = new Size(159, 48);
            // 
            // propertiesToolStripMenuItem
            // 
            propertiesToolStripMenuItem.BackColor = Color.FromArgb(64, 64, 64);
            propertiesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { renameToolStripMenuItem1, clearToolStripMenuItem1, markAsToolStripMenuItem1, configurationsToolStripMenuItem, attachScanToolStripMenuItem, closeContainerToolStripMenuItem });
            propertiesToolStripMenuItem.ForeColor = Color.WhiteSmoke;
            propertiesToolStripMenuItem.Image = Properties.Resources.list_icon;
            propertiesToolStripMenuItem.Name = "propertiesToolStripMenuItem";
            propertiesToolStripMenuItem.Size = new Size(158, 22);
            propertiesToolStripMenuItem.Text = "Properties";
            // 
            // renameToolStripMenuItem1
            // 
            renameToolStripMenuItem1.BackColor = Color.FromArgb(64, 64, 64);
            renameToolStripMenuItem1.ForeColor = Color.WhiteSmoke;
            renameToolStripMenuItem1.Image = Properties.Resources.input_box;
            renameToolStripMenuItem1.Name = "renameToolStripMenuItem1";
            renameToolStripMenuItem1.Size = new Size(180, 22);
            renameToolStripMenuItem1.Text = "Rename";
            renameToolStripMenuItem1.Click += renameToolStripMenuItem1_Click;
            // 
            // clearToolStripMenuItem1
            // 
            clearToolStripMenuItem1.BackColor = Color.FromArgb(64, 64, 64);
            clearToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { itemsToolStripMenuItem1, configurationsToolStripMenuItem1, invalidConfigurationsToolStripMenuItem });
            clearToolStripMenuItem1.ForeColor = Color.WhiteSmoke;
            clearToolStripMenuItem1.Image = (Image)resources.GetObject("clearToolStripMenuItem1.Image");
            clearToolStripMenuItem1.Name = "clearToolStripMenuItem1";
            clearToolStripMenuItem1.Size = new Size(180, 22);
            clearToolStripMenuItem1.Text = "Clear";
            // 
            // itemsToolStripMenuItem1
            // 
            itemsToolStripMenuItem1.BackColor = Color.FromArgb(64, 64, 64);
            itemsToolStripMenuItem1.ForeColor = Color.WhiteSmoke;
            itemsToolStripMenuItem1.Image = Properties.Resources.cartons_icon;
            itemsToolStripMenuItem1.Name = "itemsToolStripMenuItem1";
            itemsToolStripMenuItem1.Size = new Size(191, 22);
            itemsToolStripMenuItem1.Text = "Items";
            itemsToolStripMenuItem1.Click += itemsToolStripMenuItem_Click;
            // 
            // configurationsToolStripMenuItem1
            // 
            configurationsToolStripMenuItem1.BackColor = Color.FromArgb(64, 64, 64);
            configurationsToolStripMenuItem1.ForeColor = Color.WhiteSmoke;
            configurationsToolStripMenuItem1.Image = Properties.Resources.gear_icon;
            configurationsToolStripMenuItem1.Name = "configurationsToolStripMenuItem1";
            configurationsToolStripMenuItem1.Size = new Size(191, 22);
            configurationsToolStripMenuItem1.Text = "Configurations";
            configurationsToolStripMenuItem1.Click += configurationsToolStripMenuItem_Click;
            // 
            // invalidConfigurationsToolStripMenuItem
            // 
            invalidConfigurationsToolStripMenuItem.BackColor = Color.FromArgb(64, 64, 64);
            invalidConfigurationsToolStripMenuItem.ForeColor = Color.WhiteSmoke;
            invalidConfigurationsToolStripMenuItem.Image = Properties.Resources.gear_crossed_icon;
            invalidConfigurationsToolStripMenuItem.Name = "invalidConfigurationsToolStripMenuItem";
            invalidConfigurationsToolStripMenuItem.Size = new Size(191, 22);
            invalidConfigurationsToolStripMenuItem.Text = "Invalid Configurations";
            invalidConfigurationsToolStripMenuItem.Click += invalidConfigurationsToolStripMenuItem_Click;
            // 
            // markAsToolStripMenuItem1
            // 
            markAsToolStripMenuItem1.BackColor = Color.FromArgb(64, 64, 64);
            markAsToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { completeToolStripMenuItem, incompleteToolStripMenuItem, standbyToolStripMenuItem });
            markAsToolStripMenuItem1.ForeColor = Color.WhiteSmoke;
            markAsToolStripMenuItem1.Name = "markAsToolStripMenuItem1";
            markAsToolStripMenuItem1.Size = new Size(180, 22);
            markAsToolStripMenuItem1.Text = "Mark As";
            // 
            // completeToolStripMenuItem
            // 
            completeToolStripMenuItem.BackColor = Color.FromArgb(64, 64, 64);
            completeToolStripMenuItem.ForeColor = Color.WhiteSmoke;
            completeToolStripMenuItem.Name = "completeToolStripMenuItem";
            completeToolStripMenuItem.Size = new Size(134, 22);
            completeToolStripMenuItem.Text = "Complete";
            completeToolStripMenuItem.Click += markAsCompleteToolStripMenuItem_Click;
            // 
            // incompleteToolStripMenuItem
            // 
            incompleteToolStripMenuItem.BackColor = Color.FromArgb(64, 64, 64);
            incompleteToolStripMenuItem.ForeColor = Color.WhiteSmoke;
            incompleteToolStripMenuItem.Name = "incompleteToolStripMenuItem";
            incompleteToolStripMenuItem.Size = new Size(134, 22);
            incompleteToolStripMenuItem.Text = "Incomplete";
            incompleteToolStripMenuItem.Click += markAsIncompleteToolStripMenuItem_Click;
            // 
            // standbyToolStripMenuItem
            // 
            standbyToolStripMenuItem.BackColor = Color.FromArgb(64, 64, 64);
            standbyToolStripMenuItem.ForeColor = Color.WhiteSmoke;
            standbyToolStripMenuItem.Name = "standbyToolStripMenuItem";
            standbyToolStripMenuItem.Size = new Size(134, 22);
            standbyToolStripMenuItem.Text = "Standby";
            standbyToolStripMenuItem.Click += markAsStandbyToolStripMenuItem_Click;
            // 
            // configurationsToolStripMenuItem
            // 
            configurationsToolStripMenuItem.BackColor = Color.FromArgb(64, 64, 64);
            configurationsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { getFormattedConfigurationsToolStripMenuItem1, getRawConfigurationsToolStripMenuItem });
            configurationsToolStripMenuItem.ForeColor = Color.WhiteSmoke;
            configurationsToolStripMenuItem.Image = Properties.Resources.gear_icon;
            configurationsToolStripMenuItem.Name = "configurationsToolStripMenuItem";
            configurationsToolStripMenuItem.Size = new Size(180, 22);
            configurationsToolStripMenuItem.Text = "Configurations";
            // 
            // getFormattedConfigurationsToolStripMenuItem1
            // 
            getFormattedConfigurationsToolStripMenuItem1.BackColor = Color.FromArgb(64, 64, 64);
            getFormattedConfigurationsToolStripMenuItem1.ForeColor = Color.WhiteSmoke;
            getFormattedConfigurationsToolStripMenuItem1.Name = "getFormattedConfigurationsToolStripMenuItem1";
            getFormattedConfigurationsToolStripMenuItem1.Size = new Size(232, 22);
            getFormattedConfigurationsToolStripMenuItem1.Text = "Get Formatted Configurations";
            getFormattedConfigurationsToolStripMenuItem1.Click += getFormattedConfigurationsToolStripMenuItem_Click;
            // 
            // getRawConfigurationsToolStripMenuItem
            // 
            getRawConfigurationsToolStripMenuItem.BackColor = Color.FromArgb(64, 64, 64);
            getRawConfigurationsToolStripMenuItem.ForeColor = Color.WhiteSmoke;
            getRawConfigurationsToolStripMenuItem.Name = "getRawConfigurationsToolStripMenuItem";
            getRawConfigurationsToolStripMenuItem.Size = new Size(232, 22);
            getRawConfigurationsToolStripMenuItem.Text = "Get Raw Configurations";
            getRawConfigurationsToolStripMenuItem.Click += getRawConfigurationsToolStripMenuItem_Click;
            // 
            // attachScanToolStripMenuItem
            // 
            attachScanToolStripMenuItem.BackColor = Color.FromArgb(64, 64, 64);
            attachScanToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { fromScansToolStripMenuItem, fromSelectionToolStripMenuItem });
            attachScanToolStripMenuItem.ForeColor = Color.WhiteSmoke;
            attachScanToolStripMenuItem.Image = Properties.Resources.pdf;
            attachScanToolStripMenuItem.Name = "attachScanToolStripMenuItem";
            attachScanToolStripMenuItem.Size = new Size(180, 22);
            attachScanToolStripMenuItem.Text = "Attach Scan";
            attachScanToolStripMenuItem.Click += attachEmailToolStripMenuItem_Click;
            // 
            // fromScansToolStripMenuItem
            // 
            fromScansToolStripMenuItem.BackColor = Color.FromArgb(64, 64, 64);
            fromScansToolStripMenuItem.ForeColor = Color.LightGray;
            fromScansToolStripMenuItem.Name = "fromScansToolStripMenuItem";
            fromScansToolStripMenuItem.Size = new Size(180, 22);
            fromScansToolStripMenuItem.Text = "From Scans";
            fromScansToolStripMenuItem.Click += fromScansToolStripMenuItem_Click;
            // 
            // fromSelectionToolStripMenuItem
            // 
            fromSelectionToolStripMenuItem.BackColor = Color.FromArgb(64, 64, 64);
            fromSelectionToolStripMenuItem.ForeColor = Color.LightGray;
            fromSelectionToolStripMenuItem.Name = "fromSelectionToolStripMenuItem";
            fromSelectionToolStripMenuItem.Size = new Size(180, 22);
            fromSelectionToolStripMenuItem.Text = "From Selection";
            fromSelectionToolStripMenuItem.Click += fromSelectionToolStripMenuItem_Click;
            // 
            // deleteToolStripMenuItem
            // 
            deleteToolStripMenuItem.BackColor = Color.FromArgb(64, 64, 64);
            deleteToolStripMenuItem.ForeColor = Color.WhiteSmoke;
            deleteToolStripMenuItem.Image = Properties.Resources.delete;
            deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            deleteToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+Del";
            deleteToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Delete;
            deleteToolStripMenuItem.Size = new Size(158, 22);
            deleteToolStripMenuItem.Text = "Delete";
            deleteToolStripMenuItem.ToolTipText = "This action is irreversible.";
            deleteToolStripMenuItem.Click += deleteToolStripMenuItem_Click;
            deleteToolStripMenuItem.MouseEnter += ToolStripMenuItem_MouseEnter;
            deleteToolStripMenuItem.MouseLeave += ToolStripMenuItem_MouseLeave;
            // 
            // DropdownTimer
            // 
            DropdownTimer.Interval = 25;
            // 
            // containerList_listbox
            // 
            containerList_listbox.BackColor = Color.FromArgb(40, 40, 45);
            containerList_listbox.BorderStyle = BorderStyle.FixedSingle;
            containerList_listbox.DrawMode = DrawMode.OwnerDrawVariable;
            containerList_listbox.ForeColor = Color.LightGray;
            containerList_listbox.FormattingEnabled = true;
            containerList_listbox.ItemHeight = 15;
            containerList_listbox.Location = new Point(3, 56);
            containerList_listbox.Name = "containerList_listbox";
            containerList_listbox.Size = new Size(149, 212);
            containerList_listbox.TabIndex = 0;
            containerList_listbox.DrawItem += ContainerListBox_DrawItem;
            containerList_listbox.MeasureItem += ContainerListBox_MeasureItem;
            // 
            // selectCtn_lbl
            // 
            selectCtn_lbl.AutoEllipsis = true;
            selectCtn_lbl.BackColor = Color.Transparent;
            selectCtn_lbl.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            selectCtn_lbl.ForeColor = Color.LightGray;
            selectCtn_lbl.Location = new Point(3, 30);
            selectCtn_lbl.Name = "selectCtn_lbl";
            selectCtn_lbl.Size = new Size(166, 22);
            selectCtn_lbl.TabIndex = 12;
            selectCtn_lbl.Text = "Selected: None";
            selectCtn_lbl.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // addCtn_btn
            // 
            addCtn_btn.AutoSize = true;
            addCtn_btn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            addCtn_btn.BackColor = Color.FromArgb(47, 56, 74);
            addCtn_btn.BackgroundImageLayout = ImageLayout.None;
            addCtn_btn.Cursor = Cursors.Hand;
            addCtn_btn.FlatAppearance.BorderColor = Color.FromArgb(150, 54, 54);
            addCtn_btn.FlatAppearance.MouseOverBackColor = Color.OliveDrab;
            addCtn_btn.FlatStyle = FlatStyle.Flat;
            addCtn_btn.ForeColor = Color.LightGray;
            addCtn_btn.Location = new Point(13, 275);
            addCtn_btn.Margin = new Padding(25, 3, 25, 3);
            addCtn_btn.Name = "addCtn_btn";
            addCtn_btn.Size = new Size(27, 27);
            addCtn_btn.TabIndex = 13;
            addCtn_btn.Text = "+";
            addCtn_btn.UseVisualStyleBackColor = false;
            // 
            // delCtn_btn
            // 
            delCtn_btn.AutoSize = true;
            delCtn_btn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            delCtn_btn.BackColor = Color.FromArgb(47, 56, 74);
            delCtn_btn.BackgroundImageLayout = ImageLayout.None;
            delCtn_btn.Cursor = Cursors.Hand;
            delCtn_btn.FlatAppearance.BorderColor = Color.FromArgb(150, 54, 54);
            delCtn_btn.FlatAppearance.MouseOverBackColor = Color.IndianRed;
            delCtn_btn.FlatStyle = FlatStyle.Flat;
            delCtn_btn.ForeColor = Color.LightGray;
            delCtn_btn.Location = new Point(118, 275);
            delCtn_btn.Margin = new Padding(25, 3, 25, 3);
            delCtn_btn.Name = "delCtn_btn";
            delCtn_btn.Size = new Size(24, 27);
            delCtn_btn.TabIndex = 14;
            delCtn_btn.Text = "-";
            delCtn_btn.UseVisualStyleBackColor = false;
            // 
            // panel3
            // 
            panel3.Controls.Add(owner_Lbl);
            panel3.Controls.Add(scanDocument_lbl);
            panel3.Controls.Add(filter_panel);
            panel3.Controls.Add(getEmail_btn);
            panel3.Controls.Add(generateReport_Btn);
            panel3.Controls.Add(progress_lbl);
            panel3.Controls.Add(size_lbl);
            panel3.Controls.Add(status_lbl);
            panel3.Controls.Add(release_cbbox);
            panel3.Controls.Add(release_lbl);
            panel3.Dock = DockStyle.Right;
            panel3.Location = new Point(172, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(212, 310);
            panel3.TabIndex = 11;
            // 
            // owner_Lbl
            // 
            owner_Lbl.AutoSize = true;
            owner_Lbl.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            owner_Lbl.ForeColor = Color.LightGray;
            owner_Lbl.Location = new Point(5, 43);
            owner_Lbl.Margin = new Padding(5);
            owner_Lbl.Name = "owner_Lbl";
            owner_Lbl.Size = new Size(52, 17);
            owner_Lbl.TabIndex = 21;
            owner_Lbl.Text = "Owner:";
            owner_Lbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // scanDocument_lbl
            // 
            scanDocument_lbl.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            scanDocument_lbl.ForeColor = Color.LightGray;
            scanDocument_lbl.Location = new Point(5, 152);
            scanDocument_lbl.Margin = new Padding(5);
            scanDocument_lbl.Name = "scanDocument_lbl";
            scanDocument_lbl.Size = new Size(209, 53);
            scanDocument_lbl.TabIndex = 20;
            scanDocument_lbl.Text = "Document:";
            // 
            // filter_panel
            // 
            filter_panel.Controls.Add(filter_TxtBox);
            filter_panel.Controls.Add(filter_lbl);
            filter_panel.Location = new Point(5, 213);
            filter_panel.Name = "filter_panel";
            filter_panel.Size = new Size(204, 56);
            filter_panel.TabIndex = 19;
            // 
            // filter_TxtBox
            // 
            filter_TxtBox.BackColor = Color.FromArgb(40, 40, 45);
            filter_TxtBox.BorderStyle = BorderStyle.FixedSingle;
            filter_TxtBox.ForeColor = Color.LightGray;
            filter_TxtBox.Location = new Point(44, 20);
            filter_TxtBox.Name = "filter_TxtBox";
            filter_TxtBox.PlaceholderText = "Property or Value";
            filter_TxtBox.Size = new Size(100, 23);
            filter_TxtBox.TabIndex = 21;
            // 
            // filter_lbl
            // 
            filter_lbl.AutoSize = true;
            filter_lbl.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            filter_lbl.ForeColor = Color.LightGray;
            filter_lbl.Location = new Point(63, 0);
            filter_lbl.Name = "filter_lbl";
            filter_lbl.Size = new Size(60, 17);
            filter_lbl.TabIndex = 20;
            filter_lbl.Text = "Filter by:";
            filter_lbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // getEmail_btn
            // 
            getEmail_btn.AutoSize = true;
            getEmail_btn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            getEmail_btn.BackColor = Color.FromArgb(47, 56, 74);
            getEmail_btn.BackgroundImageLayout = ImageLayout.None;
            getEmail_btn.Cursor = Cursors.Hand;
            getEmail_btn.FlatAppearance.BorderColor = Color.FromArgb(150, 54, 54);
            getEmail_btn.FlatAppearance.MouseOverBackColor = SystemColors.ControlDark;
            getEmail_btn.FlatStyle = FlatStyle.Flat;
            getEmail_btn.ForeColor = Color.LightGray;
            getEmail_btn.Location = new Point(68, 277);
            getEmail_btn.Margin = new Padding(25, 3, 25, 3);
            getEmail_btn.Name = "getEmail_btn";
            getEmail_btn.Size = new Size(48, 27);
            getEmail_btn.TabIndex = 18;
            getEmail_btn.Text = "Email";
            getEmail_btn.UseVisualStyleBackColor = false;
            getEmail_btn.Click += getEmail_btn_Click;
            // 
            // generateReport_Btn
            // 
            generateReport_Btn.AutoSize = true;
            generateReport_Btn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            generateReport_Btn.BackColor = Color.FromArgb(47, 56, 74);
            generateReport_Btn.BackgroundImageLayout = ImageLayout.None;
            generateReport_Btn.Cursor = Cursors.Hand;
            generateReport_Btn.FlatAppearance.BorderColor = Color.FromArgb(150, 54, 54);
            generateReport_Btn.FlatAppearance.MouseOverBackColor = SystemColors.ControlDark;
            generateReport_Btn.FlatStyle = FlatStyle.Flat;
            generateReport_Btn.ForeColor = Color.LightGray;
            generateReport_Btn.Location = new Point(5, 277);
            generateReport_Btn.Margin = new Padding(25, 3, 25, 3);
            generateReport_Btn.Name = "generateReport_Btn";
            generateReport_Btn.Size = new Size(54, 27);
            generateReport_Btn.TabIndex = 17;
            generateReport_Btn.Text = "Report";
            generateReport_Btn.UseVisualStyleBackColor = false;
            generateReport_Btn.Click += generateReport_Btn_Click;
            // 
            // progress_lbl
            // 
            progress_lbl.AutoSize = true;
            progress_lbl.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            progress_lbl.ForeColor = Color.LightGray;
            progress_lbl.Location = new Point(5, 124);
            progress_lbl.Margin = new Padding(5);
            progress_lbl.Name = "progress_lbl";
            progress_lbl.Size = new Size(64, 17);
            progress_lbl.TabIndex = 16;
            progress_lbl.Text = "Progress:";
            progress_lbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // size_lbl
            // 
            size_lbl.AutoSize = true;
            size_lbl.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            size_lbl.ForeColor = Color.LightGray;
            size_lbl.Location = new Point(5, 97);
            size_lbl.Margin = new Padding(5);
            size_lbl.Name = "size_lbl";
            size_lbl.Size = new Size(34, 17);
            size_lbl.TabIndex = 15;
            size_lbl.Text = "Size:";
            size_lbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // status_lbl
            // 
            status_lbl.AutoSize = true;
            status_lbl.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            status_lbl.ForeColor = Color.LightGray;
            status_lbl.Location = new Point(5, 70);
            status_lbl.Margin = new Padding(5);
            status_lbl.Name = "status_lbl";
            status_lbl.Size = new Size(53, 17);
            status_lbl.TabIndex = 14;
            status_lbl.Text = "Status: ";
            status_lbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // release_cbbox
            // 
            release_cbbox.BackColor = Color.FromArgb(40, 40, 45);
            release_cbbox.FlatStyle = FlatStyle.Flat;
            release_cbbox.ForeColor = Color.LightGray;
            release_cbbox.FormattingEnabled = true;
            release_cbbox.Location = new Point(65, 10);
            release_cbbox.Name = "release_cbbox";
            release_cbbox.Size = new Size(51, 23);
            release_cbbox.TabIndex = 13;
            // 
            // release_lbl
            // 
            release_lbl.AutoSize = true;
            release_lbl.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            release_lbl.ForeColor = Color.LightGray;
            release_lbl.Location = new Point(5, 13);
            release_lbl.Margin = new Padding(5);
            release_lbl.Name = "release_lbl";
            release_lbl.Size = new Size(56, 17);
            release_lbl.TabIndex = 12;
            release_lbl.Text = "Release:";
            release_lbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(importCtn_picbox);
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(delCtn_btn);
            panel2.Controls.Add(addCtn_btn);
            panel2.Controls.Add(selectCtn_lbl);
            panel2.Controls.Add(containerList_listbox);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 44);
            panel2.Name = "panel2";
            panel2.Size = new Size(384, 310);
            panel2.TabIndex = 11;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImageLayout = ImageLayout.None;
            pictureBox1.Enabled = false;
            pictureBox1.Image = Properties.Resources.import;
            pictureBox1.Location = new Point(49, 271);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(10, 10);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // importCtn_picbox
            // 
            importCtn_picbox.BackColor = Color.Transparent;
            importCtn_picbox.Cursor = Cursors.Hand;
            importCtn_picbox.Image = Properties.Resources.outlook_icon;
            importCtn_picbox.Location = new Point(41, 271);
            importCtn_picbox.Name = "importCtn_picbox";
            importCtn_picbox.Size = new Size(14, 14);
            importCtn_picbox.SizeMode = PictureBoxSizeMode.StretchImage;
            importCtn_picbox.TabIndex = 15;
            importCtn_picbox.TabStop = false;
            importCtn_picbox.Click += importCtn_picbox_Click;
            // 
            // FilterInfo_ToolTip
            // 
            FilterInfo_ToolTip.AutoPopDelay = 5000;
            FilterInfo_ToolTip.InitialDelay = 250;
            FilterInfo_ToolTip.ReshowDelay = 250;
            FilterInfo_ToolTip.ToolTipIcon = ToolTipIcon.Info;
            FilterInfo_ToolTip.ToolTipTitle = "Information";
            // 
            // closeContainerToolStripMenuItem
            // 
            closeContainerToolStripMenuItem.BackColor = Color.FromArgb(64, 64, 64);
            closeContainerToolStripMenuItem.ForeColor = Color.LightGray;
            closeContainerToolStripMenuItem.Name = "closeContainerToolStripMenuItem";
            closeContainerToolStripMenuItem.Size = new Size(180, 22);
            closeContainerToolStripMenuItem.Text = "Close Container";
            closeContainerToolStripMenuItem.Click += closeContainerToolStripMenuItem_Click;
            // 
            // ContainerListGUI
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(36, 42, 54);
            ClientSize = new Size(384, 403);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(title_Label);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ContainerListGUI";
            ShowIcon = false;
            ShowInTaskbar = false;
            Text = "ContainerListGUI";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            containerMenuStrip.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            filter_panel.ResumeLayout(false);
            filter_panel.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)importCtn_picbox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label title_Label;
        private Panel panel1;
        private Button viewItems_btn;
        private Button viewContents_btn;
        private ToolTip obsolete_Tooltip;
        private ToolTip success_Tooltip;
        private ContextMenuStrip containerMenuStrip;
        private ToolStripMenuItem deleteToolStripMenuItem;
        private ToolStripMenuItem propertiesToolStripMenuItem;
        private ToolStripMenuItem renameToolStripMenuItem1;
        private ToolStripMenuItem clearToolStripMenuItem1;
        private ToolStripMenuItem markAsToolStripMenuItem1;
        private ToolStripMenuItem completeToolStripMenuItem;
        private ToolStripMenuItem incompleteToolStripMenuItem;
        private ToolStripMenuItem standbyToolStripMenuItem;
        private ToolStripMenuItem itemsToolStripMenuItem1;
        private ToolStripMenuItem configurationsToolStripMenuItem1;
        private ToolStripMenuItem attachScanToolStripMenuItem;
        private ToolStripMenuItem invalidConfigurationsToolStripMenuItem;
        private System.Windows.Forms.Timer DropdownTimer;
        private ToolStripMenuItem configurationsToolStripMenuItem;
        private ToolStripMenuItem getFormattedConfigurationsToolStripMenuItem1;
        private ToolStripMenuItem getRawConfigurationsToolStripMenuItem;
        private ListBox containerList_listbox;
        private Label selectCtn_lbl;
        private Button addCtn_btn;
        private Button delCtn_btn;
        private Panel panel3;
        private Label scanDocument_lbl;
        private Panel filter_panel;
        private Label filter_lbl;
        private Button getEmail_btn;
        private Button generateReport_Btn;
        private Label progress_lbl;
        private Label size_lbl;
        private Label status_lbl;
        private ComboBox release_cbbox;
        private Label release_lbl;
        private Panel panel2;
        private PictureBox importCtn_picbox;
        private PictureBox pictureBox1;
        private Label owner_Lbl;
        private TextBox filter_TxtBox;
        private ToolTip FilterInfo_ToolTip;
        private ToolStripMenuItem fromScansToolStripMenuItem;
        private ToolStripMenuItem fromSelectionToolStripMenuItem;
        private ToolStripMenuItem closeContainerToolStripMenuItem;
    }
}