using FreshCart.Common.Shopping;

namespace FreshCart.IRepository.Shopping;

public interface IProductAlertRepository
{
    /// <summary>Returns subscriptions belonging to the authenticated customer.</summary>
    Task<IReadOnlyList<ProductAlert>> GetMineAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Reads the current public price and branch-stock state for a pack.</summary>
    Task<ProductAlert?> GetStateAsync(Guid variantId, CancellationToken cancellationToken = default);

    /// <summary>Locks one due subscription inside the caller's transaction.</summary>
    Task<ProductAlert?> GetDueAsync(DateTime now, CancellationToken cancellationToken = default);

    /// <summary>Creates an opt-in subscription with its observation baseline.</summary>
    Task CreateAsync(ProductAlert alert, CancellationToken cancellationToken = default);

    /// <summary>Changes an owned subscription and resets its observation baseline.</summary>
    Task UpdateAsync(ProductAlert alert, CancellationToken cancellationToken = default);

    /// <summary>Deletes one owned pack subscription.</summary>
    Task DeleteAsync(Guid userId, Guid variantId, CancellationToken cancellationToken = default);

    /// <summary>Deletes all of the customer's alert preferences.</summary>
    Task DeleteAllAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Advances a checked subscription and records any notification time.</summary>
    Task ObserveAsync(ProductAlert alert, DateTime nextCheckOn, DateTime? notifiedOn, CancellationToken cancellationToken = default);

    /// <summary>Creates one product-linked inbox alert in the caller's transaction.</summary>
    Task NotifyAsync(Guid id, ProductAlert alert, string title, string message, CancellationToken cancellationToken = default);
}
