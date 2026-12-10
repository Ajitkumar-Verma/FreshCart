using FreshCart.Common.Shopping;

namespace FreshCart.IService.Shopping;
public interface IWishlistService
{
    /// <summary>Configures or clears an optional owned basket reminder without creating an order.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Wishlist> SetReminderAsync(Guid userId, Guid wishlistId, WishlistReminderRequest request, CancellationToken cancellationToken = default);

    /// <summary>Acknowledges an expected reminder once and advances its optional recurrence.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Wishlist> CompleteReminderAsync(Guid userId, Guid wishlistId, WishlistReminderRequest request, CancellationToken cancellationToken = default);

    /// <summary>Returns active wishlists belonging to a user.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Wishlist>> GetAllAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Creates a named wishlist for a user.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Wishlist> CreateAsync(Guid userId, WishlistRequest request, CancellationToken cancellationToken = default);

    /// <summary>Returns one wishlist owned by the user or raises not found.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Wishlist> GetByIdAsync(Guid userId, Guid wishlistId, CancellationToken cancellationToken = default);

    /// <summary>Renames one wishlist owned by the user.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Wishlist> UpdateAsync(Guid userId, Guid wishlistId, WishlistRequest request, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes one wishlist owned by the user.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid userId, Guid wishlistId, CancellationToken cancellationToken = default);

    /// <summary>Returns public product details saved in a user's wishlist.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<WishlistItem>> GetItemsAsync(Guid userId, Guid wishlistId, CancellationToken cancellationToken = default);

    /// <summary>Adds a visible product to a wishlist or restores its previous soft-deleted entry.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="productId">Product Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task AddItemAsync(Guid userId, Guid wishlistId, Guid productId, CancellationToken cancellationToken = default);

    /// <summary>Updates a saved product quantity for a user's wishlist.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="productId">Product Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task UpdateItemQuantityAsync(Guid userId, Guid wishlistId, Guid productId, WishlistItemRequest request, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes one product entry from a user's wishlist.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="productId">Product Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task RemoveItemAsync(Guid userId, Guid wishlistId, Guid productId, CancellationToken cancellationToken = default);
}
