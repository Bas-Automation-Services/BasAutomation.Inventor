namespace BasAutomation.Inventor.Loader.Manifest;

/// <summary>Inventor 2025 (build-major 29) per-year manifest base.</summary>
public abstract class Manifest2025Base : AddinManifestBase
{
    public sealed override string SupportedSoftwareVersionGreaterThan => "28..";

    public sealed override string SupportedSoftwareVersionLessThan => "30..";
}
