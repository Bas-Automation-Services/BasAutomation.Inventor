namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Defines a ribbon tab in the Inventor interface.
/// </summary>
public class RibbonTabDefinition(string displayName, string internalName) : IDisplayable
{
    /// <summary>
    /// Gets or sets the user-friendly display name of the tab.
    /// </summary>
    public string DisplayName { get; set; } = displayName;
    
    /// <summary>
    /// Gets or sets the internal programmatic name of the tab.
    /// </summary>
    public string InternalName { get; set; } = internalName;

    /// <summary>
    /// Initializes a new instance with a display name and auto-generated internal name.
    /// </summary>
    /// <param name="displayName">The display name for the tab.</param>
    public RibbonTabDefinition(string displayName) : this(displayName, $"{displayName}_{Guid.NewGuid():N}")
    {
    }
}