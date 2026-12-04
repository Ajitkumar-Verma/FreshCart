using Dapper;
using System.Data;
using FreshCart.Common.Orders;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;

namespace FreshCart.Repository.Orders;

public sealed class PurchaseReliabilityRepository(IUnitOfWork unitOfWork) : IPurchaseReliabilityRepository
{
    public async Task<Guid> GetOrderOwnerAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.PurchaseReliability.OrderOwner,
                    parameters: new
                    {
                        OrderId = orderId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleAsync<Guid>(command);
            }, cancellationToken);
    }

    public async Task<CheckoutAttempt?> GetAttemptAsync(Guid userId, Guid requestId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.PurchaseReliability.AttemptGet,
                    parameters: new
                    {
                        UserId = userId,
                        RequestId = requestId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return await connection.QuerySingleOrDefaultAsync<CheckoutAttempt>(command);
            }, cancellationToken);
    }

    public async Task<int> CreateAttemptAsync(CheckoutAttempt attempt, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.PurchaseReliability.AttemptCreate,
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
                    cancellationToken: cancellationToken);
                return await connection.ExecuteAsync(command);
            }, cancellationToken);
    }

    public async Task<int> AcquireAttemptAsync(CheckoutAttempt attempt, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.PurchaseReliability.AttemptAcquire,
                    parameters: new
                    {
                        attempt.Id,
                        attempt.LeaseId,
                        attempt.LeaseUntil,
                        attempt.State
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return await connection.ExecuteAsync(command);
            }, cancellationToken);
    }

    public async Task<int> SetAttemptStateAsync(Guid id, Guid leaseId, byte state, string? gatewayOrderId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.PurchaseReliability.AttemptSetState,
                    parameters: new
                    {
                        Id = id,
                        LeaseId = leaseId,
                        State = state,
                        GatewayOrderId = gatewayOrderId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return await connection.ExecuteAsync(command);
            }, cancellationToken);
    }

    public async Task<PaymentWebhookReceipt?> GetWebhookAsync(string eventId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.PurchaseReliability.WebhookGet,
                    parameters: new
                    {
                        EventId = eventId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return await connection.QuerySingleOrDefaultAsync<PaymentWebhookReceipt>(command);
            }, cancellationToken);
    }

    public async Task<int> CreateWebhookAsync(Guid id, string eventId, string bodyHash, Guid orderId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.PurchaseReliability.WebhookCreate,
                    parameters: new
                    {
                        Id = id,
                        EventId = eventId,
                        BodyHash = bodyHash,
                        OrderId = orderId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return await connection.ExecuteAsync(command);
            }, cancellationToken);
    }

    public async Task<PaymentRecord?> GetPaymentByGatewayAsync(string gatewayOrderId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.PurchaseReliability.PaymentGetGateway,
                    parameters: new
                    {
                        GatewayOrderId = gatewayOrderId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return await connection.QuerySingleOrDefaultAsync<PaymentRecord>(command);
            }, cancellationToken);
    }

    public async Task<IReadOnlyList<PaymentRecord>> GetReconciliationCandidatesAsync(int take, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.PurchaseReliability.PaymentCandidates,
                    parameters: new
                    {
                        Take = take
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return (await connection.QueryAsync<PaymentRecord>(command)).AsList();
            }, cancellationToken);
    }

    public async Task<int> MarkReconciledAsync(Guid paymentId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.PurchaseReliability.PaymentChecked,
                    parameters: new
                    {
                        PaymentId = paymentId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return await connection.ExecuteAsync(command);
            }, cancellationToken);
    }
}
