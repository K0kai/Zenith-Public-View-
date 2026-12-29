using System.Diagnostics;

namespace ArcherTools_0._0._1.utilities
{
    public static class FormUtilities
    {
        public static void SetPropertySafely(Control? control, string? PropertyName, object? PropertyValue, bool ThrowException = false)
        {
            if (control == null || PropertyName == null || PropertyValue == null)
                return;

            var controlProperty = control.GetType().GetProperty(PropertyName);
            if (controlProperty != null && PropertyValue != null)
            {
                if (controlProperty.PropertyType.IsAssignableFrom(PropertyValue.GetType()))
                {
                    try
                    {
                        if (control.InvokeRequired && control.IsHandleCreated && !control.IsDisposed)
                        {
                            control.Invoke((MethodInvoker)delegate
                            {
                                controlProperty.SetValue(control, PropertyValue);
                            });
                        }
                        else if (!control.InvokeRequired && control.IsHandleCreated && !control.IsDisposed)
                        {
                            controlProperty.SetValue(control, PropertyValue);
                        }

                    }
                    catch (Exception ex)
                    {
                        if (ThrowException)
                            throw new Exception($"Failed to set property '{PropertyName}' on control '{control.Name}': {ex.Message}", ex);

                        Debug.WriteLine($"Failed to set property '{PropertyName}' on control '{control.Name}': {ex.Message}");
                    }
                }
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
