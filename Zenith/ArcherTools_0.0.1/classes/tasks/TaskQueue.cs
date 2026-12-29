using System.Diagnostics;

namespace ArcherTools_0._0._1.classes.tasks
{
    public class TaskQueue
    {
        public static TaskQueue Instance { get; protected set; } = new();
        public Queue<QueueableTask> Queue { get; protected set; } = new();
        public bool Processing { get; protected set; } = false;
        public CancellationTokenSource CancellationTokenSource { get; } = new();
        public CancellationToken CancellationToken { get; set; }

        public TaskQueue()
        {
            CancellationToken = CancellationTokenSource.Token;
        }


        public async Task ProcessQueue()
        {
            try
            {
                Processing = true;
                while (Queue.Count > 0)
                {
                    CancellationToken.ThrowIfCancellationRequested();
                    var CurrentTask = Queue.Dequeue();
                    if (CurrentTask.CancellableTask.IsComplete)
                        continue;
                    await CurrentTask.RunPreInitAsync();
                    await CurrentTask.ExecuteAsync();
                }
                Processing = false;
            }
            catch (Exception ex)
            {
                if (ex is TaskCanceledException)
                {
                    Debug.WriteLine($"Queue successfully stopped. {ex.Message}");
                }
            }
        }

        public void StopQueue()
        {
            CancellationTokenSource.Cancel();
        }

        public void AddTask(QueueableTask task)
        {
            if (!Processing)
                Queue.Enqueue(task);
        }

        public void CancelTask(object? identifier)
        {
            if (identifier is QueueableTask qTask)
            {
                qTask.CancellableTask.Cancel();
                qTask.CancellableTask.CompleteTask();
            }
            if (identifier is CancellableTask cTask)
            {
                var tsk = Queue.FirstOrDefault(t => t.CancellableTask.TaskID == cTask.TaskID);
                tsk?.CancellableTask.Cancel();
                tsk?.CancellableTask.CompleteTask();

            }
            if (identifier is string taskId)
            {
                var tsk = Queue.FirstOrDefault(t => t.CancellableTask.TaskID == taskId);
                tsk?.CancellableTask.Cancel();
                tsk?.CancellableTask.CompleteTask();
            }
        }
    }
}
