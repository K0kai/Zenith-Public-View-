using System.Reflection;
using System.Text.RegularExpressions;
using ArcherTools_0._0._1.attributes;

namespace ArcherTools_0._0._1.commands
{
    public static class CommandParser
    {
        private static Regex placeholderRegex2 = new Regex(@"<(\w+)\.(.*?)\/>", RegexOptions.IgnoreCase);
        private static Regex placeholderRegex = new Regex(
    @"<((?:\w+(?:\(\))?\.)*\w+(?:\(\))?)\/>",
    RegexOptions.IgnoreCase);




        public static string? ProcessTemplate(string template, object[] instances)
        {
            // Automatically find all static classes with [TemplateAccessible]
            var staticTypes = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(a => a.GetTypes())
                .Where(t =>
                    t.IsClass &&
                    t.IsAbstract &&
                    t.IsSealed && // static class = abstract + sealed
                    t.GetCustomAttribute<UserAccessible>() != null)
                .ToArray();

            return placeholderRegex.Replace(template, match =>
            {
                string fullPath = match.Groups[1].Value;
                var pathDiversions = fullPath.Split('.');
                pathDiversions = pathDiversions.Skip(1).ToArray();

                var (target, isStatic) = FindRootTarget(fullPath, instances, staticTypes);
                if (target == null)
                    return $"";
                return ProcessPath(target, isStatic, pathDiversions)!;
            });
        }

        private static (object? target, bool isStatic) FindRootTarget(string className, object[] instances, Type[] staticTypes)
        {
            // Check instances first
            if (className.Split('.').Length > 1)
            {
                className = className.Split('.')[0].Trim();
            }

            var instance = instances.FirstOrDefault(obj =>
            {
                var type = obj.GetType();
                var classAttr = type.GetCustomAttribute<UserAccessible>();
                return classAttr != null && type.Name.Equals(className.Trim(), StringComparison.OrdinalIgnoreCase);
            });

            if (instance != null)
                return (instance, false);

            // Check static types
            var staticType = staticTypes.FirstOrDefault(t =>
                t.Name.Equals(className, StringComparison.OrdinalIgnoreCase));

            return staticType != null ? (staticType, true) : (null, false);
        }

        private static string? ProcessPath(object target, bool isStatic, string[] path)
        {
            object currentObject = target;
            Type currentType = isStatic ? (Type)target : target.GetType();

            //Debug.WriteLine($"type: {currentType}, static: {isStatic}, obj: {target.ToString()}");

            foreach (var part in path)
            {
                if (part.EndsWith(")"))
                {
                    currentObject = ProcessMethod(currentObject, currentType, part, isStatic)!;
                }
                else
                {
                    var processInstance = ProcessObject(currentObject, currentType);
                    currentObject = processInstance ?? ProcessProperty(currentObject, currentType, part, isStatic)!;
                }

                if (currentObject == null)
                    return "";
                currentType = isStatic && currentObject is Type ? (Type)currentObject : currentObject.GetType();
            }
            //Debug.WriteLine("currentObj to string: " + currentObject.ToString());
            if (currentObject is string strValue)
            {
                return strValue;
            }
            return currentObject.ToString();
        }

        private static object? ProcessProperty(object obj, Type type, string propName, bool isStatic)
        {
            var propInfo = type.GetProperty(propName,
                BindingFlags.Public | BindingFlags.IgnoreCase | (isStatic ? BindingFlags.Static : BindingFlags.Instance));

            if (propInfo == null)
                return null;

            var propAttr = propInfo.GetCustomAttribute<UserAccessible>();
            if (propAttr == null)
                return null;
            //Debug.WriteLine("propInfo value: " + propInfo.GetValue(isStatic ? null : obj));
            return propInfo.GetValue(isStatic ? null : obj);
        }

        private static object? ProcessObject(object obj, Type type)
        {
            var checkIfIsInstance = type.IsInstanceOfType(obj);

            if (!checkIfIsInstance)
                return null;

            return obj.ToString();
        }

        private static object? ProcessMethod(object obj, Type type, string methodPart, bool isStatic)
        {
            int paramStart = methodPart.IndexOf('(');
            string methodName = methodPart.Substring(0, paramStart);
            string paramList = methodPart.Substring(paramStart + 1, methodPart.Length - paramStart - 2);
            //Debug.WriteLine(methodName);
            var methodInfo = type.GetMethod(methodName,
                BindingFlags.Public | BindingFlags.IgnoreCase | (isStatic ? BindingFlags.Static : BindingFlags.Instance));

            if (methodInfo == null)
            {
                //Debug.WriteLine("Method info null, static: " + isStatic + " type: " + type.Name + " obj: " + obj.ToString());
                return null;
            }

            var methodAttr = methodInfo.GetCustomAttribute<UserAccessible>();
            if (methodAttr == null)
            {
                //Debug.WriteLine("Method attribute null");
                return null;
            }

            var parameters = methodInfo.GetParameters();
            var userParams = string.IsNullOrWhiteSpace(paramList)
                ? new string[0]
                : paramList.Split(',').Select(p => p.Trim()).ToArray();

            if (parameters.Length != userParams.Length)
            {
                //Debug.WriteLine("Params dont match");
                return null;
            }

            var paramValues = new object[parameters.Length];
            for (int i = 0; i < parameters.Length; i++)
            {
                try
                {
                    paramValues[i] = Convert.ChangeType(userParams[i], parameters[i].ParameterType);
                }
                catch
                {
                    //Debug.WriteLine("exception");
                    return null;
                }
            }

            return methodInfo.Invoke(isStatic ? null : obj, paramValues);
        }
    }
}
