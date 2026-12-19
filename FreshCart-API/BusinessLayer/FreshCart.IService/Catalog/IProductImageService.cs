using DTOs = FreshCart.Common.Dto;

namespace FreshCart.IService.Catalog;
/// <summary>Reads and manages product images.</summary>
public interface IProductImageService
{
    /// <summary>Lists active images for a public product.</summary>
    /// <param name="productId">Product Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Catalog.ProductImage>> GetByProductAsync(Guid productId);

    /// <summary>Adds image metadata to a product managed by the caller.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Catalog.ProductImage> CreateAsync(Guid productId, DTOs.Catalog.ProductImageInput request, Guid actorUserId);

    /// <summary>Stores an uploaded image file and attaches it to a product managed by the caller; the stored file is removed again when the attach fails.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="request">The decoded image file with its alt text and gallery position.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Catalog.ProductImage> UploadAsync(Guid productId, DTOs.Catalog.ProductImageUpload request, Guid actorUserId);

    /// <summary>Updates image metadata for a product managed by the caller.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="imageId">Image Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Catalog.ProductImage> UpdateAsync(Guid productId, Guid imageId, DTOs.Catalog.ProductImageInput request, Guid actorUserId);

    /// <summary>Soft-deletes one product image metadata row.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="imageId">Image Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid productId, Guid imageId, Guid actorUserId);
}
