namespace BasAutomation.Core;

/// <summary>
/// Persisted layout state for a shell window: position, size, and whether
/// it was maximized at close. POCO so addin settings stores can serialize
/// it without taking a UI dependency.
/// </summary>
public class ShellWindowState
{
    public double Left { get; set; }
    public double Top { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public bool IsMaximized { get; set; }
}
