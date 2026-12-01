namespace BasAutomation.Inventor.Loader.Manifest;

/// <summary>Inventor 2027 (build-major 31) per-year manifest base.</summary>
public abstract class Manifest2027Base : AddinManifestBase
{
    public sealed override string SupportedSoftwareVersionGreaterThan => "30..";

    public sealed override string SupportedSoftwareVersionLessThan => "32..";
}
