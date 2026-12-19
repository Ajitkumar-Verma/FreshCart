using Entities = FreshCart.Common.Entities;
using Dapper;
using System.Data;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;

namespace FreshCart.Repository.Orders;
public class PurchaseReliabilityRepository : IPurchaseReliabilityRepository
{
    public async Task<Guid> GetOrderOwnerAsync(IUnitOfWork unitOfWork, Guid orderId)
    {
        return await unitOfWork.Connection.QuerySingleAsync<Guid>(
            StoredProcedures.PurchaseReliabilityOrderOwner,
            new
            {
                OrderId = orderId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<Entities.Orders.CheckoutAttempt?> GetAttemptAsync(IUnitOfWork unitOfWork, Guid userId, Guid requestId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Orders.CheckoutAttempt>(
            StoredProcedures.PurchaseReliabilityAttemptGet,
            new
            {
                UserId = userId,
                RequestId = requestId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> CreateAttemptAsync(IUnitOfWork unitOfWork, Entities.Orders.CheckoutAttempt attempt)
    {
        return await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.PurchaseReliabilityAttemptCreate,
            new
            {
                attempt.Id,
                attempt.UserId,
                attempt.RequestId,
                attempt.RequestHash,
                attempt.SnapshotHash,
                attempt.OrderId,
                attempt.Amount,
                attempt.CurrencyCode,
                attempt.PaymentMethod,
                attempt.State,
                attempt.LeaseId,
                attempt.LeaseUntil
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> AcquireAttemptAsync(IUnitOfWork unitOfWork, Entities.Orders.CheckoutAttempt attempt)
    {
        return await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.PurchaseReliabilityAttemptAcquire,
            new
            {
                attempt.Id,
                attempt.LeaseId,
                attempt.LeaseUntil,
                attempt.State
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> SetAttemptStateAsync(IUnitOfWork unitOfWork, Guid id, Guid leaseId, byte state, string? gatewayOrderId)
    {
        return await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.PurchaseReliabilityAttemptSetState,
            new
            {
                Id = id,
                LeaseId = leaseId,
                State = state,
                GatewayOrderId = gatewayOrderId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<Entities.Orders.PaymentWebhookReceipt?> GetWebhookAsync(IUnitOfWork unitOfWork, string eventId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Orders.PaymentWebhookReceipt>(
            StoredProcedures.PurchaseReliabilityWebhookGet,
            new
            {
                EventId = eventId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> CreateWebhookAsync(IUnitOfWork unitOfWork, Guid id, string eventId, string bodyHash, Guid orderId)
    {
        return await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.PurchaseReliabilityWebhookCreate,
            new
            {
                Id = id,
                EventId = eventId,
                BodyHash = bodyHash,
                OrderId = orderId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<Entities.Orders.PaymentRecord?> GetPaymentByGatewayAsync(IUnitOfWork unitOfWork, string gatewayOrderId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Orders.PaymentRecord>(
            StoredProcedures.PurchaseReliabilityPaymentGetGateway,
            new
            {
                GatewayOrderId = gatewayOrderId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IReadOnlyList<Entities.Orders.PaymentRecord>> GetReconciliationCandidatesAsync(IUnitOfWork unitOfWork, int take)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Orders.PaymentRecord>(
            StoredProcedures.PurchaseReliabilityPaymentCandidates,
            new
            {
                Take = take
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<int> MarkReconciledAsync(IUnitOfWork unitOfWork, Guid paymentId)
    {
        return await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.PurchaseReliabilityPaymentChecked,
            new
            {
                PaymentId = paymentId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }
}
