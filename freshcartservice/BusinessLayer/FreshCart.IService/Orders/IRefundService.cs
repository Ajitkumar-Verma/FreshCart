using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;

namespace FreshCart.IService.Orders;
public interface IRefundService
{
    /// <summary>Lists refund history only for an order owned by the requesting customer.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.RefundRecord>> GetMineAsync(Guid orderId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Creates a pending refund request for an order owned by the customer.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.RefundRecord> RequestAsync(Guid orderId, DTOs.Orders.RefundInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Lists refund requests awaiting platform settlement.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.RefundRecord>> GetPendingAsync(CancellationToken cancellationToken = default);

    /// <summary>Records an administrator's completed or rejected external refund action.</summary>
    /// <param name="refundId">Refund Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.RefundRecord> SettleAsync(Guid refundId, DTOs.Orders.RefundSettlementInput request, Guid actorUserId, CancellationToken cancellationToken = default);
}
