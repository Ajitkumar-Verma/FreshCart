using FreshCart.Common.Contracts;
using DTOs = FreshCart.Common.Dto;

namespace FreshCart.IService.Orders;
/// <summary>Requests and settles refunds against the original payment.</summary>
public interface IRefundService
{
    /// <summary>Lists refund history only for an order owned by the requesting customer.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Orders.RefundRecord>> GetMineAsync(Guid orderId, Guid actorUserId);

    /// <summary>Creates a pending refund request for an order owned by the customer.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.RefundRecord> RequestAsync(Guid orderId, DTOs.Orders.RefundInput request, Guid actorUserId);

    /// <summary>Lists refund requests awaiting platform settlement.</summary>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Orders.RefundRecord>> GetPendingAsync();

    /// <summary>Pages the refunds waiting for an administrator decision with server-side search and sorting.</summary>
    /// <param name="request">Page, page size, search text, sort key, direction and filters.</param>
    /// <returns>One page of records with the total number of matches.</returns>
    Task<PageResult<DTOs.Orders.RefundRecord>> GetPendingPageAsync(SortablePageRequest request);

    /// <summary>Records an administrator's completed or rejected external refund action.</summary>
    /// <param name="refundId">Refund Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.RefundRecord> SettleAsync(Guid refundId, DTOs.Orders.RefundSettlementInput request, Guid actorUserId);
}
