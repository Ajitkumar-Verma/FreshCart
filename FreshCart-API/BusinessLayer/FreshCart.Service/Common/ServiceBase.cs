using System.Data;
using AutoMapper;
using FreshCart.Common.Configuration;
using FreshCart.Common.Constants;
using FreshCart.Common.Persistence;
using Microsoft.Extensions.Configuration;

namespace FreshCart.Service.Common;

/// <summary>
/// Base of every service: takes <see cref="ICoreServices"/> and opens a unit of work per method with
/// <see cref="InitialiseUnitOfWork"/>.
/// </summary>
/// <param name="coreServices">What every service needs.</param>
public abstract class ServiceBase(ICoreServices coreServices)
{
    private readonly ICoreServices _coreServices = coreServices;

    /// <summary>Maps DTOs to entities and entities to response models.</summary>
    protected IMapper Mapper
    {
        get { return _coreServices.Mapper; }
    }

    /// <summary>The clock. Read the time once per operation (<c>var now = Clock.GetUtcNow().UtcDateTime;</c>) and reuse it.</summary>
    protected TimeProvider Clock
    {
        get { return _coreServices.Clock; }
    }

    /// <summary>The application configuration.</summary>
    protected IConfiguration Configuration
    {
        get { return _coreServices.Configuration; }
    }

    /// <summary>
    /// Opens the FreshCart database and begins a transaction. Call it first in every public method that reads or writes:
    /// <c>await using var unitOfWork = await InitialiseUnitOfWork();</c>. Disposing without <c>Save</c> rolls back.
    /// </summary>
    /// <returns>The unit of work, ready to pass to repositories.</returns>
    protected virtual async Task<IUnitOfWork> InitialiseUnitOfWork()
    {
        return await InitialiseUnitOfWork(IsolationLevel.ReadCommitted);
    }

    /// <summary>
    /// Opens the database like <see cref="InitialiseUnitOfWork()"/> at a stricter isolation level. Use <see cref="IsolationLevel.Serializable"/>
    /// for writes that decide on data they also change (stock reservation, payment application, uniqueness checks).
    /// </summary>
    /// <param name="isolationLevel">The isolation level of the transaction.</param>
    /// <returns>The unit of work, ready to pass to repositories.</returns>
    protected virtual async Task<IUnitOfWork> InitialiseUnitOfWork(IsolationLevel isolationLevel)
    {
        var connectionString = Configuration.GetConnectionString(DatabaseOptions.ConnectionName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(ConfigurationErrorMessages.DatabaseConnectionMissing);
        }

        var unitOfWork = _coreServices.CreateUnitOfWork();

        return await unitOfWork.Initialise(connectionString, unitOfWork.GeneratePrimaryKey(), isolationLevel);
    }
}
