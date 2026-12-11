using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using FreshCart.Common.Validation;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;
using FreshCart.IService.Orders;
using System.Data;
using FreshCart.Common.Notifications;
using FreshCart.IService.Notifications;

namespace FreshCart.Service.Orders;
public sealed class RefundService(
    IRefundRepository refunds,
    IOrderRepository orders,
    IUnitOfWork unitOfWork,
    IOrderNotificationService notifications,
    FreshCart.IService.Shopping.ILoyaltyService loyalty,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), IRefundService
{
    public async Task<IReadOnlyList<Entities.Orders.RefundRecord>> GetMineAsync(Guid orderId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (await orders.GetByIdAsync(orderId, actorUserId, cancellationToken)is null)
            throw new NotFoundAppException();

        return await refunds.GetByOrderAsync(orderId, cancellationToken);
    }

    public async Task<Entities.Orders.RefundRecord> RequestAsync(Guid orderId, DTOs.Orders.RefundInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (request.Amount <= 0 || string.IsNullOrWhiteSpace(request.Reason))
            throw new ValidationAppException();
        var amount = decimal.Round(request.Amount, 2, MidpointRounding.AwayFromZero);
        if (amount <= 0)
            throw new ValidationAppException();
        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            var order = await orders.GetByIdAsync(orderId, actorUserId, cancellationToken) ?? throw new NotFoundAppException();
            if (order.PaymentStatus is not PaymentStatuses.Paid and not PaymentStatuses.PartiallyRefunded)
                throw new ConflictAppException(AppErrorCodes.RefundPaymentRequired);
            var payment = await orders.GetPaymentByOrderIdAsync(orderId, cancellationToken) ?? throw new NotFoundAppException();

            var reservedAmount = await refunds.GetReservedAmountAsync(payment.Id, cancellationToken);
            if (amount > payment.Amount - reservedAmount)
                throw new ConflictAppException(AppErrorCodes.RefundAmountExceedsAvailable);
            var refund = new Entities.Orders.RefundRecord
            {
                Id = UnitOfWork.GeneratePrimaryKey(),
                PaymentId = payment.Id,
                OrderId = orderId,
                Amount = amount,
                Reason = request.Reason.Trim(),
                Status = RefundStatuses.Pending
            };
            var created = await CreateRefundAndReadAsync(refund, actorUserId, cancellationToken);
            await UnitOfWork.Save(cancellationToken);

            return created;
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    public async Task<IReadOnlyList<Entities.Orders.RefundRecord>> GetPendingAsync(CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await refunds.GetPendingAsync(cancellationToken);
    }

    public async Task<Entities.Orders.RefundRecord> SettleAsync(Guid refundId, DTOs.Orders.RefundSettlementInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (request.Status is not RefundStatuses.Completed and not RefundStatuses.Rejected)
            throw new ValidationAppException();
        if (request.Status == RefundStatuses.Completed && string.IsNullOrWhiteSpace(request.GatewayReference))
            throw new ValidationAppException();
        var linkage = await refunds.GetByIdAsync(refundId, cancellationToken) ?? throw new NotFoundAppException();
        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            _ = await orders.GetByIdAsync(linkage.OrderId, null, cancellationToken) ?? throw new NotFoundAppException();

            var existing = await refunds.GetByIdAsync(refundId, cancellationToken) ?? throw new NotFoundAppException();
            if (existing.Status != RefundStatuses.Pending)
                throw new ConflictAppException(AppErrorCodes.RefundNotPending);
            var settled = await SetRefundtleAndReadAsync(refundId, request.Status, request.GatewayReference?.Trim(), actorUserId, cancellationToken) ?? throw new ConflictAppException(AppErrorCodes.RefundSettlementConflict);
            if (request.Status == RefundStatuses.Completed)
            {
                var payment = await orders.GetPaymentByOrderIdAsync(existing.OrderId, cancellationToken) ?? throw new NotFoundAppException();

                var refundedAmount = await refunds.GetCompletedAmountAsync(existing.PaymentId, cancellationToken);
                var paymentStatus = refundedAmount >= payment.Amount ? PaymentStatuses.Refunded : PaymentStatuses.PartiallyRefunded;
                if (!await orders.SetPaymentStatusAsync(existing.OrderId, paymentStatus, actorUserId, cancellationToken) || !await orders.SetOrderPaymentStatusAsync(existing.OrderId, paymentStatus, actorUserId, cancellationToken))
                    throw new ConflictAppException(AppErrorCodes.RefundPaymentStatusConflict);
            }

            await notifications.QueueAsync(existing.OrderId, OrderNotificationMessages.RefundTitle, OrderNotificationMessages.RefundBody, [existing.Id, OrderNotificationStatus.Refund(request.Status), existing.Amount], actorUserId, cancellationToken);
            await loyalty.ReconcileAsync(existing.OrderId, cancellationToken);
            await UnitOfWork.Save(cancellationToken);

            return settled;
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    private async Task<Entities.Orders.RefundRecord> CreateRefundAndReadAsync(Entities.Orders.RefundRecord refund, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            var changed = await refunds.CreateAsync(refund, actorUserId, cancellationToken);
            if (!changed)
            {
                throw new ConflictAppException();
            }

            Entities.Orders.RefundRecord result = Guard.Found(await refunds.GetByIdAsync(refund.Id, cancellationToken));

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return result;
        }
        catch
        {
            if (ownsTransaction)
            {
                await UnitOfWork.Rollback();
            }

            throw;
        }
    }

    private async Task<Entities.Orders.RefundRecord?> SetRefundtleAndReadAsync(Guid refundId, byte status, string? gatewayReference, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            _ = Guard.Found(await refunds.GetByIdAsync(refundId, cancellationToken));

            var changed = await refunds.SettleAsync(refundId, status, gatewayReference, actorUserId, cancellationToken);
            if (!changed)
            {
                if (ownsTransaction)
                {
                    await UnitOfWork.Save(cancellationToken);
                }

                return null;
            }

            Entities.Orders.RefundRecord? result = Guard.Found(await refunds.GetByIdAsync(refundId, cancellationToken));

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return result;
        }
        catch
        {
            if (ownsTransaction)
            {
                await UnitOfWork.Rollback();
            }

            throw;
        }
    }
}
