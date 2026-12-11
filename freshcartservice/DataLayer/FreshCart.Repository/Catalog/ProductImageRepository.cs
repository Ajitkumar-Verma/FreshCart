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
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.CatalogProductImageGetByProduct,
            parameters: new
            {
                ProductId = productId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Catalog.ProductImage>(command)).AsList();
    }

    public async Task<Entities.Catalog.ProductImage?> GetByIdAsync(Guid productId, Guid imageId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.CatalogProductImageGetById,
            parameters: new
            {
                ProductId = productId,
                ImageId = imageId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Catalog.ProductImage>(command);
    }

    public async Task<bool> CreateAsync(Entities.Catalog.ProductImage image, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.CatalogProductImageCreate,
            new
            {
                image.Id,
                image.ProductId,
                image.ImageUrl,
                image.AltText,
                image.SortOrder,
                CreatedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<bool> UpdateAsync(Entities.Catalog.ProductImage image, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.CatalogProductImageUpdate,
            new
            {
                image.Id,
                image.ProductId,
                image.ImageUrl,
                image.AltText,
                image.SortOrder,
                UpdatedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<bool> SoftDeleteAsync(Guid productId, Guid imageId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.CatalogProductImageSoftDelete,
            new
            {
                ProductId = productId,
                ImageId = imageId,
                DeletedBy = actorUserId
            },
            cancellationToken
        );
    }
}
