namespace BasAutomation.Inventor.Loader.Manifest;

/// <summary>Inventor 2024 (build-major 28) per-year manifest base.</summary>
public abstract class Manifest2024Base : AddinManifestBase
{
    public sealed override string SupportedSoftwareVersionGreaterThan => "27..";

    public sealed override string SupportedSoftwareVersionLessThan => "29..";
}
