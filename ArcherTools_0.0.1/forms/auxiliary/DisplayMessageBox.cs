using System.Media;
using System.Resources;
using ArcherTools_0._0._1.audio;
using ArcherTools_0._0._1.cfg;
using ArcherTools_0._0._1.navigation;

namespace ArcherTools_0._0._1.forms.auxiliary
{
    public partial class DisplayMessageBox : DraggableFormBase
    {
        public ColorConfig? Preset => ColorPreset.Instance.GetCurrentPreset();
        public Screen? OverrideScreen;

        public DisplayMessageBox()
        {
            InitializeComponent();
            AttachDragHandlers(this);
        }

        public DisplayMessageBox(string title, string message, MessageBoxButtons buttons, MessageBoxIcon type, Screen? overrideScreen = null)
        {
            InitializeComponent();
            title_Lbl.Text = title;
            description_Label.Text = message;
            SetIcon(type);
            PlayAudio(type);
            CreateButton(buttons);
            AttachDragHandlers(this);
            Load += DisplayMessageBox_Load;
            Activate();
            OverrideScreen = overrideScreen;
        }

        private void DisplayMessageBox_Load(object? sender, EventArgs e)
        {
            if (OverrideScreen != null)
            {
                RelocateForm(OverrideScreen);
            }
            this.TopMost = true;
            WindowHandler.ShowWindow(Handle, (int)WindowHandler.ShowWindowCommands.Restore);
            WindowHandler.SetForegroundWindow(Handle);
        }

        public static DialogResult Show(string message, string title, MessageBoxButtons buttons = MessageBoxButtons.OKCancel, MessageBoxIcon type = MessageBoxIcon.Information, Screen? overrideScreen = null)
        {
            using var messageBox = new DisplayMessageBox(title, message, buttons, type, overrideScreen);
            return messageBox.ShowDialog();
        }

        public void RelocateForm(Screen targetScreen)
        {
            this.Location = new Point(
            targetScreen.Bounds.X + (targetScreen.Bounds.Width - this.Width) / 2,
            targetScreen.Bounds.Y + (targetScreen.Bounds.Height - this.Height) / 2
        );
        }

        private void PlayAudio(MessageBoxIcon icon)
        {            
            switch (icon)
            {               
                case MessageBoxIcon.Error:
                    _ = AudioPlayer.PlayAudioAsync(Properties.audio.OperationsAudioResources.fatal_error);
                    break;
                default:
                    _ = AudioPlayer.PlayAudioAsync(Properties.audio.OperationsAudioResources.prompt);
                    break;
            }
        }

        private void SetIcon(MessageBoxIcon icon)
        {
            var iconPicBox = Icon_PictureBox;
            switch (icon)
            {
                case MessageBoxIcon.Warning:                    
                    iconPicBox.Image = Properties.MessageBoxResources.warning_yellow;
                    break;

                case MessageBoxIcon.Error:
                    iconPicBox.Image = Properties.MessageBoxResources.error;
                    break;

                case MessageBoxIcon.Information:
                    iconPicBox.Image = Properties.MessageBoxResources.information;
                    break;

                case MessageBoxIcon.Question:
                    iconPicBox.Image = Properties.MessageBoxResources.question;
                    break;

                default:
                    iconPicBox.Image = Properties.MessageBoxResources.warning_red;
                    break;
            }
        }

        public void CreateButton(MessageBoxButtons buttons)
        {
            var okBtn = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                Location = new Point(this.ClientSize.Width - 100, this.ClientSize.Height - 50),
                Size = new Size(75, 30),
                AutoSize = true,
                BackColor = Preset?.ButtonColors?["BackColor"] ?? Color.FromArgb(36, 42, 54),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderColor = BackColor },
                Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0),
                Name = "okBtn",
            };

            okBtn.Click += OkBtn_Click;

            var yesBtn = new Button
            {
                Text = "Yes",
                DialogResult = DialogResult.Yes,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                Location = new Point(this.ClientSize.Width - 100, this.ClientSize.Height - 50),
                Size = new Size(75, 30),
                AutoSize = true,
                BackColor = Preset?.ButtonColors?["BackColor"] ?? Color.FromArgb(36, 42, 54),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderColor = BackColor },
                Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0),
                Name = "yesBtn",
            };

            yesBtn.Click += YesBtn_Click; ;

            var noBtn = new Button
            {
                Text = "No",
                DialogResult = DialogResult.No,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                Location = new Point(this.ClientSize.Width - 100, this.ClientSize.Height - 50),
                Size = new Size(75, 30),
                AutoSize = true,
                BackColor = Preset?.ButtonColors?["BackColor"] ?? Color.FromArgb(36, 42, 54),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderColor = BackColor },
                Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0),
                Name = "noBtn",
            };

            noBtn.Click += NoBtn_Click; ;

            var cancelBtn = new Button
            {
                Text = "X",
                DialogResult = DialogResult.Cancel,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                Size = new Size(22, 23),
                AutoSize = false,
                BackColor = Color.FromArgb(184, 44, 95),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderColor = BackColor },
                Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0),
                Name = "cancelBtn",
            };
            cancelBtn.Location = new Point(title_Lbl.Width - cancelBtn.Width, 0);

            cancelBtn.Click += CancelBtn_Click;


            switch (buttons)
            {
                case MessageBoxButtons.OK:
                    ButtonsFlowPanel.Controls.Add(okBtn);
                    yesBtn.Dispose();
                    cancelBtn.Dispose();
                    break;
                case MessageBoxButtons.OKCancel:
                    ButtonsFlowPanel.Controls.Add(okBtn);
                    title_Lbl.Controls.Add(cancelBtn);
                    cancelBtn.BringToFront();
                    yesBtn.Dispose();
                    break;
                case MessageBoxButtons.YesNo:
                    ButtonsFlowPanel.Controls.Add(yesBtn);
                    ButtonsFlowPanel.Controls.Add(noBtn);
                    cancelBtn.Dispose();
                    break;
                case MessageBoxButtons.YesNoCancel:
                    ButtonsFlowPanel.Controls.Add(yesBtn);
                    ButtonsFlowPanel.Controls.Add(noBtn);
                    title_Lbl.Controls.Add(cancelBtn);
                    cancelBtn.BringToFront();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(buttons), buttons, null);
            }

        }

        private void CancelBtn_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void YesBtn_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Yes;
            this.Close();
        }

        private void NoBtn_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.No;
            this.Close();
        }

        private void OkBtn_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
