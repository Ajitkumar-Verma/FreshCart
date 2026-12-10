using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;

namespace FreshCart.IService.Catalog;
public interface IProductImageService
{
    /// <summary>Lists active images for a public product.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Catalog.ProductImage>> GetByProductAsync(Guid productId, CancellationToken cancellationToken = default);

    /// <summary>Adds image metadata to a product managed by the caller.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.ProductImage> CreateAsync(Guid productId, DTOs.Catalog.ProductImageInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates image metadata for a product managed by the caller.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="imageId">Image Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.ProductImage> UpdateAsync(Guid productId, Guid imageId, DTOs.Catalog.ProductImageInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes one product image metadata row.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="imageId">Image Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid productId, Guid imageId, Guid actorUserId, CancellationToken cancellationToken = default);
}
