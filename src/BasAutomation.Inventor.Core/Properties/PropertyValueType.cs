namespace BasAutomation.Inventor.Core.Properties;

/// <summary>
/// Specifies the data type of a property value.
/// </summary>
public enum PropertyValueType
{
    /// <summary>
    /// Text or string value.
    /// </summary>
    Text,
    
    /// <summary>
    /// Numeric value.
    /// </summary>
    Number,
    
    /// <summary>
    /// Date and time value.
    /// </summary>
    Date,
    
    /// <summary>
    /// Boolean (true/false) value.
    /// </summary>
    Boolean,
}