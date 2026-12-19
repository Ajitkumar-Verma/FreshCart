using System.Data;
using System.Data.Common;
using FreshCart.Common.Constants;
using FreshCart.Common.Persistence;

namespace FreshCart.Repository.Persistence;

/// <summary>
/// One SQL Server connection and transaction, registered keyed <see cref="UnitOfWorkKeys.Operation"/> (transient): each
/// service method gets a new one and calls <see cref="Initialise"/> with the FreshCart connection string.
/// </summary>
/// <param name="connectionFactory">Creates the provider connection.</param>
/// <param name="idGenerator">Creates primary keys.</param>
public sealed class UnitOfWork(IDbConnectionFactory connectionFactory, IIdGenerator idGenerator) : IUnitOfWork
{
    private DbConnection? _connection;

    public DbConnection Connection
    {
        get
        {
            return _connection ?? throw new InvalidOperationException(UnitOfWorkErrorMessages.ConnectionNotInitialised);
        }
    }

    public DbTransaction? Transaction { get; private set; }

    public Guid TransactionId { get; private set; }

    public async Task<IUnitOfWork> Initialise(string connectionString, Guid transactionId)
    {
        return await Initialise(connectionString, transactionId, IsolationLevel.ReadCommitted);
    }

    public async Task<IUnitOfWork> Initialise(string connectionString, Guid transactionId, IsolationLevel isolationLevel)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        if (Transaction is not null)
        {
            throw new InvalidOperationException(UnitOfWorkErrorMessages.TransactionAlreadyActive);
        }

        if (_connection is null)
        {
            _connection = connectionFactory.CreateConnection();
            _connection.ConnectionString = connectionString;
        }

        if (_connection.State != ConnectionState.Open)
        {
            await _connection.OpenAsync();
        }

        Transaction = await _connection.BeginTransactionAsync(isolationLevel);
        TransactionId = transactionId;

        return this;
    }

    public async Task Save()
    {
        var current = Transaction ?? throw new InvalidOperationException(UnitOfWorkErrorMessages.NoActiveTransaction);
        try
        {
            await current.CommitAsync();
        }
        finally
        {
            Transaction = null;
            TransactionId = Guid.Empty;
            await current.DisposeAsync();
        }
    }

    public async Task Rollback()
    {
        if (Transaction is not { } current)
        {
            return;
        }

        Transaction = null;
        TransactionId = Guid.Empty;
        try
        {
            if (current.Connection is not null)
            {
                await current.RollbackAsync();
            }
        }
        catch (DbException)
        {
            // Rollback runs while another error is being handled; disposing the transaction still ends it.
        }
        finally
        {
            await current.DisposeAsync();
        }
    }

    public Guid GeneratePrimaryKey()
    {
        return idGenerator.GeneratePrimaryKey();
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            await Rollback();
        }
        finally
        {
            if (_connection is not null)
            {
                await _connection.DisposeAsync();
                _connection = null;
            }
        }
    }
}
