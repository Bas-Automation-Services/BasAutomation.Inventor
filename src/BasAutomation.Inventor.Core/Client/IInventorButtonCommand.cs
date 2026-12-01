using System.Drawing;
using Inventor;

namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Defines a button command for use in Autodesk Inventor with icon and display properties.
/// </summary>
public interface IInventorButtonCommand : IInventorCommand
{
    /// <summary>
    /// Gets the display mode for the button.
    /// </summary>
    ButtonDisplayEnum ButtonDisplay { get; }
    
    /// <summary>
    /// Gets the icon to display on the button.
    /// </summary>
    Icon Icon { get; }
}