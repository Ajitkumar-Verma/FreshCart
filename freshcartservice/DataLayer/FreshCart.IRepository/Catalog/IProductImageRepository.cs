using Entities = FreshCart.Common.Entities;

namespace FreshCart.IRepository.Catalog;
public interface IProductImageRepository
{
    /// <summary>Lists non-deleted image metadata for a product.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Catalog.ProductImage>> GetByProductAsync(Guid productId, CancellationToken cancellationToken = default);

    /// <summary>Finds one image metadata row by product and image identifiers.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="imageId">Image Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.ProductImage?> GetByIdAsync(Guid productId, Guid imageId, CancellationToken cancellationToken = default);

    /// <summary>Inserts one product image metadata row.</summary>
    /// <param name="image">Image.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> CreateAsync(Entities.Catalog.ProductImage image, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates one product image metadata row.</summary>
    /// <param name="image">Image.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> UpdateAsync(Entities.Catalog.ProductImage image, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes one product image metadata row.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="imageId">Image Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteAsync(Guid productId, Guid imageId, Guid actorUserId, CancellationToken cancellationToken = default);
}
