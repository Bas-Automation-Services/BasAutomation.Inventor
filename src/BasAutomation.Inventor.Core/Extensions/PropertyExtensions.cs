using BasAutomation.Core.Extensions;
using BasAutomation.Inventor.Core.Properties;
using Inventor;

namespace BasAutomation.Inventor.Core.Extensions;

/// <summary>
/// Provides extension methods for working with Inventor properties.
/// </summary>
public static class PropertyExtensions
{
    /// <summary>
    /// Gets a property set by its enumerated name.
    /// </summary>
    /// <param name="doc">The document.</param>
    /// <param name="name">The property set name.</param>
    /// <returns>The property set, or null if not found.</returns>
    public static PropertySet? GetPropertySet(this Document doc, InventorPropertySetName name)
    {
        return doc.GetPropertySet(name.GetDescription());
    }

    /// <summary>
    /// Gets a property set by its string name, creating it if it doesn't exist.
    /// </summary>
    /// <param name="doc">The document.</param>
    /// <param name="name">The property set name.</param>
    /// <returns>The property set.</returns>
    public static PropertySet? GetPropertySet(this Document doc, string name)
    {
        try
        {
            return doc?.PropertySets[name];
        }
        catch (Exception ex)
        {
            var propSet = doc.PropertySets.Add(name);
            return propSet;
        }
    }

    /// <summary>
    /// Gets a property set from an apprentice server document.
    /// </summary>
    /// <param name="doc">The apprentice server document.</param>
    /// <param name="name">The property set name.</param>
    /// <returns>The property set, or null if not found.</returns>
    public static PropertySet? GetPropertySet(this ApprenticeServerDocument doc, InventorPropertySetName name)
    {
        return doc?.PropertySets[name.GetDescription()];
    }

    /// <summary>
    /// Retrieves a custom Inventor iProperty, or creates a new text property with the given name and value.
    /// If no value is specified, creates a text property with an empty string as value.
    /// </summary>
    /// <param name="doc">The document.</param>
    /// <param name="propName">The property name.</param>
    /// <param name="value">The property value. If null, an empty string is used.</param>
    /// <returns>The property.</returns>
    public static Property GetOrCreateCustomProperty(this Document doc, string propName, object? value = null)
    {
        var propSet = doc.GetPropertySet(InventorPropertySetName.Custom);
        try
        {
            return propSet![propName];
        }
        catch (Exception)
        {
            var propValue = value ?? string.Empty;

            return propSet!.Add(propValue, propName);
        }
    }

    /// <summary>
    /// Creates or updates a custom property with the specified value.
    /// </summary>
    /// <param name="doc">The document.</param>
    /// <param name="propName">The property name.</param>
    /// <param name="value">The property value.</param>
    public static void CreateAndSetCustomProperty(this Document doc, string propName, object value)
    {
        var propSet = doc.GetPropertySet(InventorPropertySetName.Custom);
        try
        {
            propSet![propName].Value = value;
        }
        catch (Exception)
        {
            propSet!.Add(value, propName);
        }
    }

    /// <summary>
    /// Retrieves a custom Inventor iProperty, or returns null if not found.
    /// </summary>
    /// <param name="doc">The document.</param>
    /// <param name="propName">The property name.</param>
    /// <returns>The property, or null if not found.</returns>
    public static Property? GetCustomProperty(this Document doc, string propName)
    {
        var propSet = doc.GetPropertySet(InventorPropertySetName.Custom);
        try
        {
            return propSet![propName];
        }
        catch (Exception)
        {
            return null;
        }
    }

    /// <summary>
    /// Gets the value of a custom property.
    /// </summary>
    /// <param name="doc">The document.</param>
    /// <param name="propName">The property name.</param>
    /// <returns>The property value, or null if not found.</returns>
    public static object? GetCustomPropertyValue(this Document doc, string propName)
    {
        return doc.GetCustomProperty(propName)?.Value;
    }

    /// <summary>
    /// Gets the string value of a custom property.
    /// </summary>
    /// <param name="doc">The document.</param>
    /// <param name="propName">The property name.</param>
    /// <returns>The property value as a string, or an empty string if not found.</returns>
    public static string GetCustomPropertyStringValue(this Document doc, string propName)
    {
        var prop = doc.GetCustomProperty(propName);
        if (prop == null)
        {
            return string.Empty;
        }

        return prop.Value.ToString()!;
    }

