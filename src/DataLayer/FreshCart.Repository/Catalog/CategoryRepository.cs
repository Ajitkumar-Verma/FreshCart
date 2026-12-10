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
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogCategoryGetAll, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<Entities.Catalog.Category>(command)).AsList();
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Catalog.Category>> GetAllForManagementAsync(CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogCategoryGetAllForManagement, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<Entities.Catalog.Category>(command)).AsList();
        }, cancellationToken);
    }

    public async Task<Entities.Catalog.Category?> GetByIdAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogCategoryGetById, parameters: new { CategoryId = categoryId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Catalog.Category>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Catalog.Category?> GetByIdForManagementAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogCategoryGetByIdForManagement, parameters: new { CategoryId = categoryId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Catalog.Category>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Catalog.Category?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogCategoryGetBySlug, parameters: new { Slug = slug }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Catalog.Category>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Catalog.Category?> RestoreAsync(Entities.Catalog.Category category, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogCategoryRestore, parameters: new { category.Id, category.ParentCategoryId, category.Name, category.Slug, category.IsActive, category.SortOrder, UpdatedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Catalog.Category>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Catalog.Category?> SetActivationAsync(Guid categoryId, bool isActive, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogCategorySetActivation, parameters: new { CategoryId = categoryId, IsActive = isActive, UpdatedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Catalog.Category>(command);
        }, cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogCategoryExists, parameters: new { CategoryId = categoryId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<bool>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Catalog.Category> CreateAsync(Entities.Catalog.Category category, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogCategoryCreate, parameters: new { category.Id, category.ParentCategoryId, category.Name, category.Slug, category.IsActive, category.SortOrder, CreatedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<Entities.Catalog.Category>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Catalog.Category?> UpdateAsync(Entities.Catalog.Category category, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogCategoryUpdate, parameters: new { category.Id, category.ParentCategoryId, category.Name, category.Slug, category.IsActive, category.SortOrder, UpdatedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Catalog.Category>(command);
        }, cancellationToken);
    }

    public async Task<bool> SoftDeleteAsync(Guid categoryId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogCategorySoftDelete, parameters: new { CategoryId = categoryId, DeletedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return await connection.QuerySingleAsync<bool>(command);
        }, cancellationToken);
    }
}
