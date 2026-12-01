using System.Windows;
using System.Windows.Interop;
using BasAutomation.Logging;
using Inventor;

namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Helper class for integrating WPF windows with Inventor's dockable window system.
/// Provides common Win32 interop and window setup functionality.
/// </summary>
public class InventorWindowIntegrationHelper : LoggableBase
{
    // Win32 constants for keyboard message handling
    private const uint DLGC_WANTARROWS = 0x0001;
    private const uint DLGC_WANTTAB = 0x0002;
    private const uint DLGC_WANTALLKEYS = 0x0004;
    private const uint DLGC_HASSETSEL = 0x0008;
    private const uint DLGC_WANTCHARS = 0x0080;
    private const uint WM_GETDLGCODE = 0x0087;

    /// <summary>
    /// Window procedure hook for handling keyboard input in embedded WPF windows.
    /// </summary>
    private static IntPtr WndProc(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_GETDLGCODE)
        {
            handled = true;
            return new IntPtr(DLGC_WANTCHARS | DLGC_WANTARROWS | DLGC_HASSETSEL | DLGC_WANTTAB | DLGC_WANTALLKEYS);
        }

        return IntPtr.Zero;
    }

    /// <summary>
    /// Initializes a WPF window and integrates it with an Inventor DockableWindow.
    /// </summary>
    /// <param name="wpfWindow">The WPF window to integrate</param>
    /// <param name="dockableWindow">The Inventor dockable window container</param>
    /// <param name="windowState">The initial window state (Normal or Maximized)</param>
    public void InitializeWindow(Window wpfWindow, DockableWindow dockableWindow, WindowState windowState = WindowState.Normal)
    {
        // Configure WPF window for embedding
        wpfWindow.WindowStyle = WindowStyle.None;
        wpfWindow.ResizeMode = ResizeMode.NoResize;
        wpfWindow.Visibility = Visibility.Visible;
        wpfWindow.WindowState = windowState;

        // Get window handle for embedding
        var helper = new WindowInteropHelper(wpfWindow);
        helper.EnsureHandle();
        var hwnd = helper.Handle;

        // Configure Inventor dockable window
        dockableWindow.ShowVisibilityCheckBox = true;
        dockableWindow.DisabledDockingStates = DockingStateEnum.kDockBottom | DockingStateEnum.kDockTop;

        // Embed WPF window in Inventor dockable window
        dockableWindow.AddChild(hwnd);

        // Add keyboard hook for proper input handling
        HwndSource.FromHwnd(hwnd)?.AddHook(WndProc);
    }

    /// <summary>
    /// Gets or creates a dockable window in Inventor.
    /// </summary>
    /// <param name="userInterfaceManager">Inventor's UserInterfaceManager</param>
    /// <param name="addInClientId">The AddIn client ID</param>
    /// <param name="internalName">Internal identifier for the dockable window</param>
    /// <param name="windowTitle">Display title for the dockable window</param>
    /// <returns>The DockableWindow instance</returns>
    public DockableWindow GetOrCreateDockableWindow(
        UserInterfaceManager userInterfaceManager,
        string addInClientId,
        string internalName,
        string windowTitle)
    {
        DockableWindow dockableWindow;
        try
        {
            dockableWindow = userInterfaceManager.DockableWindows[internalName];

            logger.LogInformation($"Retrieved existing dockable window with internal name {internalName}");
        }
        catch
        {
            dockableWindow = userInterfaceManager.DockableWindows.Add(
                addInClientId,
                internalName,
                windowTitle);

            logger.LogInformation($"Created new dockable window with internal name {internalName}");
        }

        return dockableWindow;
    }
}
