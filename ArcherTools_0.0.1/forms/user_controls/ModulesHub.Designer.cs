namespace ArcherTools_0._0._1.forms.user_controls
{
    partial class ModulesHub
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
            subt_Label = new Label();
            title_Lbl = new Label();
            UserControl_ListPanel = new FlowLayoutPanel();
            MainUserControl_ButtonsPanel = new Panel();
            return_Btn = new Button();
            listTitle_lbl = new Label();
            UserControl_DisplayPanel = new Panel();
            MainUserControl_ButtonsPanel.SuspendLayout();
            SuspendLayout();
            // 
            // subt_Label
            // 
            subt_Label.Dock = DockStyle.Top;
            subt_Label.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            subt_Label.ForeColor = Color.Lavender;
            subt_Label.Location = new Point(0, 33);
            subt_Label.Name = "subt_Label";
            subt_Label.Size = new Size(1285, 36);
            subt_Label.TabIndex = 41;
            subt_Label.Text = "Subtitle";
            subt_Label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // title_Lbl
            // 
            title_Lbl.Dock = DockStyle.Top;
            title_Lbl.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            title_Lbl.ForeColor = Color.Lavender;
            title_Lbl.Location = new Point(0, 0);
            title_Lbl.Name = "title_Lbl";
            title_Lbl.Size = new Size(1285, 33);
            title_Lbl.TabIndex = 40;
            title_Lbl.Text = "Title";
            title_Lbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // UserControl_ListPanel
            // 
            UserControl_ListPanel.Anchor = AnchorStyles.Top;
            UserControl_ListPanel.AutoScroll = true;
            UserControl_ListPanel.BorderStyle = BorderStyle.FixedSingle;
            UserControl_ListPanel.FlowDirection = FlowDirection.TopDown;
            UserControl_ListPanel.Location = new Point(1100, 69);
            UserControl_ListPanel.Name = "UserControl_ListPanel";
            UserControl_ListPanel.Padding = new Padding(0, 5, 0, 5);
            UserControl_ListPanel.Size = new Size(185, 620);
            UserControl_ListPanel.TabIndex = 44;
            UserControl_ListPanel.WrapContents = false;
            // 
            // MainUserControl_ButtonsPanel
            // 
            MainUserControl_ButtonsPanel.BorderStyle = BorderStyle.FixedSingle;
            MainUserControl_ButtonsPanel.Controls.Add(return_Btn);
            MainUserControl_ButtonsPanel.Dock = DockStyle.Bottom;
            MainUserControl_ButtonsPanel.Location = new Point(0, 629);
            MainUserControl_ButtonsPanel.Name = "MainUserControl_ButtonsPanel";
            MainUserControl_ButtonsPanel.Size = new Size(1285, 60);
            MainUserControl_ButtonsPanel.TabIndex = 45;
            // 
            // return_Btn
            // 
            return_Btn.AutoSize = true;
            return_Btn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            return_Btn.BackColor = Color.FromArgb(47, 56, 74);
            return_Btn.BackgroundImageLayout = ImageLayout.None;
            return_Btn.Cursor = Cursors.Hand;
            return_Btn.FlatAppearance.BorderColor = Color.FromArgb(150, 54, 54);
            return_Btn.FlatAppearance.MouseOverBackColor = SystemColors.ControlDark;
            return_Btn.FlatStyle = FlatStyle.Flat;
            return_Btn.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            return_Btn.ForeColor = Color.LightGray;
            return_Btn.Location = new Point(25, 16);
            return_Btn.Margin = new Padding(25, 3, 25, 3);
            return_Btn.Name = "return_Btn";
            return_Btn.Size = new Size(70, 27);
            return_Btn.TabIndex = 16;
            return_Btn.Text = "<- Return";
            return_Btn.UseVisualStyleBackColor = false;
            return_Btn.Click += return_Btn_Click;
            // 
            // listTitle_lbl
            // 
            listTitle_lbl.Anchor = AnchorStyles.Top;
            listTitle_lbl.AutoSize = true;
            listTitle_lbl.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            listTitle_lbl.Location = new Point(1128, 52);
            listTitle_lbl.Name = "listTitle_lbl";
            listTitle_lbl.Size = new Size(128, 17);
            listTitle_lbl.TabIndex = 47;
            listTitle_lbl.Text = "Available Functions:";
            // 
            // UserControl_DisplayPanel
            // 
            UserControl_DisplayPanel.Anchor = AnchorStyles.Top;
            UserControl_DisplayPanel.BorderStyle = BorderStyle.FixedSingle;
            UserControl_DisplayPanel.Location = new Point(0, 69);
            UserControl_DisplayPanel.Name = "UserControl_DisplayPanel";
            UserControl_DisplayPanel.Size = new Size(1098, 560);
            UserControl_DisplayPanel.TabIndex = 48;
            // 
            // ModulesHub
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(36, 42, 54);
            Controls.Add(UserControl_DisplayPanel);
            Controls.Add(UserControl_ListPanel);
            Controls.Add(listTitle_lbl);
            Controls.Add(MainUserControl_ButtonsPanel);
            Controls.Add(subt_Label);
            Controls.Add(title_Lbl);
            ForeColor = Color.LightGray;
            Name = "ModulesHub";
            Size = new Size(1285, 689);
            MainUserControl_ButtonsPanel.ResumeLayout(false);
            MainUserControl_ButtonsPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label subt_Label;
        private Label title_Lbl;
        private FlowLayoutPanel UserControl_ListPanel;
        private Panel MainUserControl_ButtonsPanel;
        private Label listTitle_lbl;
        private Button return_Btn;
        private Panel UserControl_DisplayPanel;
    }
}
