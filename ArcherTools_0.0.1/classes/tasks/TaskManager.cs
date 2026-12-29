using System.ComponentModel;
using System.Diagnostics;
using ArcherTools_0._0._1.forms;
using ArcherTools_0._0._1.methods.powerhouse;
using InputSimulatorEx;

namespace ArcherTools_0._0._1.classes.tasks
{
    static internal class TaskManager
    {
        internal static BindingList<CancellableTask> AliveTasks { get; private set; } = new();
        private static bool ListeningToCancel { get; set; } = false;

        public static void InitializeList()
        {
            AliveTasks = new BindingList<CancellableTask>();
            ListeningToCancel = false;
        }


        public static void AddToList(CancellableTask Task)
        {
            lock (AliveTasks)
            {
                if (AliveTasks.FirstOrDefault(t => t.TaskID == Task.TaskID) == null)
                {
                    AliveTasks.Add(Task);
                    Debug.WriteLine($"Adding {Task.TaskID}");
                }
                if (!ListeningToCancel)
                {
                    _ = ListenToKeyPress();
                }
            }
        }

        public static void RemoveFromList(CancellableTask Task)
        {
            lock (AliveTasks)
            {
                var this_task = AliveTasks.FirstOrDefault(task => task == Task);
                if (this_task != null && this_task.IsComplete)
                {
                    AliveTasks.Remove(this_task);
                }
                else
                {
                    Debug.WriteLine($"This task either doesn't exist or is not completed yet.");
                }
            }
        }

        public static void RemoveFromList(string TaskId)
        {
            lock (AliveTasks)
            {
                var this_task = AliveTasks.FirstOrDefault(task => task.TaskID == TaskId);
                if (this_task != null && this_task.IsComplete)
                {
                    Debug.WriteLine(this_task.TaskID);
                    AliveTasks.Remove(this_task);
                }
                else
                {
                    Debug.WriteLine($"This task either doesn't exist or is not completed yet.");
                }
            }
        }

        public static void Clear()
        {
            lock (AliveTasks)
            {
                var completedTasks = AliveTasks.Where(t => t.IsComplete).ToList();

                foreach (var task in completedTasks)
                {
                    task.Cancel();
                    RemoveFromList(task);
                }
            }
        }

        public static bool ContainsTask(string TaskId)
        {
            if (AliveTasks != null && AliveTasks.Count > 0)
            {
                foreach (var task in AliveTasks.ToList())
                {
                    if (task.TaskID == TaskId)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static async Task AutoCleanDeadTasks(int ms)
        {
            while (ListeningToCancel)
            {
                await Task.Delay(ms);
                Clear();
            }
        }

        public static void CancelAllTasks()
        {
            lock (AliveTasks)
            {
                foreach (var task in AliveTasks)
                {
                    task.Cancel();
                    task.CompleteTask();
                }
            }
        }

        private static async Task ListenToKeyPress()
        {
            var ips = new InputSimulator();

            ListeningToCancel = true;
            var ReceivingTask = AliveTasks.Select(task => task).Where(task => task is Receiving).FirstOrDefault();
            if (ReceivingTask != null)
            {
                var rcvGui = ReceivingGUI.GetInstance();
                rcvGui?.UpdateVisibility(rcvGui.overlayTip_lbl, ListeningToCancel);
            }
            _ = AutoCleanDeadTasks(1000);

            while (AliveTasks.Count > 0)
            {
                if (ips.InputDeviceState.IsHardwareKeyDown(InputSimulatorEx.Native.VirtualKeyCode.END))
                {
                    foreach (var task in AliveTasks.ToList())
                    {
                        AliveTasks.FirstOrDefault(x => x.TaskID == task.TaskID)?.Cancel();
                        AliveTasks.FirstOrDefault(x => x.TaskID == task.TaskID)?.CompleteTask();
                    }
                }
                await Task.Delay(25);
            }
            ListeningToCancel = false;
            if (ReceivingTask != null)
            {
                var rcvGui = ReceivingGUI.GetInstance();
                rcvGui?.UpdateVisibility(rcvGui.overlayTip_lbl, ListeningToCancel);
            }
        }




    }
}
