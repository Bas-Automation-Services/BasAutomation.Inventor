namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Represents a location in the Inventor ribbon where a command should be placed.
/// </summary>
public class RibbonLocation(RibbonEnvironment environment, RibbonTabDefinition tab, RibbonPanelDefinition panel)
{
    /// <summary>
    /// Gets or sets the Inventor environment for this ribbon location.
    /// </summary>
    public RibbonEnvironment Environment { get; set; } = environment;
    
    /// <summary>
    /// Gets or sets the ribbon tab definition.
    /// </summary>
    public RibbonTabDefinition Tab { get; set; } = tab;
    
    /// <summary>
    /// Gets the ribbon panel definition.
    /// </summary>
    public RibbonPanelDefinition Panel { get; set; } = panel;
}