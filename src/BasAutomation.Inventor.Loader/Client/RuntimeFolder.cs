namespace BasAutomation.Inventor.Loader.Client;

/// <summary>
/// Picks the <c>common\&lt;tfm&gt;\runtime</c> build for the running Inventor release.
/// </summary>
/// <remarks>
/// Keyed on the Inventor release, not on <see cref="Environment.Version"/>: Inventor 2026.4
/// and 2025.5 moved their host to .NET 10 but still ship the 2024-2026 interop and
/// <c>AddinNETFramework.AdWebServicesWrapper</c>. Loading the net10 (2027) build there fails
/// to find <c>AdWebServicesWrapper</c>; the net8 build runs fine on .NET 10.
/// </remarks>
public static class RuntimeFolder
{
    /// <summary>First Inventor major version (2027) served by the net10 build.</summary>
    private const int FirstNet10Major = 31;

    /// <summary>The runtime folder TFM for an Inventor major version (28 = 2024 ... 31 = 2027).</summary>
    public static string TfmFor(int inventorMajor) => inventorMajor >= FirstNet10Major ? "net10" : "net8";
}
