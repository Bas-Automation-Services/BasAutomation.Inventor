using System.Globalization;
using System.Windows.Data;

namespace BasAutomation.UI.Converters;

/// <summary>
/// Inverts a boolean value.
/// </summary>
/// <remarks>
/// This converter is commonly used to negate boolean properties in bindings,
/// such as inverting IsEnabled or IsVisible properties.
/// </remarks>
/// <example>
/// <code>
/// &lt;Button IsEnabled="{Binding IsBusy, Converter={StaticResource InverseBoolConverter}}" /&gt;
/// </code>
/// </example>
public sealed class InverseBoolConverter : IValueConverter
{
    /// <summary>
    /// Converts a boolean value to its inverse.
    /// </summary>
    /// <param name="value">The boolean value to invert.</param>
    /// <param name="targetType">The type of the binding target property (not used).</param>
    /// <param name="parameter">Optional parameter (not used).</param>
    /// <param name="culture">The culture to use in the converter (not used).</param>
    /// <returns>The inverted boolean value.</returns>
    /// <exception cref="ArgumentException">Thrown when value is not a boolean.</exception>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool val)
        {
            return !val;
        }

        throw new ArgumentException("Value is not a boolean");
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
