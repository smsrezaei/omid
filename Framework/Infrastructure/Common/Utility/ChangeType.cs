namespace Infrastructure.Common.Utility;

public static class ChangeTypeUtility
{
    public static T ChangeType<T>(object value)
    {
        var t = typeof(T);

        if (t.IsGenericType && t.GetGenericTypeDefinition().Equals(typeof(Nullable<>)))
        {
            if (value == null)
            {
                return default(T);
            }

            t = Nullable.GetUnderlyingType(t);
        }

        return (T)Convert.ChangeType(value, t);
    }
    public static object ChangeType(object value, Type conversion)
    {
        var t = conversion;

        if (t.IsGenericType && t.GetGenericTypeDefinition().Equals(typeof(Nullable<>)))
        {
            if (value == null)
            {
                return null;
            }

            t = Nullable.GetUnderlyingType(t);
        }
        if (t.Name == "DateTimeOffset")
        {
            value = DateTimeOffset.Parse((string)value);
        }
        return Convert.ChangeType(value, t);
    }
}
