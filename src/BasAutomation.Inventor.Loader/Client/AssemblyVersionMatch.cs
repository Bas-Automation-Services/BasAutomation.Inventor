namespace BasAutomation.Inventor.Loader.Client;

/// <summary>
/// Decides whether this add-in's private copy of an assembly may answer a load request
/// that failed in the default ALC. Only the same major version is handed out: a different
/// major has a different API, and the requester is usually another add-in built against
/// that other version (e.g. RestSharp 106 vs our 112, where <c>IRestResponse&lt;T&gt;</c>
/// no longer exists). Minor/build/revision may differ - WPF pack-URI lookups request
/// <c>x.y.z.65535</c> for our own UI assemblies.
/// </summary>
public static class AssemblyVersionMatch
{
    /// <summary>True when an assembly of version <paramref name="available"/> satisfies a request for <paramref name="requested"/>.</summary>
    public static bool IsCompatible(Version? requested, Version? available) =>
        requested is null || available is null || requested.Major == available.Major;
}
