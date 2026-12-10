using FreshCart.Common.Notifications;

namespace FreshCart.IRepository.Notifications;

public interface IOrderEmailRepository
{
    /// <summary>Creates an email in the outbox using the current transaction.</summary>
    Task CreateAsync(OrderEmail email, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Creates the customer's inbox notification using the current transaction.</summary>
    Task CreateInboxAsync(OrderEmail email, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Atomically leases the oldest eligible email, preserving order within a customer order.</summary>
    Task<OrderEmail?> ClaimAsync(Guid leaseToken, int leaseSeconds, CancellationToken cancellationToken = default);

    /// <summary>Updates delivery state only when the caller still owns the lease.</summary>
    Task CompleteAsync(Guid id, Guid leaseToken, byte status, DateTime nextAttemptAt, CancellationToken cancellationToken = default);

    /// <summary>Requeues a failed email and records the administrator who requested the retry.</summary>
    Task<bool> RetryFailedAsync(Guid id, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Returns recent queued messages with their delivery status.</summary>
    Task<IReadOnlyList<OrderEmail>> GetRecentAsync(int take, CancellationToken cancellationToken = default);
}

