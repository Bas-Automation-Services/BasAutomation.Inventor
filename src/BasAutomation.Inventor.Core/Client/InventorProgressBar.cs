using ProgressBar = Inventor.ProgressBar;

namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Represents a status bar-based progress bar in Autodesk Inventor.
/// 
/// This class simplifies using the Inventor status bar progress bar
/// when performing loops or long-running operations. It automatically
/// enables silent mode (to suppress dialogs/alerts) during its lifetime
/// and restores the original state when disposed.
/// 
/// Example usage:
/// <code>
/// var count = 10;
/// using (var bar = new InventorStatusBarProgressBar(count + 1, $"Creating {count} parts..."))
/// {
///     bar.Message("Starting...");
///     bar.Step();
///
///     for (int i = 0; i < count; i++)
///     {
///         bar.Message($"Processing item {i}");
///         bar.Step();
///     }
/// }
/// </code>
/// </summary>
public class InventorStatusBarProgressBar : InventorBaseProgressBar
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InventorStatusBarProgressBar"/> class.
    /// </summary>
    /// <param name="steps">
    /// The number of steps the progress bar will display. 
    /// The actual progress bar is initialized with <paramref name="steps"/> + 1 
    /// to allow for an initial step before the main loop.
    /// </param>
    /// <param name="title">
    /// The title or description displayed on the status bar.
    /// </param>
    public InventorStatusBarProgressBar(int steps, string title) :
        base(InventorClient.Application.CreateProgressBar(true, steps + 1, title))
    {
    }
}

/// <summary>
/// Represents a modal (blocking) progress bar in Autodesk Inventor.
/// 
/// A modal progress bar shows as a dialog window and blocks user interaction 
/// until the operation completes.
/// </summary>
public class InventorModalProgressBar : InventorBaseProgressBar
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InventorModalProgressBar"/> class.
    /// </summary>
    /// <param name="steps">
    /// The number of steps the progress bar will display. 
    /// The actual progress bar is initialized with <paramref name="steps"/> + 1 
    /// to allow for an initial step before the main loop.
    /// </param>
    /// <param name="title">
    /// The title or description displayed in the modal progress bar.
    /// </param>
    public InventorModalProgressBar(int steps, string title) :
        base(InventorClient.Application.CreateProgressBar(false, steps + 1, title))
    {
    }
}

/// <summary>
/// Base class for Inventor progress bars. Provides common functionality 
/// for updating progress, displaying messages, and managing Inventor's 
/// silent mode during long-running operations.
/// 
/// Use <see cref="InventorStatusBarProgressBar"/> for a non-blocking 
/// status bar progress bar, or <see cref="InventorModalProgressBar"/> 
/// for a modal progress bar.
/// </summary>
public abstract class InventorBaseProgressBar : IDisposable
{
    /// <summary>
    /// The underlying Inventor <see cref="ProgressBar"/> instance.
    /// </summary>
    protected ProgressBar bar;

    /// <summary>
    /// Initializes a new instance of the <see cref="InventorBaseProgressBar"/> class.
    /// Sets Inventor to silent operation mode to suppress dialogs during processing.
    /// </summary>
    /// <param name="bar">
    /// The Inventor <see cref="ProgressBar"/> instance to wrap.
    /// </param>
    public InventorBaseProgressBar(ProgressBar bar)
    {
        this.bar = bar;
        InventorClient.Application.SilentOperation = true;
    }

    /// <summary>
    /// Advances the progress bar by one step.
    /// </summary>
    public void Step()
    {
        bar.UpdateProgress();
    }

    /// <summary>
    /// Releases resources and restores Inventor's silent operation mode to false.
    /// Closes the progress bar.
    /// </summary>
    public virtual void Dispose()
    {
        InventorClient.Application.SilentOperation = false;
        bar.Close();
    }

    /// <summary>
    /// Updates the progress bar's message text.
    /// </summary>
    /// <param name="message">The message to display on the progress bar.</param>
    public void Message(string message)
    {
        bar.Message = message;
    }
}
