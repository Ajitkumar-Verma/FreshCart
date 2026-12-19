using System.Data.Common;

namespace FreshCart.Common.Persistence;

/// <summary>One open connection and one transaction for a single service operation.</summary>
public interface IUnitOfWork : IAsyncDisposable
{
    /// <summary>The open connection.</summary>
    DbConnection Connection { get; }

    /// <summary>The transaction every repository call in the operation joins.</summary>
    DbTransaction? Transaction { get; }

    /// <summary>Identifies the transaction in logs.</summary>
    Guid TransactionId { get; }

    /// <summary>Opens a connection to <paramref name="connectionString"/> and begins a read-committed transaction.</summary>
    /// <param name="connectionString">The FreshCart database; never written to logs.</param>
    /// <param name="transactionId">Identifies the transaction in logs.</param>
    /// <returns>This unit of work, ready to use.</returns>
    Task<IUnitOfWork> Initialise(string connectionString, Guid transactionId);

    /// <summary>Opens a connection and begins a transaction at the given isolation level, for writes that must keep range locks (stock, payments, uniqueness checks).</summary>
    /// <param name="connectionString">The FreshCart database; never written to logs.</param>
    /// <param name="transactionId">Identifies the transaction in logs.</param>
    /// <param name="isolationLevel">The isolation level of the transaction.</param>
    /// <returns>This unit of work, ready to use.</returns>
    Task<IUnitOfWork> Initialise(string connectionString, Guid transactionId, System.Data.IsolationLevel isolationLevel);

    /// <summary>Commits the transaction.</summary>
    /// <returns>Completion of the commit.</returns>
    Task Save();

    /// <summary>Rolls the transaction back; does nothing when none is active.</summary>
    /// <returns>Completion of the rollback.</returns>
    Task Rollback();

    /// <summary>A new primary-key GUID, generated without touching the database.</summary>
    /// <returns>The new key.</returns>
    Guid GeneratePrimaryKey();
}
