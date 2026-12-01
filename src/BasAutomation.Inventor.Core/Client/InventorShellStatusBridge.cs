using System.Windows;
using BasAutomation.UI.Shell;
using ProgressBar = Inventor.ProgressBar;

namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// <see cref="IShellStatusService"/> decorator that also drives Inventor's
/// native status-bar progress bar. Each call forwards to the inner service
/// (which updates the WPF <c>ShellFooter</c>) and is then mirrored to
/// Inventor's progress bar so the user sees progress in both places.
///
/// COM calls are marshalled onto the WPF dispatcher because exports run
/// on background threads.
/// </summary>
public sealed class InventorShellStatusBridge : IShellStatusService, IDisposable
{
    private readonly IShellStatusService inner;

    private ProgressBar? bar;
    private int currentMaxSteps;
    private int currentValue;
    private bool ownsSilentOperation;

    public InventorShellStatusBridge(IShellStatusService inner)
    {
        this.inner = inner ?? throw new ArgumentNullException(nameof(inner));
    }

    public void RegisterShell(ShellViewModelBase shellViewModel) => inner.RegisterShell(shellViewModel);

    public void UnregisterShell(ShellViewModelBase shellViewModel) => inner.UnregisterShell(shellViewModel);

    public void SetStatus(string text)
    {
        inner.SetStatus(text);
        Invoke(() =>
        {
            if (bar is not null) bar.Message = text;
            else if (InventorClient.Application is not null)
                InventorClient.Application.StatusBarText = text;
        });
    }

    public void SetProgress(double value, double maximum, string? text = null)
    {
        inner.SetProgress(value, maximum, text);

        var maxSteps = (int)Math.Max(1, Math.Round(maximum));
        var clamped = (int)Math.Round(Math.Clamp(value, 0, maxSteps));

        Invoke(() =>
        {
            EnsureBar(maxSteps, text);
            if (bar is null) return;
            StepBarTo(clamped);
            if (text is not null) bar.Message = text;
        });
    }

    public void SetIndeterminate(bool on, string? text = null)
    {
        inner.SetIndeterminate(on, text);

        Invoke(() =>
        {
            if (on)
            {
                EnsureBar(maxSteps: 1, text);
                if (bar is not null && text is not null) bar.Message = text;
            }
            else
            {
                CloseBar();
            }
        });
    }

    public void Clear()
    {
        inner.Clear();
        Invoke(CloseBar);
    }

    public void Dispose() => Invoke(CloseBar);

    private void EnsureBar(int maxSteps, string? title)
    {
        var app = InventorClient.Application;
        if (app is null) return;

        if (bar is not null && maxSteps == currentMaxSteps) return;

        CloseBar();

        try
        {
            bar = app.CreateProgressBar(true, maxSteps, title ?? string.Empty);
            currentMaxSteps = maxSteps;
            currentValue = 0;
            if (!ownsSilentOperation)
            {
                app.SilentOperation = true;
                ownsSilentOperation = true;
            }
        }
        catch
        {
            bar = null;
        }
    }

    // Inventor's ProgressBar exposes only UpdateProgress() (increment by 1),
    // not a direct Value setter. Step forward from the tracked currentValue.
    // Backward jumps are uncommon for exports; if max changes, EnsureBar
    // recreates the bar from zero.
    private void StepBarTo(int target)
    {
        if (bar is null) return;
        if (target <= currentValue) return;
        var delta = Math.Min(target, currentMaxSteps) - currentValue;
        try
        {
            for (var i = 0; i < delta; i++) bar.UpdateProgress();
            currentValue += delta;
        }
        catch { /* ignore */ }
    }

    private void CloseBar()
    {
        if (bar is not null)
        {
            try { bar.Close(); } catch { /* ignore */ }
            bar = null;
            currentMaxSteps = 0;
            currentValue = 0;
        }

        if (ownsSilentOperation && InventorClient.Application is not null)
        {
            try { InventorClient.Application.SilentOperation = false; } catch { /* ignore */ }
            ownsSilentOperation = false;
        }
    }

    private static void Invoke(Action action)
    {
        var dispatcher = Application.Current?.Dispatcher;
        if (dispatcher is null || dispatcher.CheckAccess())
        {
            try { action(); }
            catch { /* shell footer still works even if COM throws */ }
        }
        else
        {
            try { dispatcher.Invoke(action); }
            catch { /* shell footer still works even if COM throws */ }
        }
    }
}
