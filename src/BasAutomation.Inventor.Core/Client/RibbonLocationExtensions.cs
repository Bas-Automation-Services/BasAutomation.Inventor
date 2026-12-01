namespace BasAutomation.Inventor.Core.Client;

public static class RibbonLocationExtensions
{
    /// <summary>
    /// Adds a <see cref="RibbonLocation"/> for each of ZeroDoc/Part/Assembly/
    /// Drawing sharing the same tab + panel. Common case for "open this UI
    /// window" commands that should be available regardless of which Inventor
    /// document is currently open.
    /// </summary>
    public static void AddForAllEnvironments(
        this List<RibbonLocation> locations,
        RibbonTabDefinition tab,
        RibbonPanelDefinition panel)
    {
        locations.Add(new RibbonLocation(RibbonEnvironment.ZeroDoc, tab, panel));
        locations.Add(new RibbonLocation(RibbonEnvironment.Part, tab, panel));
        locations.Add(new RibbonLocation(RibbonEnvironment.Assembly, tab, panel));
        locations.Add(new RibbonLocation(RibbonEnvironment.Drawing, tab, panel));
    }
}
