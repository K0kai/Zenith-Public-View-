
using Scout.UI.Forms;

namespace Scout.UI.UserControls
{
    partial class UserReportSettingsUC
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
            RightPanel = new Panel();
            LeftPanel = new Panel();
            TopPanel = new Panel();
            TabPagesFlowLayout = new NoAutoScrollFlowLayoutPanel();
            UsersTabBtn = new DynamicTabButton();
            TablesTabBtn = new DynamicTabButton();
            FiltersTabBtn = new DynamicTabButton();
            PowerhouseTabBtn = new DynamicTabButton();
            SettingsTabBtn = new DynamicTabButton();
            separatorPanel = new Panel();
            CloseBtn = new Button();
            label1 = new Label();
            ButtonsFlowPanel = new NoAutoScrollFlowLayoutPanel();
            Table_TableStylesPanel = new Panel();
            ExcelTableStylesPicBox = new PictureBox();
            SelectTableStyleBtn = new Button();
            Table_PivotTableStylesPanel = new Panel();
            ExcelPivotTableStylePicBox = new PictureBox();
            SelectPivotTableStyleBtn = new Button();
            User_UsernamesList = new NoAutoScrollFlowLayoutPanel();
            User_AddOrRemoveUsernamePanel = new NoAutoScrollFlowLayoutPanel();
            AddUsername = new Button();
            addEmployeeLbl = new Label();
            RemoveUsername = new Button();
            User_IncludeUsersOutsideListChkBox = new CheckBox();
            Table_HeadersList = new FlowLayoutPanel();
            Table_AddAndRemoveHeadersPanel = new NoAutoScrollFlowLayoutPanel();
            AddHeader = new Button();
            AddHeadersLbl = new Label();
            RemoveHeader = new Button();
            Table_CustomTableList = new NoAutoScrollFlowLayoutPanel();
            Table_AddTablePanel = new FlowLayoutPanel();
            AddTable = new Button();
            AddTableLbl = new Label();
            button2 = new Button();
            Settings_CheckBoxList = new FlowLayoutPanel();
            mergeAndSumDupesChkBox = new CheckBox();
            repeatOverTimeChkBox = new CheckBox();
            FrequencyPanel = new Panel();
            FrequencyLbl = new Label();
            warnBeforeRepeatingChkBox = new CheckBox();
            frequencyNumericUpDown = new NumericUpDown();
            Pwh_LocOwnerPanel = new Panel();
            Location_Txtbox = new TextBox();
            Owner_Txtbox = new TextBox();
            Pwh_DatePanel = new Panel();
            ReportDateTxtBox = new TextBox();
            ReportDateSyncPicBox = new PictureBox();
            TimePickerTxtBox = new TextBox();
            Filter_FilterCtrlList = new NoAutoScrollFlowLayoutPanel();
            Filter_AddOrRemoveFIlter = new FlowLayoutPanel();
            Filter_AddFilterBtn = new Button();
            Filter_AddFilterLbl = new Label();
            Filter_RemoveFilterBtn = new Button();
            General_SaveAndLoadReportsPanel = new Panel();
            LoadReportButton = new Button();
            SaveReportButton = new Button();
            TablesContextStrip = new ContextMenuStrip(components);
            NotImplementedTip = new ToolTip(components);
            ExtractAndRunReportBtn = new Button();
            RunReportBtn = new Button();
            BottomPanel = new Panel();
            panel1 = new Panel();
            TopPanel.SuspendLayout();
            TabPagesFlowLayout.SuspendLayout();
            ButtonsFlowPanel.SuspendLayout();
            Table_TableStylesPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ExcelTableStylesPicBox).BeginInit();
            Table_PivotTableStylesPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ExcelPivotTableStylePicBox).BeginInit();
            User_AddOrRemoveUsernamePanel.SuspendLayout();
            Table_AddAndRemoveHeadersPanel.SuspendLayout();
            Table_AddTablePanel.SuspendLayout();
            Settings_CheckBoxList.SuspendLayout();
            FrequencyPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)frequencyNumericUpDown).BeginInit();
            Pwh_LocOwnerPanel.SuspendLayout();
            Pwh_DatePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ReportDateSyncPicBox).BeginInit();
            Filter_AddOrRemoveFIlter.SuspendLayout();
            General_SaveAndLoadReportsPanel.SuspendLayout();
            BottomPanel.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // RightPanel
            // 
            RightPanel.Dock = DockStyle.Right;
            RightPanel.Location = new Point(467, 0);
            RightPanel.Name = "RightPanel";
            RightPanel.Size = new Size(10, 508);
            RightPanel.TabIndex = 6;
            // 
            // LeftPanel
            // 
            LeftPanel.Dock = DockStyle.Left;
            LeftPanel.Location = new Point(0, 109);
            LeftPanel.Name = "LeftPanel";
            LeftPanel.Size = new Size(10, 399);
            LeftPanel.TabIndex = 5;
            // 
            // TopPanel
            // 
            TopPanel.BackColor = Color.Transparent;
            TopPanel.Controls.Add(TabPagesFlowLayout);
            TopPanel.Controls.Add(separatorPanel);
            TopPanel.Controls.Add(CloseBtn);
            TopPanel.Controls.Add(label1);
            TopPanel.Dock = DockStyle.Top;
            TopPanel.Location = new Point(0, 0);
            TopPanel.Name = "TopPanel";
            TopPanel.Size = new Size(467, 109);
            TopPanel.TabIndex = 3;
            // 
            // TabPagesFlowLayout
            // 
            TabPagesFlowLayout.Controls.Add(UsersTabBtn);
            TabPagesFlowLayout.Controls.Add(TablesTabBtn);
            TabPagesFlowLayout.Controls.Add(FiltersTabBtn);
            TabPagesFlowLayout.Controls.Add(PowerhouseTabBtn);
            TabPagesFlowLayout.Controls.Add(SettingsTabBtn);
            TabPagesFlowLayout.Dock = DockStyle.Top;
            TabPagesFlowLayout.Location = new Point(0, 60);
            TabPagesFlowLayout.Name = "TabPagesFlowLayout";
            TabPagesFlowLayout.Size = new Size(467, 29);
            TabPagesFlowLayout.TabIndex = 4;
            // 
            // UsersTabBtn
            // 
            UsersTabBtn.BackColor = Color.FromArgb(36, 36, 36);
            UsersTabBtn.FlatStyle = FlatStyle.Flat;
            UsersTabBtn.Location = new Point(3, 3);
            UsersTabBtn.Margin = new Padding(3, 3, 10, 3);
            UsersTabBtn.Name = "UsersTabBtn";
            UsersTabBtn.Pseudonym = "User";
            UsersTabBtn.Size = new Size(75, 26);
            UsersTabBtn.TabIndex = 1;
            UsersTabBtn.TabName = "Employees";
            UsersTabBtn.Text = "Users";
            UsersTabBtn.UseVisualStyleBackColor = false;
            // 
            // TablesTabBtn
            // 
            TablesTabBtn.BackColor = Color.FromArgb(36, 36, 36);
            TablesTabBtn.FlatStyle = FlatStyle.Flat;
            TablesTabBtn.Location = new Point(91, 3);
            TablesTabBtn.Margin = new Padding(3, 3, 10, 3);
            TablesTabBtn.Name = "TablesTabBtn";
            TablesTabBtn.Pseudonym = "Table";
            TablesTabBtn.Size = new Size(75, 26);
            TablesTabBtn.TabIndex = 0;
            TablesTabBtn.TabName = "Tables";
            TablesTabBtn.Text = "Tables";
            TablesTabBtn.UseVisualStyleBackColor = false;
            // 
            // FiltersTabBtn
            // 
            FiltersTabBtn.BackColor = Color.FromArgb(36, 36, 36);
            FiltersTabBtn.FlatStyle = FlatStyle.Flat;
            FiltersTabBtn.Location = new Point(179, 3);
            FiltersTabBtn.Margin = new Padding(3, 3, 10, 3);
            FiltersTabBtn.Name = "FiltersTabBtn";
            FiltersTabBtn.Pseudonym = "Filter";
            FiltersTabBtn.Size = new Size(63, 26);
            FiltersTabBtn.TabIndex = 4;
            FiltersTabBtn.TabName = "Filters";
            FiltersTabBtn.Text = "Filters";
            FiltersTabBtn.UseVisualStyleBackColor = false;
            // 
            // PowerhouseTabBtn
            // 
            PowerhouseTabBtn.BackColor = Color.FromArgb(36, 36, 36);
            PowerhouseTabBtn.FlatStyle = FlatStyle.Flat;
            PowerhouseTabBtn.Location = new Point(255, 3);
            PowerhouseTabBtn.Margin = new Padding(3, 3, 10, 3);
            PowerhouseTabBtn.Name = "PowerhouseTabBtn";
            PowerhouseTabBtn.Pseudonym = "Pwh";
            PowerhouseTabBtn.Size = new Size(89, 26);
            PowerhouseTabBtn.TabIndex = 2;
            PowerhouseTabBtn.TabName = "Powerhouse";
            PowerhouseTabBtn.Text = "Powerhouse";
            PowerhouseTabBtn.UseVisualStyleBackColor = false;
            // 
            // SettingsTabBtn
            // 
            SettingsTabBtn.BackColor = Color.FromArgb(36, 36, 36);
            SettingsTabBtn.FlatStyle = FlatStyle.Flat;
            SettingsTabBtn.Location = new Point(357, 3);
            SettingsTabBtn.Margin = new Padding(3, 3, 10, 3);
            SettingsTabBtn.Name = "SettingsTabBtn";
            SettingsTabBtn.Pseudonym = "Settings";
            SettingsTabBtn.Size = new Size(63, 26);
            SettingsTabBtn.TabIndex = 3;
            SettingsTabBtn.TabName = "Settings";
            SettingsTabBtn.Text = "Settings";
            SettingsTabBtn.UseVisualStyleBackColor = false;
            // 
            // separatorPanel
            // 
            separatorPanel.AutoScroll = true;
            separatorPanel.Dock = DockStyle.Top;
            separatorPanel.Location = new Point(0, 28);
            separatorPanel.Name = "separatorPanel";
            separatorPanel.Padding = new Padding(10, 0, 0, 0);
            separatorPanel.Size = new Size(467, 32);
            separatorPanel.TabIndex = 3;
            // 
            // CloseBtn
            // 
            CloseBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            CloseBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(192, 0, 0);
            CloseBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 128, 128);
            CloseBtn.FlatStyle = FlatStyle.Flat;
            CloseBtn.Font = new Font("Showcard Gothic", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CloseBtn.Location = new Point(442, 1);
            CloseBtn.Name = "CloseBtn";
            CloseBtn.Size = new Size(25, 27);
            CloseBtn.TabIndex = 2;
            CloseBtn.Text = "X";
            CloseBtn.UseVisualStyleBackColor = true;
            CloseBtn.Click += CloseBtn_Click;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.WhiteSmoke;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(467, 28);
            label1.TabIndex = 1;
            label1.Text = "User Reports";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ButtonsFlowPanel
            // 
            ButtonsFlowPanel.AutoScroll = true;
            ButtonsFlowPanel.Controls.Add(Table_TableStylesPanel);
            ButtonsFlowPanel.Controls.Add(Table_PivotTableStylesPanel);
            ButtonsFlowPanel.Controls.Add(User_UsernamesList);
            ButtonsFlowPanel.Controls.Add(User_AddOrRemoveUsernamePanel);
            ButtonsFlowPanel.Controls.Add(User_IncludeUsersOutsideListChkBox);
            ButtonsFlowPanel.Controls.Add(Table_HeadersList);
            ButtonsFlowPanel.Controls.Add(Table_AddAndRemoveHeadersPanel);
            ButtonsFlowPanel.Controls.Add(Table_CustomTableList);
            ButtonsFlowPanel.Controls.Add(Table_AddTablePanel);
            ButtonsFlowPanel.Controls.Add(Settings_CheckBoxList);
            ButtonsFlowPanel.Controls.Add(Pwh_LocOwnerPanel);
            ButtonsFlowPanel.Controls.Add(Pwh_DatePanel);
            ButtonsFlowPanel.Controls.Add(Filter_FilterCtrlList);
            ButtonsFlowPanel.Controls.Add(Filter_AddOrRemoveFIlter);
            ButtonsFlowPanel.Controls.Add(General_SaveAndLoadReportsPanel);
            ButtonsFlowPanel.Dock = DockStyle.Fill;
            ButtonsFlowPanel.FlowDirection = FlowDirection.TopDown;
            ButtonsFlowPanel.Location = new Point(0, 109);
            ButtonsFlowPanel.Name = "ButtonsFlowPanel";
            ButtonsFlowPanel.Padding = new Padding(110, 0, 0, 0);
            ButtonsFlowPanel.Size = new Size(467, 399);
            ButtonsFlowPanel.TabIndex = 7;
            ButtonsFlowPanel.WrapContents = false;
            // 
            // Table_TableStylesPanel
            // 
            Table_TableStylesPanel.Anchor = AnchorStyles.Top;
            Table_TableStylesPanel.Controls.Add(ExcelTableStylesPicBox);
            Table_TableStylesPanel.Controls.Add(SelectTableStyleBtn);
            Table_TableStylesPanel.Location = new Point(196, 3);
            Table_TableStylesPanel.Name = "Table_TableStylesPanel";
            Table_TableStylesPanel.Size = new Size(198, 109);
            Table_TableStylesPanel.TabIndex = 16;
            // 
            // ExcelTableStylesPicBox
            // 
            ExcelTableStylesPicBox.Location = new Point(38, 3);
            ExcelTableStylesPicBox.Name = "ExcelTableStylesPicBox";
            ExcelTableStylesPicBox.Size = new Size(134, 76);
            ExcelTableStylesPicBox.SizeMode = PictureBoxSizeMode.Zoom;
            ExcelTableStylesPicBox.TabIndex = 15;
            ExcelTableStylesPicBox.TabStop = false;
            // 
            // SelectTableStyleBtn
            // 
            SelectTableStyleBtn.AutoSize = true;
            SelectTableStyleBtn.FlatStyle = FlatStyle.Flat;
            SelectTableStyleBtn.Location = new Point(55, 82);
            SelectTableStyleBtn.Margin = new Padding(100, 3, 3, 3);
            SelectTableStyleBtn.Name = "SelectTableStyleBtn";
            SelectTableStyleBtn.Size = new Size(100, 27);
            SelectTableStyleBtn.TabIndex = 14;
            SelectTableStyleBtn.Text = "Table Style";
            SelectTableStyleBtn.UseVisualStyleBackColor = true;
            SelectTableStyleBtn.Click += SelectTableStyleBtn_Click;
            // 
            // Table_PivotTableStylesPanel
            // 
            Table_PivotTableStylesPanel.Anchor = AnchorStyles.Top;
            Table_PivotTableStylesPanel.Controls.Add(ExcelPivotTableStylePicBox);
            Table_PivotTableStylesPanel.Controls.Add(SelectPivotTableStyleBtn);
            Table_PivotTableStylesPanel.Location = new Point(196, 118);
            Table_PivotTableStylesPanel.Name = "Table_PivotTableStylesPanel";
            Table_PivotTableStylesPanel.Size = new Size(198, 109);
            Table_PivotTableStylesPanel.TabIndex = 15;
            // 
            // ExcelPivotTableStylePicBox
            // 
            ExcelPivotTableStylePicBox.Location = new Point(38, 3);
            ExcelPivotTableStylePicBox.Name = "ExcelPivotTableStylePicBox";
            ExcelPivotTableStylePicBox.Size = new Size(134, 76);
            ExcelPivotTableStylePicBox.SizeMode = PictureBoxSizeMode.Zoom;
            ExcelPivotTableStylePicBox.TabIndex = 15;
            ExcelPivotTableStylePicBox.TabStop = false;
            // 
            // SelectPivotTableStyleBtn
            // 
            SelectPivotTableStyleBtn.AutoSize = true;
            SelectPivotTableStyleBtn.FlatStyle = FlatStyle.Flat;
            SelectPivotTableStyleBtn.Location = new Point(55, 82);
            SelectPivotTableStyleBtn.Margin = new Padding(100, 3, 3, 3);
            SelectPivotTableStyleBtn.Name = "SelectPivotTableStyleBtn";
            SelectPivotTableStyleBtn.Size = new Size(105, 27);
            SelectPivotTableStyleBtn.TabIndex = 14;
            SelectPivotTableStyleBtn.Text = "Pivot Table Style";
            SelectPivotTableStyleBtn.UseVisualStyleBackColor = true;
            SelectPivotTableStyleBtn.Click += SelectPivotTableStyleBtn_Click;
            // 
            // User_UsernamesList
            // 
            User_UsernamesList.AutoScroll = true;
            User_UsernamesList.BorderStyle = BorderStyle.FixedSingle;
            User_UsernamesList.Location = new Point(115, 231);
            User_UsernamesList.Margin = new Padding(5, 1, 0, 0);
            User_UsernamesList.Name = "User_UsernamesList";
            User_UsernamesList.Size = new Size(292, 225);
            User_UsernamesList.TabIndex = 1;
            // 
            // User_AddOrRemoveUsernamePanel
            // 
            User_AddOrRemoveUsernamePanel.Anchor = AnchorStyles.Top;
            User_AddOrRemoveUsernamePanel.BorderStyle = BorderStyle.FixedSingle;
            User_AddOrRemoveUsernamePanel.Controls.Add(AddUsername);
            User_AddOrRemoveUsernamePanel.Controls.Add(addEmployeeLbl);
            User_AddOrRemoveUsernamePanel.Controls.Add(RemoveUsername);
            User_AddOrRemoveUsernamePanel.Location = new Point(194, 459);
            User_AddOrRemoveUsernamePanel.Margin = new Padding(0, 3, 3, 3);
            User_AddOrRemoveUsernamePanel.Name = "User_AddOrRemoveUsernamePanel";
            User_AddOrRemoveUsernamePanel.Size = new Size(199, 31);
            User_AddOrRemoveUsernamePanel.TabIndex = 3;
            User_AddOrRemoveUsernamePanel.WrapContents = false;
            // 
            // AddUsername
            // 
            AddUsername.FlatAppearance.BorderColor = Color.FromArgb(128, 255, 128);
            AddUsername.FlatStyle = FlatStyle.Flat;
            AddUsername.Location = new Point(3, 3);
            AddUsername.Margin = new Padding(3, 3, 30, 3);
            AddUsername.Name = "AddUsername";
            AddUsername.Size = new Size(23, 24);
            AddUsername.TabIndex = 2;
            AddUsername.Text = "+";
            AddUsername.UseVisualStyleBackColor = true;
            AddUsername.Click += AddUsername_Click;
            // 
            // addEmployeeLbl
            // 
            addEmployeeLbl.AutoSize = true;
            addEmployeeLbl.Location = new Point(59, 8);
            addEmployeeLbl.Margin = new Padding(3, 8, 25, 0);
            addEmployeeLbl.Name = "addEmployeeLbl";
            addEmployeeLbl.Size = new Size(84, 15);
            addEmployeeLbl.TabIndex = 4;
            addEmployeeLbl.Text = "Add Employee";
            // 
            // RemoveUsername
            // 
            RemoveUsername.FlatAppearance.BorderColor = Color.IndianRed;
            RemoveUsername.FlatStyle = FlatStyle.Flat;
            RemoveUsername.Location = new Point(171, 3);
            RemoveUsername.Name = "RemoveUsername";
            RemoveUsername.Size = new Size(23, 24);
            RemoveUsername.TabIndex = 3;
            RemoveUsername.Text = "-";
            RemoveUsername.UseVisualStyleBackColor = true;
            RemoveUsername.Click += RemoveUsername_Click;
            // 
            // User_IncludeUsersOutsideListChkBox
            // 
            User_IncludeUsersOutsideListChkBox.AutoSize = true;
            User_IncludeUsersOutsideListChkBox.BackColor = Color.FromArgb(24, 24, 24);
            User_IncludeUsersOutsideListChkBox.FlatStyle = FlatStyle.Flat;
            User_IncludeUsersOutsideListChkBox.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            User_IncludeUsersOutsideListChkBox.Location = new Point(113, 493);
            User_IncludeUsersOutsideListChkBox.Margin = new Padding(3, 0, 0, 2);
            User_IncludeUsersOutsideListChkBox.Name = "User_IncludeUsersOutsideListChkBox";
            User_IncludeUsersOutsideListChkBox.Size = new Size(222, 21);
            User_IncludeUsersOutsideListChkBox.TabIndex = 6;
            User_IncludeUsersOutsideListChkBox.Text = "Include employees not in the list";
            User_IncludeUsersOutsideListChkBox.UseVisualStyleBackColor = false;
            // 
            // Table_HeadersList
            // 
            Table_HeadersList.Anchor = AnchorStyles.Top;
            Table_HeadersList.AutoScroll = true;
            Table_HeadersList.BorderStyle = BorderStyle.FixedSingle;
            Table_HeadersList.Location = new Point(148, 519);
            Table_HeadersList.Name = "Table_HeadersList";
            Table_HeadersList.Size = new Size(294, 231);
            Table_HeadersList.TabIndex = 9;
            // 
            // Table_AddAndRemoveHeadersPanel
            // 
            Table_AddAndRemoveHeadersPanel.Anchor = AnchorStyles.Top;
            Table_AddAndRemoveHeadersPanel.BorderStyle = BorderStyle.FixedSingle;
            Table_AddAndRemoveHeadersPanel.Controls.Add(AddHeader);
            Table_AddAndRemoveHeadersPanel.Controls.Add(AddHeadersLbl);
            Table_AddAndRemoveHeadersPanel.Controls.Add(RemoveHeader);
            Table_AddAndRemoveHeadersPanel.Location = new Point(191, 756);
            Table_AddAndRemoveHeadersPanel.Name = "Table_AddAndRemoveHeadersPanel";
            Table_AddAndRemoveHeadersPanel.Size = new Size(208, 31);
            Table_AddAndRemoveHeadersPanel.TabIndex = 8;
            Table_AddAndRemoveHeadersPanel.WrapContents = false;
            // 
            // AddHeader
            // 
            AddHeader.FlatAppearance.BorderColor = Color.FromArgb(128, 255, 128);
            AddHeader.FlatStyle = FlatStyle.Flat;
            AddHeader.Font = new Font("Segoe UI", 9F);
            AddHeader.Location = new Point(3, 3);
            AddHeader.Margin = new Padding(3, 3, 30, 3);
            AddHeader.Name = "AddHeader";
            AddHeader.Size = new Size(23, 24);
            AddHeader.TabIndex = 2;
            AddHeader.Text = "+";
            AddHeader.UseVisualStyleBackColor = true;
            AddHeader.Click += AddHeader_Click;
            // 
            // AddHeadersLbl
            // 
            AddHeadersLbl.AutoSize = true;
            AddHeadersLbl.Location = new Point(59, 8);
            AddHeadersLbl.Margin = new Padding(3, 8, 47, 0);
            AddHeadersLbl.Name = "AddHeadersLbl";
            AddHeadersLbl.Size = new Size(70, 15);
            AddHeadersLbl.TabIndex = 4;
            AddHeadersLbl.Text = "Add Header";
            // 
            // RemoveHeader
            // 
            RemoveHeader.FlatAppearance.BorderColor = Color.IndianRed;
            RemoveHeader.FlatStyle = FlatStyle.Flat;
            RemoveHeader.Location = new Point(179, 3);
            RemoveHeader.Name = "RemoveHeader";
            RemoveHeader.Size = new Size(23, 24);
            RemoveHeader.TabIndex = 3;
            RemoveHeader.Text = "-";
            RemoveHeader.UseVisualStyleBackColor = true;
            RemoveHeader.Click += RemoveHeader_Click;
            // 
            // Table_CustomTableList
            // 
            Table_CustomTableList.Anchor = AnchorStyles.Top;
            Table_CustomTableList.AutoScroll = true;
            Table_CustomTableList.BorderStyle = BorderStyle.FixedSingle;
            Table_CustomTableList.Location = new Point(151, 793);
            Table_CustomTableList.Name = "Table_CustomTableList";
            Table_CustomTableList.Size = new Size(287, 231);
            Table_CustomTableList.TabIndex = 10;
            // 
            // Table_AddTablePanel
            // 
            Table_AddTablePanel.Anchor = AnchorStyles.Top;
            Table_AddTablePanel.BorderStyle = BorderStyle.FixedSingle;
            Table_AddTablePanel.Controls.Add(AddTable);
            Table_AddTablePanel.Controls.Add(AddTableLbl);
            Table_AddTablePanel.Controls.Add(button2);
            Table_AddTablePanel.Location = new Point(191, 1030);
            Table_AddTablePanel.Name = "Table_AddTablePanel";
            Table_AddTablePanel.Size = new Size(208, 31);
            Table_AddTablePanel.TabIndex = 9;
            Table_AddTablePanel.WrapContents = false;
            // 
            // AddTable
            // 
            AddTable.FlatAppearance.BorderColor = Color.FromArgb(128, 255, 128);
            AddTable.FlatStyle = FlatStyle.Flat;
            AddTable.Font = new Font("Segoe UI", 9F);
            AddTable.Location = new Point(3, 3);
            AddTable.Margin = new Padding(3, 3, 35, 3);
            AddTable.Name = "AddTable";
            AddTable.Size = new Size(23, 24);
            AddTable.TabIndex = 2;
            AddTable.Text = "+";
            AddTable.UseVisualStyleBackColor = true;
            AddTable.Click += AddTable_Click;
            // 
            // AddTableLbl
            // 
            AddTableLbl.AutoSize = true;
            AddTableLbl.Location = new Point(64, 8);
            AddTableLbl.Margin = new Padding(3, 8, 55, 0);
            AddTableLbl.Name = "AddTableLbl";
            AddTableLbl.Size = new Size(60, 15);
            AddTableLbl.TabIndex = 4;
            AddTableLbl.Text = "Add Table";
            // 
            // button2
            // 
            button2.FlatAppearance.BorderColor = Color.IndianRed;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Location = new Point(182, 3);
            button2.Name = "button2";
            button2.Size = new Size(23, 24);
            button2.TabIndex = 3;
            button2.Text = "-";
            button2.UseVisualStyleBackColor = true;
            // 
            // Settings_CheckBoxList
            // 
            Settings_CheckBoxList.Anchor = AnchorStyles.Top;
            Settings_CheckBoxList.AutoScroll = true;
            Settings_CheckBoxList.BorderStyle = BorderStyle.FixedSingle;
            Settings_CheckBoxList.Controls.Add(mergeAndSumDupesChkBox);
            Settings_CheckBoxList.Controls.Add(repeatOverTimeChkBox);
            Settings_CheckBoxList.Controls.Add(FrequencyPanel);
            Settings_CheckBoxList.FlowDirection = FlowDirection.TopDown;
            Settings_CheckBoxList.Location = new Point(187, 1067);
            Settings_CheckBoxList.Name = "Settings_CheckBoxList";
            Settings_CheckBoxList.Size = new Size(216, 100);
            Settings_CheckBoxList.TabIndex = 6;
            Settings_CheckBoxList.WrapContents = false;
            // 
            // mergeAndSumDupesChkBox
            // 
            mergeAndSumDupesChkBox.AutoSize = true;
            mergeAndSumDupesChkBox.BackColor = Color.FromArgb(24, 24, 24);
            mergeAndSumDupesChkBox.FlatStyle = FlatStyle.Flat;
            mergeAndSumDupesChkBox.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            mergeAndSumDupesChkBox.Location = new Point(3, 0);
            mergeAndSumDupesChkBox.Margin = new Padding(3, 0, 0, 2);
            mergeAndSumDupesChkBox.Name = "mergeAndSumDupesChkBox";
            mergeAndSumDupesChkBox.Size = new Size(185, 21);
            mergeAndSumDupesChkBox.TabIndex = 5;
            mergeAndSumDupesChkBox.Text = "Merge and sum duplicates";
            mergeAndSumDupesChkBox.UseVisualStyleBackColor = false;
            // 
            // repeatOverTimeChkBox
            // 
            repeatOverTimeChkBox.AutoSize = true;
            repeatOverTimeChkBox.BackColor = Color.FromArgb(24, 24, 24);
            repeatOverTimeChkBox.FlatStyle = FlatStyle.Flat;
            repeatOverTimeChkBox.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            repeatOverTimeChkBox.Location = new Point(3, 23);
            repeatOverTimeChkBox.Margin = new Padding(3, 0, 0, 2);
            repeatOverTimeChkBox.Name = "repeatOverTimeChkBox";
            repeatOverTimeChkBox.Size = new Size(128, 21);
            repeatOverTimeChkBox.TabIndex = 6;
            repeatOverTimeChkBox.Text = "Repeat over time";
            repeatOverTimeChkBox.UseVisualStyleBackColor = false;
            // 
            // FrequencyPanel
            // 
            FrequencyPanel.Controls.Add(FrequencyLbl);
            FrequencyPanel.Controls.Add(warnBeforeRepeatingChkBox);
            FrequencyPanel.Controls.Add(frequencyNumericUpDown);
            FrequencyPanel.Dock = DockStyle.Top;
            FrequencyPanel.Location = new Point(3, 49);
            FrequencyPanel.Name = "FrequencyPanel";
            FrequencyPanel.Size = new Size(182, 84);
            FrequencyPanel.TabIndex = 9;
            // 
            // FrequencyLbl
            // 
            FrequencyLbl.AutoSize = true;
            FrequencyLbl.Location = new Point(3, 0);
            FrequencyLbl.Name = "FrequencyLbl";
            FrequencyLbl.Size = new Size(129, 15);
            FrequencyLbl.TabIndex = 8;
            FrequencyLbl.Text = "Frequency (in seconds)";
            // 
            // warnBeforeRepeatingChkBox
            // 
            warnBeforeRepeatingChkBox.AutoSize = true;
            warnBeforeRepeatingChkBox.BackColor = Color.FromArgb(24, 24, 24);
            warnBeforeRepeatingChkBox.Checked = true;
            warnBeforeRepeatingChkBox.CheckState = CheckState.Checked;
            warnBeforeRepeatingChkBox.FlatStyle = FlatStyle.Flat;
            warnBeforeRepeatingChkBox.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            warnBeforeRepeatingChkBox.ForeColor = Color.LightGray;
            warnBeforeRepeatingChkBox.Location = new Point(3, 61);
            warnBeforeRepeatingChkBox.Margin = new Padding(3, 0, 0, 2);
            warnBeforeRepeatingChkBox.Name = "warnBeforeRepeatingChkBox";
            warnBeforeRepeatingChkBox.Size = new Size(161, 21);
            warnBeforeRepeatingChkBox.TabIndex = 10;
            warnBeforeRepeatingChkBox.Text = "Warn before repeating";
            warnBeforeRepeatingChkBox.UseVisualStyleBackColor = false;
            // 
            // frequencyNumericUpDown
            // 
            frequencyNumericUpDown.BackColor = Color.FromArgb(36, 36, 36);
            frequencyNumericUpDown.BorderStyle = BorderStyle.FixedSingle;
            frequencyNumericUpDown.ForeColor = Color.LightGray;
            frequencyNumericUpDown.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            frequencyNumericUpDown.Location = new Point(4, 28);
            frequencyNumericUpDown.Maximum = new decimal(new int[] { 1410065407, 2, 0, 0 });
            frequencyNumericUpDown.Minimum = new decimal(new int[] { 60, 0, 0, 0 });
            frequencyNumericUpDown.Name = "frequencyNumericUpDown";
            frequencyNumericUpDown.Size = new Size(120, 23);
            frequencyNumericUpDown.TabIndex = 7;
            frequencyNumericUpDown.Value = new decimal(new int[] { 60, 0, 0, 0 });
            // 
            // Pwh_LocOwnerPanel
            // 
            Pwh_LocOwnerPanel.Anchor = AnchorStyles.Top;
            Pwh_LocOwnerPanel.Controls.Add(Location_Txtbox);
            Pwh_LocOwnerPanel.Controls.Add(Owner_Txtbox);
            Pwh_LocOwnerPanel.Location = new Point(195, 1173);
            Pwh_LocOwnerPanel.Name = "Pwh_LocOwnerPanel";
            Pwh_LocOwnerPanel.Size = new Size(200, 60);
            Pwh_LocOwnerPanel.TabIndex = 11;
            // 
            // Location_Txtbox
            // 
            Location_Txtbox.BackColor = Color.FromArgb(36, 36, 36);
            Location_Txtbox.BorderStyle = BorderStyle.FixedSingle;
            Location_Txtbox.CharacterCasing = CharacterCasing.Upper;
            Location_Txtbox.ForeColor = Color.LightGray;
            Location_Txtbox.Location = new Point(55, 34);
            Location_Txtbox.Name = "Location_Txtbox";
            Location_Txtbox.PlaceholderText = "Location";
            Location_Txtbox.Size = new Size(100, 23);
            Location_Txtbox.TabIndex = 1;
            // 
            // Owner_Txtbox
            // 
            Owner_Txtbox.BackColor = Color.FromArgb(36, 36, 36);
            Owner_Txtbox.BorderStyle = BorderStyle.FixedSingle;
            Owner_Txtbox.CharacterCasing = CharacterCasing.Upper;
            Owner_Txtbox.ForeColor = Color.LightGray;
            Owner_Txtbox.Location = new Point(55, 5);
            Owner_Txtbox.Name = "Owner_Txtbox";
            Owner_Txtbox.PlaceholderText = "Owner";
            Owner_Txtbox.Size = new Size(100, 23);
            Owner_Txtbox.TabIndex = 0;
            // 
            // Pwh_DatePanel
            // 
            Pwh_DatePanel.Anchor = AnchorStyles.Top;
            Pwh_DatePanel.Controls.Add(ReportDateTxtBox);
            Pwh_DatePanel.Controls.Add(ReportDateSyncPicBox);
            Pwh_DatePanel.Controls.Add(TimePickerTxtBox);
            Pwh_DatePanel.Location = new Point(181, 1239);
            Pwh_DatePanel.Name = "Pwh_DatePanel";
            Pwh_DatePanel.Size = new Size(227, 58);
            Pwh_DatePanel.TabIndex = 13;
            // 
            // ReportDateTxtBox
            // 
            ReportDateTxtBox.BackColor = Color.FromArgb(36, 36, 36);
            ReportDateTxtBox.BorderStyle = BorderStyle.FixedSingle;
            ReportDateTxtBox.CharacterCasing = CharacterCasing.Upper;
            ReportDateTxtBox.ForeColor = Color.LightGray;
            ReportDateTxtBox.Location = new Point(55, 3);
            ReportDateTxtBox.Name = "ReportDateTxtBox";
            ReportDateTxtBox.PlaceholderText = "Date";
            ReportDateTxtBox.Size = new Size(100, 23);
            ReportDateTxtBox.TabIndex = 2;
            // 
            // ReportDateSyncPicBox
            // 
            ReportDateSyncPicBox.Cursor = Cursors.Hand;
            ReportDateSyncPicBox.Image = Resources.IconResources.Clock_Icon;
            ReportDateSyncPicBox.Location = new Point(34, 3);
            ReportDateSyncPicBox.Name = "ReportDateSyncPicBox";
            ReportDateSyncPicBox.Size = new Size(20, 19);
            ReportDateSyncPicBox.SizeMode = PictureBoxSizeMode.Zoom;
            ReportDateSyncPicBox.TabIndex = 12;
            ReportDateSyncPicBox.TabStop = false;
            ReportDateSyncPicBox.Click += ReportDateSyncPicBox_Click;
            // 
            // TimePickerTxtBox
            // 
            TimePickerTxtBox.BackColor = Color.FromArgb(36, 36, 36);
            TimePickerTxtBox.BorderStyle = BorderStyle.FixedSingle;
            TimePickerTxtBox.CharacterCasing = CharacterCasing.Upper;
            TimePickerTxtBox.ForeColor = Color.LightGray;
            TimePickerTxtBox.Location = new Point(22, 30);
            TimePickerTxtBox.Name = "TimePickerTxtBox";
            TimePickerTxtBox.PlaceholderText = "Time Range (hh-hh)";
            TimePickerTxtBox.Size = new Size(179, 23);
            TimePickerTxtBox.TabIndex = 2;
            // 
            // Filter_FilterCtrlList
            // 
            Filter_FilterCtrlList.Anchor = AnchorStyles.Top;
            Filter_FilterCtrlList.AutoScroll = true;
            Filter_FilterCtrlList.BorderStyle = BorderStyle.FixedSingle;
            Filter_FilterCtrlList.FlowDirection = FlowDirection.TopDown;
            Filter_FilterCtrlList.Location = new Point(113, 1303);
            Filter_FilterCtrlList.Name = "Filter_FilterCtrlList";
            Filter_FilterCtrlList.Size = new Size(364, 390);
            Filter_FilterCtrlList.TabIndex = 18;
            Filter_FilterCtrlList.WrapContents = false;
            // 
            // Filter_AddOrRemoveFIlter
            // 
            Filter_AddOrRemoveFIlter.Anchor = AnchorStyles.Top;
            Filter_AddOrRemoveFIlter.BorderStyle = BorderStyle.FixedSingle;
            Filter_AddOrRemoveFIlter.Controls.Add(Filter_AddFilterBtn);
            Filter_AddOrRemoveFIlter.Controls.Add(Filter_AddFilterLbl);
            Filter_AddOrRemoveFIlter.Controls.Add(Filter_RemoveFilterBtn);
            Filter_AddOrRemoveFIlter.Location = new Point(191, 1699);
            Filter_AddOrRemoveFIlter.Name = "Filter_AddOrRemoveFIlter";
            Filter_AddOrRemoveFIlter.Size = new Size(208, 31);
            Filter_AddOrRemoveFIlter.TabIndex = 17;
            Filter_AddOrRemoveFIlter.WrapContents = false;
            // 
            // Filter_AddFilterBtn
            // 
            Filter_AddFilterBtn.FlatAppearance.BorderColor = Color.FromArgb(128, 255, 128);
            Filter_AddFilterBtn.FlatStyle = FlatStyle.Flat;
            Filter_AddFilterBtn.Font = new Font("Segoe UI", 9F);
            Filter_AddFilterBtn.Location = new Point(3, 3);
            Filter_AddFilterBtn.Margin = new Padding(3, 3, 35, 3);
            Filter_AddFilterBtn.Name = "Filter_AddFilterBtn";
            Filter_AddFilterBtn.Size = new Size(23, 24);
            Filter_AddFilterBtn.TabIndex = 2;
            Filter_AddFilterBtn.Text = "+";
            Filter_AddFilterBtn.UseVisualStyleBackColor = true;
            Filter_AddFilterBtn.Click += Filter_AddFilterBtn_Click;
            // 
            // Filter_AddFilterLbl
            // 
            Filter_AddFilterLbl.AutoSize = true;
            Filter_AddFilterLbl.Location = new Point(64, 8);
            Filter_AddFilterLbl.Margin = new Padding(3, 8, 55, 0);
            Filter_AddFilterLbl.Name = "Filter_AddFilterLbl";
            Filter_AddFilterLbl.Size = new Size(58, 15);
            Filter_AddFilterLbl.TabIndex = 4;
            Filter_AddFilterLbl.Text = "Add Filter";
            // 
            // Filter_RemoveFilterBtn
            // 
            Filter_RemoveFilterBtn.FlatAppearance.BorderColor = Color.IndianRed;
            Filter_RemoveFilterBtn.FlatStyle = FlatStyle.Flat;
            Filter_RemoveFilterBtn.Location = new Point(180, 3);
            Filter_RemoveFilterBtn.Name = "Filter_RemoveFilterBtn";
            Filter_RemoveFilterBtn.Size = new Size(23, 24);
            Filter_RemoveFilterBtn.TabIndex = 3;
            Filter_RemoveFilterBtn.Text = "-";
            Filter_RemoveFilterBtn.UseVisualStyleBackColor = true;
            // 
            // General_SaveAndLoadReportsPanel
            // 
            General_SaveAndLoadReportsPanel.Anchor = AnchorStyles.Top;
            General_SaveAndLoadReportsPanel.Controls.Add(LoadReportButton);
            General_SaveAndLoadReportsPanel.Controls.Add(SaveReportButton);
            General_SaveAndLoadReportsPanel.Location = new Point(184, 1736);
            General_SaveAndLoadReportsPanel.Margin = new Padding(5, 3, 3, 3);
            General_SaveAndLoadReportsPanel.Name = "General_SaveAndLoadReportsPanel";
            General_SaveAndLoadReportsPanel.Size = new Size(223, 26);
            General_SaveAndLoadReportsPanel.TabIndex = 10;
            // 
            // LoadReportButton
            // 
            LoadReportButton.Anchor = AnchorStyles.Top;
            LoadReportButton.BackColor = Color.FromArgb(36, 36, 36);
            LoadReportButton.FlatStyle = FlatStyle.Flat;
            LoadReportButton.Location = new Point(173, 2);
            LoadReportButton.Name = "LoadReportButton";
            LoadReportButton.Size = new Size(50, 23);
            LoadReportButton.TabIndex = 1;
            LoadReportButton.Text = "Load";
            LoadReportButton.UseVisualStyleBackColor = false;
            LoadReportButton.Click += LoadReportButton_Click;
            // 
            // SaveReportButton
            // 
            SaveReportButton.Anchor = AnchorStyles.Top;
            SaveReportButton.BackColor = Color.FromArgb(36, 36, 36);
            SaveReportButton.FlatStyle = FlatStyle.Flat;
            SaveReportButton.Location = new Point(3, 2);
            SaveReportButton.Name = "SaveReportButton";
            SaveReportButton.Size = new Size(50, 23);
            SaveReportButton.TabIndex = 0;
            SaveReportButton.Text = "Save";
            SaveReportButton.UseVisualStyleBackColor = false;
            SaveReportButton.Click += SaveReportButton_Click;
            // 
            // TablesContextStrip
            // 
            TablesContextStrip.BackColor = Color.FromArgb(32, 32, 32);
            TablesContextStrip.Name = "TablesContextStrip";
            TablesContextStrip.ShowImageMargin = false;
            TablesContextStrip.Size = new Size(36, 4);
            // 
            // NotImplementedTip
            // 
            NotImplementedTip.BackColor = Color.DarkRed;
            NotImplementedTip.ForeColor = Color.FromArgb(255, 255, 128);
            NotImplementedTip.ToolTipIcon = ToolTipIcon.Warning;
            NotImplementedTip.ToolTipTitle = "Not Implemented";
            // 
            // ExtractAndRunReportBtn
            // 
            ExtractAndRunReportBtn.Anchor = AnchorStyles.Top;
            ExtractAndRunReportBtn.AutoSize = true;
            ExtractAndRunReportBtn.FlatStyle = FlatStyle.Flat;
            ExtractAndRunReportBtn.Location = new Point(136, 0);
            ExtractAndRunReportBtn.Margin = new Padding(3, 0, 3, 15);
            ExtractAndRunReportBtn.Name = "ExtractAndRunReportBtn";
            ExtractAndRunReportBtn.Size = new Size(139, 27);
            ExtractAndRunReportBtn.TabIndex = 1;
            ExtractAndRunReportBtn.Text = "Extract and Run Report";
            ExtractAndRunReportBtn.UseVisualStyleBackColor = true;
            ExtractAndRunReportBtn.Click += ExtractAndRunReport_Click;
            // 
            // RunReportBtn
            // 
            RunReportBtn.Anchor = AnchorStyles.Top;
            RunReportBtn.AutoSize = true;
            RunReportBtn.FlatStyle = FlatStyle.Flat;
            RunReportBtn.Location = new Point(278, 0);
            RunReportBtn.Margin = new Padding(3, 0, 3, 15);
            RunReportBtn.Name = "RunReportBtn";
            RunReportBtn.Size = new Size(78, 27);
            RunReportBtn.TabIndex = 2;
            RunReportBtn.Text = "Run Report";
            RunReportBtn.UseVisualStyleBackColor = true;
            RunReportBtn.Click += RunReport_Click;
            // 
            // BottomPanel
            // 
            BottomPanel.Controls.Add(panel1);
            BottomPanel.Dock = DockStyle.Bottom;
            BottomPanel.Location = new Point(0, 508);
            BottomPanel.Name = "BottomPanel";
            BottomPanel.Size = new Size(477, 47);
            BottomPanel.TabIndex = 4;
            // 
            // panel1
            // 
            panel1.Controls.Add(RunReportBtn);
            panel1.Controls.Add(ExtractAndRunReportBtn);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(477, 30);
            panel1.TabIndex = 3;
            // 
            // UserReportSettingsUC
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(LeftPanel);
            Controls.Add(ButtonsFlowPanel);
            Controls.Add(TopPanel);
            Controls.Add(RightPanel);
            Controls.Add(BottomPanel);
            ForeColor = Color.LightGray;
            Name = "UserReportSettingsUC";
            Size = new Size(477, 555);
            TopPanel.ResumeLayout(false);
            TabPagesFlowLayout.ResumeLayout(false);
            ButtonsFlowPanel.ResumeLayout(false);
            ButtonsFlowPanel.PerformLayout();
            Table_TableStylesPanel.ResumeLayout(false);
            Table_TableStylesPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ExcelTableStylesPicBox).EndInit();
            Table_PivotTableStylesPanel.ResumeLayout(false);
            Table_PivotTableStylesPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ExcelPivotTableStylePicBox).EndInit();
            User_AddOrRemoveUsernamePanel.ResumeLayout(false);
            User_AddOrRemoveUsernamePanel.PerformLayout();
            Table_AddAndRemoveHeadersPanel.ResumeLayout(false);
            Table_AddAndRemoveHeadersPanel.PerformLayout();
            Table_AddTablePanel.ResumeLayout(false);
            Table_AddTablePanel.PerformLayout();
            Settings_CheckBoxList.ResumeLayout(false);
            Settings_CheckBoxList.PerformLayout();
            FrequencyPanel.ResumeLayout(false);
            FrequencyPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)frequencyNumericUpDown).EndInit();
            Pwh_LocOwnerPanel.ResumeLayout(false);
            Pwh_LocOwnerPanel.PerformLayout();
            Pwh_DatePanel.ResumeLayout(false);
            Pwh_DatePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ReportDateSyncPicBox).EndInit();
            Filter_AddOrRemoveFIlter.ResumeLayout(false);
            Filter_AddOrRemoveFIlter.PerformLayout();
            General_SaveAndLoadReportsPanel.ResumeLayout(false);
            BottomPanel.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel RightPanel;
        private Panel LeftPanel;
        private Panel TopPanel;
        private Label label1;
        private NoAutoScrollFlowLayoutPanel ButtonsFlowPanel;
        private Button CloseBtn;
        private Button AddUsername;
        private Button RemoveUsername;
        private FlowLayoutPanel Settings_CheckBoxList;
        private CheckBox mergeAndSumDupesChkBox;
        private Label addEmployeeLbl;
        private CheckBox repeatOverTimeChkBox;
        private Label FrequencyLbl;
        private NumericUpDown frequencyNumericUpDown;
        private Panel FrequencyPanel;
        private FlowLayoutPanel Table_HeadersList;
        private Button AddHeader;
        private Label AddHeadersLbl;
        private Button RemoveHeader;
        private Panel General_SaveAndLoadReportsPanel;
        private Button SaveReportButton;
        private Button LoadReportButton;
        private CheckBox warnBeforeRepeatingChkBox;
        private Panel Pwh_LocOwnerPanel;
        private TextBox Location_Txtbox;
        private TextBox Owner_Txtbox;
        private TextBox TimePickerTxtBox;
        private Panel Pwh_DatePanel;
        private TextBox ReportDateTxtBox;
        private PictureBox ReportDateSyncPicBox;
        private FlowLayoutPanel Table_AddTablePanel;
        private Button AddTable;
        private Label AddTableLbl;
        private Button button2;
        private ContextMenuStrip TablesContextStrip;
        private ToolTip NotImplementedTip;
        private CheckBox User_IncludeUsersOutsideListChkBox;
        private NoAutoScrollFlowLayoutPanel User_UsernamesList;
        private NoAutoScrollFlowLayoutPanel User_AddOrRemoveUsernamePanel;
        private NoAutoScrollFlowLayoutPanel Table_AddAndRemoveHeadersPanel;
        private NoAutoScrollFlowLayoutPanel Table_CustomTableList;
        private Button SelectPivotTableStyleBtn;
        private Panel Table_PivotTableStylesPanel;
        private PictureBox ExcelPivotTableStylePicBox;
        private Panel Table_TableStylesPanel;
        private PictureBox ExcelTableStylesPicBox;
        private Button SelectTableStyleBtn;
        private Panel separatorPanel;
        private DynamicTabButton TablesTabBtn;
        private DynamicTabButton UsersTabBtn;
        private DynamicTabButton PowerhouseTabBtn;
        private DynamicTabButton SettingsTabBtn;
        private Button ExtractAndRunReportBtn;
        private Button RunReportBtn;
        private Panel BottomPanel;
        private NoAutoScrollFlowLayoutPanel TabPagesFlowLayout;
        private DynamicTabButton FiltersTabBtn;
        private NoAutoScrollFlowLayoutPanel Filter_FilterCtrlList;
        private FlowLayoutPanel Filter_AddOrRemoveFIlter;
        private Button Filter_AddFilterBtn;
        private Label Filter_AddFilterLbl;
        private Button Filter_RemoveFilterBtn;
        private Panel panel1;
    }
}
