using System.Drawing;
using BasAutomation.Inventor.Core.Support;

namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Shared ribbon glyphs embedded in this assembly, available to every add-in so
/// common commands look consistent without each repo carrying its own icon copy.
/// Resource names use the (rename-stable) RootNamespace, so they resolve in every
/// add-in process regardless of the per-addin AssemblyName rewrite.
/// </summary>
public static class SharedIcons
{
    /// <summary>Gear/settings glyph for "Settings"-style commands.</summary>
    public static Icon Settings { get; } =
        EmbeddedIconLoader.Load("BasAutomation.Inventor.Core.Assets.settings.ico");
}
