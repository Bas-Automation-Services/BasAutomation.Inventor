namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Identifies a ribbon panel within a specific Inventor environment and tab.
/// </summary>
public readonly record struct RibbonPanelTarget(
    RibbonEnvironment Environment,
    string TabInternalName,
    string PanelInternalName)
{
    public static RibbonPanelTarget FromLocation(RibbonLocation location)
        => new(location.Environment, location.Tab.InternalName, location.Panel.InternalName);
}
