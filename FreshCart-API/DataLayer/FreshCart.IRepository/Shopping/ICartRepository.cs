using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Persistence;
namespace FreshCart.IRepository.Shopping;
public interface ICartRepository
{
    /// <summary>Finds the active cart belonging to a user.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.Cart?> GetByUserIdAsync(IUnitOfWork unitOfWork, Guid userId);

    /// <summary>Inserts an empty cart row for a user.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="cartId">Cart Id.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task CreateAsync(IUnitOfWork unitOfWork, Guid cartId, Guid userId);

    /// <summary>Returns the current active cart items with current prices and availability.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="cartId">Cart Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Shopping.CartItem>> GetItemsAsync(IUnitOfWork unitOfWork, Guid cartId);

    /// <summary>Finds a cart item by cart and variant, including soft-deleted rows.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="cartId">Cart Id.</param>
    /// <param name="productVariantId">Product Variant Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.CartItem?> GetItemByVariantAsync(IUnitOfWork unitOfWork, Guid cartId, Guid productVariantId);

    /// <summary>Inserts one cart item row.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="itemId">Item Id.</param>
    /// <param name="cartId">Cart Id.</param>
    /// <param name="productVariantId">Product Variant Id.</param>
    /// <param name="quantity">Quantity.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task CreateItemAsync(IUnitOfWork unitOfWork, Guid itemId, Guid cartId, Guid productVariantId, decimal quantity, Guid userId);

    /// <summary>Updates or restores one cart item row.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="itemId">Item Id.</param>
    /// <param name="quantity">Quantity.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task UpdateItemAsync(IUnitOfWork unitOfWork, Guid itemId, decimal quantity, Guid userId);

    /// <summary>Soft-deletes one cart item belonging to the user's cart.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="cartId">Cart Id.</param>
    /// <param name="productVariantId">Product Variant Id.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteItemAsync(IUnitOfWork unitOfWork, Guid cartId, Guid productVariantId, Guid userId);
}
