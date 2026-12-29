namespace ArcherTools_0._0._1.forms.user_controls
{
    partial class QueueTaskUC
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
            panel1 = new Panel();
            TasksListView = new ListView();
            title_Label = new Label();
            topPanel = new Panel();
            queuedTasks_btn = new Button();
            taskManager_btn = new Button();
            panel1.SuspendLayout();
            topPanel.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(TasksListView);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 75);
            panel1.Name = "panel1";
            panel1.Size = new Size(469, 429);
            panel1.TabIndex = 10;
            // 
            // TasksListView
            // 
            TasksListView.BackColor = Color.FromArgb(32, 32, 32);
            TasksListView.Location = new Point(20, 20);
            TasksListView.Name = "TasksListView";
            TasksListView.Size = new Size(427, 377);
            TasksListView.TabIndex = 0;
            TasksListView.UseCompatibleStateImageBehavior = false;
            // 
            // title_Label
            // 
            title_Label.BackColor = Color.FromArgb(36, 42, 54);
            title_Label.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            title_Label.ForeColor = Color.Lavender;
            title_Label.Location = new Point(-3, 37);
            title_Label.Name = "title_Label";
            title_Label.Size = new Size(469, 28);
            title_Label.TabIndex = 11;
            title_Label.Text = "Task Queue";
            title_Label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // topPanel
            // 
            topPanel.Controls.Add(queuedTasks_btn);
            topPanel.Controls.Add(taskManager_btn);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(0, 0);
            topPanel.Name = "topPanel";
            topPanel.Size = new Size(469, 34);
            topPanel.TabIndex = 12;
            // 
            // queuedTasks_btn
            // 
            queuedTasks_btn.AutoSize = true;
            queuedTasks_btn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            queuedTasks_btn.FlatStyle = FlatStyle.Flat;
            queuedTasks_btn.ForeColor = SystemColors.Control;
            queuedTasks_btn.Location = new Point(234, 3);
            queuedTasks_btn.Name = "queuedTasks_btn";
            queuedTasks_btn.Size = new Size(92, 27);
            queuedTasks_btn.TabIndex = 10;
            queuedTasks_btn.Text = "Queued Tasks";
            queuedTasks_btn.UseVisualStyleBackColor = true;
            // 
            // taskManager_btn
            // 
            taskManager_btn.AutoSize = true;
            taskManager_btn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            taskManager_btn.FlatStyle = FlatStyle.Flat;
            taskManager_btn.ForeColor = SystemColors.Control;
            taskManager_btn.Location = new Point(127, 3);
            taskManager_btn.Name = "taskManager_btn";
            taskManager_btn.Size = new Size(92, 27);
            taskManager_btn.TabIndex = 4;
            taskManager_btn.Text = "Task Manager";
            taskManager_btn.UseVisualStyleBackColor = true;
            // 
            // QueueTaskUC
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(36, 42, 54);
            Controls.Add(topPanel);
            Controls.Add(panel1);
            Controls.Add(title_Label);
            Name = "QueueTaskUC";
            Size = new Size(469, 504);
            panel1.ResumeLayout(false);
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private ListView TasksListView;
        private Label title_Label;
        private Panel topPanel;
        private Button queuedTasks_btn;
        private Button taskManager_btn;
    }
}
