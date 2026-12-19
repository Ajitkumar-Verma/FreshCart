using FreshCart.Common.Contracts;
using FreshCart.Common.Persistence;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Notifications;

namespace FreshCart.IRepository.Notifications;
public interface IOrderEmailRepository
{
    /// <summary>Creates an email in the outbox using the current transaction.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="email">Email.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task CreateAsync(IUnitOfWork unitOfWork, Entities.Notifications.OrderEmail email, Guid actorUserId);

    /// <summary>Creates the customer's inbox notification using the current transaction.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="email">Email.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task CreateInboxAsync(IUnitOfWork unitOfWork, Entities.Notifications.OrderEmail email, Guid actorUserId);

    /// <summary>Atomically leases the oldest eligible email, preserving order within a customer order.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="leaseToken">Lease Token.</param>
    /// <param name="leaseSeconds">Lease Seconds.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> ClaimAsync(IUnitOfWork unitOfWork, Guid leaseToken, int leaseSeconds);

    /// <summary>Updates delivery state only when the caller still owns the lease.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="id">Id.</param>
    /// <param name="leaseToken">Lease Token.</param>
    /// <param name="status">Status.</param>
    /// <param name="nextAttemptAt">Next Attempt At.</param>
    /// <returns>The operation result.</returns>
    Task CompleteAsync(IUnitOfWork unitOfWork, Guid id, Guid leaseToken, byte status, DateTime nextAttemptAt);

    /// <summary>Requeues a failed email and records the administrator who requested the retry.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="id">Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> RetryFailedAsync(IUnitOfWork unitOfWork, Guid id, Guid actorUserId);

    /// <summary>Returns recent queued messages with their delivery status.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="take">Take.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Notifications.OrderEmail>> GetRecentAsync(IUnitOfWork unitOfWork, int take);

    /// <summary>Pages the order emails of the outbox; search, filters, order and one page come from one procedure that also counts the matches.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="page">Validated page, search text and sort.</param>
    /// <param name="status">Status filter, or null for every status.</param>
    /// <returns>One page of rows with the total match count.</returns>
    Task<PageResult<Entities.Notifications.OrderEmailPageRecord>> GetPageAsync(IUnitOfWork unitOfWork, PageArguments page, byte? status);

    /// <summary>Reads OrderEmail through its dedicated lookup procedure.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="leaseToken">Unique token belonging to the claimed queue item.</param>
    /// <returns>The matching visible record, or null when it is not available.</returns>
    Task<Entities.Notifications.OrderEmail?> GetClaimedAsync(IUnitOfWork unitOfWork, Guid leaseToken);
}
