namespace BasAutomation.UI.Shell;

/// <summary>
/// Default <see cref="IShellStatusService"/> that forwards updates to a
/// <see cref="ShellViewModelBase"/> registered at shell construction time.
/// </summary>
public sealed class ShellStatusService : IShellStatusService
{
    private ShellViewModelBase? shell;

    public void RegisterShell(ShellViewModelBase shellViewModel)
    {
        shell = shellViewModel;
    }

    public void UnregisterShell(ShellViewModelBase shellViewModel)
    {
        if (ReferenceEquals(shell, shellViewModel))
        {
            shell = null;
        }
    }

    public void SetStatus(string text)
    {
        if (shell is null) return;
        shell.StatusText = text;
    }

    public void SetProgress(double value, double maximum, string? text = null)
    {
        if (shell is null) return;
        shell.ProgressMaximum = Math.Max(1, maximum);
        shell.ProgressValue = Math.Clamp(value, 0, shell.ProgressMaximum);
        shell.ProgressText = text;
        shell.IsProgressIndeterminate = false;
        shell.IsProgressVisible = true;
    }

    public void SetIndeterminate(bool on, string? text = null)
    {
        if (shell is null) return;
        shell.IsProgressIndeterminate = on;
        shell.IsProgressVisible = on;
        shell.ProgressText = text;
    }

    public void Clear()
    {
        if (shell is null) return;
        shell.IsProgressVisible = false;
        shell.IsProgressIndeterminate = false;
        shell.ProgressValue = 0;
        shell.ProgressMaximum = 1;
        shell.ProgressText = null;
    }
}
