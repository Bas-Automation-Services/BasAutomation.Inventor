using System.Reflection;

namespace BasAutomation.Inventor.Loader.Client;

/// <summary>
/// Third-party WPF control libraries that may exist only once per Inventor process.
/// WPF resolves XAML types and a control's default style by assembly name across the whole
/// process, so when two add-ins each load a private copy, one add-in's controls meet the
/// other copy's type and WPF throws "'PackIconModern' TargetType does not match type of
/// element 'PackIconModern'" - which takes Inventor down. The first add-in to load such a
/// library supplies it; every later add-in reuses that copy.
/// </summary>
/// <remarks>
/// Only libraries that define WPF controls/XAML types belong here, plus their own
/// dependencies within the same family. Everything else stays private per add-in: e.g.
/// Serilog keeps a static <c>Log.Logger</c> that must not be shared.
/// </remarks>
public static class SharedWpfAssemblies
{
    private static readonly string[] Families =
    [
        "MahApps.Metro",
        "ControlzEx",
        "Microsoft.Xaml.Behaviors",
        "Syncfusion.",
    ];

    /// <summary>True when <paramref name="simpleName"/> is a WPF control library shared by all add-ins.</summary>
    public static bool IsShared(string? simpleName) =>
        simpleName != null && Families.Any(family => simpleName.StartsWith(family, StringComparison.Ordinal));

    /// <summary>
    /// The copy already loaded anywhere in the process (by Inventor, or by another add-in's
    /// context), provided it has the requested major version; otherwise <see langword="null"/>.
    /// </summary>
    public static Assembly? FindLoaded(AssemblyName requested) =>
        AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(assembly =>
        {
            var loaded = assembly.GetName();
            return string.Equals(loaded.Name, requested.Name, StringComparison.OrdinalIgnoreCase)
                   && AssemblyVersionMatch.IsCompatible(requested.Version, loaded.Version);
        });
}
