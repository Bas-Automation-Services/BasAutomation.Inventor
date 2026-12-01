using System.Windows;

// Lets WPF auto-discover Themes/Generic.xaml for the templated controls defined in
// this assembly (Filtering.TypeFilterToggle / TypeFilterToggleBar / TypeFilterRadioOption).
// Without this attribute, DefaultStyleKey lookup resolves the generic-dictionary
// location to None and those controls render unstyled.
[assembly: ThemeInfo(ResourceDictionaryLocation.None, ResourceDictionaryLocation.SourceAssembly)]
