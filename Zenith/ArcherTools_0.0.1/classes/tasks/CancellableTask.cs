using System.Text.Json.Serialization;

namespace ArcherTools_0._0._1.classes.tasks
{
    public abstract class CancellableTask
    {
        private static readonly Random _rng = new();
        [JsonIgnore]
        public string TaskID { get; private set; }
        [JsonIgnore]
        public CancellationTokenSource CancellationTokenSource { get; set; }
        [JsonIgnore]
        public CancellationToken CancellationToken { get; set; }
        [JsonIgnore]
        public bool IsComplete { get; set; } = false;
        [JsonIgnore]
        public bool IsQueued { get; set; } = false;
        [JsonIgnore]
        public bool ExceptionThrown { get; } = false;
        [JsonIgnore]
        public Exception? Exception { get; set; }
        public void CompleteTask()
        {
            IsComplete = true;
            if (!CancellationToken.IsCancellationRequested)
                Cancel();
        }

        public CancellableTask()
        {
            TaskID = GenerateId();
            CancellationTokenSource = new CancellationTokenSource();
            CancellationToken = CancellationTokenSource.Token;
            IsComplete = false;
            ExceptionThrown = false;
        }
        public string GenerateId()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, 10)
                .Select(s => s[_rng.Next(s.Length)]).ToArray());
        }

        public void Cancel()
        {
            CancellationTokenSource.Cancel();
        }

        public override bool Equals(object? obj)
        {
            if (ReferenceEquals(this, obj)) return true;
            if (obj == null || obj.GetType() != GetType()) return false;

            CancellableTask other = (CancellableTask)obj;

            return TaskID == other.TaskID;
        }

        public static bool operator ==(CancellableTask? left, CancellableTask? right)
        {
            if (ReferenceEquals(left, right)) return true;
            if (left is null || right is null) return false;
            return left.Equals(right);
        }

        public static bool operator !=(CancellableTask? left, CancellableTask? right)
        {
            return !(left == right);
        }

        public override int GetHashCode()
        {
            return TaskID?.GetHashCode() ?? 0;
        }

        public override string ToString()
        {
            return TaskID;
        }


    }
}
