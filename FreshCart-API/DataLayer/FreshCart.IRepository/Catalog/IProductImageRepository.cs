using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Persistence;

namespace FreshCart.IRepository.Catalog;
public interface IProductImageRepository
{
    /// <summary>Lists non-deleted image metadata for a product.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="productId">Product Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Catalog.ProductImage>> GetByProductAsync(IUnitOfWork unitOfWork, Guid productId);

    /// <summary>Finds one image metadata row by product and image identifiers.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="productId">Product Id.</param>
    /// <param name="imageId">Image Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.ProductImage?> GetByIdAsync(IUnitOfWork unitOfWork, Guid productId, Guid imageId);

    /// <summary>Inserts one product image metadata row.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="image">Image.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> CreateAsync(IUnitOfWork unitOfWork, Entities.Catalog.ProductImage image, Guid actorUserId);

    /// <summary>Updates one product image metadata row.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="image">Image.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> UpdateAsync(IUnitOfWork unitOfWork, Entities.Catalog.ProductImage image, Guid actorUserId);

    /// <summary>Soft-deletes one product image metadata row.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="productId">Product Id.</param>
    /// <param name="imageId">Image Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteAsync(IUnitOfWork unitOfWork, Guid productId, Guid imageId, Guid actorUserId);
}
