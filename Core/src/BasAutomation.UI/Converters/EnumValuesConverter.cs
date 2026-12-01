using System.Globalization;
using System.Windows.Data;

namespace BasAutomation.UI.Converters;

/// <summary>
/// Converts an enum Type to an array of its values.
/// </summary>
/// <remarks>
/// This converter is useful for binding to ComboBox or ListBox controls
/// to display all possible values of an enum type. The input value should
/// be a Type object representing an enum.
/// </remarks>
/// <example>
/// <code>
/// &lt;ComboBox ItemsSource="{Binding Source={x:Type local:MyEnumType}, Converter={StaticResource EnumValuesConverter}}" /&gt;
/// </code>
/// </example>
public class EnumValuesConverter : IValueConverter
{
    /// <summary>
    /// Converts an enum Type to an array of all its values.
    /// </summary>
    /// <param name="value">The Type object representing an enum.</param>
    /// <param name="targetType">The type of the binding target property (not used).</param>
    /// <param name="parameter">Optional parameter (not used).</param>
    /// <param name="culture">The culture to use in the converter (not used).</param>
    /// <returns>An array of all enum values if value is a valid enum Type; otherwise, null.</returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is Type enumType && enumType.IsEnum)
            return Enum.GetValues(enumType);
        return null;
    }

    /// <summary>
    /// ConvertBack is not supported for this converter.
    /// </summary>
    /// <param name="value">The value produced by the binding target.</param>
    /// <param name="targetType">The type to convert to.</param>
    /// <param name="parameter">Optional parameter.</param>
    /// <param name="culture">The culture to use in the converter.</param>
    /// <returns>Not implemented.</returns>
    /// <exception cref="NotImplementedException">This method is not implemented.</exception>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
