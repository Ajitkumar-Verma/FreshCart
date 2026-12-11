using Entities = FreshCart.Common.Entities;
namespace FreshCart.IRepository.Shopping;
public interface IWishlistRepository
{
    /// <summary>Sets or clears an owned reminder, optionally matching the date being acknowledged.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="reminderOn">Reminder On.</param>
    /// <param name="repeatDays">Repeat Days.</param>
    /// <param name="expectedReminderOn">Expected Reminder On.</param>
    /// <param name="requireExpected">Require Expected.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task SetReminderAsync(Guid userId, Guid wishlistId, DateOnly? reminderOn, int? repeatDays, DateOnly? expectedReminderOn, bool requireExpected, CancellationToken cancellationToken = default);

    /// <summary>Returns active wishlists owned by a user.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Shopping.Wishlist>> GetAllAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Finds one active wishlist owned by a user.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.Wishlist?> GetByIdAsync(Guid userId, Guid wishlistId, CancellationToken cancellationToken = default);

    /// <summary>Finds a wishlist name, including soft-deleted rows, to enforce the unique owner/name key.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="name">Name.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.Wishlist?> GetByNameAsync(Guid userId, string name, CancellationToken cancellationToken = default);

    /// <summary>Inserts one wishlist.</summary>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="name">Name.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreateAsync(Guid wishlistId, Guid userId, string name, CancellationToken cancellationToken = default);

    /// <summary>Updates the name of one active wishlist.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="name">Name.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task UpdateAsync(Guid userId, Guid wishlistId, string name, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes one active wishlist owned by a user.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteAsync(Guid userId, Guid wishlistId, CancellationToken cancellationToken = default);

    /// <summary>Returns public product details for active entries in a wishlist.</summary>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Shopping.WishlistItem>> GetItemsAsync(Guid wishlistId, CancellationToken cancellationToken = default);

    /// <summary>Finds a wishlist entry for a product, including soft-deleted entries.</summary>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="productId">Product Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Guid?> GetItemIdAsync(Guid wishlistId, Guid productId, CancellationToken cancellationToken = default);

    /// <summary>Inserts one product entry into a wishlist.</summary>
    /// <param name="itemId">Item Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="productId">Product Id.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreateItemAsync(Guid itemId, Guid wishlistId, Guid productId, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Updates the saved quantity for one active wishlist item.</summary>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="productId">Product Id.</param>
    /// <param name="quantity">Quantity.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> UpdateItemQuantityAsync(Guid wishlistId, Guid productId, decimal quantity, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Restores one previously removed wishlist entry.</summary>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="productId">Product Id.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task RestoreItemAsync(Guid wishlistId, Guid productId, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes one active wishlist entry.</summary>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="productId">Product Id.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteItemAsync(Guid wishlistId, Guid productId, Guid userId, CancellationToken cancellationToken = default);
}
