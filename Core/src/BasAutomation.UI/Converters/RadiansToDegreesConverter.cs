using System.Globalization;
using System.Windows.Data;

namespace BasAutomation.UI.Converters;

/// <summary>
/// Converts angle values from radians to degrees.
/// </summary>
/// <remarks>
/// This converter is useful when working with mathematical calculations in radians
/// but needing to display angle values in degrees for better user understanding.
/// </remarks>
/// <example>
/// <code>
/// &lt;TextBlock Text="{Binding Angle, Converter={StaticResource RadiansToDegreesConverter}, StringFormat={}{0:F2}°}" /&gt;
/// </code>
/// </example>
public sealed class RadiansToDegreesConverter : IValueConverter
{
    /// <summary>
    /// Converts radians to degrees.
    /// </summary>
    /// <param name="value">The angle in radians (must be a double).</param>
    /// <param name="targetType">The type of the binding target property (not used).</param>
    /// <param name="parameter">Optional parameter (not used).</param>
    /// <param name="culture">The culture to use in the converter (not used).</param>
    /// <returns>The angle in degrees.</returns>
    /// <exception cref="NotSupportedException">Thrown when value is not a double.</exception>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is double radians)
        {
            return radians * (180.0 / Math.PI);
        }

        throw new NotSupportedException("Value is not a double");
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
