using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BasAutomation.UI.Services;

public class WindowServiceOptions
{
    public string StateDirectory { get; set; } = "";
    public bool EnableStatePersistence { get; set; } = true;
}

/// <summary>
/// Service for managing WPF windows with dependency injection and automatic cleanup.
/// </summary>
public interface IWindowService
{
    /// <summary>
    /// Shows a window of the specified type, creating it if it doesn't exist.
    /// </summary>
    /// <typeparam name="T">The type of window to show.</typeparam>
    /// <returns>The window instance.</returns>
    T ShowWindow<T>() where T : Window;

    /// <summary>
    /// Shows a window of the specified type with additional configuration.
    /// </summary>
    /// <typeparam name="T">The type of window to show.</typeparam>
    /// <param name="configure">Action to configure the window before showing.</param>
    /// <returns>The window instance.</returns>
    T ShowWindow<T>(Action<T> configure) where T : Window;

    /// <summary>
    /// Closes a window of the specified type if it exists.
    /// </summary>
    /// <typeparam name="T">The type of window to close.</typeparam>
    void CloseWindow<T>() where T : Window;

    /// <summary>
    /// Gets an existing window of the specified type if it's currently open.
    /// </summary>
    /// <typeparam name="T">The type of window to retrieve.</typeparam>
    /// <returns>The window instance if it exists and is alive; otherwise, null.</returns>
    T? GetWindow<T>() where T : Window;

    /// <summary>
    /// Closes all windows managed by this service.
    /// </summary>
    void CloseAllWindows();
}

