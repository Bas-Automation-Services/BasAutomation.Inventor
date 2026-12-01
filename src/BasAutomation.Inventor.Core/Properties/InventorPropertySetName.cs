using System.ComponentModel;

namespace BasAutomation.Inventor.Core.Properties;

/// <summary>
/// Specifies the standard property set names in Autodesk Inventor.
/// Descriptions are used to fetch Inventor property sets. Do not change them.
/// </summary>
public enum InventorPropertySetName
{
    /// <summary>
    /// Design tracking properties.
    /// </summary>
    [Description("Design Tracking Properties")]
    Design,
    
    /// <summary>
    /// User-defined custom properties.
    /// </summary>
    [Description("Inventor User Defined Properties")]
    Custom,
    
    /// <summary>
    /// Summary information properties.
    /// </summary>
    [Description("Inventor Summary Information")]
    Summary,
    
    /// <summary>
    /// Document summary information properties.
    /// </summary>
    [Description("Inventor Document Summary Information")]
    DocumentSummary
}