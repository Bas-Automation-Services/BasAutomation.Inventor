using System.Drawing;
using Inventor;

namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Base class for Inventor button commands with icon and display properties.
/// </summary>
public abstract class ButtonCommandBase : InventorCommandBase, IInventorButtonCommand
{
    /// <summary>
    /// Gets the icon to display on the button.
    /// </summary>
    public virtual Icon Icon { get; protected set; }
    
    /// <summary>
    /// Gets the display mode for the button.
    /// </summary>
    public virtual ButtonDisplayEnum ButtonDisplay => ButtonDisplayEnum.kDisplayTextInLearningMode;
}