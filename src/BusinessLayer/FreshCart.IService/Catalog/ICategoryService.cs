using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;

namespace FreshCart.IService.Catalog;
public interface ICategoryService
{
    /// <summary>Returns active categories ordered for storefront display.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Catalog.Category>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns active and inactive categories for the admin catalog.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Catalog.Category>> GetAllForManagementAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns one active category by its identifier or raises not found.</summary>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.Category> GetByIdAsync(Guid categoryId, CancellationToken cancellationToken = default);

    /// <summary>Creates an active category after checking its slug and optional parent.</summary>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.Category> CreateAsync(DTOs.Catalog.CategoryInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates a category and its audit fields.</summary>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.Category> UpdateAsync(Guid categoryId, DTOs.Catalog.CategoryInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Activates or deactivates a category without deleting it.</summary>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="isActive">Is Active.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.Category> SetActivationAsync(Guid categoryId, bool isActive, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Restores a soft-deleted category.</summary>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.Category> RestoreAsync(Guid categoryId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes a category so historical product references remain intact.</summary>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid categoryId, Guid actorUserId, CancellationToken cancellationToken = default);
}
