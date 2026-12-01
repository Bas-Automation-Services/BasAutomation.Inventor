using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace BasAutomation.UI.Converters;

/// <summary>
/// Converts a null/non-null value to a Visibility value (inverted logic).
/// Returns Collapsed for non-null, Visible for null.
/// </summary>
/// <remarks>
/// This converter is the inverse of NullToVisibilityConverter.
/// It's useful when you want to show a placeholder or message when data is null
/// and hide it when data is present.
/// </remarks>
/// <example>
/// <code>
/// &lt;TextBlock Text="No image available" Visibility="{Binding ImagePath, Converter={StaticResource NotNullToVisibilityConverter}}" /&gt;
/// </code>
/// </example>
public sealed class NotNullToVisibilityConverter : IValueConverter
{
    /// <summary>
    /// Converts a value to Visibility based on whether it is null (inverted logic).
    /// </summary>
    /// <param name="value">The value to check for null.</param>
    /// <param name="targetType">The type of the binding target property (not used).</param>
    /// <param name="parameter">Optional parameter (not used).</param>
    /// <param name="culture">The culture to use in the converter (not used).</param>
    /// <returns>Visibility.Collapsed if value is not null; otherwise, Visibility.Visible.</returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value != null)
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
