using BasAutomation.Logging;
using Inventor;

namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Provides methods to execute operations within Inventor transactions.
/// </summary>
public class InventorTransaction : LoggableBase
{
    /// <summary>
    /// Executes an action within a transaction on the active document.
    /// </summary>
    /// <param name="action">The action to execute.</param>
    /// <param name="name">The name of the transaction.</param>
    public static void Wrap(Action action, string name)
    {
        var document = InventorClient.Application.ActiveDocument;

        var transactionManager = InventorClient.Application.TransactionManager;
        var txn = transactionManager.StartTransaction(document, name);

        try
        {
            action();
            txn.End();
        }
        catch (Exception ex)
        {
            logger?.LogError($"Failed to execute {action.Method} - {action.Target}", ex);
            txn.Abort();
            throw;
        }
    }

    /// <summary>
    /// Executes an action within a transaction on a specific document.
    /// </summary>
    /// <param name="action">The action to execute.</param>
    /// <param name="document">The document to run the transaction on.</param>
    /// <param name="name">The name of the transaction.</param>
    public static void Wrap(Action action, Document document, string name)
    {
        var transactionManager = InventorClient.Application.TransactionManager;
        var txn = transactionManager.StartTransaction((_Document)document, name);

        try
        {
            action();
            txn.End();
        }
        catch (Exception ex)
        {
            logger?.LogError($"Failed to execute {action.Method} - {action.Target}", ex);
            txn.Abort();
            throw;
        }
    }
}