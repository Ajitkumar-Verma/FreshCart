using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;
using System.Data;

namespace FreshCart.Repository.Orders;
public class OrderDocumentRepository : IOrderDocumentRepository
{
    public async Task<string?> GetVersionAsync(IUnitOfWork unitOfWork, Guid orderId, int revisionNumber)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<string>(
            StoredProcedures.OrderRevisionsGetVersion,
            new
            {
                OrderId = orderId,
                RevisionNumber = revisionNumber
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<decimal> GetBalanceReceiptsAsync(IUnitOfWork unitOfWork, Guid orderId)
    {
        return await unitOfWork.Connection.QuerySingleAsync<decimal>(
            StoredProcedures.OrderRevisionsReceiptTotal,
            new
            {
                OrderId = orderId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task CreateBalanceReceiptAsync(IUnitOfWork unitOfWork, Guid id, Guid orderId, decimal amount, string receiptReference, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.OrderRevisionsReceiptCreate,
            new
            {
                Id = id,
                OrderId = orderId,
                Amount = amount,
                ReceiptReference = receiptReference,
                CreatedBy = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task CreateRevisionAsync(IUnitOfWork unitOfWork, Entities.Orders.OrderDocument document, Guid revisionId, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.OrderRevisionsCreate,
            new
            {
                Id = revisionId,
                document.OrderId,
                document.RevisionNumber,
                SnapshotJson = System.Text.Json.JsonSerializer.Serialize(document),
                CreatedBy = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task ReviseTotalsAsync(IUnitOfWork unitOfWork, Entities.Orders.OrderSummary order, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.OrderRevisionsTotals,
            new
            {
                OrderId = order.Id,
                order.Subtotal,
                order.DiscountAmount,
                order.GrandTotal,
                UpdatedBy = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task ReviseItemAsync(IUnitOfWork unitOfWork, Entities.Orders.OrderItemSummary item, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.OrderRevisionsItem,
            new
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
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task RevisePendingCashAsync(IUnitOfWork unitOfWork, Guid orderId, decimal amount, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.OrderRevisionsPendingCash,
            new
            {
                OrderId = orderId,
                Amount = amount,
                UpdatedBy = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<string?> GetSnapshotAsync(IUnitOfWork unitOfWork, Guid orderId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<string>(
            StoredProcedures.OrderDocumentsDocumentGet,
            new
            {
                OrderId = orderId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task CreateSnapshotAsync(IUnitOfWork unitOfWork, Guid id, Guid orderId, string snapshotJson, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.OrderDocumentsDocumentCreate,
            new
            {
                Id = id,
                OrderId = orderId,
                SnapshotJson = snapshotJson,
                CreatedBy = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<Entities.Orders.OrderRecipient?> GetRecipientAsync(IUnitOfWork unitOfWork, Guid orderId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Orders.OrderRecipient>(
            StoredProcedures.OrderDocumentsRecipientGet,
            new
            {
                OrderId = orderId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IReadOnlyList<Entities.Orders.OrderTimelineEntry>> GetTimelineAsync(IUnitOfWork unitOfWork, Guid orderId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Orders.OrderTimelineEntry>(
            StoredProcedures.OrderDocumentsTimelineGet,
            new
            {
                OrderId = orderId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }
}
