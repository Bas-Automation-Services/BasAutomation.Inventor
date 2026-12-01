using System.ComponentModel;
using System.Reflection;

namespace BasAutomation.Core.Extensions;

/// <summary>
/// Provides extension methods for working with enums.
/// </summary>
public static class EnumExtensions
{
    /// <summary>
    /// Returns description attribute from an enum. Returns cached item if already
    /// requested before in this session. If no description present, returns the enum name.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static string GetDescription(this Enum value)
    {
        var key = $"{value.GetType().FullName}.{value}";

        var name = (DescriptionAttribute[])value
            .GetType()
            .GetTypeInfo()
            .GetField(value.ToString())
            .GetCustomAttributes(typeof(DescriptionAttribute), false);

        return name.Length > 0 ? name[0].Description : value.ToString();
    }
    
    /// <summary>
    /// Returns the attribute value of an attribute of type T which inherits from DescriptionAttribute.
    /// </summary>
    /// <typeparam name="T">The attribute type which must inherit from DescriptionAttribute</typeparam>
    /// <param name="value">The enum value</param>
    /// <returns>The attribute value or the enum value as a string</returns>
    public static string GetAttributeValue<T>(this Enum value) where T : DescriptionAttribute
    {
        var key = $"{value.GetType().FullName}.{value}";

        var name = (T[])value
            .GetType()
            .GetTypeInfo()
            .GetField(value.ToString())
            .GetCustomAttributes(typeof(T), false);

        return name.Length > 0 ? name[0].Description : value.ToString();
    }

    public static T GetAttribute<T>(this Enum value) where T : Attribute
    {
        var field = value.GetType().GetField(value.ToString());
        return field?.GetCustomAttributes(typeof(T), false).FirstOrDefault() as T;
    }

    /// <summary>
    /// Gets the name of the enum value.
    /// </summary>
    /// <typeparam name="T">The enum type</typeparam>
    /// <param name="value">The enum value</param>
    /// <returns>The name of the enum value</returns>
    public static string Name<T>(this T value) where T : Enum
    {
        return value.ToString();
    }

    /// <summary>
    /// Converts an enum value to a target enum type.
    /// </summary>
    /// <typeparam name="TTargetEnum">The target enum type</typeparam>
    /// <param name="source">The source enum value</param>
    /// <returns>The converted enum value</returns>
    public static TTargetEnum ConvertTo<TTargetEnum>(this Enum source) where TTargetEnum : struct, Enum
    {
        var sourceName = Enum.GetName(source.GetType(), source);

        if (Enum.TryParse(typeof(TTargetEnum), sourceName, out var targetEnumValue))
        {
            return (TTargetEnum)targetEnumValue;
        }

        throw new ArgumentException($"No matching enum value found in {typeof(TTargetEnum).Name} for {sourceName}");
    }

    /// <summary>
    /// Retrieves the enum value by its name as a string.
    /// </summary>
    /// <typeparam name="T">The enum type</typeparam>
    /// <param name="enumName">The name of the enum value</param>
    /// <returns>The enum value</returns>
    public static T GetEnumValueByName<T>(this string enumName) where T : Enum
    {
        if (Enum.TryParse(typeof(T), enumName, out var result))
        {
            return (T)result;
        }
        else
        {
            throw new ArgumentException($"'{enumName}' is not a valid name for enum '{typeof(T).Name}'.");
        }
    }

    /// <summary>
    /// Tries to retrieve the enum value by its name or by the Description attribute.
    /// </summary>
    /// <typeparam name="T">The enum type</typeparam>
    /// <param name="value">The name or description of the enum value</param>
    /// <returns>The corresponding enum value</returns>
    public static T GetEnumValueByNameOrDescription<T>(this string value) where T : Enum
    {
        if (Enum.TryParse(typeof(T), value, out var enumValue))
        {
            return (T)enumValue;
        }

        foreach (var field in typeof(T).GetFields())
        {
            var descriptionAttribute = field.GetCustomAttribute<DescriptionAttribute>();
            if (descriptionAttribute != null && descriptionAttribute.Description.Equals(value, StringComparison.OrdinalIgnoreCase))
            {
                return (T)field.GetValue(null);
            }
        }

        throw new ArgumentException($"'{value}' is not a valid name or description for enum '{typeof(T).Name}'.");
    }
}

