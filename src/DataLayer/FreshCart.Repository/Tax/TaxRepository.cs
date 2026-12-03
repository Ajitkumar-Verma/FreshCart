using Dapper;
using System.Data;
using FreshCart.Common.Persistence;
using FreshCart.Common.Tax;
using FreshCart.IRepository.Tax;

namespace FreshCart.Repository.Tax;

public sealed class TaxRepository(IUnitOfWork unitOfWork) : ITaxRepository
{
    public async Task<ProductTaxSettings?> GetProductAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Tax.ProductGet,
                    parameters: new
                    {
                        ProductId = productId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleOrDefaultAsync<ProductTaxSettings>(command);
            }, cancellationToken);
    }

    public async Task<ProductTaxSettings?> GetProductByVariantAsync(Guid variantId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Tax.ProductGetByVariant,
                    parameters: new
                    {
                        VariantId = variantId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleOrDefaultAsync<ProductTaxSettings>(command);
            }, cancellationToken);
    }

    public async Task<BranchTaxSettings?> GetBranchAsync(Guid branchId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Tax.BranchGet,
                    parameters: new
                    {
                        BranchId = branchId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleOrDefaultAsync<BranchTaxSettings>(command);
            }, cancellationToken);
    }

    public async Task<ProductTaxSettings> CreateProductAsync(Guid productId, ProductTaxRequest request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Tax.ProductCreate,
                    parameters: new
                    {
                        ProductId = productId,
                        request.HsnCode,
                        request.GstRate,
                        ActorUserId = actorUserId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleAsync<ProductTaxSettings>(command);
            }, cancellationToken);
    }

    public async Task<ProductTaxSettings> UpdateProductAsync(Guid productId, ProductTaxRequest request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Tax.ProductUpdate,
                    parameters: new
                    {
                        ProductId = productId,
                        request.HsnCode,
                        request.GstRate,
                        ActorUserId = actorUserId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleAsync<ProductTaxSettings>(command);
            }, cancellationToken);
    }

    public async Task<BranchTaxSettings> CreateBranchAsync(Guid branchId, BranchTaxRequest request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Tax.BranchCreate,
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
                    cancellationToken: cancellationToken);
                return connection.QuerySingleAsync<BranchTaxSettings>(command);
            }, cancellationToken);
    }

    public async Task<BranchTaxSettings> UpdateBranchAsync(Guid branchId, BranchTaxRequest request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Tax.BranchUpdate,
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
                    cancellationToken: cancellationToken);
                return connection.QuerySingleAsync<BranchTaxSettings>(command);
            }, cancellationToken);
    }
}
