using FreshCart.Common.Persistence;

namespace FreshCart.IRepository.Marketplace;

public interface ITenantRepository
{
    Task<TenantDescriptor?> GetByHostNameAsync(string hostName, CancellationToken cancellationToken = default);

    Task<TenantDescriptor?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);

    Task<TenantDescriptor?> GetByIdAsync(Guid tenantId, CancellationToken cancellationToken = default);
}
