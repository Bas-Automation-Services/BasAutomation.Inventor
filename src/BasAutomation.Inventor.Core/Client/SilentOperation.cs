using BasAutomation.Logging;

namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Provides a disposable wrapper for Inventor silent operations.
/// </summary>
public class SilentOperationWrapper : IDisposable
{
    private readonly bool _previousState;

    /// <summary>
    /// Initializes a new instance and enables silent operation mode.
    /// </summary>
    public SilentOperationWrapper()
    {
        _previousState = InventorClient.Application.SilentOperation;
        InventorClient.Application.SilentOperation = true;
    }

    /// <summary>
    /// Restores the previous silent operation mode.
    /// </summary>
    public void Dispose()
    {
        InventorClient.Application.SilentOperation = _previousState;
    }
}

/// <summary>
/// Provides methods to execute operations in Inventor's silent mode.
/// </summary>
public class SilentOperation : LoggableBase
{
    /// <summary>
    /// Executes an action in silent operation mode, ensuring the mode is restored afterward.
    /// </summary>
    /// <param name="action">The action to execute.</param>
    public static void Wrap(Action action)
    {
        InventorClient.Application.SilentOperation = true;

        try
        {
            action();
        }
        catch (Exception ex)
        {
            logger?.LogError($"Failed to execute {action.Method} - {action.Target}", ex);
            throw;
        }
        finally
        {
            InventorClient.Application.SilentOperation = false;
        }
    }
}   