using System.ComponentModel;

namespace BasAutomation.Inventor.Core.Properties;

/// <summary>
/// Defines standard Inventor property names with their data types.
/// </summary>
public enum InventorPropertyName
{
    /// <summary>Document title.</summary>
    [PropertySet(InventorPropertySetName.Summary)][PropertyType(PropertyValueType.Text)][Description("Title")] Title,
    
    /// <summary>Document subject.</summary>
    [PropertySet(InventorPropertySetName.Summary)][PropertyType(PropertyValueType.Text)][Description("Subject")] Subject,
    
    /// <summary>Document author.</summary>
    [PropertySet(InventorPropertySetName.Summary)][PropertyType(PropertyValueType.Text)][Description("Author")] Author,
    
    /// <summary>Document keywords.</summary>
    [PropertySet(InventorPropertySetName.Summary)][PropertyType(PropertyValueType.Text)][Description("Keywords")] Keywords,
    
    /// <summary>Document comments.</summary>
    [PropertySet(InventorPropertySetName.Summary)][PropertyType(PropertyValueType.Text)][Description("Comments")] Comments,
    
    /// <summary>User who last saved the document.</summary>
    [PropertySet(InventorPropertySetName.Summary)][PropertyType(PropertyValueType.Text)][Description("Last Saved By")] LastSavedBy,
    
    /// <summary>Revision number.</summary>
    [PropertySet(InventorPropertySetName.Summary)][PropertyType(PropertyValueType.Text)][Description("Revision Number")] RevisionNumber,
    
    /// <summary>Document thumbnail.</summary>
    [PropertySet(InventorPropertySetName.Summary)][PropertyType(PropertyValueType.Text)][Description("Thumbnail")] Thumbnail,
    
    /// <summary>Document category.</summary>
    [PropertySet(InventorPropertySetName.DocumentSummary)][PropertyType(PropertyValueType.Text)][Description("Category")] Category,
    
    /// <summary>Project manager.</summary>
    [PropertySet(InventorPropertySetName.DocumentSummary)][PropertyType(PropertyValueType.Text)][Description("Manager")] Manager,
    
    /// <summary>Company name.</summary>
    [PropertySet(InventorPropertySetName.DocumentSummary)][PropertyType(PropertyValueType.Text)][Description("Company")] Company,
    
    /// <summary>Document creation time.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Date)][Description("Creation Time")] CreationTime,
    
    /// <summary>Part number.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Part Number")] PartNumber,
    
    /// <summary>Project name.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Project")] Project,
    
    /// <summary>Cost center.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Cost Center")] CostCenter,
    
    /// <summary>Name of person who checked the document.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Checked By")] CheckedBy,
    
    /// <summary>Date when document was checked.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Date)][Description("Date Checked")] DateChecked,
    
    /// <summary>Name of engineering approver.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Engr Approved By")] EngrApprovedBy,
    
    /// <summary>Date of engineering approval.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Date)][Description("Engr Date Approved")] EngrDateApproved,
    
    /// <summary>User-defined status.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("User Status")] UserStatus,
    
    /// <summary>Material name.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Material")] Material,
    
    /// <summary>Part property revision ID.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Part Property Revision Id")] PartPropertyRevisionId,
    
    /// <summary>Catalog web link.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Catalog Web Link")] CatalogWebLink,
    
    /// <summary>Part icon.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Part Icon")] PartIcon,
    
    /// <summary>Part description.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Description")] Description,
    
    /// <summary>Vendor name.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Vendor")] Vendor,
    
    /// <summary>Drawing document subtype.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("DrawingDocument SubType")] DocumentSubType,
    
    /// <summary>Drawing document subtype name.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("DrawingDocument SubType Name")] DocumentSubTypeName,
    
    /// <summary>Proxy refresh date.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Date)][Description("Proxy Refresh Date")] ProxyRefreshDate,
    
    /// <summary>Name of manufacturing approver.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Mfg Approved By")] MfgApprovedBy,
    
    /// <summary>Date of manufacturing approval.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Date)][Description("Mfg Date Approved")] MfgDateApproved,
    
    /// <summary>Part cost.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Number)][Description("Cost")] Cost,
    
    /// <summary>Standard specification.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Standard")] Standard,
    
    /// <summary>Design status.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Design Status")] DesignStatus,
    
    /// <summary>Designer name.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Designer")] Designer,
    
    /// <summary>Engineer name.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Engineer")] Engineer,
    
    /// <summary>Authority.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Authority")] Authority,
    
    /// <summary>Parameterized template.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Parameterized Template")] ParameterizedTemplate,
    
    /// <summary>Template row.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Template Row")] TemplateRow,
    
    /// <summary>External property revision ID.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("External Property Revision Id")] ExternalPropertyRevisionId,
    
    /// <summary>Standard revision.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Standard Revision")] StandardRevision,
    
    /// <summary>Manufacturer name.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Manufacturer")] Manufacturer,
    
    /// <summary>Standards organization.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Standards Organization")] StandardsOrganization,
    
    /// <summary>Language.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Language")] Language,
    
    /// <summary>Defer updates flag.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Boolean)][Description("Defer Updates")] DeferUpdates,
    
    /// <summary>Size designation.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Size Designation")] SizeDesignation,
    
    /// <summary>Categories.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Categories")] Categories,
    
    /// <summary>Stock number.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Stock Number")] StockNumber,
    
    /// <summary>Weld material.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Weld Material")] WeldMaterial,
    
    /// <summary>Part mass.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Number)][Description("Mass")] Mass,
    
    /// <summary>Part surface area.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Number)][Description("SurfaceArea")] SurfaceArea,
    
    /// <summary>Part volume.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Number)][Description("Volume")] Volume,
    
    /// <summary>Material density.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Number)][Description("Density")] Density,
    
    /// <summary>Valid mass properties flag.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Boolean)][Description("Valid MassProps")] ValidMassProps,
    
    /// <summary>Flat pattern width.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Number)][Description("Flat Pattern Width")] FlatPatternWidth,
    
    /// <summary>Flat pattern length.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Number)][Description("Flat Pattern Length")] FlatPatternLength,
    
    /// <summary>Flat pattern area.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Number)][Description("Flat Pattern Area")] FlatPatternArea,
    
    /// <summary>Sheet metal rule.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Sheet Metal Rule")] SheetMetalRule,
    
    /// <summary>Last updated with version.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Last Updated With")] LastUpdatedWith,
    
    /// <summary>Sheet metal width.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Number)][Description("Sheet Metal Width")] SheetMetalWidth,
    
    /// <summary>Sheet metal length.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Number)][Description("Sheet Metal Length")] SheetMetalLength,
    
    /// <summary>Sheet metal area.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Number)][Description("Sheet Metal Area")] SheetMetalArea,
    
    /// <summary>Material identifier.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Material Identifier")] MaterialIdentifier,
    
    /// <summary>Appearance name.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Text)][Description("Appearance")] Appearance,
    
    /// <summary>Flat pattern defer update flag.</summary>
    [PropertySet(InventorPropertySetName.Design)][PropertyType(PropertyValueType.Boolean)][Description("Flat Pattern Defer Update")] FlatPatternDeferUpdate,
}