namespace ArcherTools_0._0._1.forms.user_controls
{
    partial class AuthenticationUC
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
            copyrights = new LinkLabel();
            pagelabel = new Label();
            auth_btn = new Button();
            panel2 = new Panel();
            statuslabel = new Label();
            server_Status_lbl = new Label();
            SuspendLayout();
            // 
            // copyrights
            // 
            copyrights.BackColor = Color.Transparent;
            copyrights.DisabledLinkColor = Color.Black;
            copyrights.Dock = DockStyle.Top;
            copyrights.Font = new Font("Segoe UI", 9F);
            copyrights.ForeColor = SystemColors.ButtonHighlight;
            copyrights.LinkArea = new LinkArea(26, 5);
            copyrights.LinkColor = SystemColors.ActiveCaption;
            copyrights.Location = new Point(0, 0);
            copyrights.Name = "copyrights";
            copyrights.Size = new Size(378, 21);
            copyrights.TabIndex = 1;
            copyrights.TabStop = true;
            copyrights.Tag = "https://github.com/K0kai";
            copyrights.Text = "This tool was created by: K0kai";
            copyrights.TextAlign = ContentAlignment.TopCenter;
            copyrights.UseCompatibleTextRendering = true;
            copyrights.VisitedLinkColor = Color.FromArgb(255, 128, 128);
            copyrights.LinkClicked += copyrights_LinkClicked;
            // 
            // pagelabel
            // 
            pagelabel.Dock = DockStyle.Top;
            pagelabel.Font = new Font("Franklin Gothic Medium Cond", 20.25F);
            pagelabel.ForeColor = Color.FromArgb(150, 54, 54);
            pagelabel.Location = new Point(0, 21);
            pagelabel.Name = "pagelabel";
            pagelabel.Size = new Size(378, 44);
            pagelabel.TabIndex = 3;
            pagelabel.Text = "Zenith";
            pagelabel.TextAlign = ContentAlignment.TopCenter;
            // 
            // auth_btn
            // 
            auth_btn.AutoSize = true;
            auth_btn.BackColor = Color.FromArgb(47, 56, 74);
            auth_btn.BackgroundImageLayout = ImageLayout.None;
            auth_btn.Cursor = Cursors.Hand;
            auth_btn.FlatAppearance.BorderColor = Color.FromArgb(150, 54, 54);
            auth_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(150, 54, 54);
            auth_btn.FlatStyle = FlatStyle.Flat;
            auth_btn.ForeColor = Color.LightGray;
            auth_btn.Location = new Point(137, 166);
            auth_btn.Margin = new Padding(25, 3, 25, 3);
            auth_btn.Name = "auth_btn";
            auth_btn.Size = new Size(100, 34);
            auth_btn.TabIndex = 9;
            auth_btn.Text = "Request Access";
            auth_btn.UseVisualStyleBackColor = false;
            auth_btn.Click += auth_btn_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(150, 54, 54);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 353);
            panel2.Name = "panel2";
            panel2.Size = new Size(378, 10);
            panel2.TabIndex = 10;
            // 
            // statuslabel
            // 
            statuslabel.AutoEllipsis = true;
            statuslabel.Dock = DockStyle.Bottom;
            statuslabel.Font = new Font("Franklin Gothic Medium Cond", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            statuslabel.ForeColor = Color.Lavender;
            statuslabel.Location = new Point(0, 329);
            statuslabel.Name = "statuslabel";
            statuslabel.Size = new Size(378, 24);
            statuslabel.TabIndex = 11;
            statuslabel.Text = "Authentication: Waiting";
            statuslabel.TextAlign = ContentAlignment.TopCenter;
            // 
            // server_Status_lbl
            // 
            server_Status_lbl.AutoEllipsis = true;
            server_Status_lbl.Dock = DockStyle.Bottom;
            server_Status_lbl.Font = new Font("Franklin Gothic Medium Cond", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            server_Status_lbl.ForeColor = Color.WhiteSmoke;
            server_Status_lbl.Location = new Point(0, 310);
            server_Status_lbl.Name = "server_Status_lbl";
            server_Status_lbl.Size = new Size(378, 19);
            server_Status_lbl.TabIndex = 12;
            server_Status_lbl.Text = "Server Connection:";
            server_Status_lbl.TextAlign = ContentAlignment.TopCenter;
            // 
            // AuthenticationUC
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(36, 42, 54);
            Controls.Add(server_Status_lbl);
            Controls.Add(statuslabel);
            Controls.Add(panel2);
            Controls.Add(auth_btn);
            Controls.Add(pagelabel);
            Controls.Add(copyrights);
            Name = "AuthenticationUC";
            Size = new Size(378, 363);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private LinkLabel copyrights;
        private Label pagelabel;
        private Button auth_btn;
        private Panel panel2;
        private Label statuslabel;
        private Label server_Status_lbl;
    }
}
