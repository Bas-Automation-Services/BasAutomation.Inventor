using BasAutomation.Logging;

namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Base class for commands that can be executed conditionally.
/// </summary>
public abstract class CommandBase : LoggableBase, ICommand
{
    /// <summary>
    /// Executes the command logic.
    /// </summary>
    public abstract void Execute();
    
    /// <summary>
    /// Determines whether the command can execute.
    /// </summary>
    public abstract bool CanExecute();

    /// <summary>
    /// Occurs when changes affect whether the command should execute.
    /// </summary>
    public event EventHandler CanExecuteChanged;

    /// <summary>
    /// Raises the CanExecuteChanged event.
    /// </summary>
    protected virtual void OnCanExecuteChanged()
    {
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}