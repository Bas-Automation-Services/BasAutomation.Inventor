using CommunityToolkit.Mvvm.ComponentModel;

namespace BasAutomation.UI;

/// <summary>
/// Base class for view models in the BasAutomation.UI framework.
/// </summary>
/// <remarks>
/// This class inherits from CommunityToolkit.Mvvm's ObservableObject, providing
/// automatic implementation of INotifyPropertyChanged and related functionality.
/// All view models in the application should inherit from this base class to ensure
/// consistent property change notification and MVVM pattern implementation.
/// 
/// The class leverages the MVVM Community Toolkit to provide:
/// - INotifyPropertyChanged implementation
/// - SetProperty helper methods
/// - Property change notification
/// - RelayCommand support through the toolkit
/// </remarks>
/// <example>
/// <code>
/// public class MyViewModel : ViewModelBase
/// {
///     private string _name;
///     
///     public string Name
///     {
///         get => _name;
///         set => SetProperty(ref _name, value);
///     }
/// }
/// </code>
/// </example>
public class ViewModelBase : ObservableObject
{
}
