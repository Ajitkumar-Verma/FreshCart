using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Contracts;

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

    /// <summary>Returns one page of categories for the admin catalog, including inactive and soft-deleted ones, searched and sorted by an allowed key.</summary>
    /// <param name="request">Page, page size, query, sort and direction.</param>
    /// <returns>The page with the total number of matching categories.</returns>
    /// <exception cref="FreshCart.Common.Exceptions.ValidationAppException">The paging values, the sort key or the direction are not allowed.</exception>
    Task<PageResult<DTOs.Catalog.Category>> GetManagementPageAsync(SortablePageRequest request);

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
