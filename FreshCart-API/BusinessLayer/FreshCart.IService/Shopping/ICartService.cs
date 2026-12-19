using DTOs = FreshCart.Common.Dto;
namespace FreshCart.IService.Shopping;
/// <summary>Manages the authenticated customer's shopping cart.</summary>
public interface ICartService
{
    /// <summary>Returns the authenticated user's cart, creating an empty cart if needed.</summary>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Shopping.Cart> GetAsync(Guid userId);

    /// <summary>Adds the requested quantity of a public active product variant to the cart.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="productVariantId">Product Variant Id.</param>
    /// <param name="request">Request.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Shopping.Cart> AddItemAsync(Guid userId, Guid productVariantId, DTOs.Shopping.CartItemInput request);

    /// <summary>Sets the quantity of one item in the authenticated user's cart.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="productVariantId">Product Variant Id.</param>
    /// <param name="request">Request.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Shopping.Cart> UpdateItemAsync(Guid userId, Guid productVariantId, DTOs.Shopping.CartItemInput request);

    /// <summary>Soft-deletes one item from the authenticated user's cart.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="productVariantId">Product Variant Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Shopping.Cart> RemoveItemAsync(Guid userId, Guid productVariantId);
}
