using System.Reflection;
using ArcherTools_0._0._1.attributes;

namespace ArcherTools_0._0._1.classes.tasks
{
    public class QueueableTask
    {
        public CancellableTask CancellableTask { get; }
        public Func<Task> Action { get; }
        public MethodInfo ActionMethodInfo { get; }

        public QueueableTask(CancellableTask task, Func<Task> action, MethodInfo actionMethodInfo)
        {
            CancellableTask = task;
            Action = action;
            ActionMethodInfo = actionMethodInfo;

            if (ActionMethodInfo.GetCustomAttributes(typeof(QueueableTaskAttribute), false).Length == 0)
                throw new InvalidDataException($"The method is required to have the QueueableTask attribute and be adapated to it");
        }

        public async Task RunPreInitAsync()
        {
            var preInitMethods = CancellableTask.GetType().GetMethods()
                .Where(m => m.GetCustomAttributes(typeof(QueueableTaskAttribute), false)
                    .Cast<QueueableTaskAttribute>()
                    .Any(attr => attr.Type == "PreInit"));

            foreach (var method in preInitMethods)
            {
                var attr = method.GetCustomAttributes(typeof(QueueableTaskAttribute), false)
                    .Cast<QueueableTaskAttribute>()
                    .FirstOrDefault(a => a.Type == "PreInit");

                if (attr == null)
                    continue;

                var parameters = method.GetParameters();
                object?[] parameterValues = new object?[parameters.Length];

                for (int i = 0; i < parameters.Length; i++)
                {
                    var param = parameters[i];

                    string? propertyName = (attr.ParameterPropertyNames != null && i < attr.ParameterPropertyNames.Length)
                        ? attr.ParameterPropertyNames[i]
                        : param.Name;

                    var prop = CancellableTask.GetType().GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

                    if (prop != null)
                    {
                        parameterValues[i] = prop.GetValue(CancellableTask);
                    }
                    else
                    {
                        throw new Exception($"Property '{propertyName}' not found in '{CancellableTask.GetType().Name}' for pre-init parameter '{param.Name}'.");
                    }
                }


                var invokeResult = method.Invoke(CancellableTask, parameterValues);

                // Check if async
                if (typeof(Task).IsAssignableFrom(method.ReturnType))
                {
                    var awaitedTask = (Task)invokeResult!;
                    await awaitedTask;
                }
            }
        }

        public async Task ExecuteAsync()
        {
            await Action.Invoke();
        }
    }
}
