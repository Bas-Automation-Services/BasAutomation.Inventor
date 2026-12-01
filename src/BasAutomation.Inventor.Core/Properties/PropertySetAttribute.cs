namespace BasAutomation.Inventor.Core.Properties;

/// <summary>
/// The Inventor property set a standard property lives in.
/// </summary>
[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
public class PropertySetAttribute(InventorPropertySetName set) : Attribute
{
    /// <summary>
    /// Gets the property set.
    /// </summary>
    public InventorPropertySetName Set { get; } = set;
}
