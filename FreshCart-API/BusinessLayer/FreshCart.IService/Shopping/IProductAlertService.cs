using DTOs = FreshCart.Common.Dto;
namespace FreshCart.IService.Shopping;
/// <summary>Manages customer stock and price alert subscriptions and processes due alerts.</summary>
public interface IProductAlertService
{
    /// <summary>Lists only the caller's saved product alert preferences.</summary>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Shopping.ProductAlert>> GetMineAsync(Guid userId);

    /// <summary>Opts in to an active public pack, or removes a preference when both flags are false.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="variantId">Variant Id.</param>
    /// <param name="request">Request.</param>
    /// <returns>The operation result.</returns>
    Task SetAsync(Guid userId, Guid variantId, DTOs.Shopping.ProductAlertInput request);

    /// <summary>Removes one owned subscription, including one for an unavailable pack.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="variantId">Variant Id.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid userId, Guid variantId);

    /// <summary>Deletes the caller's complete alert preference list.</summary>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAllAsync(Guid userId);

    /// <summary>Atomically checks one due subscription, queues an inbox update and advances its baseline.</summary>
    /// <returns>The operation result.</returns>
    Task<bool> ProcessNextAsync();
}
