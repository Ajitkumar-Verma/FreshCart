using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Marketplace;
using System.Data;

namespace FreshCart.Repository.Marketplace;

public sealed class TenantRepository(IUnitOfWork unitOfWork) : ITenantRepository
{
    public Task<TenantDescriptor?> GetByHostNameAsync(string hostName, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    StoredProcedure.Marketplace.TenantGetByHostName,
                    new { HostName = hostName },
                    transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return await connection.QuerySingleOrDefaultAsync<TenantDescriptor>(command);
            }, cancellationToken);
    }

    public Task<TenantDescriptor?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    StoredProcedure.Marketplace.TenantGetBySlug,
                    new { Slug = slug },
                    transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return await connection.QuerySingleOrDefaultAsync<TenantDescriptor>(command);
            }, cancellationToken);
    }

    public Task<TenantDescriptor?> GetByIdAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    StoredProcedure.Marketplace.TenantGetById,
                    new { TenantId = tenantId },
                    transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return await connection.QuerySingleOrDefaultAsync<TenantDescriptor>(command);
            }, cancellationToken);
    }
}
