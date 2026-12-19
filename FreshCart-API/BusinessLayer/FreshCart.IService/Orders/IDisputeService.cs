using FreshCart.Common.Contracts;
using DTOs = FreshCart.Common.Dto;

namespace FreshCart.IService.Orders;
/// <summary>Opens and resolves customer disputes on delivered orders.</summary>
public interface IDisputeService
{
    /// <summary>Opens an eligible customer dispute for a delivered order.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.OrderDispute> CreateAsync(Guid orderId, DTOs.Orders.DisputeInput request, Guid actorUserId);

    /// <summary>Lists disputes awaiting platform review.</summary>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Orders.OrderDispute>> GetPendingAsync();

    /// <summary>Pages the disputes waiting for an administrator decision with server-side search and sorting.</summary>
    /// <param name="request">Page, page size, search text, sort key, direction and filters.</param>
    /// <returns>One page of records with the total number of matches.</returns>
    Task<PageResult<DTOs.Orders.OrderDispute>> GetPendingPageAsync(SortablePageRequest request);

    /// <summary>Records the platform resolution of a pending dispute.</summary>
    /// <param name="disputeId">Dispute Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.OrderDispute> ResolveAsync(Guid disputeId, DTOs.Orders.DisputeResolutionInput request, Guid actorUserId);
}
