using System.Collections.Concurrent;
using System.Diagnostics;
using ArcherTools_0._0._1.interfaces;

namespace ArcherTools_0._0._1.utilities.handlers
{
    public static class SerializationHandler
    {
        private static readonly ConcurrentDictionary<object, DateTime> SerializeQueue = new();
        private static bool IsRunning = true;

        public static void AddToQueue(ISerializableObject item)
        {
            SerializeQueue.AddOrUpdate(item, DateTime.UtcNow, (_, existingTimeStamp) => DateTime.UtcNow);
        }

        public static void RemoveFromQueue(object item)
        {
            SerializeQueue.TryRemove(item, out DateTime removedValue);
        }

        internal static void StartAutoFlash()
        {
            Process.GetCurrentProcess().Exited += (sender, args) => Stop();
            Task.Run(async () =>
            {
                var rnd = new Random();
                while (IsRunning)
                {
                    await Task.Delay(rnd.Next(5000, 10000));
                    FlushToFile();
                }
            });
        }

        private static void FlushToFile()
        {
            List<object> ThisBatch;
            lock (SerializeQueue)
            {
                ThisBatch = SerializeQueue.OrderBy(kvp => kvp.Value)
                             .Select(kvp => kvp.Key)
                             .ToList();
            }
            if (ThisBatch.Count > 0)
            {
                foreach (var Obj in ThisBatch)
                {
                    ISerializableObject? obj = Obj as ISerializableObject;
                    obj?.SerializeToFileAsync(Path.Combine(obj.FilePath, obj.FilePath));
                    SerializeQueue.TryRemove(Obj, out _);
                }
            }

        }

        internal static void Stop()
        {
            IsRunning = false;
            FlushToFile();
        }
    }
}
