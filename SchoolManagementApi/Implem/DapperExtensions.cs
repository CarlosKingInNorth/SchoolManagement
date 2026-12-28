using System.Reflection;

namespace SchoolManagementApi.Implem
{
    public static class DapperExtensions
    {
        // Maps dynamic Dapper rows to T, converting TimeSpan columns into TimeOnly/TimeOnly? properties automatically.
        public static List<T> MapRows<T>(IEnumerable<dynamic> rows) where T : new()
        {
            var list = new List<T>();
            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                  .Where(p => p.CanWrite)
                                  .ToDictionary(p => p.Name, StringComparer.OrdinalIgnoreCase);

            foreach (var row in rows)
            {
                var dict = (IDictionary<string, object>)row;
                var item = new T();

                foreach (var kvp in dict)
                {
                    if (!props.TryGetValue(kvp.Key, out var prop)) continue;
                    var value = kvp.Value;
                    if (value == null || value is DBNull) continue;

                    var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

                    if (targetType == typeof(TimeOnly) && value is TimeSpan ts)
                        prop.SetValue(item, TimeOnly.FromTimeSpan(ts));
                    else
                        prop.SetValue(item, Convert.ChangeType(value, targetType));
                }

                list.Add(item);
            }
            return list;
        }
    }
}
