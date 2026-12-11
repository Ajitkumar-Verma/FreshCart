using Entities = FreshCart.Common.Entities;

namespace FreshCart.IRepository.Catalog;
public interface ICategoryRepository
{
    /// <summary>Returns active categories in display order.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Catalog.Category>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns all non-deleted categories for the admin catalog.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Catalog.Category>> GetAllForManagementAsync(CancellationToken cancellationToken = default);

    /// <summary>Finds an active category by identifier.</summary>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.Category?> GetByIdAsync(Guid categoryId, CancellationToken cancellationToken = default);

    /// <summary>Finds a category including inactive and soft-deleted rows.</summary>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.Category?> GetByIdForManagementAsync(Guid categoryId, CancellationToken cancellationToken = default);

    /// <summary>Finds a category by slug to detect duplicate category URLs.</summary>
    /// <param name="slug">Slug.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.Category?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);

    /// <summary>Checks whether an active parent category exists.</summary>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<bool> ExistsAsync(Guid categoryId, CancellationToken cancellationToken = default);

    /// <summary>Inserts one category and reports whether the write succeeded.</summary>
    /// <param name="category">Category.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> CreateAsync(Entities.Catalog.Category category, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Restores a soft-deleted category and updates its details.</summary>
    /// <param name="category">Category.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> RestoreAsync(Entities.Catalog.Category category, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Sets the active state of a non-deleted category.</summary>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="isActive">Is Active.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SetActivationAsync(Guid categoryId, bool isActive, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates one category and reports whether the write succeeded.</summary>
    /// <param name="category">Category.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> UpdateAsync(Entities.Catalog.Category category, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Marks one category as deleted.</summary>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteAsync(Guid categoryId, Guid actorUserId, CancellationToken cancellationToken = default);
}
