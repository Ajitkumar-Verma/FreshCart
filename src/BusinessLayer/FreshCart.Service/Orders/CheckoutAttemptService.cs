using Entities = FreshCart.Common.Entities;
using System.Data;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;
using FreshCart.IService.Orders;

namespace FreshCart.Service.Orders;
public sealed class CheckoutAttemptService(IPurchaseReliabilityRepository attempts, IUnitOfWork unitOfWork) : ICheckoutAttemptService
{
    public async Task<Entities.Orders.CheckoutAttempt?> GetAsync(Guid userId, Guid requestId, string requestHash, CancellationToken cancellationToken = default)
    {
        var attempt = await attempts.GetAttemptAsync(userId, requestId, cancellationToken);
        if (attempt is not null && attempt.RequestHash != requestHash)
            throw new ConflictAppException(AppErrorCodes.CheckoutRequestChanged);

        return attempt;
    }

    public async Task<Entities.Orders.CheckoutAttempt> ClaimAsync(Guid userId, Guid requestId, string requestHash, string snapshotHash, Entities.Orders.CheckoutQuote quote, byte method, CancellationToken cancellationToken = default)
    {
        await unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            var attempt = await GetAsync(userId, requestId, requestHash, cancellationToken);
            if (attempt?.State == CheckoutReliability.Completed)
            {
                await unitOfWork.CommitAsync(cancellationToken);

                return attempt;
            }

            if (attempt?.State == CheckoutReliability.Processing && attempt.LeaseUntil > DateTime.UtcNow)
                throw new ConflictAppException(AppErrorCodes.CheckoutInProgress);
            if (attempt is not null && attempt.SnapshotHash != snapshotHash)
                throw new ConflictAppException(AppErrorCodes.CheckoutQuoteChanged);
            if (attempt is null)
            {
                attempt = new Entities.Orders.CheckoutAttempt
                {
                    Id = unitOfWork.CreatePrimaryKey(),
                    UserId = userId,
                    RequestId = requestId,
                    RequestHash = requestHash,
                    SnapshotHash = snapshotHash,
                    OrderId = unitOfWork.CreatePrimaryKey(),
                    Amount = quote.GrandTotal,
                    CurrencyCode = quote.CurrencyCode,
                    PaymentMethod = method,
                    State = CheckoutReliability.Processing,
                    LeaseId = unitOfWork.CreatePrimaryKey(),
                    LeaseUntil = DateTime.UtcNow.AddMinutes(CheckoutReliability.LeaseMinutes)
                };
                await attempts.CreateAttemptAsync(attempt, cancellationToken);
            }
            else
            {
                attempt.NeedsReconciliation = method == PaymentMethods.Razorpay && (attempt.State == CheckoutReliability.Uncertain || attempt.State == CheckoutReliability.Processing);
                attempt.LeaseId = unitOfWork.CreatePrimaryKey();
                attempt.LeaseUntil = DateTime.UtcNow.AddMinutes(CheckoutReliability.LeaseMinutes);
                attempt.State = CheckoutReliability.Processing;
                await attempts.AcquireAttemptAsync(attempt, cancellationToken);
            }

            await unitOfWork.CommitAsync(cancellationToken);

            return attempt;
        }
        catch
        {
            await unitOfWork.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task EnsureLeaseAsync(Entities.Orders.CheckoutAttempt attempt, CancellationToken cancellationToken = default)
    {
        var current = await attempts.GetAttemptAsync(attempt.UserId, attempt.RequestId, cancellationToken);
        if (current?.LeaseId != attempt.LeaseId || current.State != CheckoutReliability.Processing)
            throw new ConflictAppException(AppErrorCodes.CheckoutInProgress);
    }

    public async Task SetStateAsync(Entities.Orders.CheckoutAttempt attempt, byte state, string? gatewayOrderId, CancellationToken cancellationToken = default)
    {
        if (await attempts.SetAttemptStateAsync(attempt.Id, attempt.LeaseId, state, gatewayOrderId, cancellationToken) == 0)
            throw new ConflictAppException(AppErrorCodes.CheckoutInProgress);
    }
}
