using Document = Inventor.Document;
using _Document = Inventor._Document;
using Transaction = Inventor.Transaction;
using TransactionManager = Inventor.TransactionManager;

namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Provides a disposable wrapper for Inventor transactions.
/// </summary>
public class InventorTransactionWrapper : IDisposable
{
    private readonly TransactionManager transactionManager = InventorClient.Application.TransactionManager;
    private readonly Transaction txn;

    /// <summary>
    /// Initializes a new instance and starts a transaction on the active document.
    /// </summary>
    /// <param name="name">The name of the transaction.</param>
    public InventorTransactionWrapper(string name)
    {
        var document = InventorClient.Application.ActiveDocument;
        txn = transactionManager.StartTransaction(document, name);
    }

    /// <summary>
    /// Initializes a new instance and starts a transaction on the supplied document. Prefer this
    /// over the name-only overload in headless / programmatic flows: there is no ActiveDocument
    /// when documents are opened invisibly, and StartTransaction(null) throws E_INVALIDARG.
    /// </summary>
    /// <param name="document">The document the transaction acts on.</param>
    /// <param name="name">The name of the transaction.</param>
    public InventorTransactionWrapper(Document document, string name)
    {
        // Cast to _Document: the coclass Document interface doesn't implicitly convert to the raw
        // _Document that StartTransaction takes under embedded interop (see InventorTransaction.cs).
        txn = transactionManager.StartTransaction((_Document)document, name);
    }

    /// <summary>
    /// Aborts the transaction, rolling back all changes.
    /// </summary>
    public void Abort()
    {
        txn.Abort();
    }

    /// <summary>
    /// Ends the transaction, committing all changes.
    /// </summary>
    public void Dispose()
    {
        txn.End();
    }
}