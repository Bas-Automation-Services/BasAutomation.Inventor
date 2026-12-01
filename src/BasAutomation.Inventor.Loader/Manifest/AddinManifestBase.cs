namespace BasAutomation.Inventor.Loader.Manifest;

/// <summary>
/// Declarative source-of-truth for the <c>Autodesk.&lt;Product&gt;&lt;Year&gt;.Inventor.Addin</c>
/// XML manifest that Inventor reads at startup. Subclassed per Inventor major
/// (see <see cref="Manifest2024Base"/>, <see cref="Manifest2025Base"/>, etc.) for the
/// version-bound bits, then subclassed once more per add-in for <see cref="DisplayName"/>
/// and <see cref="Description"/>. The build-time <c>AddinManifestGenerator</c> tool
/// instantiates the leaf type, fills in <see cref="ClassId"/> / <see cref="ClientId"/> /
/// <see cref="Assembly"/> from MSBuild metadata, and serializes the result.
/// </summary>
/// <remarks>
/// Stay POCO. The generator loads the shim assembly via reflection and instantiates
/// this hierarchy; any reference to <c>Autodesk.Inventor.Interop</c> here would force
/// the COM types to resolve in the generator process.
/// </remarks>
public abstract class AddinManifestBase
{
    public virtual AddinType Type => AddinType.Standard;

    public virtual LoadBehavior LoadBehavior => LoadBehavior.Standard;

    public virtual Tristate LoadOnStartUp => Tristate.Yes;

    public virtual Tristate UserUnloadable => Tristate.Yes;

    public virtual Tristate Hidden => Tristate.No;

    public virtual int DataVersion => 1;

    public virtual int UserInterfaceVersion => 1;

    /// <summary>Inventor build-number lower bound (exclusive). Sealed by the per-year base.</summary>
    public abstract string SupportedSoftwareVersionGreaterThan { get; }

    /// <summary>Inventor build-number upper bound (exclusive). Sealed by the per-year base.</summary>
    public abstract string SupportedSoftwareVersionLessThan { get; }

    /// <summary>User-visible name in Inventor's Add-In Manager.</summary>
    public abstract string DisplayName { get; }

    /// <summary>One-line description shown in Inventor's Add-In Manager.</summary>
    public abstract string Description { get; }

    /// <summary>Filled in by the generator from <c>$(ShimClsidGuid)</c>. Do not override.</summary>
    public string ClassId { get; internal set; } = string.Empty;

    /// <summary>Filled in by the generator from <c>$(ShimClsidGuid)</c>. Do not override.</summary>
    public string ClientId { get; internal set; } = string.Empty;

    /// <summary>Filled in by the generator from <c>$(AssemblyName).dll</c>. Do not override.</summary>
    public string Assembly { get; internal set; } = string.Empty;
}
