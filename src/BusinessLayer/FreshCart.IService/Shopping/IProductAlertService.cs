using FreshCart.Common.Shopping;

namespace FreshCart.IService.Shopping;

public interface IProductAlertService
{
    /// <summary>Lists only the caller's saved product alert preferences.</summary>
    Task<IReadOnlyList<ProductAlert>> GetMineAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Opts in to an active public pack, or removes a preference when both flags are false.</summary>
    Task SetAsync(Guid userId, Guid variantId, ProductAlertRequest request, CancellationToken cancellationToken = default);

    /// <summary>Removes one owned subscription, including one for an unavailable pack.</summary>
    Task DeleteAsync(Guid userId, Guid variantId, CancellationToken cancellationToken = default);

    /// <summary>Deletes the caller's complete alert preference list.</summary>
    Task DeleteAllAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Atomically checks one due subscription, queues an inbox update and advances its baseline.</summary>
    Task<bool> ProcessNextAsync(CancellationToken cancellationToken = default);
}
