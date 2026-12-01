using System.Reflection;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BasAutomation.UI.Shell;

/// <summary>
/// Base class for add-in shell view models. Provides the status/progress observable
/// properties expected by <see cref="ShellFooter"/> and a 3-second auto-clear timer
/// on <see cref="StatusText"/>.
/// </summary>
public abstract partial class ShellViewModelBase : ViewModelBase
{
    private const int StatusClearDelayMs = 3000;

    private CancellationTokenSource? statusClearCts;

    private string statusText = string.Empty;
    public string StatusText
    {
        get => statusText;
        set
        {
            if (SetProperty(ref statusText, value))
                OnStatusTextChanged(value);
        }
    }

    private bool isProgressVisible;
    public bool IsProgressVisible
    {
        get => isProgressVisible;
        set => SetProperty(ref isProgressVisible, value);
    }

    private bool isProgressIndeterminate;
    public bool IsProgressIndeterminate
    {
        get => isProgressIndeterminate;
        set => SetProperty(ref isProgressIndeterminate, value);
    }

    private double progressValue;
    public double ProgressValue
    {
        get => progressValue;
        set => SetProperty(ref progressValue, value);
    }

    private double progressMaximum = 1;
    public double ProgressMaximum
    {
        get => progressMaximum;
        set => SetProperty(ref progressMaximum, value);
    }

    private string? progressText;
    public string? ProgressText
    {
        get => progressText;
        set => SetProperty(ref progressText, value);
    }

    public string Version { get; }

    protected ShellViewModelBase()
    {
        // Display the informational (semantic) version — that's the one the
        // release/CI pipeline bumps via <Version>. AssemblyVersion is pinned
        // (e.g. 0.0.0.1) to avoid binding churn, so it must NOT be used here.
        // Read it from the concrete shell VM's own assembly (the addin's UI
        // assembly); GetEntryAssembly() is null/foreign when hosted in Inventor.
        var asm = GetType().Assembly;
        var info = asm.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        if (!string.IsNullOrEmpty(info))
        {
            // Strip any "+<build metadata>" (e.g. SourceLink git hash).
            var plus = info.IndexOf('+');
            Version = plus >= 0 ? info.Substring(0, plus) : info;
        }
        else
        {
            Version = asm.GetName().Version?.ToString() ?? string.Empty;
        }
    }

    private void OnStatusTextChanged(string value)
    {
        statusClearCts?.Cancel();
        statusClearCts = new CancellationTokenSource();

        if (string.IsNullOrEmpty(value))
        {
            return;
        }

        var token = statusClearCts.Token;
        _ = Task.Run(async () =>
        {
            try
            {
                await Task.Delay(StatusClearDelayMs, token).ConfigureAwait(false);
                if (!token.IsCancellationRequested)
                {
                    StatusText = string.Empty;
                }
            }
            catch (TaskCanceledException)
            {
            }
        });
    }

    [RelayCommand]
    protected virtual void Loaded()
    {
    }

    [RelayCommand]
    protected virtual void Unloaded()
    {
    }
}
