using System.Data;
using System.Reflection;
using ArcherTools_0._0._1.navigation.powerhouse;
using static ArcherTools_0._0._1.utilities.FormUtilities;

namespace ArcherTools_0._0._1.utilities.extensions
{
    public static class Extensions
    {
        public static string ToReadableString(this DataRow row)
        {
            return string.Join(", ", row.Table.Columns
                .Cast<DataColumn>()
                .Select(col => $"{col.ColumnName}: {row[col]}"));
        }
        public static object? GetSafeValue(this DataRow row, string columnName, object? defaultValue = null)
        {
            if (row == null || row.Table == null)
                return defaultValue;

            return row.Table.Columns.Contains(columnName) ? row[columnName] : defaultValue;
        }

        public static void HighlightRow(this DataGridView dgv, int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgv.Rows.Count)
                return;
            InvokeMethodSafely(dgv, "ClearSelection");
            dgv.Rows[rowIndex].Selected = true;
            SetPropertySafely(dgv, "FirstDisplayedScrollingRowIndex", rowIndex);
        }

        public static List<Type> GetTypesImplementing<TBase>()
        {
            var BaseType = typeof(TBase);

            return AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(x =>
                {
                    try
                    {
                        return x.GetTypes();
                    }
                    catch (ReflectionTypeLoadException ex)
                    {
                        return ex.Types.Where(t => t != null);
                    }
                }).Where(t => t != null && BaseType.IsAssignableFrom(t) && !t.IsAbstract && !t.IsInterface).ToList()!;
        }

        public static T? Clone<T>(this T control) where T : Control
        {            
            var CtrlType = control.GetType();
            T NewCtrl = Activator.CreateInstance<T>();

            var CtrlProperties = CtrlType
     .GetProperties(BindingFlags.Public | BindingFlags.Instance)
     .Where(p => p.CanRead && p.CanWrite);

            if (NewCtrl != null)
            {
                foreach (var property in CtrlProperties)
                {
                    if (property.Name != "WindowTarget")
                    {
                        var value = property.GetValue(control);

                        if (value is ICloneable cloneable)
                        {
                            property.SetValue(NewCtrl, cloneable.Clone());
                        }
                        else
                        {
                            property.SetValue(NewCtrl, value);
                        }
                    }
                }
                NewCtrl.Name = control.Name + "_cloned";
            }
            
            return NewCtrl;
        }

        public static T? GetSafeValue<T>(this DataRow row, string columnName, T? defaultValue = default)
        {
            if (row == null || row.Table == null)
                return defaultValue;

            return row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value
                ? (T)Convert.ChangeType(row[columnName], typeof(T))
                : defaultValue;
        }
    }
}
