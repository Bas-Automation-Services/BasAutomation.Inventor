using System.Globalization;
using System.Windows.Data;

namespace BasAutomation.UI.Converters;

/// <summary>
/// Returns true if the value is null, otherwise false.
/// </summary>
public sealed class NullToBoolConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value == null)
        {
            return true;
        }

        return false;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}