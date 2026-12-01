namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Defines a command that can be executed with conditional execution support.
/// </summary>
public interface ICommand
{
    /// <summary>
    /// Executes the command.
    /// </summary>
    void Execute();
    
    /// <summary>
    /// Determines whether the command can be executed in its current state.
    /// </summary>
    /// <returns>true if the command can execute; otherwise, false.</returns>
    bool CanExecute();
    
    /// <summary>
    /// Occurs when changes occur that affect whether the command should execute.
    /// </summary>
    event EventHandler CanExecuteChanged;
}