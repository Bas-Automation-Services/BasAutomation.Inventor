using System.Windows;

namespace BasAutomation.UI.Helpers;

public static class WpfApplicationHelper
{
    /// <summary>
    /// Merges the given resource dictionary into <see cref="Application.Resources"/> if it isn't already.
    /// Call from plugin <c>Initialize</c> so XAML <c>{StaticResource ...}</c> references resolve at parse
    /// time even when there is no App.xaml (e.g. plugins hosted inside Inventor).
    /// </summary>
    /// <remarks>
    /// Creates an <see cref="Application"/> with <see cref="ShutdownMode.OnExplicitShutdown"/> when one
    /// doesn't exist yet, since <see cref="Application.Resources"/> is the only globally-visible scope
    /// the WPF parser walks before the element joins the visual tree.
    /// </remarks>
    public static void EnsureSharedResourcesMerged(Uri sharedResourcesUri)
    {
        EnsureApplication();

        var dictionaries = Application.Current!.Resources.MergedDictionaries;
        if (dictionaries.Any(d => d.Source == sharedResourcesUri)) return;

        dictionaries.Add(new ResourceDictionary { Source = sharedResourcesUri });
    }

    /// <summary>
    /// Ensures a WPF <see cref="Application"/> exists for the process. Beyond giving a
    /// global <see cref="Application.Resources"/> scope, constructing the
    /// <see cref="Application"/> is what registers WPF's <c>pack://</c> URI scheme.
    /// </summary>
    /// <remarks>
    /// Call this before constructing any <c>pack://application:,,,/...</c> URI. When
    /// Inventor natively hosts .NET (2025+) the host has already created an
    /// <see cref="Application"/>, so the scheme is registered and this is a no-op; under
    /// Inventor 2024 the add-in's comhost-bootstrapped runtime has touched no WPF yet, so
    /// <c>new Uri("pack://...")</c> would otherwise throw
    /// <see cref="UriFormatException"/> ("Invalid port specified") because the scheme is
    /// unknown to the generic URI parser.
    /// </remarks>
    public static void EnsureApplication()
    {
        if (Application.Current == null)
        {
            _ = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        }
    }
}
