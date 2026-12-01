using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace BasAutomation.UI.Converters;

/// <summary>
/// Converts a boolean value to a Visibility value.
/// Returns Visible for true, Collapsed for false.
/// </summary>
/// <remarks>
/// This converter is commonly used to control the visibility of UI elements
/// based on boolean properties. True results in Visibility.Visible, while
/// false results in Visibility.Collapsed.
/// </remarks>
/// <example>
/// <code>
/// &lt;TextBlock Visibility="{Binding IsDataLoaded, Converter={StaticResource TrueToVisibilityConverter}}" /&gt;
/// </code>
/// </example>
public sealed class TrueToVisibilityConverter : IValueConverter
{
    /// <summary>
    /// Converts a boolean value to a Visibility value.
    /// </summary>
    /// <param name="value">The boolean value to convert.</param>
    /// <param name="targetType">The type of the binding target property (not used).</param>
    /// <param name="parameter">Optional parameter (not used).</param>
    /// <param name="culture">The culture to use in the converter (not used).</param>
    /// <returns>Visibility.Visible if value is true; otherwise, Visibility.Collapsed.</returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return ((bool)value ? Visibility.Visible : Visibility.Collapsed);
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
