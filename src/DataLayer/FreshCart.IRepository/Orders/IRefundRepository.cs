using Entities = FreshCart.Common.Entities;

namespace FreshCart.IRepository.Orders;
public interface IRefundRepository
{
    /// <summary>Lists non-deleted refund requests for one order already authorized by the service.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.RefundRecord>> GetByOrderAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Returns one refund and its parent order identifiers.</summary>
    /// <param name="refundId">Refund Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.RefundRecord?> GetByIdAsync(Guid refundId, CancellationToken cancellationToken = default);

    /// <summary>Returns pending refund requests for platform administration.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.RefundRecord>> GetPendingAsync(CancellationToken cancellationToken = default);

    /// <summary>Counts pending and completed refund value for one payment.</summary>
    /// <param name="paymentId">Payment Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<decimal> GetReservedAmountAsync(Guid paymentId, CancellationToken cancellationToken = default);

    /// <summary>Counts completed refund value for one payment.</summary>
    /// <param name="paymentId">Payment Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<decimal> GetCompletedAmountAsync(Guid paymentId, CancellationToken cancellationToken = default);

    /// <summary>Creates a pending refund request.</summary>
    /// <param name="refund">Refund.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> CreateAsync(Entities.Orders.RefundRecord refund, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Changes settlement status and stores an optional external receipt reference.</summary>
    /// <param name="refundId">Refund Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="gatewayReference">Gateway Reference.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SettleAsync(Guid refundId, byte status, string? gatewayReference, Guid actorUserId, CancellationToken cancellationToken = default);
}
