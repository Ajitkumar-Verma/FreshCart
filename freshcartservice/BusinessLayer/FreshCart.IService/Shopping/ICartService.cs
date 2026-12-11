using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
namespace FreshCart.IService.Shopping;
public interface ICartService
{
    /// <summary>Returns the authenticated user's cart, creating an empty cart if needed.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.Cart> GetAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Adds the requested quantity of a public active product variant to the cart.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="productVariantId">Product Variant Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.Cart> AddItemAsync(Guid userId, Guid productVariantId, DTOs.Shopping.CartItemInput request, CancellationToken cancellationToken = default);

    /// <summary>Sets the quantity of one item in the authenticated user's cart.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="productVariantId">Product Variant Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.Cart> UpdateItemAsync(Guid userId, Guid productVariantId, DTOs.Shopping.CartItemInput request, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes one item from the authenticated user's cart.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="productVariantId">Product Variant Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.Cart> RemoveItemAsync(Guid userId, Guid productVariantId, CancellationToken cancellationToken = default);
}
