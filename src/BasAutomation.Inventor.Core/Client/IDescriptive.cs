namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Defines an object with descriptive text properties.
/// </summary>
public interface IDescriptive
{
    /// <summary>
    /// Gets the description of the object.
    /// </summary>
    string Description { get; }
    
    /// <summary>
    /// Gets the tooltip text for the object.
    /// </summary>
    string ToolTip { get; }
}