    /// <summary>
    /// Returns an iProperty from the specified property set.
    /// </summary>
    /// <param name="doc">The document.</param>
    /// <param name="propSetName">The property set name.</param>
    /// <param name="propName">The property name.</param>
    /// <returns>The property.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the property set is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the property is not found in the set.</exception>
    public static Property GetProperty(this Document doc, InventorPropertySetName propSetName, 
        InventorPropertyName propName)
    {
        var propSet = doc.GetPropertySet(propSetName);

        // Property set should never be null, since we are using an enum.
        // Check for null to remove the compiler warning.
        if (propSet == null)
        {
            throw new ArgumentNullException(nameof(propSet));
        }

        try
        {
            return propSet[propName.GetDescription()];
        }
        catch (Exception)
        {
            throw new ArgumentOutOfRangeException(nameof(propName), $"{propSetName.GetDescription()} does not contain {propName.GetDescription()}");
        }
    }

    /// <summary>
    /// Returns an iProperty, automatically determining the property set.
    /// </summary>
    /// <param name="doc">The document.</param>
    /// <param name="propName">The property name.</param>
    /// <returns>The property.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the property set is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the property is not found.</exception>
    public static Property GetProperty(this Document doc,
        InventorPropertyName propName)
    {
        var propSetName = InventorProperties.PropertyNameToSetMapping[propName];
        var propSet = doc.GetPropertySet(propSetName);

        // Property set should never be null, since we are using an enum.
        // Check for null to remove the compiler warning.
        if (propSet == null)
        {
            throw new ArgumentNullException(nameof(propSet));
        }

        try
        {
            return propSet[propName.GetDescription()];
        }
        catch (Exception)
        {
            throw new ArgumentOutOfRangeException(nameof(propName), 
                $"{propSetName.GetDescription()} does not contain {propName.GetDescription()}");
        }
    }

    /// <summary>
    /// Sets the value of an iProperty.
    /// </summary>
    /// <param name="doc">The document.</param>
    /// <param name="propName">The property name.</param>
    /// <param name="value">The value to set.</param>
    public static void SetProperty(this Document doc, InventorPropertyName propName, object value)
    {
        try
        {
            var prop = doc.GetProperty(propName);
            prop.Value = value;
        }
        catch (Exception ex)
        {
            // ignored
        }
    }

    /// <summary>
    /// Gets the value of an iProperty.
    /// </summary>
    /// <param name="doc">The document.</param>
    /// <param name="propName">The property name.</param>
    /// <returns>The property value.</returns>
    public static object GetPropertyValue(this Document doc, InventorPropertyName propName)
    {
        return doc.GetProperty(propName).Value;
    }

    /// <summary>
    /// Gets a property from an apprentice server document.
    /// </summary>
    /// <param name="doc">The apprentice server document.</param>
    /// <param name="propSetName">The property set name.</param>
    /// <param name="propName">The property name.</param>
    /// <returns>The property.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the property set is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the property is not found.</exception>
    public static Property GetProperty(this ApprenticeServerDocument doc, InventorPropertySetName propSetName,
        InventorPropertyName propName)
    {
        var propSet = doc.GetPropertySet(propSetName);

        // Property set should never be null, since we are using an enum.
        // Check for null to remove the compiler warning.
        if (propSet == null)
        {
            throw new ArgumentNullException(nameof(propSet));
        }

        try
        {
            return propSet[propName.GetDescription()];
        }
        catch (Exception)
        {
            throw new ArgumentOutOfRangeException(nameof(propName), $"{propSetName.GetDescription()} does not contain {propName.GetDescription()}");
        }
    }

    /// <summary>
    /// Gets a property from an assembly document.
    /// </summary>
    /// <param name="doc">The assembly document.</param>
    /// <param name="propSetName">The property set name.</param>
    /// <param name="propName">The property name.</param>
    /// <returns>The property.</returns>
    public static Property GetProperty(this AssemblyDocument doc, InventorPropertySetName propSetName, InventorPropertyName propName)
    {
        return ((Document)doc).GetProperty(propSetName, propName);
    }

    /// <summary>
    /// Gets a property from a part document.
    /// </summary>
    /// <param name="doc">The part document.</param>
    /// <param name="propSetName">The property set name.</param>
    /// <param name="propName">The property name.</param>
    /// <returns>The property.</returns>
    public static Property GetProperty(this PartDocument doc, InventorPropertySetName propSetName, InventorPropertyName propName)
    {
        return ((Document)doc).GetProperty(propSetName, propName);
    }

    /// <summary>
    /// Gets a design property from a part document.
    /// </summary>
    /// <param name="doc">The part document.</param>
    /// <param name="propName">The property name.</param>
    /// <returns>The property.</returns>
    public static Property GetDesignProperty(this PartDocument doc, InventorPropertyName propName)
    {
        return ((Document)doc).GetProperty(InventorPropertySetName.Design, propName);
    }
}