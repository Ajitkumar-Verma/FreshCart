using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Persistence;
namespace FreshCart.IRepository.Shopping;
public interface IProductAlertRepository
{
    /// <summary>Returns subscriptions belonging to the authenticated customer.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Shopping.ProductAlert>> GetMineAsync(IUnitOfWork unitOfWork, Guid userId);

    /// <summary>Reads the current public price and branch-stock state for a pack.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="variantId">Variant Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.ProductAlert?> GetStateAsync(IUnitOfWork unitOfWork, Guid variantId);

    /// <summary>Locks one due subscription inside the caller's transaction.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="now">Now.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.ProductAlert?> GetDueAsync(IUnitOfWork unitOfWork, DateTime now);

    /// <summary>Creates an opt-in subscription with its observation baseline.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="alert">Alert.</param>
    /// <returns>The operation result.</returns>
    Task CreateAsync(IUnitOfWork unitOfWork, Entities.Shopping.ProductAlert alert);

    /// <summary>Changes an owned subscription and resets its observation baseline.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="alert">Alert.</param>
    /// <returns>The operation result.</returns>
    Task UpdateAsync(IUnitOfWork unitOfWork, Entities.Shopping.ProductAlert alert);

    /// <summary>Deletes one owned pack subscription.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="variantId">Variant Id.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(IUnitOfWork unitOfWork, Guid userId, Guid variantId);

    /// <summary>Deletes all of the customer's alert preferences.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAllAsync(IUnitOfWork unitOfWork, Guid userId);

    /// <summary>Advances a checked subscription and records any notification time.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="alert">Alert.</param>
    /// <param name="nextCheckOn">Next Check On.</param>
    /// <param name="notifiedOn">Notified On.</param>
    /// <returns>The operation result.</returns>
    Task ObserveAsync(IUnitOfWork unitOfWork, Entities.Shopping.ProductAlert alert, DateTime nextCheckOn, DateTime? notifiedOn);

    /// <summary>Creates one product-linked inbox alert in the caller's transaction.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="id">Id.</param>
    /// <param name="alert">Alert.</param>
    /// <param name="title">Title.</param>
    /// <param name="message">Message.</param>
    /// <returns>The operation result.</returns>
    Task NotifyAsync(IUnitOfWork unitOfWork, Guid id, Entities.Shopping.ProductAlert alert, string title, string message);
}
