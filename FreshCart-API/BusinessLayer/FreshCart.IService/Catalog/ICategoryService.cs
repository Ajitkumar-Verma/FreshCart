using DTOs = FreshCart.Common.Dto;

namespace FreshCart.IService.Catalog;
/// <summary>Reads and manages product categories.</summary>
public interface ICategoryService
{
    /// <summary>Returns active categories ordered for storefront display.</summary>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Catalog.Category>> GetAllAsync();

    /// <summary>Returns active and inactive categories for the admin catalog.</summary>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Catalog.Category>> GetAllForManagementAsync();

    /// <summary>Returns one active category by its identifier or raises not found.</summary>
    /// <param name="categoryId">Category Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Catalog.Category> GetByIdAsync(Guid categoryId);

    /// <summary>Creates an active category after checking its slug and optional parent.</summary>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Catalog.Category> CreateAsync(DTOs.Catalog.CategoryInput request, Guid actorUserId);

    /// <summary>Updates a category and its audit fields.</summary>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Catalog.Category> UpdateAsync(Guid categoryId, DTOs.Catalog.CategoryInput request, Guid actorUserId);

    /// <summary>Activates or deactivates a category without deleting it.</summary>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="isActive">Is Active.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Catalog.Category> SetActivationAsync(Guid categoryId, bool isActive, Guid actorUserId);

    /// <summary>Restores a soft-deleted category.</summary>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Catalog.Category> RestoreAsync(Guid categoryId, Guid actorUserId);

    /// <summary>Soft-deletes a category so historical product references remain intact.</summary>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid categoryId, Guid actorUserId);
}
