using System.Diagnostics;
using System.Reflection;
using MethodInvoker = System.Windows.Forms.MethodInvoker;

namespace Scout.Shared.Extensions
{
    public static class FormUtilities
    {
        public static void SetPropertySafely(Control? control, string propertyName, object propertyValue)
        {
            if (control == null || propertyName == null || propertyValue == null)
                return;

            var property = control.GetType().GetProperty(propertyName,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase);

            if (property == null || !property.PropertyType.IsAssignableFrom(propertyValue.GetType()))
                return;

            try
            {
                if (control.InvokeRequired)
                {
                    control.BeginInvoke((MethodInvoker)(() => property.SetValue(control, propertyValue)));
                }
                else
                {
                    property.SetValue(control, propertyValue);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to set property '{propertyName}' on control '{control.Name}': {ex.Message}");
            }
        }

        public static void InvokeMethodOnPropertySafely(Control? control, string? propertyName, string? methodName, params object?[]? parameters)
        {
            if (control == null || propertyName == null || methodName == null)
                return;

            var controlProperty = control.GetType().GetProperty(propertyName);
            if (controlProperty == null)
                return;

            object? propertyValue = controlProperty.GetValue(control);
            if (propertyValue == null)
                return;

            var methodInfo = propertyValue.GetType().GetMethod(methodName);
            if (methodInfo == null)
                return;

            try
            {
                if (control.InvokeRequired && control.IsHandleCreated && !control.IsDisposed)
                {
                    control.Invoke((MethodInvoker)delegate
                    {
                        methodInfo.Invoke(propertyValue, parameters);
                    });
                }
                else if (!control.InvokeRequired && control.IsHandleCreated && !control.IsDisposed)
                {
                    methodInfo.Invoke(propertyValue, parameters);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to invoke method '{methodName}' on property '{propertyName}' of control '{control.Name}': {ex.Message}");
            }
        }


        public static void InvokeMethodSafely(Control? control, string? methodName, params object?[]? parameters)
        {
            if (control == null || methodName == null)
                return;

            var methodInfo = control.GetType().GetMethod(methodName);
            if (methodInfo != null)
            {
                try
                {
                    if (control.InvokeRequired && control.IsHandleCreated && !control.IsDisposed)
                    {
                        control.Invoke((MethodInvoker)delegate
                        {
                            methodInfo.Invoke(control, parameters);
                        });
                    }
                    else if (!control.InvokeRequired && control.IsHandleCreated && !control.IsDisposed)
                    {
                        methodInfo.Invoke(control, parameters);
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Failed to invoke method '{methodName}' on control '{control.Name}': {ex.Message}");
                }
            }
        }


        public static void CloseForm(object? sender, EventArgs e)
        {
            if (sender is Control control)
            {
                Form? form = control.FindForm();

                if (form != null)
                {
                    form.Close();
                    form.Dispose();
                    var type = form.GetType();
                    var properties = type.GetProperties(
                 System.Reflection.BindingFlags.Static |
                 System.Reflection.BindingFlags.Public |
                 System.Reflection.BindingFlags.NonPublic);
                    foreach (var property in properties)
                    {
                        if (property.Name.Contains("instance", StringComparison.OrdinalIgnoreCase)
                    && property.PropertyType == type
                    && property.CanWrite)
                        {
                            property.SetValue(null, null);
                        }
                    }
                }
            }
        }
    }
}
