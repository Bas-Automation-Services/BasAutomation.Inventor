using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Windows.Data;
using BasAutomation.Core.Extensions;

namespace BasAutomation.UI.Converters;

/// <summary>
/// Converts an enum value to its Description attribute value and vice versa.
/// </summary>
/// <remarks>
/// This converter uses the DescriptionAttribute from System.ComponentModel to provide
/// user-friendly text for enum values. It's commonly used to display localized or
/// formatted text in UI controls while binding to enum properties.
/// </remarks>
/// <example>
/// <code>
/// public enum Status
/// {
///     [Description("Not Started")]
///     NotStarted,
///     
///     [Description("In Progress")]
///     InProgress,
///     
///     [Description("Completed")]
///     Completed
/// }
/// 
/// &lt;TextBlock Text="{Binding Status, Converter={StaticResource EnumToDescriptionConverter}}" /&gt;
/// </code>
/// </example>
public sealed class EnumToDescriptionConverter : IValueConverter
{
    /// <summary>
    /// Converts an enum value to its Description attribute value.
    /// </summary>
    /// <param name="value">The enum value to convert.</param>
    /// <param name="targetType">The type of the binding target property (not used).</param>
    /// <param name="parameter">Optional parameter (not used).</param>
    /// <param name="culture">The culture to use in the converter (not used).</param>
    /// <returns>The description from the DescriptionAttribute, or the enum name if no description is present.</returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // Enums get their [Description]; anything else (e.g. a string option in a
        // generic dropdown) falls back to its text, so this is safe to apply to a
        // heterogeneous Options list rather than only enum-typed bindings.
        if (value is Enum e)
        {
            return e.GetDescription();
        }

        return value?.ToString() ?? string.Empty;
    }

    /// <summary>
    /// Converts a description string back to its corresponding enum value.
    /// </summary>
    /// <param name="value">The description string to convert back.</param>
    /// <param name="targetType">The enum type to convert to.</param>
    /// <param name="parameter">Optional parameter (not used).</param>
    /// <param name="culture">The culture to use in the converter (not used).</param>
    /// <returns>The enum value with the matching Description attribute, or Binding.DoNothing if no match is found.</returns>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        foreach (var field in targetType.GetFields())
        {
            if (field.GetCustomAttribute<DescriptionAttribute>()?.Description == (string)value)
                return Enum.Parse(targetType, field.Name);
        }

        return Binding.DoNothing;
    }
}
