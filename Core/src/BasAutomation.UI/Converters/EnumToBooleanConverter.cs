using System.Globalization;
using System.Windows.Data;

namespace BasAutomation.UI.Converters;

/// <summary>
/// Converts an enum value to a boolean by comparing it with a parameter value.
/// </summary>
/// <remarks>
/// This converter is commonly used in WPF to bind RadioButtons to enum properties.
/// The Convert method returns true if the enum value matches the parameter.
/// The ConvertBack method parses the parameter as the target enum type when the boolean is true.
/// </remarks>
/// <example>
/// <code>
/// &lt;RadioButton IsChecked="{Binding MyEnumProperty, Converter={StaticResource EnumToBooleanConverter}, ConverterParameter=Value1}" /&gt;
/// &lt;RadioButton IsChecked="{Binding MyEnumProperty, Converter={StaticResource EnumToBooleanConverter}, ConverterParameter=Value2}" /&gt;
/// </code>
/// </example>
public class EnumToBooleanConverter : IValueConverter
{
    /// <summary>
    /// Converts an enum value to a boolean by comparing it with the parameter.
    /// </summary>
    /// <param name="value">The enum value to convert.</param>
    /// <param name="targetType">The type of the binding target property (not used).</param>
    /// <param name="parameter">The enum value to compare against (as string or enum).</param>
    /// <param name="culture">The culture to use in the converter (not used).</param>
    /// <returns>true if the value matches the parameter; otherwise, false.</returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value?.ToString() == parameter?.ToString();
    }

    /// <summary>
    /// Converts a boolean back to an enum value.
    /// </summary>
    /// <param name="value">The boolean value from the binding target.</param>
    /// <param name="targetType">The type to convert to (the enum type).</param>
    /// <param name="parameter">The enum value to set when true (as string).</param>
    /// <param name="culture">The culture to use in the converter (not used).</param>
    /// <returns>The enum value parsed from the parameter if value is true; otherwise, Binding.DoNothing.</returns>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if ((bool)value)
            return Enum.Parse(targetType, parameter.ToString());

        return Binding.DoNothing;
    }
}
