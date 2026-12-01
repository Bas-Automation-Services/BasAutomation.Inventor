using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace BasAutomation.UI.Converters;

/// <summary>
/// Converts a null/non-null value to a Visibility value.
/// Returns Collapsed for null, Visible for non-null.
/// </summary>
/// <remarks>
/// This converter is useful for hiding UI elements when bound data is null
/// and showing them when data is present.
/// </remarks>
/// <example>
/// <code>
/// &lt;Image Source="{Binding ImagePath}" Visibility="{Binding ImagePath, Converter={StaticResource NullToVisibilityConverter}}" /&gt;
/// </code>
/// </example>
public sealed class NullToVisibilityConverter : IValueConverter
{
    /// <summary>
    /// Converts a value to Visibility based on whether it is null.
    /// </summary>
    /// <param name="value">The value to check for null.</param>
    /// <param name="targetType">The type of the binding target property (not used).</param>
    /// <param name="parameter">Optional parameter (not used).</param>
    /// <param name="culture">The culture to use in the converter (not used).</param>
    /// <returns>Visibility.Collapsed if value is null; otherwise, Visibility.Visible.</returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value == null)
        {
            return Visibility.Collapsed;
        }

        return Visibility.Visible;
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
