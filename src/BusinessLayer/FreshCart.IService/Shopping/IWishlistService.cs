using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
namespace FreshCart.IService.Shopping;
public interface IWishlistService
{
    /// <summary>Configures or clears an optional owned basket reminder without creating an order.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.Wishlist> SetReminderAsync(Guid userId, Guid wishlistId, DTOs.Shopping.WishlistReminderInput request, CancellationToken cancellationToken = default);

    /// <summary>Acknowledges an expected reminder once and advances its optional recurrence.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.Wishlist> CompleteReminderAsync(Guid userId, Guid wishlistId, DTOs.Shopping.WishlistReminderInput request, CancellationToken cancellationToken = default);

    /// <summary>Returns active wishlists belonging to a user.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Shopping.Wishlist>> GetAllAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Creates a named wishlist for a user.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.Wishlist> CreateAsync(Guid userId, DTOs.Shopping.WishlistInput request, CancellationToken cancellationToken = default);

    /// <summary>Returns one wishlist owned by the user or raises not found.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.Wishlist> GetByIdAsync(Guid userId, Guid wishlistId, CancellationToken cancellationToken = default);

    /// <summary>Renames one wishlist owned by the user.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.Wishlist> UpdateAsync(Guid userId, Guid wishlistId, DTOs.Shopping.WishlistInput request, CancellationToken cancellationToken = default);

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
    Task<IReadOnlyList<Entities.Shopping.WishlistItem>> GetItemsAsync(Guid userId, Guid wishlistId, CancellationToken cancellationToken = default);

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
    Task UpdateItemQuantityAsync(Guid userId, Guid wishlistId, Guid productId, DTOs.Shopping.WishlistItemInput request, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes one product entry from a user's wishlist.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="productId">Product Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task RemoveItemAsync(Guid userId, Guid wishlistId, Guid productId, CancellationToken cancellationToken = default);
}
