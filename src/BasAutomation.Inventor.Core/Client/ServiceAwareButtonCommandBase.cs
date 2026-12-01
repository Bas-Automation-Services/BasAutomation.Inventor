using System.Drawing;
using Inventor;

namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Base class for button commands that need access to dependency injection services.
/// This inherits from ButtonCommandBase but changes the inheritance chain to include ServiceAwareInventorCommandBase.
/// </summary>
public abstract class ServiceAwareButtonCommandBase : ServiceAwareInventorCommandBase, IInventorButtonCommand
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