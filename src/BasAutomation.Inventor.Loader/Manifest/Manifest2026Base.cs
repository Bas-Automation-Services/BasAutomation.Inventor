namespace BasAutomation.Inventor.Loader.Manifest;

/// <summary>Inventor 2026 (build-major 30) per-year manifest base.</summary>
public abstract class Manifest2026Base : AddinManifestBase
{
    public sealed override string SupportedSoftwareVersionGreaterThan => "29..";

    public sealed override string SupportedSoftwareVersionLessThan => "31..";
}
