namespace ArcherTools_0._0._1.attributes
{
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public class QueueableTaskAttribute : Attribute
    {
        public string? Type { get; }
        public string[]? ParameterPropertyNames { get; } = null;

        public QueueableTaskAttribute() { }
        public QueueableTaskAttribute(string type)
        {
            Type = type;
        }

        public QueueableTaskAttribute(string type, string[]? parameterPropertyNames)
        {
            Type = type;
            ParameterPropertyNames = parameterPropertyNames;
        }
    }
}
