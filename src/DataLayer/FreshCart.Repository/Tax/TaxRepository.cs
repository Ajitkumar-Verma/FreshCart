using Entities = FreshCart.Common.Entities;
using Dapper;
using System.Data;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Tax;

namespace FreshCart.Repository.Tax;
public sealed class TaxRepository(IUnitOfWork unitOfWork) : ITaxRepository
{
    public async Task<Entities.Tax.ProductTaxSettings?> GetProductAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.TaxProductGet,
            parameters: new
            {
                ProductId = productId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Tax.ProductTaxSettings>(command);
    }

    public async Task<Entities.Tax.ProductTaxSettings?> GetProductByVariantAsync(Guid variantId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.TaxProductGetByVariant,
            parameters: new
            {
                VariantId = variantId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Tax.ProductTaxSettings>(command);
    }

    public async Task<Entities.Tax.BranchTaxSettings?> GetBranchAsync(Guid branchId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.TaxBranchGet,
            parameters: new
            {
                BranchId = branchId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Tax.BranchTaxSettings>(command);
    }

    public async Task CreateProductAsync(Guid productId, Entities.Tax.ProductTaxConfiguration request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.TaxProductCreate,
            parameters: new
            {
                ProductId = productId,
                request.HsnCode,
                request.GstRate,
                ActorUserId = actorUserId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        await connection.ExecuteAsync(command);

        return;
    }

    public async Task UpdateProductAsync(Guid productId, Entities.Tax.ProductTaxConfiguration request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.TaxProductUpdate,
            parameters: new
            {
                ProductId = productId,
                request.HsnCode,
                request.GstRate,
                ActorUserId = actorUserId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        await connection.ExecuteAsync(command);

        return;
    }

    public async Task CreateBranchAsync(Guid branchId, Entities.Tax.BranchTaxConfiguration request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.TaxBranchCreate,
            parameters: new
            {
                BranchId = branchId,
                request.Gstin,
                request.DeliveryGstRate,
                request.DeliverySacCode,
                request.UseUtgst,
                ActorUserId = actorUserId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        await connection.ExecuteAsync(command);

        return;
    }

    public async Task UpdateBranchAsync(Guid branchId, Entities.Tax.BranchTaxConfiguration request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.TaxBranchUpdate,
            parameters: new
            {
                BranchId = branchId,
                request.Gstin,
                request.DeliveryGstRate,
                request.DeliverySacCode,
                request.UseUtgst,
                ActorUserId = actorUserId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        await connection.ExecuteAsync(command);

        return;
    }
}
