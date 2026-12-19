using Entities = FreshCart.Common.Entities;
using Dapper;
using System.Data;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Tax;

namespace FreshCart.Repository.Tax;
public sealed class TaxRepository : ITaxRepository
{
    public async Task<Entities.Tax.ProductTaxSettings?> GetProductAsync(IUnitOfWork unitOfWork, Guid productId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Tax.ProductTaxSettings>(
            StoredProcedures.TaxProductGet,
            new
            {
                ProductId = productId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<Entities.Tax.ProductTaxSettings?> GetProductByVariantAsync(IUnitOfWork unitOfWork, Guid variantId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Tax.ProductTaxSettings>(
            StoredProcedures.TaxProductGetByVariant,
            new
            {
                VariantId = variantId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<Entities.Tax.BranchTaxSettings?> GetBranchAsync(IUnitOfWork unitOfWork, Guid branchId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Tax.BranchTaxSettings>(
            StoredProcedures.TaxBranchGet,
            new
            {
                BranchId = branchId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task CreateProductAsync(IUnitOfWork unitOfWork, Guid productId, Entities.Tax.ProductTaxConfiguration request, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.TaxProductCreate,
            new
            {
                ProductId = productId,
                request.HsnCode,
                request.GstRate,
                ActorUserId = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);

        return;
    }

    public async Task UpdateProductAsync(IUnitOfWork unitOfWork, Guid productId, Entities.Tax.ProductTaxConfiguration request, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.TaxProductUpdate,
            new
            {
                ProductId = productId,
                request.HsnCode,
                request.GstRate,
                ActorUserId = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);

        return;
    }

    public async Task CreateBranchAsync(IUnitOfWork unitOfWork, Guid branchId, Entities.Tax.BranchTaxConfiguration request, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.TaxBranchCreate,
            new
            {
                BranchId = branchId,
                request.Gstin,
                request.DeliveryGstRate,
                request.DeliverySacCode,
                request.UseUtgst,
                ActorUserId = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);

        return;
    }

    public async Task UpdateBranchAsync(IUnitOfWork unitOfWork, Guid branchId, Entities.Tax.BranchTaxConfiguration request, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.TaxBranchUpdate,
            new
            {
                BranchId = branchId,
                request.Gstin,
                request.DeliveryGstRate,
                request.DeliverySacCode,
                request.UseUtgst,
                ActorUserId = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);

        return;
    }
}
