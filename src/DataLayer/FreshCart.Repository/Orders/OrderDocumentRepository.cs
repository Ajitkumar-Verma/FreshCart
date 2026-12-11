using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;
using System.Data;

namespace FreshCart.Repository.Orders;
public sealed class OrderDocumentRepository(IUnitOfWork unitOfWork) : IOrderDocumentRepository
{
    public async Task<string?> GetVersionAsync(Guid orderId, int revisionNumber, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        return await connection.QuerySingleOrDefaultAsync<string>(new CommandDefinition(
            commandText: StoredProcedure.OrderRevisionsGetVersion,
            parameters: new
            {
                OrderId = orderId,
                RevisionNumber = revisionNumber
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        ));
    }

    public async Task<decimal> GetBalanceReceiptsAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        return await connection.QuerySingleAsync<decimal>(new CommandDefinition(
            commandText: StoredProcedure.OrderRevisionsReceiptTotal,
            parameters: new
            {
                OrderId = orderId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        ));
    }

    public async Task CreateBalanceReceiptAsync(Guid id, Guid orderId, decimal amount, string receiptReference, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.OrderRevisionsReceiptCreate,
            parameters: new
            {
                Id = id,
                OrderId = orderId,
                Amount = amount,
                ReceiptReference = receiptReference,
                CreatedBy = actorUserId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }

    public async Task CreateRevisionAsync(Entities.Orders.OrderDocument document, Guid revisionId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.OrderRevisionsCreate,
            parameters: new
            {
                Id = revisionId,
                document.OrderId,
                document.RevisionNumber,
                SnapshotJson = System.Text.Json.JsonSerializer.Serialize(document),
                CreatedBy = actorUserId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }

    public async Task ReviseTotalsAsync(Entities.Orders.OrderSummary order, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.OrderRevisionsTotals,
            parameters: new
            {
                OrderId = order.Id,
                order.Subtotal,
                order.DiscountAmount,
                order.GrandTotal,
                UpdatedBy = actorUserId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }

    public async Task ReviseItemAsync(Entities.Orders.OrderItemSummary item, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.OrderRevisionsItem,
            parameters: new
            {
                item.Id,
                item.ProductVariantId,
                item.ProductName,
                item.UnitName,
                item.UnitPrice,
                item.LineTotal,
                item.Quantity,
                UpdatedBy = actorUserId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }

    public async Task RevisePendingCashAsync(Guid orderId, decimal amount, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.OrderRevisionsPendingCash,
            parameters: new
            {
                OrderId = orderId,
                Amount = amount,
                UpdatedBy = actorUserId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }

    public async Task<string?> GetSnapshotAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.OrderDocumentsDocumentGet,
            parameters: new
            {
                OrderId = orderId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<string>(command);
    }

    public async Task CreateSnapshotAsync(Guid id, Guid orderId, string snapshotJson, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.OrderDocumentsDocumentCreate,
            parameters: new
            {
                Id = id,
                OrderId = orderId,
                SnapshotJson = snapshotJson,
                CreatedBy = actorUserId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }

    public async Task<Entities.Orders.OrderRecipient?> GetRecipientAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.OrderDocumentsRecipientGet,
            parameters: new
            {
                OrderId = orderId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Orders.OrderRecipient>(command);
    }

    public async Task<IReadOnlyList<Entities.Orders.OrderTimelineEntry>> GetTimelineAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.OrderDocumentsTimelineGet,
            parameters: new
            {
                OrderId = orderId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Orders.OrderTimelineEntry>(command)).AsList();
    }
}
