namespace BasAutomation.UI.Contracts;

/// <summary>
/// Defines methods for view models or pages that need to be notified of navigation events.
/// </summary>
/// <remarks>
/// Implement this interface in view models or page classes that need to perform
/// initialization or cleanup when navigating to or from a page. This is commonly
/// used in MVVM navigation scenarios to pass parameters and manage page lifecycle.
/// </remarks>
/// <example>
/// <code>
/// public class MyViewModel : ViewModelBase, INavigationAware
/// {
///     public void OnNavigatedTo(object parameter)
///     {
///         // Initialize with parameter data
///         var id = parameter as int?;
///         LoadData(id);
///     }
///     
///     public void OnNavigatedFrom()
///     {
///         // Clean up resources
///         SaveState();
///     }
/// }
/// </code>
/// </example>
public interface INavigationAware
{
    /// <summary>
    /// Called when navigation to this page/view model occurs.
    /// </summary>
    /// <param name="parameter">The navigation parameter passed from the source page/view model.</param>
    /// <remarks>
    /// Use this method to initialize the view model with data passed during navigation.
    /// The parameter can be any object type and should be cast to the expected type.
    /// </remarks>
    void OnNavigatedTo(object parameter);

    /// <summary>
    /// Called when navigating away from this page/view model.
    /// </summary>
    /// <remarks>
    /// Use this method to perform cleanup operations, save state, or release resources
    /// before the page/view model is no longer active.
    /// </remarks>
    void OnNavigatedFrom();
}
