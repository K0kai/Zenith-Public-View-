namespace ArcherTools_0._0._1.forms
{
    partial class TaskManagerUI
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
            panel1 = new Panel();
            button2 = new Button();
            killtask_btn = new Button();
            addtask_btn = new Button();
            TasksListView = new ListView();
            title_Label = new Label();
            taskManager_btn = new Button();
            queuedTasks_btn = new Button();
            topPanel = new Panel();
            panel1.SuspendLayout();
            topPanel.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(button2);
            panel1.Controls.Add(killtask_btn);
            panel1.Controls.Add(addtask_btn);
            panel1.Controls.Add(TasksListView);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 75);
            panel1.Name = "panel1";
            panel1.Size = new Size(469, 429);
            panel1.TabIndex = 0;
            // 
            // button2
            // 
            button2.FlatStyle = FlatStyle.Flat;
            button2.ForeColor = SystemColors.Control;
            button2.Location = new Point(183, 403);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 3;
            button2.Text = "Show";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // killtask_btn
            // 
            killtask_btn.FlatStyle = FlatStyle.Flat;
            killtask_btn.ForeColor = SystemColors.Control;
            killtask_btn.Location = new Point(50, 403);
            killtask_btn.Name = "killtask_btn";
            killtask_btn.Size = new Size(61, 23);
            killtask_btn.TabIndex = 2;
            killtask_btn.Text = "Kill Task";
            killtask_btn.UseVisualStyleBackColor = true;
            killtask_btn.Click += killtask_btn_Click;
            // 
            // addtask_btn
            // 
            addtask_btn.FlatStyle = FlatStyle.Flat;
            addtask_btn.ForeColor = SystemColors.Control;
            addtask_btn.Location = new Point(325, 403);
            addtask_btn.Name = "addtask_btn";
            addtask_btn.Size = new Size(75, 23);
            addtask_btn.TabIndex = 1;
            addtask_btn.Text = "Add Task";
            addtask_btn.UseVisualStyleBackColor = true;
            addtask_btn.Click += addtask_btn_Click;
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
            title_Label.Location = new Point(0, 44);
            title_Label.Name = "title_Label";
            title_Label.Size = new Size(469, 28);
            title_Label.TabIndex = 9;
            title_Label.Text = "Task Manager";
            title_Label.TextAlign = ContentAlignment.MiddleCenter;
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
            queuedTasks_btn.Click += queuedTasks_btn_Click;
            // 
            // topPanel
            // 
            topPanel.Controls.Add(queuedTasks_btn);
            topPanel.Controls.Add(taskManager_btn);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(0, 0);
            topPanel.Name = "topPanel";
            topPanel.Size = new Size(469, 41);
            topPanel.TabIndex = 11;
            // 
            // TaskManagerUI
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(36, 42, 54);
            ClientSize = new Size(469, 504);
            Controls.Add(topPanel);
            Controls.Add(title_Label);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.SizableToolWindow;
            Name = "TaskManagerUI";
            Text = "Task Manager";
            panel1.ResumeLayout(false);
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label title_Label;
        private Button addtask_btn;
        private ListView TasksListView;
        private Button button1;
        private Button killtask_btn;
        private Button button2;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Button taskManager_btn;
        private Button queuedTasks_btn;
        private Panel topPanel;
    }
}