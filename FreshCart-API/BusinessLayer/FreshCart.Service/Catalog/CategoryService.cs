using System.Data;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Catalog;
using FreshCart.IService.Catalog;
using FreshCart.Service.Common;
using FreshCart.Common.Contracts;

namespace FreshCart.Service.Catalog;
public sealed class CategoryService(ICoreServices coreServices, ICategoryRepository categories) : ServiceBase(coreServices), ICategoryService
{
    public async Task<IReadOnlyList<DTOs.Catalog.Category>> GetAllAsync()
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        var result = await categories.GetAllAsync(unitOfWork);

        return Mapper.Map<IReadOnlyList<DTOs.Catalog.Category>>(result);
    }

    public async Task<IReadOnlyList<DTOs.Catalog.Category>> GetAllForManagementAsync()
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        var result = await categories.GetAllForManagementAsync(unitOfWork);

        return Mapper.Map<IReadOnlyList<DTOs.Catalog.Category>>(result);
    }

    public async Task<PageResult<DTOs.Catalog.Category>> GetManagementPageAsync(SortablePageRequest request)
    {
        var page = PageArguments.From(request, ListSortKeys.Categories);

        await using var unitOfWork = await InitialiseUnitOfWork();

        var rows = await categories.GetManagementPageAsync(unitOfWork, page);

        return rows.Map(Mapper.Map<DTOs.Catalog.Category>);
    }

    public async Task<DTOs.Catalog.Category> GetByIdAsync(Guid categoryId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        var result = Guard.Found(await categories.GetByIdAsync(unitOfWork, categoryId));

        return Mapper.Map<DTOs.Catalog.Category>(result);
    }

    public async Task<DTOs.Catalog.Category> CreateAsync(DTOs.Catalog.CategoryInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            var category = BuildCategory(request, unitOfWork.GeneratePrimaryKey());

            var existing = await categories.GetBySlugAsync(unitOfWork, category.Slug);
            Entities.Catalog.Category result;
            if (existing is not null)
            {
                Guard.ThrowIf<ConflictAppException>(!existing.IsDeleted && !existing.IsActive, AppErrorCodes.CategoryInactive);
                Guard.ThrowIf<ConflictAppException>(!existing.IsDeleted, AppErrorCodes.CategoryAlreadyExists);

                category.Id = existing.Id;
                await ValidateAsync(unitOfWork, category, existing.Id);

                result = Guard.Found(await RestoreCategoryAndReadAsync(unitOfWork, category, actorUserId));
            }
            else
            {
                await ValidateAsync(unitOfWork, category, null);

                result = await CreateCategoryAndReadAsync(unitOfWork, category, actorUserId);
            }

            await unitOfWork.Save();

            return Mapper.Map<DTOs.Catalog.Category>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Catalog.Category> UpdateAsync(Guid categoryId, DTOs.Catalog.CategoryInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            Guard.Found(await categories.GetByIdAsync(unitOfWork, categoryId));

            var category = BuildCategory(request, categoryId);
            await ValidateAsync(unitOfWork, category, categoryId);

            var result = Guard.Found(await UpdateCategoryAndReadAsync(unitOfWork, category, actorUserId));

            await unitOfWork.Save();

            return Mapper.Map<DTOs.Catalog.Category>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Catalog.Category> SetActivationAsync(Guid categoryId, bool isActive, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            var result = Guard.Found(await SetCategoryActivationAndReadAsync(unitOfWork, categoryId, isActive, actorUserId));

            await unitOfWork.Save();

            return Mapper.Map<DTOs.Catalog.Category>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Catalog.Category> RestoreAsync(Guid categoryId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            var category = Guard.Found(await categories.GetByIdForManagementAsync(unitOfWork, categoryId));
            Guard.ThrowIfNot<ConflictAppException>(category.IsDeleted, AppErrorCodes.CategoryAlreadyExists);

            var result = Guard.Found(await RestoreCategoryAndReadAsync(unitOfWork, category, actorUserId));

            await unitOfWork.Save();

            return Mapper.Map<DTOs.Catalog.Category>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task DeleteAsync(Guid categoryId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();
        try
        {
            Guard.Found(await categories.GetByIdAsync(unitOfWork, categoryId));

            Guard.ThrowIfNot<NotFoundAppException>(await categories.SoftDeleteAsync(unitOfWork, categoryId, actorUserId), AppErrorCodes.NotFound);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    /// <summary>Checks the parent and slug rules of a category inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="category">The category being saved.</param>
    /// <param name="currentId">The identifier of the category being updated, or null when creating.</param>
    private async Task ValidateAsync(IUnitOfWork unitOfWork, Entities.Catalog.Category category, Guid? currentId)
    {
        Guard.ThrowIf<ValidationAppException>(category.ParentCategoryId == category.Id || (currentId.HasValue && category.ParentCategoryId == currentId), AppErrorCodes.Validation);
        Guard.ThrowIf<ValidationAppException>(category.ParentCategoryId.HasValue && !await categories.ExistsAsync(unitOfWork, category.ParentCategoryId.Value), AppErrorCodes.Validation);

        var existing = await categories.GetBySlugAsync(unitOfWork, category.Slug);
        Guard.ThrowIf<ConflictAppException>(existing is not null && existing.Id != currentId, AppErrorCodes.CategoryAlreadyExists);
    }

    /// <summary>Maps a category request to an entity with the given identifier.</summary>
    /// <param name="request">The category request.</param>
    /// <param name="id">The category identifier.</param>
    /// <returns>The category entity.</returns>
    private Entities.Catalog.Category BuildCategory(DTOs.Catalog.CategoryInput request, Guid id)
    {
        var entity = Mapper.Map<DTOs.Catalog.CategoryInput, Entities.Catalog.Category>(request);
        entity.Id = id;

        return entity;
    }

    /// <summary>Updates a category and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="category">The category values to write.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The updated category, or null when nothing changed.</returns>
    private async Task<Entities.Catalog.Category?> UpdateCategoryAndReadAsync(IUnitOfWork unitOfWork, Entities.Catalog.Category category, Guid actorUserId)
    {
        Guard.Found(await categories.GetByIdForManagementAsync(unitOfWork, category.Id));

        var changed = await categories.UpdateAsync(unitOfWork, category, actorUserId);
        if (!changed)
        {
            return null;
        }

        return Guard.Found(await categories.GetByIdForManagementAsync(unitOfWork, category.Id));
    }

    /// <summary>Creates a category and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="category">The category to create.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The created category.</returns>
    private async Task<Entities.Catalog.Category> CreateCategoryAndReadAsync(IUnitOfWork unitOfWork, Entities.Catalog.Category category, Guid actorUserId)
    {
        var changed = await categories.CreateAsync(unitOfWork, category, actorUserId);
        Guard.ThrowIfNot<ConflictAppException>(changed, AppErrorCodes.Conflict);

        return Guard.Found(await categories.GetByIdForManagementAsync(unitOfWork, category.Id));
    }

    /// <summary>Changes the activation flag and reads the category back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="categoryId">The category to change.</param>
    /// <param name="isActive">The new activation flag.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The changed category, or null when nothing changed.</returns>
    private async Task<Entities.Catalog.Category?> SetCategoryActivationAndReadAsync(IUnitOfWork unitOfWork, Guid categoryId, bool isActive, Guid actorUserId)
    {
        Guard.Found(await categories.GetByIdForManagementAsync(unitOfWork, categoryId));

        var changed = await categories.SetActivationAsync(unitOfWork, categoryId, isActive, actorUserId);
        if (!changed)
        {
            return null;
        }

        return Guard.Found(await categories.GetByIdForManagementAsync(unitOfWork, categoryId));
    }

    /// <summary>Restores a deleted category and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="category">The category values to restore.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The restored category, or null when nothing changed.</returns>
    private async Task<Entities.Catalog.Category?> RestoreCategoryAndReadAsync(IUnitOfWork unitOfWork, Entities.Catalog.Category category, Guid actorUserId)
    {
        Guard.Found(await categories.GetByIdForManagementAsync(unitOfWork, category.Id));

        var changed = await categories.RestoreAsync(unitOfWork, category, actorUserId);
        if (!changed)
        {
            return null;
        }

        return Guard.Found(await categories.GetByIdForManagementAsync(unitOfWork, category.Id));
    }
}
