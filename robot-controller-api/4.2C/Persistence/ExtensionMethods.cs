using FastMember;
using System.Data;

namespace robot_controller_api.Persistence;

public static class ExtensionMethods
{
    public static T MapTo<T>(this IDataRecord record) where T : new()
    {
        var obj = new T();
        var accessor = TypeAccessor.Create(typeof(T));

        for (int i = 0; i < record.FieldCount; i++)
        {
            var columnName = record.GetName(i);
            var propertyName = ToPascalCase(columnName);

            if (record[i] != DBNull.Value)
            {
                accessor[obj, propertyName] = record[i];
            }
        }

        return obj;
    }

    private static string ToPascalCase(string value)
    {
        var parts = value.Split('_', StringSplitOptions.RemoveEmptyEntries);

        return string.Concat(parts.Select(part =>
            char.ToUpperInvariant(part[0]) + part[1..]));
    }
}