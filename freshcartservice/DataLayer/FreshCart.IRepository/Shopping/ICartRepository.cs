using Entities = FreshCart.Common.Entities;
namespace FreshCart.IRepository.Shopping;
public interface ICartRepository
{
    /// <summary>Finds the active cart belonging to a user.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.Cart?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Inserts an empty cart row for a user.</summary>
    /// <param name="cartId">Cart Id.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreateAsync(Guid cartId, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Returns the current active cart items with current prices and availability.</summary>
    /// <param name="cartId">Cart Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Shopping.CartItem>> GetItemsAsync(Guid cartId, CancellationToken cancellationToken = default);

    /// <summary>Finds a cart item by cart and variant, including soft-deleted rows.</summary>
    /// <param name="cartId">Cart Id.</param>
    /// <param name="productVariantId">Product Variant Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.CartItem?> GetItemByVariantAsync(Guid cartId, Guid productVariantId, CancellationToken cancellationToken = default);

    /// <summary>Inserts one cart item row.</summary>
    /// <param name="itemId">Item Id.</param>
    /// <param name="cartId">Cart Id.</param>
    /// <param name="productVariantId">Product Variant Id.</param>
    /// <param name="quantity">Quantity.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreateItemAsync(Guid itemId, Guid cartId, Guid productVariantId, decimal quantity, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Updates or restores one cart item row.</summary>
    /// <param name="itemId">Item Id.</param>
    /// <param name="quantity">Quantity.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task UpdateItemAsync(Guid itemId, decimal quantity, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes one cart item belonging to the user's cart.</summary>
    /// <param name="cartId">Cart Id.</param>
    /// <param name="productVariantId">Product Variant Id.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteItemAsync(Guid cartId, Guid productVariantId, Guid userId, CancellationToken cancellationToken = default);
}
