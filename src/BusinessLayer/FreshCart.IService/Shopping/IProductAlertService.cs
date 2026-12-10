using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
namespace FreshCart.IService.Shopping;
public interface IProductAlertService
{
    /// <summary>Lists only the caller's saved product alert preferences.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Shopping.ProductAlert>> GetMineAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Opts in to an active public pack, or removes a preference when both flags are false.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="variantId">Variant Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task SetAsync(Guid userId, Guid variantId, DTOs.Shopping.ProductAlertInput request, CancellationToken cancellationToken = default);

    /// <summary>Removes one owned subscription, including one for an unavailable pack.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="variantId">Variant Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid userId, Guid variantId, CancellationToken cancellationToken = default);

    /// <summary>Deletes the caller's complete alert preference list.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAllAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Atomically checks one due subscription, queues an inbox update and advances its baseline.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<bool> ProcessNextAsync(CancellationToken cancellationToken = default);
}
