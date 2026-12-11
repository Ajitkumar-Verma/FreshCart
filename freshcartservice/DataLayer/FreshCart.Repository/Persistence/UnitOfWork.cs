using System.Data;
using System.Data.Common;
using FreshCart.Common.Constants;
using FreshCart.Common.Persistence;

namespace FreshCart.Repository.Persistence;

/// <summary>Owns one scoped connection, transaction lifecycle and transaction log identifier.</summary>
public sealed class UnitOfWork(IDbConnectionFactory connectionFactory, IIdGenerator idGenerator) : IUnitOfWork
{
    private DbConnection? _connection;
    private string? _initialisedConnectionString;
    private bool _disposed;

    public DbConnection Connection
    {
        get
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_connection is null || _connection.State != ConnectionState.Open)
            {
                throw new InvalidOperationException(UnitOfWorkErrorMessages.ConnectionNotInitialised);
            }

            return _connection;
        }
    }

    public DbTransaction? Transaction { get; private set; }

    public Guid TransactionId { get; private set; }

    public async Task<IUnitOfWork> Initialise(string connectionString)
    {
        return await Initialise(connectionString, CancellationToken.None);
    }

    public async Task<IUnitOfWork> Initialise(string connectionString, CancellationToken cancellationToken)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        cancellationToken.ThrowIfCancellationRequested();
        if (_connection is not null)
        {
            if (!string.Equals(connectionString, _initialisedConnectionString, StringComparison.Ordinal))
            {
                throw new InvalidOperationException(UnitOfWorkErrorMessages.DifferentConnectionAlreadyInitialised);
            }

            return this;
        }

        await OpenConnectionAsync(connectionString, cancellationToken);

        return this;
    }

    public async Task<DbConnection> GetConnectionAsync(CancellationToken cancellationToken = default)
    {
        return await OpenConnectionAsync(null, cancellationToken);
    }

    public async Task BeginAsync(CancellationToken cancellationToken = default)
    {
        await BeginAsync(IsolationLevel.ReadCommitted, cancellationToken);
    }

    public async Task BeginAsync(IsolationLevel isolationLevel, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (Transaction is not null)
        {
            throw new InvalidOperationException(UnitOfWorkErrorMessages.TransactionAlreadyActive);
        }

        var connection = await GetConnectionAsync(cancellationToken);
        var transactionId = GeneratePrimaryKey();
        Transaction = await connection.BeginTransactionAsync(isolationLevel, cancellationToken);
        TransactionId = transactionId;
    }

    public async Task Save(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        var transaction = Transaction;
        if (transaction is null)
        {
            return;
        }

        await transaction.CommitAsync(cancellationToken);
        try
        {
            await transaction.DisposeAsync();
        }
        finally
        {
            Transaction = null;
            TransactionId = Guid.Empty;
        }
    }

    public async Task Rollback()
    {
        var transaction = Transaction;
        if (transaction is null)
        {
            return;
        }

        try
        {
            await transaction.RollbackAsync(CancellationToken.None);
        }
        finally
        {
            try
            {
                await transaction.DisposeAsync();
            }
            finally
            {
                Transaction = null;
                TransactionId = Guid.Empty;
            }
        }
    }

    public Guid GeneratePrimaryKey()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        return idGenerator.GeneratePrimaryKey();
    }

    private async Task<DbConnection> OpenConnectionAsync(string? connectionString, CancellationToken cancellationToken)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_connection is not null)
        {
            if (connectionString is not null && !string.Equals(connectionString, _initialisedConnectionString, StringComparison.Ordinal))
            {
                throw new InvalidOperationException(UnitOfWorkErrorMessages.DifferentConnectionAlreadyInitialised);
            }

            if (_connection.State != ConnectionState.Open)
            {
                await _connection.OpenAsync(cancellationToken);
            }

            return _connection;
        }

        var candidate = connectionFactory.CreateConnection();
        try
        {
            if (connectionString is not null)
            {
                candidate.ConnectionString = connectionString;
            }

            var initialisedConnectionString = candidate.ConnectionString;
            await candidate.OpenAsync(cancellationToken);
            _connection = candidate;
            _initialisedConnectionString = initialisedConnectionString;

            return candidate;
        }
        catch
        {
            await candidate.DisposeAsync();
            throw;
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        try
        {
            await Rollback();
        }
        finally
        {
            _disposed = true;
            if (_connection is not null)
            {
                await _connection.DisposeAsync();
                _connection = null;
                _initialisedConnectionString = null;
            }
        }
    }
}
