using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Persistence;
using FreshCart.Common.Contracts;
namespace FreshCart.IRepository.Shopping;
public interface IWishlistRepository
{
    /// <summary>Sets or clears an owned reminder, optionally matching the date being acknowledged.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="reminderOn">Reminder On.</param>
    /// <param name="repeatDays">Repeat Days.</param>
    /// <param name="expectedReminderOn">Expected Reminder On.</param>
    /// <param name="requireExpected">Require Expected.</param>
    /// <returns>The operation result.</returns>
    Task SetReminderAsync(IUnitOfWork unitOfWork, Guid userId, Guid wishlistId, DateOnly? reminderOn, int? repeatDays, DateOnly? expectedReminderOn, bool requireExpected);

    /// <summary>Returns active wishlists owned by a user.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Shopping.Wishlist>> GetAllAsync(IUnitOfWork unitOfWork, Guid userId);

    /// <summary>Finds one active wishlist owned by a user.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.Wishlist?> GetByIdAsync(IUnitOfWork unitOfWork, Guid userId, Guid wishlistId);

    /// <summary>Finds a wishlist name, including soft-deleted rows, to enforce the unique owner/name key.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="name">Name.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.Wishlist?> GetByNameAsync(IUnitOfWork unitOfWork, Guid userId, string name);

    /// <summary>Inserts one wishlist.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="name">Name.</param>
    /// <returns>The operation result.</returns>
    Task CreateAsync(IUnitOfWork unitOfWork, Guid wishlistId, Guid userId, string name);

    /// <summary>Updates the name of one active wishlist.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="name">Name.</param>
    /// <returns>The operation result.</returns>
    Task UpdateAsync(IUnitOfWork unitOfWork, Guid userId, Guid wishlistId, string name);

    /// <summary>Soft-deletes one active wishlist owned by a user.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteAsync(IUnitOfWork unitOfWork, Guid userId, Guid wishlistId);

    /// <summary>Returns public product details for active entries in a wishlist.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Shopping.WishlistItem>> GetItemsAsync(IUnitOfWork unitOfWork, Guid wishlistId);

    /// <summary>Finds a wishlist entry for a product, including soft-deleted entries.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="productId">Product Id.</param>
    /// <returns>The operation result.</returns>
    Task<Guid?> GetItemIdAsync(IUnitOfWork unitOfWork, Guid wishlistId, Guid productId);

    /// <summary>Inserts one product entry into a wishlist.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="itemId">Item Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="productId">Product Id.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task CreateItemAsync(IUnitOfWork unitOfWork, Guid itemId, Guid wishlistId, Guid productId, Guid userId);

    /// <summary>Updates the saved quantity for one active wishlist item.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="productId">Product Id.</param>
    /// <param name="quantity">Quantity.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> UpdateItemQuantityAsync(IUnitOfWork unitOfWork, Guid wishlistId, Guid productId, decimal quantity, Guid userId);

    /// <summary>Restores one previously removed wishlist entry.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="productId">Product Id.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task RestoreItemAsync(IUnitOfWork unitOfWork, Guid wishlistId, Guid productId, Guid userId);

    /// <summary>Soft-deletes one active wishlist entry.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="productId">Product Id.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteItemAsync(IUnitOfWork unitOfWork, Guid wishlistId, Guid productId, Guid userId);

    /// <summary>Returns one page of the signed-in user's wishlists and the total number of matches.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="userId">Owner of the wishlists.</param>
    /// <param name="page">The checked paging, search and sort values.</param>
    /// <returns>The page; <c>TotalCount</c> is 0 when the page is past the last row.</returns>
    Task<PageResult<Entities.Shopping.WishlistPageRecord>> GetPageAsync(IUnitOfWork unitOfWork, Guid userId, PageArguments page);

    /// <summary>Returns one page of the currently visible products saved in one of the signed-in user's wishlists and the total number of matches.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="wishlistId">Wishlist whose products are paged.</param>
    /// <param name="page">The checked paging, search and sort values.</param>
    /// <returns>The page; <c>TotalCount</c> is 0 when the page is past the last row.</returns>
    Task<PageResult<Entities.Shopping.WishlistItemPageRecord>> GetItemsPageAsync(IUnitOfWork unitOfWork, Guid wishlistId, PageArguments page);
}
