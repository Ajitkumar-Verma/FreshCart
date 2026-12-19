using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Persistence;
using FreshCart.Common.Contracts;

namespace FreshCart.IRepository.Catalog;
public interface ICategoryRepository
{
    /// <summary>Returns active categories in display order.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Catalog.Category>> GetAllAsync(IUnitOfWork unitOfWork);

    /// <summary>Returns all non-deleted categories for the admin catalog.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Catalog.Category>> GetAllForManagementAsync(IUnitOfWork unitOfWork);

    /// <summary>Returns one page of categories for the admin catalog, including inactive and soft-deleted rows, with the total number of matches.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="page">The checked page, query and sort values.</param>
    /// <returns>The page; <c>TotalCount</c> is 0 when the page is past the last row.</returns>
    Task<PageResult<Entities.Catalog.Category>> GetManagementPageAsync(IUnitOfWork unitOfWork, PageArguments page);

    /// <summary>Finds an active category by identifier.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="categoryId">Category Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.Category?> GetByIdAsync(IUnitOfWork unitOfWork, Guid categoryId);

    /// <summary>Finds a category including inactive and soft-deleted rows.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="categoryId">Category Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.Category?> GetByIdForManagementAsync(IUnitOfWork unitOfWork, Guid categoryId);

    /// <summary>Finds a category by slug to detect duplicate category URLs.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="slug">Slug.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.Category?> GetBySlugAsync(IUnitOfWork unitOfWork, string slug);

    /// <summary>Checks whether an active parent category exists.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="categoryId">Category Id.</param>
    /// <returns>The operation result.</returns>
    Task<bool> ExistsAsync(IUnitOfWork unitOfWork, Guid categoryId);

    /// <summary>Inserts one category and reports whether the write succeeded.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="category">Category.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> CreateAsync(IUnitOfWork unitOfWork, Entities.Catalog.Category category, Guid actorUserId);

    /// <summary>Restores a soft-deleted category and updates its details.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="category">Category.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> RestoreAsync(IUnitOfWork unitOfWork, Entities.Catalog.Category category, Guid actorUserId);

    /// <summary>Sets the active state of a non-deleted category.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="isActive">Is Active.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SetActivationAsync(IUnitOfWork unitOfWork, Guid categoryId, bool isActive, Guid actorUserId);

    /// <summary>Updates one category and reports whether the write succeeded.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="category">Category.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> UpdateAsync(IUnitOfWork unitOfWork, Entities.Catalog.Category category, Guid actorUserId);

    /// <summary>Marks one category as deleted.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteAsync(IUnitOfWork unitOfWork, Guid categoryId, Guid actorUserId);
}
