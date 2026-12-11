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
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.TaxProductGet, parameters: new { ProductId = productId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Tax.ProductTaxSettings>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Tax.ProductTaxSettings?> GetProductByVariantAsync(Guid variantId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.TaxProductGetByVariant, parameters: new { VariantId = variantId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Tax.ProductTaxSettings>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Tax.BranchTaxSettings?> GetBranchAsync(Guid branchId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.TaxBranchGet, parameters: new { BranchId = branchId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Tax.BranchTaxSettings>(command);
        }, cancellationToken);
    }

    public async Task CreateProductAsync(Guid productId, Entities.Tax.ProductTaxConfiguration request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.TaxProductCreate, parameters: new { ProductId = productId, request.HsnCode, request.GstRate, ActorUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task UpdateProductAsync(Guid productId, Entities.Tax.ProductTaxConfiguration request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.TaxProductUpdate, parameters: new { ProductId = productId, request.HsnCode, request.GstRate, ActorUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task CreateBranchAsync(Guid branchId, Entities.Tax.BranchTaxConfiguration request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.TaxBranchCreate, parameters: new { BranchId = branchId, request.Gstin, request.DeliveryGstRate, request.DeliverySacCode, request.UseUtgst, ActorUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task UpdateBranchAsync(Guid branchId, Entities.Tax.BranchTaxConfiguration request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.TaxBranchUpdate, parameters: new { BranchId = branchId, request.Gstin, request.DeliveryGstRate, request.DeliverySacCode, request.UseUtgst, ActorUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.ExecuteAsync(command);
        }, cancellationToken);
    }
}
