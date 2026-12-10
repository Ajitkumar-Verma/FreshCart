using Entities = FreshCart.Common.Entities;
namespace FreshCart.IRepository.Shopping;
public interface IProductAlertRepository
{
    /// <summary>Returns subscriptions belonging to the authenticated customer.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Shopping.ProductAlert>> GetMineAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Reads the current public price and branch-stock state for a pack.</summary>
    /// <param name="variantId">Variant Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.ProductAlert?> GetStateAsync(Guid variantId, CancellationToken cancellationToken = default);

    /// <summary>Locks one due subscription inside the caller's transaction.</summary>
    /// <param name="now">Now.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.ProductAlert?> GetDueAsync(DateTime now, CancellationToken cancellationToken = default);

    /// <summary>Creates an opt-in subscription with its observation baseline.</summary>
    /// <param name="alert">Alert.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreateAsync(Entities.Shopping.ProductAlert alert, CancellationToken cancellationToken = default);

    /// <summary>Changes an owned subscription and resets its observation baseline.</summary>
    /// <param name="alert">Alert.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task UpdateAsync(Entities.Shopping.ProductAlert alert, CancellationToken cancellationToken = default);

    /// <summary>Deletes one owned pack subscription.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="variantId">Variant Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid userId, Guid variantId, CancellationToken cancellationToken = default);

    /// <summary>Deletes all of the customer's alert preferences.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAllAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Advances a checked subscription and records any notification time.</summary>
    /// <param name="alert">Alert.</param>
    /// <param name="nextCheckOn">Next Check On.</param>
    /// <param name="notifiedOn">Notified On.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task ObserveAsync(Entities.Shopping.ProductAlert alert, DateTime nextCheckOn, DateTime? notifiedOn, CancellationToken cancellationToken = default);

    /// <summary>Creates one product-linked inbox alert in the caller's transaction.</summary>
    /// <param name="id">Id.</param>
    /// <param name="alert">Alert.</param>
    /// <param name="title">Title.</param>
    /// <param name="message">Message.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task NotifyAsync(Guid id, Entities.Shopping.ProductAlert alert, string title, string message, CancellationToken cancellationToken = default);
}
