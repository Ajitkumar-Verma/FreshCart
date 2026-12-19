using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Catalog;
using System.Data;

namespace FreshCart.Repository.Catalog;
public class ProductImageRepository : IProductImageRepository
{
    public async Task<IReadOnlyList<Entities.Catalog.ProductImage>> GetByProductAsync(IUnitOfWork unitOfWork, Guid productId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Catalog.ProductImage>(
            StoredProcedures.CatalogProductImageGetByProduct,
            new
            {
                ProductId = productId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Entities.Catalog.ProductImage?> GetByIdAsync(IUnitOfWork unitOfWork, Guid productId, Guid imageId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Catalog.ProductImage>(
            StoredProcedures.CatalogProductImageGetById,
            new
            {
                ProductId = productId,
                ImageId = imageId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> CreateAsync(IUnitOfWork unitOfWork, Entities.Catalog.ProductImage image, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.CatalogProductImageCreate,
            new
            {
                image.Id,
                image.ProductId,
                image.ImageUrl,
                image.AltText,
                image.SortOrder,
                CreatedBy = actorUserId
            }
        );
    }

    public async Task<bool> UpdateAsync(IUnitOfWork unitOfWork, Entities.Catalog.ProductImage image, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.CatalogProductImageUpdate,
            new
            {
                image.Id,
                image.ProductId,
                image.ImageUrl,
                image.AltText,
                image.SortOrder,
                UpdatedBy = actorUserId
            }
        );
    }

    public async Task<bool> SoftDeleteAsync(IUnitOfWork unitOfWork, Guid productId, Guid imageId, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.CatalogProductImageSoftDelete,
            new
            {
                ProductId = productId,
                ImageId = imageId,
                DeletedBy = actorUserId
            }
        );
    }
}
