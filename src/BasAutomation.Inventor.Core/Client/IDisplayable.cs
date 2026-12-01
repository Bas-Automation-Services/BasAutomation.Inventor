namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Defines an object with display name properties.
/// </summary>
public interface IDisplayable
{
    /// <summary>
    /// Gets the user-friendly display name.
    /// </summary>
    string DisplayName { get; }
    
    /// <summary>
    /// Gets the internal programmatic name.
    /// </summary>
    string InternalName { get; }
}