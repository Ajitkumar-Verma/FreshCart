using Dapper;
using FreshCart.Common.Orders;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;
using System.Data;

namespace FreshCart.Repository.Orders;

public sealed class OrderDocumentRepository(IUnitOfWork unitOfWork) : IOrderDocumentRepository
{
    public Task<string?> GetVersionAsync(Guid orderId, int revisionNumber, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync((connection, transaction) => connection.QuerySingleOrDefaultAsync<string>(new CommandDefinition(
            commandText: StoredProcedure.OrderRevisions.GetVersion,
            parameters: new { OrderId = orderId, RevisionNumber = revisionNumber },
            transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken)), cancellationToken);
    }
    public Task<decimal> GetBalanceReceiptsAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync((connection, transaction) => connection.QuerySingleAsync<decimal>(new CommandDefinition(
            commandText: StoredProcedure.OrderRevisions.ReceiptTotal,
            parameters: new { OrderId = orderId }, transaction: transaction,
            commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken)), cancellationToken);
    }

    public async Task CreateBalanceReceiptAsync(Guid id, Guid orderId, decimal amount, string receiptReference, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(
                commandText: StoredProcedure.OrderRevisions.ReceiptCreate,
                parameters: new { Id = id, OrderId = orderId, Amount = amount, ReceiptReference = receiptReference, CreatedBy = actorUserId },
                transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }
    public async Task CreateRevisionAsync(OrderDocument document, Guid revisionId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(
                commandText: StoredProcedure.OrderRevisions.Create,
                parameters: new { Id = revisionId, document.OrderId, document.RevisionNumber, SnapshotJson = System.Text.Json.JsonSerializer.Serialize(document), CreatedBy = actorUserId },
                transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task ReviseTotalsAsync(OrderSummary order, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(
                commandText: StoredProcedure.OrderRevisions.Totals,
                parameters: new { OrderId = order.Id, order.Subtotal, order.DiscountAmount, order.GrandTotal, UpdatedBy = actorUserId },
                transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task ReviseItemAsync(OrderItemSummary item, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(
                commandText: StoredProcedure.OrderRevisions.Item,
                parameters: new { item.Id, item.ProductVariantId, item.ProductName, item.UnitName, item.UnitPrice, item.LineTotal, item.Quantity, UpdatedBy = actorUserId },
                transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task RevisePendingCashAsync(Guid orderId, decimal amount, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(
                commandText: StoredProcedure.OrderRevisions.PendingCash,
                parameters: new { OrderId = orderId, Amount = amount, UpdatedBy = actorUserId },
                transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task<string?> GetSnapshotAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.OrderDocuments.DocumentGet,
                    parameters: new
                    {
                        OrderId = orderId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return await connection.QuerySingleOrDefaultAsync<string>(command);
            }, cancellationToken);
    }

    public async Task CreateSnapshotAsync(Guid id, Guid orderId, string snapshotJson, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.OrderDocuments.DocumentCreate,
                    parameters: new
                    {
                        Id = id,
                        OrderId = orderId,
                        SnapshotJson = snapshotJson,
                        CreatedBy = actorUserId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                await connection.ExecuteAsync(command);
            }, cancellationToken);
    }

    public async Task<OrderRecipient?> GetRecipientAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.OrderDocuments.RecipientGet,
                    parameters: new
                    {
                        OrderId = orderId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return await connection.QuerySingleOrDefaultAsync<OrderRecipient>(command);
            }, cancellationToken);
    }

    public async Task<IReadOnlyList<OrderTimelineEntry>> GetTimelineAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.OrderDocuments.TimelineGet,
                    parameters: new
                    {
                        OrderId = orderId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return (await connection.QueryAsync<OrderTimelineEntry>(command)).AsList();
            }, cancellationToken);
    }

}

