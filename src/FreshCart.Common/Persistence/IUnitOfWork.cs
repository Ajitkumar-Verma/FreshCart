using System.Data;
using System.Data.Common;

namespace FreshCart.Common.Persistence;
public interface IUnitOfWork : IAsyncDisposable
{
    /// <summary>Creates a fresh row identifier before persistence.</summary>
    /// <returns>A new independent primary key.</returns>
    Guid CreatePrimaryKey();
    DbTransaction? Transaction { get; }

    /// <summary>Runs an operation with this unit of work's opened connection and current transaction.</summary>
    Task<TResult> WithConnectionAsync<TResult>(Func<DbConnection, DbTransaction?, Task<TResult>> operation, CancellationToken cancellationToken = default);

    /// <summary>Runs an operation with this unit of work's opened connection and current transaction.</summary>
    Task WithConnectionAsync(Func<DbConnection, DbTransaction?, Task> operation, CancellationToken cancellationToken = default);

    /// <summary>Opens and returns the connection owned by this unit of work.</summary>
    Task<DbConnection> GetConnectionAsync(CancellationToken cancellationToken = default);

    /// <summary>Starts a transaction at the requested isolation level when none is active.</summary>
    Task BeginTransactionAsync(IsolationLevel isolationLevel = IsolationLevel.ReadCommitted, CancellationToken cancellationToken = default);

    /// <summary>Commits an active transaction and returns whether a transaction was committed.</summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>Commits and disposes the active transaction.</summary>
    Task CommitAsync(CancellationToken cancellationToken = default);

    /// <summary>Rolls back and disposes the active transaction when one exists.</summary>
    Task RollbackAsync(CancellationToken cancellationToken = default);
}
