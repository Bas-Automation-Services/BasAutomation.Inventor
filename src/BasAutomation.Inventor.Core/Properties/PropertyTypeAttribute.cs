namespace BasAutomation.Inventor.Core.Properties;

/// <summary>
/// Specifies the value type of an Inventor property.
/// </summary>
[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
public class PropertyTypeAttribute(PropertyValueType type) : Attribute
{
    /// <summary>
    /// Gets the property value type.
    /// </summary>
    public PropertyValueType Type { get; } = type;
}