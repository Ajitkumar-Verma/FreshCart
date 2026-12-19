using FreshCart.Common.Contracts;
using FreshCart.Common.Persistence;
using Entities = FreshCart.Common.Entities;

namespace FreshCart.IRepository.Orders;
public interface IRefundRepository
{
    /// <summary>Lists non-deleted refund requests for one order already authorized by the service.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="orderId">Order Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.RefundRecord>> GetByOrderAsync(IUnitOfWork unitOfWork, Guid orderId);

    /// <summary>Returns one refund and its parent order identifiers.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="refundId">Refund Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.RefundRecord?> GetByIdAsync(IUnitOfWork unitOfWork, Guid refundId);

    /// <summary>Returns pending refund requests for platform administration.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.RefundRecord>> GetPendingAsync(IUnitOfWork unitOfWork);

    /// <summary>Pages the refunds waiting for an administrator decision; search, filters, order and one page come from one procedure that also counts the matches.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="page">Validated page, search text and sort.</param>
    /// <returns>One page of rows with the total match count.</returns>
    Task<PageResult<Entities.Orders.RefundPageRecord>> GetPendingPageAsync(IUnitOfWork unitOfWork, PageArguments page);

    /// <summary>Counts pending and completed refund value for one payment.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="paymentId">Payment Id.</param>
    /// <returns>The operation result.</returns>
    Task<decimal> GetReservedAmountAsync(IUnitOfWork unitOfWork, Guid paymentId);

    /// <summary>Counts completed refund value for one payment.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="paymentId">Payment Id.</param>
    /// <returns>The operation result.</returns>
    Task<decimal> GetCompletedAmountAsync(IUnitOfWork unitOfWork, Guid paymentId);

    /// <summary>Creates a pending refund request.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="refund">Refund.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> CreateAsync(IUnitOfWork unitOfWork, Entities.Orders.RefundRecord refund, Guid actorUserId);

    /// <summary>Changes settlement status and stores an optional external receipt reference.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="refundId">Refund Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="gatewayReference">Gateway Reference.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SettleAsync(IUnitOfWork unitOfWork, Guid refundId, byte status, string? gatewayReference, Guid actorUserId);
}
