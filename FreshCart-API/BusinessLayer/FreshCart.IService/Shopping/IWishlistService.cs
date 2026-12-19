using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Contracts;
namespace FreshCart.IService.Shopping;
/// <summary>Manages a customer's wishlists, items and reminders.</summary>
public interface IWishlistService
{
    /// <summary>Configures or clears an optional owned basket reminder without creating an order.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="request">Request.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Shopping.Wishlist> SetReminderAsync(Guid userId, Guid wishlistId, DTOs.Shopping.WishlistReminderInput request);

    /// <summary>Acknowledges an expected reminder once and advances its optional recurrence.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="request">Request.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Shopping.Wishlist> CompleteReminderAsync(Guid userId, Guid wishlistId, DTOs.Shopping.WishlistReminderInput request);

    /// <summary>Returns active wishlists belonging to a user.</summary>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Shopping.Wishlist>> GetAllAsync(Guid userId);

    /// <summary>Creates a named wishlist for a user.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="request">Request.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Shopping.Wishlist> CreateAsync(Guid userId, DTOs.Shopping.WishlistInput request);

    /// <summary>Returns one wishlist owned by the user or raises not found.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Shopping.Wishlist> GetByIdAsync(Guid userId, Guid wishlistId);

    /// <summary>Renames one wishlist owned by the user.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="request">Request.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Shopping.Wishlist> UpdateAsync(Guid userId, Guid wishlistId, DTOs.Shopping.WishlistInput request);

    /// <summary>Soft-deletes one wishlist owned by the user.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid userId, Guid wishlistId);

    /// <summary>Returns public product details saved in a user's wishlist.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Shopping.WishlistItem>> GetItemsAsync(Guid userId, Guid wishlistId);

    /// <summary>Adds a visible product to a wishlist or restores its previous soft-deleted entry.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="productId">Product Id.</param>
    /// <returns>The operation result.</returns>
    Task AddItemAsync(Guid userId, Guid wishlistId, Guid productId);

    /// <summary>Updates a saved product quantity for a user's wishlist.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="productId">Product Id.</param>
    /// <param name="request">Request.</param>
    /// <returns>The operation result.</returns>
    Task UpdateItemQuantityAsync(Guid userId, Guid wishlistId, Guid productId, DTOs.Shopping.WishlistItemInput request);

    /// <summary>Soft-deletes one product entry from a user's wishlist.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="wishlistId">Wishlist Id.</param>
    /// <param name="productId">Product Id.</param>
    /// <returns>The operation result.</returns>
    Task RemoveItemAsync(Guid userId, Guid wishlistId, Guid productId);

    /// <summary>Pages the signed-in user's wishlists with server-side search and sorting.</summary>
    /// <param name="userId">Owner of the wishlists.</param>
    /// <param name="request">Page, page size, query, sort, direction.</param>
    /// <returns>One page of wishlists with the total number of matches.</returns>
    /// <exception cref="FreshCart.Common.Exceptions.ValidationAppException">The paging values, the sort key, the direction or a filter are not allowed.</exception>
    Task<PageResult<DTOs.Shopping.Wishlist>> GetPageAsync(Guid userId, SortablePageRequest request);

    /// <summary>Pages the currently visible products saved in one of the signed-in user's wishlists with server-side search and sorting.</summary>
    /// <param name="userId">Owner of the wishlist.</param>
    /// <param name="wishlistId">Wishlist whose products are paged.</param>
    /// <param name="request">Page, page size, query, sort, direction.</param>
    /// <returns>One page of saved products with the total number of matches.</returns>
    /// <exception cref="FreshCart.Common.Exceptions.ValidationAppException">The paging values, the sort key, the direction or a filter are not allowed.</exception>
    Task<PageResult<DTOs.Shopping.WishlistItem>> GetItemsPageAsync(Guid userId, Guid wishlistId, SortablePageRequest request);
}