/// <summary>
/// Implementation of <see cref="IWindowService"/> that manages window lifecycle, state persistence, and cleanup.
/// </summary>
/// <remarks>
/// This service creates transient windows - each call to ShowWindow creates a new instance with its own
/// service scope. Windows are tracked using weak references to prevent memory leaks. The service handles 
/// thread marshaling for UI operations and automatically saves/restores window state if configured. 
/// The service works well with WeakReferenceMessenger since both use weak references.
/// </remarks>
public class WindowService(
    IServiceProvider serviceProvider,
    ILogger<WindowService> logger,
    IFileService fileService,
    IOptions<WindowServiceOptions> options)
    : IWindowService
{
    private readonly WindowServiceOptions options = options.Value;
    private readonly List<WeakReference> allWindows = new();
    private readonly object @lock = new();

    /// <inheritdoc/>
    public T ShowWindow<T>() where T : Window => ShowWindow<T>(null);

    /// <inheritdoc/>
    public T ShowWindow<T>(Action<T>? configure) where T : Window
    {
        lock (@lock)
        {
            // Always create a new instance with its own scope
            var scope = serviceProvider.CreateScope();
            var window = ActivatorUtilities.CreateInstance<T>(scope.ServiceProvider);

            // Track with weak reference
            allWindows.Add(new WeakReference(window));

            // Set up event handlers
            SetupWindowEventHandlers<T>(window, scope);

            // Configure the window if needed
            configure?.Invoke(window);

            // Restore window state if enabled
            if (options.EnableStatePersistence)
            {
                RestoreWindowState(window);
            }

            // Show the window on UI thread
            if (window.Dispatcher.CheckAccess())
            {
                window.Show();
            }
            else
            {
                window.Dispatcher.Invoke(() => window.Show());
            }

            logger.LogDebug("Created new transient window of type {WindowType}", typeof(T).Name);
            return window;
        }
    }

    /// <inheritdoc/>
    public void CloseWindow<T>() where T : Window
    {
        lock (@lock)
        {
            var windowsToClose = new List<Window>();

            foreach (var weakRef in allWindows.ToList())
            {
                if (weakRef.IsAlive && weakRef.Target is T window)
                {
                    windowsToClose.Add(window);
                }
            }

            foreach (var window in windowsToClose)
            {
                if (window.Dispatcher.CheckAccess())
                {
                    window.Close();
                }
                else
                {
                    window.Dispatcher.Invoke(() => window.Close());
                }
            }
        }
    }

    /// <inheritdoc/>
    public T? GetWindow<T>() where T : Window
    {
        lock (@lock)
        {
            foreach (var weakRef in allWindows)
            {
                if (weakRef.IsAlive && weakRef.Target is T window && window.IsLoaded)
                {
                    return window;
                }
            }
            return null;
        }
    }

    /// <inheritdoc/>
    public void CloseAllWindows()
    {
        lock (@lock)
        {
            var windowsToClose = new List<Window>();

            foreach (var weakRef in allWindows)
            {
                if (weakRef.IsAlive && weakRef.Target is Window window)
                {
                    windowsToClose.Add(window);
                }
            }

            allWindows.Clear();

            foreach (var window in windowsToClose)
            {
                try
                {
                    if (window.Dispatcher.CheckAccess())
                    {
                        window.Close();
                    }
                    else
                    {
                        window.Dispatcher.Invoke(() => window.Close());
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error closing window {WindowType}", window.GetType().Name);
                }
            }
        }
    }

    private void SetupWindowEventHandlers<T>(Window window, IServiceScope scope) where T : Window
    {
        // Handle state saving on close
        if (options.EnableStatePersistence)
        {
            window.Closing += (s, e) =>
            {
                SaveWindowState(window);
            };
        }

        // Handle scope disposal and cleanup on close
        window.Closed += (s, e) =>
        {
            scope.Dispose();
            lock (@lock)
            {
                allWindows.RemoveAll(wr => !wr.IsAlive);
                logger.LogDebug("Window {WindowType} closed and scope disposed", typeof(T).Name);
            }
        };
    }

    private void SaveWindowState(Window window)
    {
        try
        {
            var state = WindowState.FromWindow(window);
            var fileName = GetStateFileName(window.GetType());
            fileService.Save(options.StateDirectory, fileName, state);

            logger.LogDebug("Saved window state for {WindowType}", window.GetType().Name);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to save window state for {WindowType}", window.GetType().Name);
        }
    }

    private void RestoreWindowState(Window window)
    {
        try
        {
            var fileName = GetStateFileName(window.GetType());
            var state = fileService.Read<WindowState>(options.StateDirectory, fileName);

            if (state != null)
            {
                state.ApplyTo(window);
                logger.LogDebug("Restored window state for {WindowType}", window.GetType().Name);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to restore window state for {WindowType}", window.GetType().Name);
        }
    }

    private string GetStateFileName(Type windowType)
    {
        return $"{windowType.Name}_state.json";
    }
}

/// <summary>
/// Represents the persisted state of a window (position, size, and window state).
/// </summary>
public class WindowState
{
    /// <summary>
    /// Window left position in screen coordinates.
    /// </summary>
    public double Left { get; init; }

    /// <summary>
    /// Window top position in screen coordinates.
    /// </summary>
    public double Top { get; init; }

    /// <summary>
    /// Window width.
    /// </summary>
    public double Width { get; init; }

    /// <summary>
    /// Window height.
    /// </summary>
    public double Height { get; init; }

    /// <summary>
    /// Window state (Normal, Minimized, Maximized).
    /// </summary>
    public System.Windows.WindowState State { get; init; }

    /// <summary>
    /// Creates a WindowState from a WPF Window.
    /// </summary>
    public static WindowState FromWindow(Window window)
    {
        return new WindowState
        {
            Left = window.Left,
            Top = window.Top,
            Width = window.Width,
            Height = window.Height,
            State = window.WindowState
        };
    }

    /// <summary>
    /// Applies this state to a WPF Window, with screen bounds validation.
    /// If the window would be off-screen, it resets to default centered position.
    /// </summary>
    public void ApplyTo(Window window)
    {
        // Get virtual screen bounds (all monitors combined)
        var virtualLeft = SystemParameters.VirtualScreenLeft;
        var virtualTop = SystemParameters.VirtualScreenTop;
        var virtualWidth = SystemParameters.VirtualScreenWidth;
        var virtualHeight = SystemParameters.VirtualScreenHeight;

        // Check if at least part of the window would be visible on screen
        // We require at least 100px of the window to be visible
        const double minVisiblePortion = 100;

        var isLeftValid = Left + Width > virtualLeft + minVisiblePortion &&
                          Left < virtualLeft + virtualWidth - minVisiblePortion;
        var isTopValid = Top + Height > virtualTop + minVisiblePortion &&
                         Top < virtualTop + virtualHeight - minVisiblePortion;
        var isWidthValid = Width >= 200 && Width <= virtualWidth;
        var isHeightValid = Height >= 200 && Height <= virtualHeight;

        if (isLeftValid && isTopValid && isWidthValid && isHeightValid)
        {
            window.Left = Left;
            window.Top = Top;
            window.Width = Width;
            window.Height = Height;
            window.WindowState = State;
        }
        else
        {
            // Reset to default: center on primary screen with reasonable size
            window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            window.WindowState = System.Windows.WindowState.Normal;
        }
    }

    /// <summary>
    /// Checks if the stored position and size are valid for current screen configuration.
    /// </summary>
    public bool IsValidForCurrentScreens()
    {
        var virtualLeft = SystemParameters.VirtualScreenLeft;
        var virtualTop = SystemParameters.VirtualScreenTop;
        var virtualWidth = SystemParameters.VirtualScreenWidth;
        var virtualHeight = SystemParameters.VirtualScreenHeight;

        const double minVisiblePortion = 100;

        return Left + Width > virtualLeft + minVisiblePortion &&
               Left < virtualLeft + virtualWidth - minVisiblePortion &&
               Top + Height > virtualTop + minVisiblePortion &&
               Top < virtualTop + virtualHeight - minVisiblePortion &&
               Width >= 200 && Width <= virtualWidth &&
               Height >= 200 && Height <= virtualHeight;
    }
}