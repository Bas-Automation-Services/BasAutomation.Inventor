namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Defines a ribbon panel within a ribbon tab in the Inventor interface.
/// </summary>
public class RibbonPanelDefinition(string displayName, string internalName) : IDisplayable
{
    /// <summary>
    /// Gets or sets the user-friendly display name of the panel.
    /// </summary>
    public string DisplayName { get; set; } = displayName;
    
    /// <summary>
    /// Gets or sets the internal programmatic name of the panel.
    /// </summary>
    public string InternalName { get; set; } = internalName;

    /// <summary>
    /// Initializes a new instance with a display name and auto-generated internal name.
    /// </summary>
    /// <param name="displayName">The display name for the panel.</param>
    public RibbonPanelDefinition(string displayName) : this(displayName, CommandHelpers.CreateDefaultInternalName(displayName))
    {
    }
}