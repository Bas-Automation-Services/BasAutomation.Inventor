using System.Windows;
using System.Windows.Controls;

namespace BasAutomation.UI.Controls;

/// <summary>
/// A titled settings card — a <c>ModernCard</c> border with a compact header
/// (the <see cref="Title"/>) over arbitrary content. Replaces the hand-copied
/// "<c>ModernCard</c> → <c>CompactSectionHeader</c>{<c>SectionTitle</c>} →
/// content" wrapper that every settings page repeats, so the section look is
/// defined once. Default template lives in <c>Themes/Generic.xaml</c> and
/// references the shared card/header/title styles via <c>DynamicResource</c>
/// (those live in the app-merged <c>Resources.xaml</c>, a separate scope from
/// the theme dictionary).
/// </summary>
public class SettingsSection : ContentControl
{
    static SettingsSection()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SettingsSection), new FrameworkPropertyMetadata(typeof(SettingsSection)));
    }

    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title), typeof(string), typeof(SettingsSection), new PropertyMetadata(string.Empty));

    /// <summary>Header text shown in the section's compact header bar.</summary>
    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public static readonly DependencyProperty ContentMarginProperty = DependencyProperty.Register(
        nameof(ContentMargin), typeof(Thickness), typeof(SettingsSection),
        new PropertyMetadata(new Thickness(20)));

    /// <summary>Padding around the section body. Default 20.</summary>
    public Thickness ContentMargin
    {
        get => (Thickness)GetValue(ContentMarginProperty);
        set => SetValue(ContentMarginProperty, value);
    }
}
