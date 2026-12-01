using System.Reflection;
using BasAutomation.Core.Extensions;

namespace BasAutomation.Inventor.Core.Properties;

/// <summary>
/// Lookups over the standard Inventor properties. Everything here is derived from
/// <see cref="InventorPropertyName"/>: each member carries its set (<see cref="PropertySetAttribute"/>),
/// its value type (<see cref="PropertyTypeAttribute"/>) and its display name.
/// </summary>
public static class InventorProperties
{
    /// <summary>
    /// Every standard property, in enum order.
    /// </summary>
    public static readonly List<InventorPropertyName> All = Enum.GetValues<InventorPropertyName>().ToList();

    /// <summary>
    /// Maps each standard property to the property set it lives in.
    /// </summary>
    public static readonly Dictionary<InventorPropertyName, InventorPropertySetName> PropertyNameToSetMapping =
        All.ToDictionary(name => name, name => Field(name).GetCustomAttribute<PropertySetAttribute>()!.Set);

    /// <summary>
    /// The standard properties per property set, in the order Design, Summary, Document Summary,
    /// Custom (which has no standard properties). Within a set, in enum order.
    /// </summary>
    public static readonly Dictionary<InventorPropertySetName, List<InventorPropertyName>> PropertySets =
        new[]
        {
            InventorPropertySetName.Design, InventorPropertySetName.Summary,
            InventorPropertySetName.DocumentSummary, InventorPropertySetName.Custom
        }.ToDictionary(set => set, set => All.Where(name => PropertyNameToSetMapping[name] == set).ToList());

    /// <summary>
    /// Finds a standard property by its display name, such as "Part Number".
    /// </summary>
    /// <returns>The property, or null when no standard property has that name.</returns>
    public static InventorPropertyName? FindProperty(string property, bool caseSensitive = false)
    {
        var comparison = caseSensitive ? StringComparison.CurrentCulture : StringComparison.CurrentCultureIgnoreCase;

        return All
            .Where(name => name.GetDescription().Equals(property, comparison))
            .Select(name => (InventorPropertyName?)name)
            .FirstOrDefault();
    }

    /// <summary>
    /// The value type of a standard property.
    /// </summary>
    public static PropertyValueType GetPropertyType(InventorPropertyName? property)
    {
        if (property is not { } name)
            throw new ArgumentNullException(nameof(property));

        return Field(name).GetCustomAttribute<PropertyTypeAttribute>()?.Type
            ?? throw new NotSupportedException($"The property '{name.GetDescription()}' has no type attribute.");
    }

    private static FieldInfo Field(InventorPropertyName name) => typeof(InventorPropertyName).GetField(name.ToString())!;
}
