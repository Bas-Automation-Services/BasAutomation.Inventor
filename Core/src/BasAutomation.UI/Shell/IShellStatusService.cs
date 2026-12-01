namespace BasAutomation.UI.Shell;

/// <summary>
/// Lets page view models push status and progress updates into the add-in shell
/// without holding a reference to the shell view model directly.
/// </summary>
public interface IShellStatusService
{
    /// <summary>
    /// Makes <paramref name="shellViewModel"/> the shell that status and progress land
    /// on. Part of the contract on purpose: in the suite there is ONE status pipeline,
    /// forwarded to every module from the root container, so a module's shell must
    /// register through the interface it is handed — depending on the concrete
    /// <see cref="ShellStatusService"/> instead cannot be satisfied there, and DI then
    /// silently builds the shell view model with its design-time constructor.
    /// </summary>
    void RegisterShell(ShellViewModelBase shellViewModel);

    /// <summary>Detaches <paramref name="shellViewModel"/> if it is the registered shell.</summary>
    void UnregisterShell(ShellViewModelBase shellViewModel);

    void SetStatus(string text);
    void SetProgress(double value, double maximum, string? text = null);
    void SetIndeterminate(bool on, string? text = null);
    void Clear();
}
