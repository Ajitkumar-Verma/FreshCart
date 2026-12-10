using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Catalog;
using System.Data;

namespace FreshCart.Repository.Catalog;
public sealed class ProductImageRepository(IUnitOfWork unitOfWork) : IProductImageRepository
{
    public async Task<IReadOnlyList<Entities.Catalog.ProductImage>> GetByProductAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogProductImageGetByProduct, parameters: new { ProductId = productId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<Entities.Catalog.ProductImage>(command)).AsList();
        }, cancellationToken);
    }

    public async Task<Entities.Catalog.ProductImage?> GetByIdAsync(Guid productId, Guid imageId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogProductImageGetById, parameters: new { ProductId = productId, ImageId = imageId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Catalog.ProductImage>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Catalog.ProductImage> CreateAsync(Entities.Catalog.ProductImage image, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogProductImageCreate, parameters: new { image.Id, image.ProductId, image.ImageUrl, image.AltText, image.SortOrder, CreatedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<Entities.Catalog.ProductImage>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Catalog.ProductImage?> UpdateAsync(Entities.Catalog.ProductImage image, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogProductImageUpdate, parameters: new { image.Id, image.ProductId, image.ImageUrl, image.AltText, image.SortOrder, UpdatedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Catalog.ProductImage>(command);
        }, cancellationToken);
    }

    public async Task<bool> SoftDeleteAsync(Guid productId, Guid imageId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogProductImageSoftDelete, parameters: new { ProductId = productId, ImageId = imageId, DeletedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<bool>(command);
        }, cancellationToken);
    }
}
