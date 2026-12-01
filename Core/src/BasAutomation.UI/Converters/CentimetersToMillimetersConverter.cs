using System;
using System.Globalization;
using System.Windows.Data;

namespace BasAutomation.UI.Converters;

/// <summary>
/// Shows a length the model stores in centimetres (Inventor's native unit) as
/// millimetres in the UI, and converts typed millimetres back to centimetres.
/// Empty input maps to null for nullable sources (e.g. an "auto" override) and is
/// left unchanged for non-nullable ones.
/// </summary>
public sealed class CentimetersToMillimetersConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is double cm ? cm * 10.0 : null;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var text = value as string;
        if (string.IsNullOrWhiteSpace(text))
        {
            // Empty: null for a nullable source (auto), otherwise keep the current value.
            return Nullable.GetUnderlyingType(targetType) != null ? null : Binding.DoNothing;
        }

        return double.TryParse(text, NumberStyles.Any, culture, out var mm)
            ? mm / 10.0
            : Binding.DoNothing;
    }
}
