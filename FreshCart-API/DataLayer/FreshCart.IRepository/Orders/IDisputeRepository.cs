using FreshCart.Common.Contracts;
using FreshCart.Common.Persistence;
using Entities = FreshCart.Common.Entities;

namespace FreshCart.IRepository.Orders;
public interface IDisputeRepository
{
    /// <summary>Checks for a non-deleted dispute belonging to the order and customer.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="orderId">Order Id.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<bool> ExistsForOrderAsync(IUnitOfWork unitOfWork, Guid orderId, Guid userId);

    /// <summary>Inserts one dispute in the current transaction.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="dispute">Dispute.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> CreateAsync(IUnitOfWork unitOfWork, Entities.Orders.OrderDispute dispute, Guid actorUserId);

    /// <summary>Reads pending, non-deleted disputes.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.OrderDispute>> GetPendingAsync(IUnitOfWork unitOfWork);

    /// <summary>Pages the disputes waiting for an administrator decision; search, filters, order and one page come from one procedure that also counts the matches.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="page">Validated page, search text and sort.</param>
    /// <returns>One page of rows with the total match count.</returns>
    Task<PageResult<Entities.Orders.DisputePageRecord>> GetPendingPageAsync(IUnitOfWork unitOfWork, PageArguments page);

    /// <summary>Updates a pending dispute and returns it when the transition succeeds.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="disputeId">Dispute Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="resolution">Resolution.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> ResolveAsync(IUnitOfWork unitOfWork, Guid disputeId, byte status, string? resolution, Guid actorUserId);

    /// <summary>Reads OrderDispute through its dedicated lookup procedure.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="disputeId">Identifier of the requested record.</param>
    /// <returns>The matching visible record, or null when it is not available.</returns>
    Task<Entities.Orders.OrderDispute?> GetByIdAsync(IUnitOfWork unitOfWork, Guid disputeId);
}
