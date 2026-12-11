using System.Data;
using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using FreshCart.Common.Validation;
using AutoMapper;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Catalog;
using FreshCart.IService.Catalog;

namespace FreshCart.Service.Catalog;
public sealed class CategoryService(
    ICategoryRepository categories,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), ICategoryService
{
    public async Task<IReadOnlyList<Entities.Catalog.Category>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await categories.GetAllAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Catalog.Category>> GetAllForManagementAsync(CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await categories.GetAllForManagementAsync(cancellationToken);
    }

    public async Task<Entities.Catalog.Category> GetByIdAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await categories.GetByIdAsync(categoryId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task<Entities.Catalog.Category> CreateAsync(DTOs.Catalog.CategoryInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var category = BuildCategory(request, UnitOfWork.GeneratePrimaryKey());
        var existing = await categories.GetBySlugAsync(category.Slug, cancellationToken);
        if (existing is not null)
        {
            if (!existing.IsDeleted && !existing.IsActive)
                throw new ConflictAppException(AppErrorCodes.CategoryInactive);
            if (!existing.IsDeleted)
                throw new ConflictAppException(AppErrorCodes.CategoryAlreadyExists);
            category.Id = existing.Id;
            await ValidateAsync(category, existing.Id, cancellationToken);
            if (!existing.IsDeleted)
                return await UpdateCategoryAndReadAsync(category, actorUserId, cancellationToken) ?? throw new NotFoundAppException();

            return await RestoreCategoryAndReadAsync(category, actorUserId, cancellationToken) ?? throw new NotFoundAppException();
        }

        await ValidateAsync(category, null, cancellationToken);

        return await CreateCategoryAndReadAsync(category, actorUserId, cancellationToken);
    }

    public async Task<Entities.Catalog.Category> UpdateAsync(Guid categoryId, DTOs.Catalog.CategoryInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        _ = await GetByIdAsync(categoryId, cancellationToken);
        var category = BuildCategory(request, categoryId);
        await ValidateAsync(category, categoryId, cancellationToken);

        return await UpdateCategoryAndReadAsync(category, actorUserId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task<Entities.Catalog.Category> SetActivationAsync(Guid categoryId, bool isActive, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await SetCategoryActivationAndReadAsync(categoryId, isActive, actorUserId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task<Entities.Catalog.Category> RestoreAsync(Guid categoryId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var category = await categories.GetByIdForManagementAsync(categoryId, cancellationToken) ?? throw new NotFoundAppException();
        if (!category.IsDeleted)
            throw new ConflictAppException(AppErrorCodes.CategoryAlreadyExists);

        return await RestoreCategoryAndReadAsync(category, actorUserId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task DeleteAsync(Guid categoryId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        _ = await GetByIdAsync(categoryId, cancellationToken);
        if (!await categories.SoftDeleteAsync(categoryId, actorUserId, cancellationToken))
            throw new NotFoundAppException();
    }

    private async Task ValidateAsync(Entities.Catalog.Category category, Guid? currentId, CancellationToken cancellationToken)
    {
        if (category.ParentCategoryId == category.Id || (currentId.HasValue && category.ParentCategoryId == currentId))
            throw new ValidationAppException();
        if (category.ParentCategoryId.HasValue && !await categories.ExistsAsync(category.ParentCategoryId.Value, cancellationToken))
            throw new ValidationAppException();
        var existing = await categories.GetBySlugAsync(category.Slug, cancellationToken);
        if (existing is not null && existing.Id != currentId)
            throw new ConflictAppException(AppErrorCodes.CategoryAlreadyExists);
    }

    private Entities.Catalog.Category BuildCategory(DTOs.Catalog.CategoryInput request, Guid id)
    {
        var entity = mapper.Map<DTOs.Catalog.CategoryInput, Entities.Catalog.Category>(request);
        entity.Id = id;

        return entity;
    }

    private async Task<Entities.Catalog.Category?> UpdateCategoryAndReadAsync(Entities.Catalog.Category category, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            _ = Guard.Found(await categories.GetByIdForManagementAsync(category.Id, cancellationToken));

            var changed = await categories.UpdateAsync(category, actorUserId, cancellationToken);
            if (!changed)
            {
                if (ownsTransaction)
                {
                    await UnitOfWork.Save(cancellationToken);
                }

                return null;
            }

            Entities.Catalog.Category? result = Guard.Found(await categories.GetByIdForManagementAsync(category.Id, cancellationToken));

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return result;
        }
        catch
        {
            if (ownsTransaction)
            {
                await UnitOfWork.Rollback();
            }

            throw;
        }
    }

    private async Task<Entities.Catalog.Category> CreateCategoryAndReadAsync(Entities.Catalog.Category category, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            var changed = await categories.CreateAsync(category, actorUserId, cancellationToken);
            if (!changed)
            {
                throw new ConflictAppException();
            }

            Entities.Catalog.Category result = Guard.Found(await categories.GetByIdForManagementAsync(category.Id, cancellationToken));

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return result;
        }
        catch
        {
            if (ownsTransaction)
            {
                await UnitOfWork.Rollback();
            }

            throw;
        }
    }

    private async Task<Entities.Catalog.Category?> SetCategoryActivationAndReadAsync(Guid categoryId, bool isActive, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            _ = Guard.Found(await categories.GetByIdForManagementAsync(categoryId, cancellationToken));

            var changed = await categories.SetActivationAsync(categoryId, isActive, actorUserId, cancellationToken);
            if (!changed)
            {
                if (ownsTransaction)
                {
                    await UnitOfWork.Save(cancellationToken);
                }

                return null;
            }

            Entities.Catalog.Category? result = Guard.Found(await categories.GetByIdForManagementAsync(categoryId, cancellationToken));

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return result;
        }
        catch
        {
            if (ownsTransaction)
            {
                await UnitOfWork.Rollback();
            }

            throw;
        }
    }

    private async Task<Entities.Catalog.Category?> RestoreCategoryAndReadAsync(Entities.Catalog.Category category, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            _ = Guard.Found(await categories.GetByIdForManagementAsync(category.Id, cancellationToken));

            var changed = await categories.RestoreAsync(category, actorUserId, cancellationToken);
            if (!changed)
            {
                if (ownsTransaction)
                {
                    await UnitOfWork.Save(cancellationToken);
                }

                return null;
            }

            Entities.Catalog.Category? result = Guard.Found(await categories.GetByIdForManagementAsync(category.Id, cancellationToken));

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return result;
        }
        catch
        {
            if (ownsTransaction)
            {
                await UnitOfWork.Rollback();
            }

            throw;
        }
    }
}
