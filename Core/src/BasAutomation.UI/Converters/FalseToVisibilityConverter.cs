using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace BasAutomation.UI.Converters;

/// <summary>
/// Converts a boolean value to a Visibility value.
/// Returns Visible for false, Collapsed for true.
/// </summary>
/// <remarks>
/// This converter is the inverse of TrueToVisibilityConverter.
/// It's useful when you want to hide elements when a condition is true.
/// False results in Visibility.Visible, while true results in Visibility.Collapsed.
/// </remarks>
/// <example>
/// <code>
/// &lt;TextBlock Text="Loading..." Visibility="{Binding IsDataLoaded, Converter={StaticResource FalseToVisibilityConverter}}" /&gt;
/// </code>
/// </example>
public sealed class FalseToVisibilityConverter : IValueConverter
{
    /// <summary>
    /// Converts a boolean value to a Visibility value (inverted logic).
    /// </summary>
    /// <param name="value">The boolean value to convert.</param>
    /// <param name="targetType">The type of the binding target property (not used).</param>
    /// <param name="parameter">Optional parameter (not used).</param>
    /// <param name="culture">The culture to use in the converter (not used).</param>
    /// <returns>Visibility.Visible if value is false; otherwise, Visibility.Collapsed.</returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (!(bool)value ? Visibility.Visible : Visibility.Collapsed);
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
    {
        throw new NotImplementedException();
    }
}
