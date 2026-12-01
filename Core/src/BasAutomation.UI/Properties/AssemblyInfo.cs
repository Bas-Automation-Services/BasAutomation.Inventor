using System.Windows.Markup;

// Stable XAML URI for the BasAutomation.UI library so consumers can reference
// its types without hard-coding the assembly name. Each addin renames the
// shared assembly to <Addin>.Shared.UI (see Directory.Build.props), which
// breaks plain `assembly=BasAutomation.UI` clauses in cross-library XAML. The
// URI form resolves through the embedded XmlnsDefinition regardless of the
// renamed assembly name.
[assembly: XmlnsDefinition("http://schemas.basautomation.com/wpf/ui", "BasAutomation.UI.Controls")]
[assembly: XmlnsDefinition("http://schemas.basautomation.com/wpf/ui", "BasAutomation.UI.Converters")]
[assembly: XmlnsDefinition("http://schemas.basautomation.com/wpf/ui", "BasAutomation.UI.Models")]
