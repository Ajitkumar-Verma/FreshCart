using System.Data;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Validation;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;
using FreshCart.IService.Orders;
using FreshCart.Service.Common;

namespace FreshCart.Service.Orders;

public sealed class CheckoutAttemptService(ICoreServices coreServices, IPurchaseReliabilityRepository attempts) : ServiceBase(coreServices), ICheckoutAttemptService
{
    public async Task<DTOs.Orders.CheckoutAttempt?> GetAsync(Guid userId, Guid requestId, string requestHash)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return await GetAsync(unitOfWork, userId, requestId, requestHash);
    }

    public async Task<DTOs.Orders.CheckoutAttempt?> GetAsync(IUnitOfWork unitOfWork, Guid userId, Guid requestId, string requestHash)
    {
        var attempt = await FindAsync(unitOfWork, userId, requestId, requestHash);

        return Mapper.Map<DTOs.Orders.CheckoutAttempt?>(attempt);
    }

    public async Task<DTOs.Orders.CheckoutAttempt> ClaimAsync(Guid userId, Guid requestId, string requestHash, string snapshotHash, DTOs.Orders.CheckoutQuote quote, byte method)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            var attempt = await FindAsync(unitOfWork, userId, requestId, requestHash);
            if (attempt?.State == CheckoutReliability.Completed)
            {
                return Mapper.Map<DTOs.Orders.CheckoutAttempt>(attempt);
            }

            var now = Clock.GetUtcNow().UtcDateTime;
            Guard.ThrowIf<ConflictAppException>(attempt?.State == CheckoutReliability.Processing && attempt.LeaseUntil > now, AppErrorCodes.CheckoutInProgress);

            Guard.ThrowIf<ConflictAppException>(attempt is not null && attempt.SnapshotHash != snapshotHash, AppErrorCodes.CheckoutQuoteChanged);

            if (attempt is null)
            {
                attempt = new Entities.Orders.CheckoutAttempt
                {
                    Id = unitOfWork.GeneratePrimaryKey(),
                    UserId = userId,
                    RequestId = requestId,
                    RequestHash = requestHash,
                    SnapshotHash = snapshotHash,
                    OrderId = unitOfWork.GeneratePrimaryKey(),
                    Amount = quote.GrandTotal,
                    CurrencyCode = quote.CurrencyCode,
                    PaymentMethod = method,
                    State = CheckoutReliability.Processing,
                    LeaseId = unitOfWork.GeneratePrimaryKey(),
                    LeaseUntil = now.AddMinutes(CheckoutReliability.LeaseMinutes)
                };

                await attempts.CreateAttemptAsync(unitOfWork, attempt);
            }
            else
            {
                attempt.NeedsReconciliation = method == PaymentMethods.Razorpay && (attempt.State == CheckoutReliability.Uncertain || attempt.State == CheckoutReliability.Processing);
                attempt.LeaseId = unitOfWork.GeneratePrimaryKey();
                attempt.LeaseUntil = now.AddMinutes(CheckoutReliability.LeaseMinutes);
                attempt.State = CheckoutReliability.Processing;

                await attempts.AcquireAttemptAsync(unitOfWork, attempt);
            }

            await unitOfWork.Save();

            return Mapper.Map<DTOs.Orders.CheckoutAttempt>(attempt);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task EnsureLeaseAsync(IUnitOfWork unitOfWork, DTOs.Orders.CheckoutAttempt attempt)
    {
        var current = await attempts.GetAttemptAsync(unitOfWork, attempt.UserId, attempt.RequestId);
        Guard.ThrowIf<ConflictAppException>(current?.LeaseId != attempt.LeaseId || current.State != CheckoutReliability.Processing, AppErrorCodes.CheckoutInProgress);
    }

    public async Task SetStateAsync(IUnitOfWork unitOfWork, DTOs.Orders.CheckoutAttempt attempt, byte state, string? gatewayOrderId)
    {
        Guard.ThrowIf<ConflictAppException>(await attempts.SetAttemptStateAsync(unitOfWork, attempt.Id, attempt.LeaseId, state, gatewayOrderId) == 0, AppErrorCodes.CheckoutInProgress);
    }

    public async Task SetStateAsync(DTOs.Orders.CheckoutAttempt attempt, byte state, string? gatewayOrderId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();
        try
        {
            await SetStateAsync(unitOfWork, attempt, state, gatewayOrderId);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    /// <summary>Finds an owned attempt and rejects reuse of its request identity with different purchase selections.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="requestId">Request Id.</param>
    /// <param name="requestHash">Request Hash.</param>
    /// <returns>The stored attempt, or null when none exists.</returns>
    private async Task<Entities.Orders.CheckoutAttempt?> FindAsync(IUnitOfWork unitOfWork, Guid userId, Guid requestId, string requestHash)
    {
        var attempt = await attempts.GetAttemptAsync(unitOfWork, userId, requestId);
        Guard.ThrowIf<ConflictAppException>(attempt is not null && attempt.RequestHash != requestHash, AppErrorCodes.CheckoutRequestChanged);

        return attempt;
    }
}
