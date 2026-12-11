using Entities = FreshCart.Common.Entities;
using Dapper;
using System.Data;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;

namespace FreshCart.Repository.Orders;
public sealed class PurchaseReliabilityRepository(IUnitOfWork unitOfWork) : IPurchaseReliabilityRepository
{
    public async Task<Guid> GetOrderOwnerAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.PurchaseReliabilityOrderOwner,
            parameters: new
            {
                OrderId = orderId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleAsync<Guid>(command);
    }

    public async Task<Entities.Orders.CheckoutAttempt?> GetAttemptAsync(Guid userId, Guid requestId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.PurchaseReliabilityAttemptGet,
            parameters: new
            {
                UserId = userId,
                RequestId = requestId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Orders.CheckoutAttempt>(command);
    }

    public async Task<int> CreateAttemptAsync(Entities.Orders.CheckoutAttempt attempt, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.PurchaseReliabilityAttemptCreate,
            parameters: new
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
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.ExecuteAsync(command);
    }

    public async Task<int> AcquireAttemptAsync(Entities.Orders.CheckoutAttempt attempt, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.PurchaseReliabilityAttemptAcquire,
            parameters: new
            {
                attempt.Id,
                attempt.LeaseId,
                attempt.LeaseUntil,
                attempt.State
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.ExecuteAsync(command);
    }

    public async Task<int> SetAttemptStateAsync(Guid id, Guid leaseId, byte state, string? gatewayOrderId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.PurchaseReliabilityAttemptSetState,
            parameters: new
            {
                Id = id,
                LeaseId = leaseId,
                State = state,
                GatewayOrderId = gatewayOrderId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.ExecuteAsync(command);
    }

    public async Task<Entities.Orders.PaymentWebhookReceipt?> GetWebhookAsync(string eventId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.PurchaseReliabilityWebhookGet,
            parameters: new
            {
                EventId = eventId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Orders.PaymentWebhookReceipt>(command);
    }

    public async Task<int> CreateWebhookAsync(Guid id, string eventId, string bodyHash, Guid orderId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.PurchaseReliabilityWebhookCreate,
            parameters: new
            {
                Id = id,
                EventId = eventId,
                BodyHash = bodyHash,
                OrderId = orderId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.ExecuteAsync(command);
    }

    public async Task<Entities.Orders.PaymentRecord?> GetPaymentByGatewayAsync(string gatewayOrderId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.PurchaseReliabilityPaymentGetGateway,
            parameters: new
            {
                GatewayOrderId = gatewayOrderId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Orders.PaymentRecord>(command);
    }

    public async Task<IReadOnlyList<Entities.Orders.PaymentRecord>> GetReconciliationCandidatesAsync(int take, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.PurchaseReliabilityPaymentCandidates,
            parameters: new
            {
                Take = take
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Orders.PaymentRecord>(command)).AsList();
    }

    public async Task<int> MarkReconciledAsync(Guid paymentId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.PurchaseReliabilityPaymentChecked,
            parameters: new
            {
                PaymentId = paymentId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.ExecuteAsync(command);
    }
}
