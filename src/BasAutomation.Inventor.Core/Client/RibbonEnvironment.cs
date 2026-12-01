namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Specifies the Inventor environment where a ribbon element should appear.
/// </summary>
public enum RibbonEnvironment
{
    /// <summary>
    /// No document is open.
    /// </summary>
    ZeroDoc,
    
    /// <summary>
    /// Part document environment.
    /// </summary>
    Part,
    
    /// <summary>
    /// Assembly document environment.
    /// </summary>
    Assembly,
    
    /// <summary>
    /// Drawing document environment.
    /// </summary>
    Drawing
}