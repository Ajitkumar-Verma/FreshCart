using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Catalog;
using System.Data;

namespace FreshCart.Repository.Catalog;
public sealed class CategoryRepository(IUnitOfWork unitOfWork) : ICategoryRepository
{
    public async Task<IReadOnlyList<Entities.Catalog.Category>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.CatalogCategoryGetAll,
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Catalog.Category>(command)).AsList();
    }

    public async Task<IReadOnlyList<Entities.Catalog.Category>> GetAllForManagementAsync(CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.CatalogCategoryGetAllForManagement,
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Catalog.Category>(command)).AsList();
    }

    public async Task<Entities.Catalog.Category?> GetByIdAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.CatalogCategoryGetById,
            parameters: new
            {
                CategoryId = categoryId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Catalog.Category>(command);
    }

    public async Task<Entities.Catalog.Category?> GetByIdForManagementAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.CatalogCategoryGetByIdForManagement,
            parameters: new
            {
                CategoryId = categoryId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Catalog.Category>(command);
    }

    public async Task<Entities.Catalog.Category?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.CatalogCategoryGetBySlug,
            parameters: new
            {
                Slug = slug
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Catalog.Category>(command);
    }

    public async Task<bool> RestoreAsync(Entities.Catalog.Category category, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.CatalogCategoryRestore,
            new
            {
                category.Id,
                category.ParentCategoryId,
                category.Name,
                category.Slug,
                category.IsActive,
                category.SortOrder,
                UpdatedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<bool> SetActivationAsync(Guid categoryId, bool isActive, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.CatalogCategorySetActivation,
            new
            {
                CategoryId = categoryId,
                IsActive = isActive,
                UpdatedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<bool> ExistsAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.CatalogCategoryExists,
            parameters: new
            {
                CategoryId = categoryId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleAsync<bool>(command);
    }

    public async Task<bool> CreateAsync(Entities.Catalog.Category category, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.CatalogCategoryCreate,
            new
            {
                category.Id,
                category.ParentCategoryId,
                category.Name,
                category.Slug,
                category.IsActive,
                category.SortOrder,
                CreatedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<bool> UpdateAsync(Entities.Catalog.Category category, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.CatalogCategoryUpdate,
            new
            {
                category.Id,
                category.ParentCategoryId,
                category.Name,
                category.Slug,
                category.IsActive,
                category.SortOrder,
                UpdatedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<bool> SoftDeleteAsync(Guid categoryId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.CatalogCategorySoftDelete,
            new
            {
                CategoryId = categoryId,
                DeletedBy = actorUserId
            },
            cancellationToken
        );
    }
}
