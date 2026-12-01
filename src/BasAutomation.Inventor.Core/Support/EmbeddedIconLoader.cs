using System.Drawing;

namespace BasAutomation.Inventor.Core.Support;

/// <summary>
/// Loads embedded .ico ribbon icons from this assembly. Resource names use the
/// (rename-stable) RootNamespace, so they resolve in every addin process
/// regardless of the per-addin AssemblyName rewrite. Falls back to a system
/// icon when the resource is missing or unreadable.
/// </summary>
internal static class EmbeddedIconLoader
{
    public static Icon Load(string resourceName, int size = 32)
    {
        try
        {
            var assembly = typeof(EmbeddedIconLoader).Assembly;
            using var stream = assembly.GetManifestResourceStream(resourceName);
            return stream != null
                ? new Icon(stream, new Size(size, size))
                : SystemIcons.Information;
        }
        catch
        {
            return SystemIcons.Information;
        }
    }
}
