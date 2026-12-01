using Inventor;

namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Base class for regular Inventor commands. 
/// </summary>
public abstract class InventorCommandBase : CommandBase, IInventorCommand
{
    /// <summary>
    /// Gets the Inventor application instance.
    /// </summary>
    protected Application app => InventorClient.Application;

    /// <summary>
    /// Gets the user-friendly display name of the command.
    /// </summary>
    public abstract string DisplayName { get; }
    
    /// <summary>
    /// Internal programmatic name. Defaults to the command type's full name
    /// — stable across launches (so Inventor's ribbon-customisation
    /// persistence works) and unique per command class (no collisions when
    /// two commands share a DisplayName). Override only when you need a
    /// specific external ID (e.g., for backward-compat with an existing
    /// installed ribbon entry).
    /// </summary>
    public virtual string InternalName => CommandHelpers.CreateDefaultInternalName(GetType().FullName ?? DisplayName);
    
    /// <summary>
    /// Gets the description of the command.
    /// </summary>
    public virtual string Description => DisplayName;
    
    /// <summary>
    /// Gets the tooltip text for the command.
    /// </summary>
    public virtual string ToolTip => DisplayName;
    
    /// <summary>
    /// Gets the classification type of the command in Inventor.
    /// </summary>
    public virtual CommandTypesEnum Classification => CommandTypesEnum.kNonShapeEditCmdType;

    protected InventorCommandBase()
    {

    }
}
