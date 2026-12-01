namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Represents a command definition for placement in the Inventor ribbon interface.
/// </summary>
public abstract class CommandDefinition
{
    /// <summary>
    /// Gets the command to be executed.
    /// </summary>
    public abstract IInventorCommand Command { get; }
    
    /// <summary>
    /// Gets the list of ribbon locations where this command should appear.
    /// </summary>
    public List<RibbonLocation> RibbonLocations { get; } = new();
    
    /// <summary>
    /// Gets a value indicating whether text should be shown alongside the icon.
    /// </summary>
    public virtual bool ShowText => true;
    
    /// <summary>
    /// Gets a value indicating whether to use the large icon version.
    /// </summary>
    public virtual bool UseLargeIcon => true;
}