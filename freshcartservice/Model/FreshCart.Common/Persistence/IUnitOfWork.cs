using System.Data;
using System.Data.Common;

namespace FreshCart.Common.Persistence;

/// <summary>Owns the connection and transaction of one request or background-job scope.</summary>
public interface IUnitOfWork : IAsyncDisposable
{
    /// <summary>The open connection; throws until Initialise or GetConnectionAsync opens it.</summary>
    DbConnection Connection { get; }

    /// <summary>The active transaction, or null when reads run without a transaction.</summary>
    DbTransaction? Transaction { get; }

    /// <summary>Identifies the active transaction for logs; Guid.Empty when none is active.</summary>
    Guid TransactionId { get; }

    /// <summary>Opens the supplied connection; repeated calls with the same string are idempotent.</summary>
    /// <param name="connectionString">Connection string for this scope, never written to logs.</param>
    /// <returns>This initialized unit of work.</returns>
    Task<IUnitOfWork> Initialise(string connectionString);

    /// <summary>Opens the supplied connection while honoring request cancellation.</summary>
    /// <param name="connectionString">Connection string for this scope, never written to logs.</param>
    /// <param name="cancellationToken">Cancels opening the connection.</param>
    /// <returns>This initialized unit of work.</returns>
    Task<IUnitOfWork> Initialise(string connectionString, CancellationToken cancellationToken);

    /// <summary>Opens the configured connection on first use and returns the owned connection.</summary>
    /// <param name="cancellationToken">Cancels opening the connection.</param>
    /// <returns>The open connection owned by this scope.</returns>
    Task<DbConnection> GetConnectionAsync(CancellationToken cancellationToken = default);

    /// <summary>Starts a read-committed transaction for the current service operation.</summary>
    /// <param name="cancellationToken">Cancels starting the transaction.</param>
    /// <returns>Completion of transaction creation.</returns>
    Task BeginAsync(CancellationToken cancellationToken = default);

    /// <summary>Starts a transaction with the isolation required by the service workflow.</summary>
    /// <param name="isolationLevel">Required database isolation level.</param>
    /// <param name="cancellationToken">Cancels starting the transaction.</param>
    /// <returns>Completion of transaction creation; an existing transaction is rejected.</returns>
    Task BeginAsync(IsolationLevel isolationLevel, CancellationToken cancellationToken = default);

    /// <summary>Commits and disposes the active transaction; does nothing when none is active.</summary>
    /// <param name="cancellationToken">Cancels committing the transaction.</param>
    /// <returns>Completion of the commit and transaction disposal.</returns>
    Task Save(CancellationToken cancellationToken = default);

    /// <summary>Rolls back and disposes the active transaction without a cancelled request token.</summary>
    /// <returns>Completion of rollback; does nothing when no transaction is active.</returns>
    Task Rollback();

    /// <summary>Generates a fresh primary-key GUID without accessing the database.</summary>
    /// <returns>A new GUID for a persisted row.</returns>
    Guid GeneratePrimaryKey();
}
