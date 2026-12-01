using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using BasAutomation.Core;
using BasAutomation.Core.Settings;
using BasAutomation.UI.Controls;

namespace BasAutomation.UI.Shell;

/// <summary>
/// Shared base window for add-in shells. Provides a two-row layout with a
/// <see cref="Frame"/> on top for page navigation and a <see cref="ShellFooter"/>
/// at the bottom. Content is built programmatically so derived <c>Window</c>
/// XAML files can use this type as their root element (WPF does not allow a
/// XAML-defined window to be the root of another XAML window).
///
/// The window's <see cref="FrameworkElement.DataContext"/> is expected to be a
/// <see cref="ShellViewModelBase"/>; its <c>LoadedCommand</c> and
/// <c>UnloadedCommand</c> are invoked on the corresponding window events.
/// </summary>
public class ShellWindowBase : Window
{
    /// <summary>
    /// The <see cref="Frame"/> that hosts page navigation. Pass this to
    /// <c>INavigationService.Initialize</c> from the derived window's constructor.
    /// </summary>
    public Frame ShellFrame { get; }

    /// <summary>
    /// Default window title applied to <see cref="Window.Title"/> if the
    /// derived XAML/code doesn't set one. Override to provide the product name.
    /// </summary>
    protected virtual string DefaultShellTitle => "BasAutomation";

    /// <summary>
    /// Pack URI of the addin's window icon (.ico under the addin's UI assembly).
    /// Return <c>null</c> to skip setting <see cref="Window.Icon"/>. Override
    /// to point at e.g.
    /// <c>pack://application:,,,/MyAddin.UI;component/Assets/app-icon.ico</c>.
    /// </summary>
    protected virtual Uri? DefaultIconUri => null;

    /// <summary>
    /// Default startup size for the shell window (width × height in DIPs).
    /// Override to change. Defaults to 1000 × 700.
    /// </summary>
    protected virtual Size DefaultShellSize => new(1000, 700);

    /// <summary>
    /// Default minimum size for the shell window. Override to change.
    /// Defaults to 800 × 500.
    /// </summary>
    protected virtual Size DefaultShellMinSize => new(800, 500);

    public ShellWindowBase()
    {
        WindowStyle = WindowStyle.SingleBorderWindow;
        Background = new SolidColorBrush(Color.FromRgb(0xF5, 0xF7, 0xFA));
        WindowStartupLocation = WindowStartupLocation.CenterScreen;

        // Sensible defaults — XAML-set values still win because XAML attributes
        // apply after the constructor returns. Addins that don't set these in
        // their derived XAML inherit the values from the virtual overrides.
        Title = DefaultShellTitle;
        Width = DefaultShellSize.Width;
        Height = DefaultShellSize.Height;
        MinWidth = DefaultShellMinSize.Width;
        MinHeight = DefaultShellMinSize.Height;
        if (DefaultIconUri is { } iconUri)
        {
            Icon = new BitmapImage(iconUri);
        }

        ShellFrame = new Frame
        {
            Focusable = false,
            NavigationUIVisibility = NavigationUIVisibility.Hidden
        };

        var footer = new ShellFooter();

        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        Grid.SetRow(ShellFrame, 0);
        Grid.SetRow(footer, 1);
        grid.Children.Add(ShellFrame);
        grid.Children.Add(footer);

        Content = grid;

        Loaded += OnShellWindowLoaded;
        Unloaded += OnShellWindowUnloaded;
        Closing += OnShellWindowClosing;
    }

    private bool _leaveConfirmed;

    /// <summary>
    /// Closing on a Settings page with unsaved edits (its view model is an
    /// <see cref="IUnsavedSettingsPage"/>) asks Save / Discard / Cancel first.
    /// </summary>
    private async void OnShellWindowClosing(object? sender, CancelEventArgs e)
    {
        if (_leaveConfirmed
            || (ShellFrame.Content as FrameworkElement)?.DataContext is not IUnsavedSettingsPage page
            || !page.HasUnsavedChanges())
        {
            return;
        }

        e.Cancel = true;
        if (await UnsavedChangesDialog.ConfirmLeaveAsync(page))
        {
            _leaveConfirmed = true;
            Close();
        }
    }

    private void OnShellWindowLoaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is ShellViewModelBase vm && vm.LoadedCommand.CanExecute(null))
        {
            vm.LoadedCommand.Execute(null);
        }

        OnShellLoaded();
    }

    private void OnShellWindowUnloaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is ShellViewModelBase vm && vm.UnloadedCommand.CanExecute(null))
        {
            vm.UnloadedCommand.Execute(null);
        }

        OnShellUnloaded();
    }

    /// <summary>Override to run app-specific initialisation after the shell loads.</summary>
    protected virtual void OnShellLoaded()
    {
    }

    /// <summary>Override to run app-specific teardown when the shell unloads.</summary>
    protected virtual void OnShellUnloaded()
    {
    }

    /// <summary>
    /// Wires up window-state persistence: restores the saved layout immediately
    /// (if any) and saves the current layout when the window closes. Defaults
    /// (size when no state has been saved yet) come from the derived window's
    /// XAML — this method only acts when <paramref name="load"/> returns a
    /// non-null state with positive dimensions.
    /// </summary>
    /// <param name="load">Returns the saved layout, or <c>null</c> for first run.</param>
    /// <param name="save">Persists the current layout. Called once on Closing.</param>
    protected void EnableWindowStatePersistence(
        Func<ShellWindowState?> load,
        Action<ShellWindowState> save)
    {
        var state = load();
        if (state != null && state.Width > 0 && state.Height > 0)
        {
            Left = state.Left;
            Top = state.Top;
            Width = state.Width;
            Height = state.Height;
            WindowState = state.IsMaximized ? System.Windows.WindowState.Maximized : System.Windows.WindowState.Normal;
        }

        Closing += (_, _) =>
        {
            var bounds = WindowState == System.Windows.WindowState.Maximized
                ? RestoreBounds
                : new Rect(Left, Top, Width, Height);

            save(new ShellWindowState
            {
                Left = bounds.Left,
                Top = bounds.Top,
                Width = bounds.Width,
                Height = bounds.Height,
                IsMaximized = WindowState == System.Windows.WindowState.Maximized,
            });
        };
    }
}
