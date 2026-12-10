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
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: TaxProcedures.ProductGet, parameters: new { ProductId = productId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<ProductTaxSettings>(command);
        }, cancellationToken);
    }

    public async Task<ProductTaxSettings?> GetProductByVariantAsync(Guid variantId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: TaxProcedures.ProductGetByVariant, parameters: new { VariantId = variantId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<ProductTaxSettings>(command);
        }, cancellationToken);
    }

    public async Task<BranchTaxSettings?> GetBranchAsync(Guid branchId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: TaxProcedures.BranchGet, parameters: new { BranchId = branchId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<BranchTaxSettings>(command);
        }, cancellationToken);
    }

    public async Task CreateProductAsync(Guid productId, ProductTaxRequest request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: TaxProcedures.ProductCreate, parameters: new { ProductId = productId, request.HsnCode, request.GstRate, ActorUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task UpdateProductAsync(Guid productId, ProductTaxRequest request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: TaxProcedures.ProductUpdate, parameters: new { ProductId = productId, request.HsnCode, request.GstRate, ActorUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task CreateBranchAsync(Guid branchId, BranchTaxRequest request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: TaxProcedures.BranchCreate, parameters: new { BranchId = branchId, request.Gstin, request.DeliveryGstRate, request.DeliverySacCode, request.UseUtgst, ActorUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task UpdateBranchAsync(Guid branchId, BranchTaxRequest request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: TaxProcedures.BranchUpdate, parameters: new { BranchId = branchId, request.Gstin, request.DeliveryGstRate, request.DeliverySacCode, request.UseUtgst, ActorUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.ExecuteAsync(command);
        }, cancellationToken);
    }
}
