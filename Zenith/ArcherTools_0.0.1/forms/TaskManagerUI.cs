using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using ArcherTools_0._0._1.classes.tasks;
using ArcherTools_0._0._1.methods.powerhouse;
using InputSimulatorEx;

namespace ArcherTools_0._0._1.forms
{
    public partial class TaskManagerUI : Form
    {

        public static TaskManagerUI? Instance { get; private set; }
        public static Form? Form { get; private set; }
        private BindingList<CancellableTask> CancellableTasks { get; set; } = new BindingList<CancellableTask>();

        public TaskManagerUI()
        {
            InitializeComponent();
            if (Instance == null)
                InitializeList();
            Instance = this;
            TaskManager.AliveTasks.ListChanged += AliveTasks_ListChanged;
            Load += TaskManagerUI_Load;
        }

        private void TaskManagerUI_Load(object? sender, EventArgs e)
        {
            Form = Instance?.FindForm();
            if (Form != null)
            {
                Form.FormClosing += Form_FormClosing;

            }
        }

        private void Form_FormClosing(object? sender, FormClosingEventArgs e)
        {
            Instance = null;
            Form = null;
            _ = OpenTaskManager();
        }

        private void AliveTasks_ListChanged(object? sender, ListChangedEventArgs e)
        {
            RefreshListView();
        }

        private void InitializeList()
        {
            TasksListView.View = View.Details;
            TasksListView.FullRowSelect = true;

            TasksListView.Columns.Add("Task ID", 100);
            TasksListView.Columns.Add("Task Type", 90);
            TasksListView.Columns.Add("Completed", 80);

            RefreshListView();

        }

        internal static async Task OpenTaskManager()
        {
            var ips = new InputSimulator();
            while (true)
            {
                if (ips.InputDeviceState.IsKeyDown(InputSimulatorEx.Native.VirtualKeyCode.SHIFT))
                {
                    if (ips.InputDeviceState.IsKeyDown(InputSimulatorEx.Native.VirtualKeyCode.ESCAPE))
                    {
                        new TaskManagerUI().Show();
                        break;
                    }
                }
                await Task.Delay(50);
            }
        }

        private void AddTask(CancellableTask cancellableTask)
        {
            if (!string.IsNullOrEmpty(cancellableTask.TaskID) &&
                !TasksListView.Items.ContainsKey(cancellableTask.TaskID))
            {
                var listViewItem = new ListViewItem(cancellableTask.TaskID);
                listViewItem.Name = cancellableTask.TaskID;
                listViewItem.SubItems.Add(cancellableTask.GetType().Name);
                listViewItem.SubItems.Add(cancellableTask.IsComplete.ToString());
                listViewItem.ForeColor = Color.White;
                TasksListView.Items.Add(listViewItem);
                TasksListView.Refresh();
            }
        }

        private void RemoveTask(string TaskId)
        {
            TasksListView.Items[TaskId]?.Remove();
            TasksListView.Refresh();
        }

        private void RefreshListView()
        {
            TasksListView.Items.Clear();
            TasksListView.Refresh();
            if (TaskManager.AliveTasks?.Count > 0)
            {
                foreach (var task in TaskManager.AliveTasks.Select(task => task).Where(task => !task.IsComplete).ToList())
                {
                    if (!TasksListView.Items.ContainsKey(task.TaskID))
                        AddTask(task);
                }
            }

        }

        private void addtask_btn_Click(object sender, EventArgs e)
        {
            Receiving RcvTask = new Receiving();
        }

        private void killtask_btn_Click(object sender, EventArgs e)
        {
            var selectedItems = TasksListView.SelectedItems.Cast<ListViewItem>().ToList();
            var tasksToCancel = new List<CancellableTask>();

            foreach (ListViewItem item in selectedItems)
            {
                var task = TaskManager.AliveTasks.ToList().FirstOrDefault(t => t.TaskID == item.Name);
                if (task != null)
                {
                    tasksToCancel.Add(task);
                }
            }

            // Agora cancelamos fora do loop principal
            foreach (var task in tasksToCancel)
            {
                task.Cancel();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (TaskManager.AliveTasks?.Count == 0)
            {
                return;
            }
            CancellableTask? previous_task = null;
            foreach (var task in TaskManager.AliveTasks)
            {
                if (previous_task != null)
                {
                    Debug.WriteLine($"{task.TaskID} = {previous_task.TaskID} " + task.Equals(previous_task));
                }
                previous_task = task;
            }
        }

        private void queuedTasks_btn_Click(object sender, EventArgs e)
        {

        }
    }
}
