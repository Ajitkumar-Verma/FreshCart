using FreshCart.Common.Contracts;
using System.Data;
using FreshCart.Service.Common;
using FreshCart.Common.Validation;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;
using FreshCart.IService.Orders;
using FreshCart.Common.Notifications;
using FreshCart.IService.Notifications;

namespace FreshCart.Service.Orders;
public sealed class RefundService(
    ICoreServices coreServices,
    IRefundRepository refunds,
    IOrderRepository orders,
    IOrderNotificationService notifications,
    FreshCart.IService.Shopping.ILoyaltyService loyalty
)
    : ServiceBase(coreServices), IRefundService
{
    public async Task<IReadOnlyList<DTOs.Orders.RefundRecord>> GetMineAsync(Guid orderId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        _ = Guard.Found(await orders.GetByIdAsync(unitOfWork, orderId, actorUserId));

        var mine = await refunds.GetByOrderAsync(unitOfWork, orderId);

        return Mapper.Map<IReadOnlyList<DTOs.Orders.RefundRecord>>(mine);
    }

    public async Task<DTOs.Orders.RefundRecord> RequestAsync(Guid orderId, DTOs.Orders.RefundInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            Guard.ThrowIf<ValidationAppException>(request.Amount <= 0 || string.IsNullOrWhiteSpace(request.Reason), AppErrorCodes.Validation);

            var amount = decimal.Round(request.Amount, 2, MidpointRounding.AwayFromZero);
            Guard.ThrowIf<ValidationAppException>(amount <= 0, AppErrorCodes.Validation);

            var order = Guard.Found(await orders.GetByIdAsync(unitOfWork, orderId, actorUserId));
            Guard.ThrowIf<ConflictAppException>(order.PaymentStatus is not PaymentStatuses.Paid and not PaymentStatuses.PartiallyRefunded, AppErrorCodes.RefundPaymentRequired);

            var payment = Guard.Found(await orders.GetPaymentByOrderIdAsync(unitOfWork, orderId));

            var reservedAmount = await refunds.GetReservedAmountAsync(unitOfWork, payment.Id);
            Guard.ThrowIf<ConflictAppException>(amount > payment.Amount - reservedAmount, AppErrorCodes.RefundAmountExceedsAvailable);

            var refund = Mapper.Map<Entities.Orders.RefundRecord>(request);
            refund.Id = unitOfWork.GeneratePrimaryKey();
            refund.PaymentId = payment.Id;
            refund.OrderId = orderId;
            refund.Amount = amount;
            refund.Reason = refund.Reason.Trim();
            refund.Status = RefundStatuses.Pending;

            var created = Mapper.Map<DTOs.Orders.RefundRecord>(await CreateRefundAndReadAsync(unitOfWork, refund, actorUserId));

            await unitOfWork.Save();

            return created;
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<PageResult<DTOs.Orders.RefundRecord>> GetPendingPageAsync(SortablePageRequest request)
    {
        var page = PageArguments.From(request, ListSortKeys.PendingRefunds);

        await using var unitOfWork = await InitialiseUnitOfWork();

        var rows = await refunds.GetPendingPageAsync(unitOfWork, page);

        return rows.Map(row => Mapper.Map<Entities.Orders.RefundPageRecord, DTOs.Orders.RefundRecord>(row));
    }

    public async Task<IReadOnlyList<DTOs.Orders.RefundRecord>> GetPendingAsync()
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        var pending = await refunds.GetPendingAsync(unitOfWork);

        return Mapper.Map<IReadOnlyList<DTOs.Orders.RefundRecord>>(pending);
    }

    public async Task<DTOs.Orders.RefundRecord> SettleAsync(Guid refundId, DTOs.Orders.RefundSettlementInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            Guard.ThrowIf<ValidationAppException>(request.Status is not RefundStatuses.Completed and not RefundStatuses.Rejected, AppErrorCodes.Validation);
            Guard.ThrowIf<ValidationAppException>(request.Status == RefundStatuses.Completed && string.IsNullOrWhiteSpace(request.GatewayReference), AppErrorCodes.Validation);

            var linkage = Guard.Found(await refunds.GetByIdAsync(unitOfWork, refundId));

            _ = Guard.Found(await orders.GetByIdAsync(unitOfWork, linkage.OrderId, null));

            var existing = Guard.Found(await refunds.GetByIdAsync(unitOfWork, refundId));
            Guard.ThrowIf<ConflictAppException>(existing.Status != RefundStatuses.Pending, AppErrorCodes.RefundNotPending);

            var settled = Guard.ThrowIfNull<ConflictAppException, Entities.Orders.RefundRecord>(await SetRefundtleAndReadAsync(unitOfWork, refundId, request.Status, request.GatewayReference?.Trim(), actorUserId), AppErrorCodes.RefundSettlementConflict);
            if (request.Status == RefundStatuses.Completed)
            {
                var payment = Guard.Found(await orders.GetPaymentByOrderIdAsync(unitOfWork, existing.OrderId));

                var refundedAmount = await refunds.GetCompletedAmountAsync(unitOfWork, existing.PaymentId);
                var paymentStatus = refundedAmount >= payment.Amount ? PaymentStatuses.Refunded : PaymentStatuses.PartiallyRefunded;
                var statusChanged = await orders.SetPaymentStatusAsync(unitOfWork, existing.OrderId, paymentStatus, actorUserId) && await orders.SetOrderPaymentStatusAsync(unitOfWork, existing.OrderId, paymentStatus, actorUserId);
                Guard.ThrowIfNot<ConflictAppException>(statusChanged, AppErrorCodes.RefundPaymentStatusConflict);
            }

            await notifications.QueueAsync(unitOfWork, existing.OrderId, OrderNotificationMessages.RefundTitle, OrderNotificationMessages.RefundBody, [existing.Id, OrderNotificationStatus.Refund(request.Status), existing.Amount], actorUserId);
            await loyalty.ReconcileAsync(unitOfWork, existing.OrderId);

            var settledDto = Mapper.Map<DTOs.Orders.RefundRecord>(settled);

            await unitOfWork.Save();

            return settledDto;
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    /// <summary>Creates a refund record and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="refund">Refund to create.</param>
    /// <param name="actorUserId">User creating the refund.</param>
    /// <returns>The created refund.</returns>
    private async Task<Entities.Orders.RefundRecord> CreateRefundAndReadAsync(IUnitOfWork unitOfWork, Entities.Orders.RefundRecord refund, Guid actorUserId)
    {
        var changed = await refunds.CreateAsync(unitOfWork, refund, actorUserId);
        Guard.ThrowIfNot<ConflictAppException>(changed, AppErrorCodes.Conflict);

        return Guard.Found(await refunds.GetByIdAsync(unitOfWork, refund.Id));
    }

    /// <summary>Settles a refund and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="refundId">Refund to settle.</param>
    /// <param name="status">Settlement status.</param>
    /// <param name="gatewayReference">Gateway reference, when provided.</param>
    /// <param name="actorUserId">User settling the refund.</param>
    /// <returns>The settled refund, or null when nothing was changed.</returns>
    private async Task<Entities.Orders.RefundRecord?> SetRefundtleAndReadAsync(IUnitOfWork unitOfWork, Guid refundId, byte status, string? gatewayReference, Guid actorUserId)
    {
        _ = Guard.Found(await refunds.GetByIdAsync(unitOfWork, refundId));

        var changed = await refunds.SettleAsync(unitOfWork, refundId, status, gatewayReference, actorUserId);
        if (!changed)
        {
            return null;
        }

        return Guard.Found(await refunds.GetByIdAsync(unitOfWork, refundId));
    }
}
