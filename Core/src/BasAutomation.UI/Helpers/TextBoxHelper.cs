using System.Windows;

namespace BasAutomation.UI.Helpers;

/// <summary>
/// Attached properties for TextBox controls.
/// </summary>
public static class TextBoxHelper
{
    /// <summary>
    /// Placeholder text displayed when the TextBox is empty.
    /// </summary>
    public static readonly DependencyProperty PlaceholderProperty =
        DependencyProperty.RegisterAttached(
            "Placeholder",
            typeof(string),
            typeof(TextBoxHelper),
            new PropertyMetadata(string.Empty));

    public static string GetPlaceholder(DependencyObject obj)
    {
        return (string)obj.GetValue(PlaceholderProperty);
    }

    public static void SetPlaceholder(DependencyObject obj, string value)
    {
        obj.SetValue(PlaceholderProperty, value);
    }
}
