namespace ArcherTools_0._0._1.forms
{
    partial class ContainerContentsGUI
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ContainerContentsGUI));
            panel1 = new Panel();
            title_Label = new Label();
            panel2 = new Panel();
            lineCfg_DtGridView = new DataGridView();
            releaseBindingSource = new BindingSource(components);
            ContentsMenuStrip = new ContextMenuStrip(components);
            copyConfigurationsToolStripMenuItem = new ToolStripMenuItem();
            fullToolStripMenuItem = new ToolStripMenuItem();
            formattedToolStripMenuItem = new ToolStripMenuItem();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)lineCfg_DtGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)releaseBindingSource).BeginInit();
            ContentsMenuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(title_Label);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(716, 54);
            panel1.TabIndex = 1;
            // 
            // title_Label
            // 
            title_Label.Dock = DockStyle.Top;
            title_Label.FlatStyle = FlatStyle.Flat;
            title_Label.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            title_Label.ForeColor = Color.Lavender;
            title_Label.Location = new Point(0, 0);
            title_Label.Name = "title_Label";
            title_Label.Size = new Size(716, 42);
            title_Label.TabIndex = 2;
            title_Label.Text = "Viewing Configurations for:";
            title_Label.TextAlign = ContentAlignment.BottomCenter;
            // 
            // panel2
            // 
            panel2.AutoSize = true;
            panel2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panel2.Controls.Add(lineCfg_DtGridView);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 54);
            panel2.Name = "panel2";
            panel2.Size = new Size(716, 396);
            panel2.TabIndex = 2;
            // 
            // lineCfg_DtGridView
            // 
            lineCfg_DtGridView.AllowUserToDeleteRows = false;
            lineCfg_DtGridView.AllowUserToResizeColumns = false;
            lineCfg_DtGridView.AllowUserToResizeRows = false;
            lineCfg_DtGridView.BackgroundColor = Color.FromArgb(64, 64, 64);
            lineCfg_DtGridView.BorderStyle = BorderStyle.Fixed3D;
            lineCfg_DtGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            lineCfg_DtGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            lineCfg_DtGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            lineCfg_DtGridView.Dock = DockStyle.Fill;
            lineCfg_DtGridView.GridColor = SystemColors.ButtonShadow;
            lineCfg_DtGridView.Location = new Point(0, 0);
            lineCfg_DtGridView.Name = "lineCfg_DtGridView";
            lineCfg_DtGridView.RowHeadersVisible = false;
            lineCfg_DtGridView.RowHeadersWidth = 30;
            lineCfg_DtGridView.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            lineCfg_DtGridView.RowTemplate.DefaultCellStyle.BackColor = Color.Black;
            lineCfg_DtGridView.RowTemplate.DefaultCellStyle.ForeColor = SystemColors.ButtonHighlight;
            lineCfg_DtGridView.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.DarkRed;
            lineCfg_DtGridView.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.FromArgb(255, 255, 128);
            lineCfg_DtGridView.Size = new Size(716, 396);
            lineCfg_DtGridView.TabIndex = 0;
            // 
            // releaseBindingSource
            // 
            releaseBindingSource.DataSource = typeof(classes.Release);
            // 
            // ContentsMenuStrip
            // 
            ContentsMenuStrip.BackColor = Color.FromArgb(64, 64, 64);
            ContentsMenuStrip.Items.AddRange(new ToolStripItem[] { copyConfigurationsToolStripMenuItem });
            ContentsMenuStrip.Name = "ContentsMenuStrip";
            ContentsMenuStrip.RenderMode = ToolStripRenderMode.Professional;
            ContentsMenuStrip.ShowImageMargin = false;
            ContentsMenuStrip.Size = new Size(160, 48);
            // 
            // copyConfigurationsToolStripMenuItem
            // 
            copyConfigurationsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { fullToolStripMenuItem, formattedToolStripMenuItem });
            copyConfigurationsToolStripMenuItem.ForeColor = SystemColors.ButtonHighlight;
            copyConfigurationsToolStripMenuItem.Name = "copyConfigurationsToolStripMenuItem";
            copyConfigurationsToolStripMenuItem.Size = new Size(159, 22);
            copyConfigurationsToolStripMenuItem.Text = "Copy Configurations";
            // 
            // fullToolStripMenuItem
            // 
            fullToolStripMenuItem.BackColor = Color.FromArgb(64, 64, 64);
            fullToolStripMenuItem.ForeColor = SystemColors.ButtonHighlight;
            fullToolStripMenuItem.Name = "fullToolStripMenuItem";
            fullToolStripMenuItem.Size = new Size(180, 22);
            fullToolStripMenuItem.Text = "Full";
            fullToolStripMenuItem.Click += fullToolStripMenuItem_Click;
            // 
            // formattedToolStripMenuItem
            // 
            formattedToolStripMenuItem.BackColor = Color.FromArgb(64, 64, 64);
            formattedToolStripMenuItem.ForeColor = SystemColors.ButtonHighlight;
            formattedToolStripMenuItem.Name = "formattedToolStripMenuItem";
            formattedToolStripMenuItem.Size = new Size(180, 22);
            formattedToolStripMenuItem.Text = "Formatted";
            // 
            // ContainerContentsGUI
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            ClientSize = new Size(716, 450);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "ContainerContentsGUI";
            Text = "ContainerContentsGUI";
            TopMost = true;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)lineCfg_DtGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)releaseBindingSource).EndInit();
            ContentsMenuStrip.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel panel1;
        private Panel panel2;
        private Label title_Label;
        private DataGridView lineCfg_DtGridView;
        private BindingSource releaseBindingSource;
        private ContextMenuStrip ContentsMenuStrip;
        private ToolStripMenuItem copyConfigurationsToolStripMenuItem;
        private ToolStripMenuItem fullToolStripMenuItem;
        private ToolStripMenuItem formattedToolStripMenuItem;
    }
}