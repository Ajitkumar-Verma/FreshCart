using FreshCart.Common.Configuration;
using FreshCart.Common.Constants;
using FreshCart.Common.Persistence;
using Microsoft.Extensions.Configuration;

namespace FreshCart.Service.Common;

/// <summary>Provides shared database initialization for controller-facing service operations.</summary>
/// <param name="unitOfWork">The scoped connection and transaction owner.</param>
/// <param name="configuration">Trusted application configuration.</param>
public abstract class BaseService(IUnitOfWork unitOfWork, IConfiguration configuration)
{
    protected IUnitOfWork UnitOfWork { get; } = unitOfWork;

    protected IConfiguration Configuration { get; } = configuration;

    /// <summary>Initializes the scoped database using ConnectionStrings:FreshCart.</summary>
    /// <param name="cancellationToken">Cancels opening the scoped connection.</param>
    /// <returns>The initialized scoped unit of work.</returns>
    protected virtual async Task<IUnitOfWork> InitialiseUnitOfWork(CancellationToken cancellationToken = default)
    {
        var connectionString = Configuration.GetConnectionString(DatabaseOptions.ConnectionName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(ConfigurationErrorMessages.DatabaseConnectionMissing);
        }

        return await UnitOfWork.Initialise(connectionString, cancellationToken);
    }
}
