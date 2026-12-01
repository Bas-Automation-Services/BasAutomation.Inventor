namespace BasAutomation.Inventor.Core.Properties;

/// <summary>
/// Specifies the type of an Inventor property.
/// </summary>
public enum PropertyType
{
    /// <summary>
    /// Numeric property type.
    /// </summary>
    Number,
    
    /// <summary>
    /// Date property type.
    /// </summary>
    Date,
    
    /// <summary>
    /// Boolean (Yes/No) property type.
    /// </summary>
    YesOrNo,
    
    /// <summary>
    /// Mass property type.
    /// </summary>
    Mass,
    
    /// <summary>
    /// Text property type.
    /// </summary>
    Text,
    
    /// <summary>
    /// Text with dropdown selection property type.
    /// </summary>
    TextDropdown
}
