using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Notifications;

namespace FreshCart.IRepository.Notifications;
public interface IOrderEmailRepository
{
    /// <summary>Creates an email in the outbox using the current transaction.</summary>
    /// <param name="email">Email.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreateAsync(Entities.Notifications.OrderEmail email, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Creates the customer's inbox notification using the current transaction.</summary>
    /// <param name="email">Email.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreateInboxAsync(Entities.Notifications.OrderEmail email, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Atomically leases the oldest eligible email, preserving order within a customer order.</summary>
    /// <param name="leaseToken">Lease Token.</param>
    /// <param name="leaseSeconds">Lease Seconds.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Notifications.OrderEmail?> ClaimAsync(Guid leaseToken, int leaseSeconds, CancellationToken cancellationToken = default);

    /// <summary>Updates delivery state only when the caller still owns the lease.</summary>
    /// <param name="id">Id.</param>
    /// <param name="leaseToken">Lease Token.</param>
    /// <param name="status">Status.</param>
    /// <param name="nextAttemptAt">Next Attempt At.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CompleteAsync(Guid id, Guid leaseToken, byte status, DateTime nextAttemptAt, CancellationToken cancellationToken = default);

    /// <summary>Requeues a failed email and records the administrator who requested the retry.</summary>
    /// <param name="id">Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<bool> RetryFailedAsync(Guid id, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Returns recent queued messages with their delivery status.</summary>
    /// <param name="take">Take.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Notifications.OrderEmail>> GetRecentAsync(int take, CancellationToken cancellationToken = default);
}
