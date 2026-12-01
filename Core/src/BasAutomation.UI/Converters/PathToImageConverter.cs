using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace BasAutomation.UI.Converters;

/// <summary>
/// Converts a file path string to a BitmapImage for displaying images in WPF controls.
/// </summary>
/// <remarks>
/// This converter takes a file path and creates a BitmapImage that can be used as a source
/// for Image controls. If the file doesn't exist, it returns Binding.DoNothing.
/// </remarks>
/// <example>
/// <code>
/// &lt;Image Source="{Binding ImageFilePath, Converter={StaticResource PathToImageConverter}}" /&gt;
/// </code>
/// </example>
public class PathToImageConverter : IValueConverter
{
    /// <summary>
    /// Converts a file path to a BitmapImage.
    /// </summary>
    /// <param name="value">The file path as a string.</param>
    /// <param name="targetType">The type of the binding target property (not used).</param>
    /// <param name="parameter">Optional parameter (not used).</param>
    /// <param name="culture">The culture to use in the converter (not used).</param>
    /// <returns>A BitmapImage if the file exists; otherwise, Binding.DoNothing.</returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string path)
        {
            if (File.Exists(path))
            {
                return new BitmapImage(new Uri(path));
            }
        }

        return Binding.DoNothing;
    }

    /// <summary>
    /// ConvertBack is not supported for this converter.
    /// </summary>
    /// <param name="value">The value produced by the binding target.</param>
    /// <param name="targetType">The type to convert to.</param>
    /// <param name="parameter">Optional parameter.</param>
    /// <param name="culture">The culture to use in the converter.</param>
    /// <returns>Binding.DoNothing.</returns>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return Binding.DoNothing;
    }
}
