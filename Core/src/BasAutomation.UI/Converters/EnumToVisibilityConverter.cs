using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace BasAutomation.UI.Converters;

/// <summary>
/// Converts an enum value to a Visibility value by comparing it with a parameter.
/// </summary>
/// <remarks>
/// This converter is useful for showing or hiding UI elements based on the current
/// enum value. The element is visible when the enum matches the parameter, and
/// collapsed otherwise.
/// </remarks>
/// <example>
/// <code>
/// &lt;TextBlock Text="Active" Visibility="{Binding Status, Converter={StaticResource EnumToVisibilityConverter}, ConverterParameter=Active}" /&gt;
/// &lt;TextBlock Text="Inactive" Visibility="{Binding Status, Converter={StaticResource EnumToVisibilityConverter}, ConverterParameter=Inactive}" /&gt;
/// </code>
/// </example>
public sealed class EnumToVisibilityConverter : IValueConverter
{
    /// <summary>
    /// Converts an enum value to Visibility by comparing it with the parameter.
    /// </summary>
    /// <param name="value">The enum value to convert.</param>
    /// <param name="targetType">The type of the binding target property (not used).</param>
    /// <param name="parameter">The enum value to compare against (as string or enum).</param>
    /// <param name="culture">The culture to use in the converter (not used).</param>
    /// <returns>Visibility.Visible if the values match (case-insensitive); otherwise, Visibility.Collapsed.</returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value == null || parameter == null)
            return Visibility.Collapsed;

        string targetValue = parameter.ToString();
        string currentValue = value.ToString();

        return currentValue.Equals(targetValue, StringComparison.OrdinalIgnoreCase)
            ? Visibility.Visible
            : Visibility.Collapsed;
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
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotImplementedException();
}
