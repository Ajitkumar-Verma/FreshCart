using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Catalog;
using System.Data;
using FreshCart.Common.Contracts;

namespace FreshCart.Repository.Catalog;
public class CategoryRepository : ICategoryRepository
{
    public async Task<IReadOnlyList<Entities.Catalog.Category>> GetAllAsync(IUnitOfWork unitOfWork)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Catalog.Category>(
            StoredProcedures.CatalogCategoryGetAll,
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<IReadOnlyList<Entities.Catalog.Category>> GetAllForManagementAsync(IUnitOfWork unitOfWork)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Catalog.Category>(
            StoredProcedures.CatalogCategoryGetAllForManagement,
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public Task<PageResult<Entities.Catalog.Category>> GetManagementPageAsync(IUnitOfWork unitOfWork, PageArguments page)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Catalog.Category>(unitOfWork, StoredProcedures.CatalogCategoryGetManagementPage, page);
    }

    public async Task<Entities.Catalog.Category?> GetByIdAsync(IUnitOfWork unitOfWork, Guid categoryId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Catalog.Category>(
            StoredProcedures.CatalogCategoryGetById,
            new
            {
                CategoryId = categoryId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<Entities.Catalog.Category?> GetByIdForManagementAsync(IUnitOfWork unitOfWork, Guid categoryId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Catalog.Category>(
            StoredProcedures.CatalogCategoryGetByIdForManagement,
            new
            {
                CategoryId = categoryId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<Entities.Catalog.Category?> GetBySlugAsync(IUnitOfWork unitOfWork, string slug)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Catalog.Category>(
            StoredProcedures.CatalogCategoryGetBySlug,
            new
            {
                Slug = slug
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> RestoreAsync(IUnitOfWork unitOfWork, Entities.Catalog.Category category, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.CatalogCategoryRestore,
            new
            {
                category.Id,
                category.ParentCategoryId,
                category.Name,
                category.Slug,
                category.IsActive,
                category.SortOrder,
                UpdatedBy = actorUserId
            }
        );
    }

    public async Task<bool> SetActivationAsync(IUnitOfWork unitOfWork, Guid categoryId, bool isActive, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.CatalogCategorySetActivation,
            new
            {
                CategoryId = categoryId,
                IsActive = isActive,
                UpdatedBy = actorUserId
            }
        );
    }

    public async Task<bool> ExistsAsync(IUnitOfWork unitOfWork, Guid categoryId)
    {
        return await unitOfWork.Connection.QuerySingleAsync<bool>(
            StoredProcedures.CatalogCategoryExists,
            new
            {
                CategoryId = categoryId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> CreateAsync(IUnitOfWork unitOfWork, Entities.Catalog.Category category, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.CatalogCategoryCreate,
            new
            {
                category.Id,
                category.ParentCategoryId,
                category.Name,
                category.Slug,
                category.IsActive,
                category.SortOrder,
                CreatedBy = actorUserId
            }
        );
    }

    public async Task<bool> UpdateAsync(IUnitOfWork unitOfWork, Entities.Catalog.Category category, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.CatalogCategoryUpdate,
            new
            {
                category.Id,
                category.ParentCategoryId,
                category.Name,
                category.Slug,
                category.IsActive,
                category.SortOrder,
                UpdatedBy = actorUserId
            }
        );
    }

    public async Task<bool> SoftDeleteAsync(IUnitOfWork unitOfWork, Guid categoryId, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.CatalogCategorySoftDelete,
            new
            {
                CategoryId = categoryId,
                DeletedBy = actorUserId
            }
        );
    }
}
