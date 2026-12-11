using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using FreshCart.Common.Validation;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using System.Data;
using System.Text.Json;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Catalog;
using FreshCart.IRepository.Marketplace;
using FreshCart.IRepository.Orders;
using FreshCart.IService.Notifications;
using FreshCart.IService.Orders;

namespace FreshCart.Service.Orders;
public sealed class ReturnService(
    IReturnRepository returns,
    IOrderRepository orders,
    IShopRepository shops,
    IProductRepository products,
    IOrderDocumentService documents,
    IRefundRepository refunds,
    IOrderNotificationService notifications,
    IUnitOfWork unitOfWork,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), IReturnService
{
    public async Task<Entities.Orders.ReturnPolicy> GetPolicyAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureShopAsync(shopId, actorUserId, false, cancellationToken);
        var policy = await ReadPolicyAsync(shopId, cancellationToken);
        policy.CanEdit = await shops.CanManageMembershipsAsync(shopId, actorUserId, cancellationToken);

        return policy;
    }

    public async Task<Entities.Orders.ReturnPolicy> SetPolicyAsync(Guid shopId, Entities.Orders.ReturnPolicy request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureShopAsync(shopId, actorUserId, true, cancellationToken);
        request.ShopId = shopId;
        request.CanEdit = false;
        request.Instructions = request.Instructions.Trim();
        request.Rules = request.Rules.Trim();
        request.ProductIds = request.ProductIds.Distinct().ToArray();
        if (request.WindowDays is < 0 or > 365 || request.Enabled && (request.WindowDays == 0 || request.ProductIds.Count == 0 || request.Instructions.Length == 0 || request.Rules.Length == 0))
            throw new ValidationAppException(AppErrorCodes.ReturnPolicyInvalid);
        foreach (var productId in request.ProductIds)
            if (await products.GetShopIdAsync(productId, cancellationToken) != shopId)
                throw new ValidationAppException(AppErrorCodes.ReturnPolicyInvalid);
        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            var existing = await returns.GetPolicyAsync(shopId, cancellationToken);
            var json = JsonSerializer.Serialize(request);
            if (existing is null)
                await returns.CreatePolicyAsync(UnitOfWork.GeneratePrimaryKey(), shopId, json, actorUserId, cancellationToken);
            else
                await returns.UpdatePolicyAsync(shopId, json, actorUserId, cancellationToken);
            await UnitOfWork.Save(cancellationToken);
            request.CanEdit = true;

            return request;
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    public async Task<Entities.Orders.ReturnOverview> GetMineAsync(Guid orderId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        _ = await orders.GetByIdAsync(orderId, actorUserId, cancellationToken) ?? throw new NotFoundAppException();

        var requests = await returns.GetByOrderAsync(orderId, cancellationToken);
        foreach (var record in requests)
            record.History = await returns.GetHistoryAsync(record.Id, cancellationToken);
        var options = new List<Entities.Orders.ReturnOption>();
        foreach (var item in await returns.GetItemsAsync(orderId, cancellationToken))
        {
            var policy = await ReadPolicyAsync(item.ShopId, cancellationToken);
            var available = item.Quantity - requests.Where(record => record.OrderItemId == item.OrderItemId && record.Status != ReturnStates.Rejected).Sum(record => record.Quantity);
            if (!Eligible(item, policy) || available <= 0)
                continue;
            options.Add(new Entities.Orders.ReturnOption
            {
                OrderItemId = item.OrderItemId,
                ShopId = item.ShopId,
                ShopName = item.ShopName,
                ProductName = item.ProductName,
                AvailableQuantity = available,
                WindowEndsAt = item.DeliveredAt!.Value.AddDays(policy.WindowDays),
                Instructions = policy.Instructions,
                Rules = policy.Rules
            });
        }

        return new Entities.Orders.ReturnOverview
        {
            Requests = requests,
            EligibleItems = options
        };
    }

    public async Task<Entities.Orders.ReturnRecord> RequestAsync(Guid orderId, DTOs.Orders.ReturnCreateInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            _ = await orders.GetByIdAsync(orderId, actorUserId, cancellationToken) ?? throw new NotFoundAppException();

            var item = (await returns.GetItemsAsync(orderId, cancellationToken)).SingleOrDefault(item => item.OrderItemId == request.OrderItemId) ?? throw new NotFoundAppException();
            var policy = await ReadPolicyAsync(item.ShopId, cancellationToken);
            var existing = (await returns.GetByOrderAsync(orderId, cancellationToken)).Where(record => record.Status != ReturnStates.Rejected).ToArray();
            var sameItem = existing.Where(record => record.OrderItemId == item.OrderItemId).ToArray();
            var remaining = item.Quantity - sameItem.Sum(record => record.Quantity);
            if (!Eligible(item, policy) || request.Quantity <= 0 || request.Quantity > remaining || string.IsNullOrWhiteSpace(request.Reason))
                throw new ConflictAppException(AppErrorCodes.ReturnNotEligible);
            var document = await documents.GetAsync(orderId, actorUserId, false, cancellationToken);
            var shipment = document.Shipments.Single(shipment => shipment.ShopOrderId == item.ShopOrderId);
            if (!shipment.DiscountAmount.HasValue)
                throw new ConflictAppException(AppErrorCodes.ReturnNotEligible);
            var tax = shipment.Tax?.Items.SingleOrDefault(line => line.ProductVariantId == item.ProductVariantId);
            var net = tax?.GrossAmount ?? Round(item.LineTotal - (shipment.Subtotal == 0 ? 0 : shipment.DiscountAmount.Value * item.LineTotal / shipment.Subtotal));
            var remainingItemValue = Math.Max(0, net - sameItem.Sum(record => record.EstimatedRefund));
            var remainingShopValue = Math.Max(0, shipment.Subtotal - shipment.DiscountAmount.Value - existing.Where(record => record.ShopOrderId == item.ShopOrderId).Sum(record => record.EstimatedRefund));
            var estimate = Math.Min(remainingShopValue, Math.Min(remainingItemValue, request.Quantity == remaining ? remainingItemValue : Round(net * request.Quantity / item.Quantity)));
            var result = new Entities.Orders.ReturnRecord
            {
                Id = UnitOfWork.GeneratePrimaryKey(),
                OrderId = orderId,
                ShopOrderId = item.ShopOrderId,
                OrderItemId = item.OrderItemId,
                Quantity = request.Quantity,
                Reason = request.Reason.Trim(),
                EstimatedRefund = estimate
            };
            await returns.CreateAsync(result, actorUserId, cancellationToken);
            await AppendHistoryAsync(result, actorUserId, cancellationToken);
            result = await returns.GetAsync(result.Id, cancellationToken) ?? throw new NotFoundAppException();
            await NotifyAsync(result, actorUserId, cancellationToken);
            await UnitOfWork.Save(cancellationToken);

            return result;
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    public async Task<IReadOnlyList<Entities.Orders.ReturnRecord>> GetShopAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureShopAsync(shopId, actorUserId, false, cancellationToken);
        var items = await returns.GetByShopAsync(shopId, cancellationToken);
        foreach (var item in items)
            item.History = await returns.GetHistoryAsync(item.Id, cancellationToken);

        return items;
    }

    public async Task<Entities.Orders.ReturnRecord> UpdateAsync(Guid shopId, Guid returnId, DTOs.Orders.ReturnUpdateInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureShopAsync(shopId, actorUserId, false, cancellationToken);
        var existing = await returns.GetAsync(returnId, cancellationToken) ?? throw new NotFoundAppException();
        if (existing.ShopId != shopId)
            throw new NotFoundAppException();
        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            _ = await orders.GetByIdAsync(existing.OrderId, null, cancellationToken) ?? throw new NotFoundAppException();

            existing = await returns.GetAsync(returnId, cancellationToken) ?? throw new NotFoundAppException();
            if (existing.Status == request.Status)
            {
                await UnitOfWork.Save(cancellationToken);

                return existing;
            }

            var allowed = existing.Status == ReturnStates.Requested && request.Status is ReturnStates.Approved or ReturnStates.Rejected || existing.Status == ReturnStates.Approved && request.Status is ReturnStates.Received or ReturnStates.Rejected;
            if (!allowed || request.Status == ReturnStates.Rejected && string.IsNullOrWhiteSpace(request.Note))
                throw new ConflictAppException(AppErrorCodes.ReturnTransitionInvalid);
            existing.Status = request.Status;
            existing.Note = request.Note?.Trim();
            await AppendHistoryAsync(existing, actorUserId, cancellationToken);
            if (existing.Status == ReturnStates.Received)
            {
                await LinkRefundAsync(existing, actorUserId, cancellationToken);
                if (existing.Status == ReturnStates.RefundRequested)
                    await AppendHistoryAsync(existing, actorUserId, cancellationToken);
            }

            await returns.UpdateAsync(existing.Id, existing.Status, existing.Note, existing.RefundId, actorUserId, cancellationToken);
            await NotifyAsync(existing, actorUserId, cancellationToken);
            await UnitOfWork.Save(cancellationToken);

            return existing;
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    public async Task<Entities.Orders.ReturnRecord> RequestRefundAsync(Guid orderId, Guid returnId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            _ = await orders.GetByIdAsync(orderId, actorUserId, cancellationToken) ?? throw new NotFoundAppException();

            var item = await returns.GetAsync(returnId, cancellationToken) ?? throw new NotFoundAppException();
            if (item.OrderId != orderId)
                throw new NotFoundAppException();
            if (item.RefundId.HasValue)
            {
                await UnitOfWork.Save(cancellationToken);

                return item;
            }

            if (item.Status != ReturnStates.Received)
                throw new ConflictAppException(AppErrorCodes.ReturnTransitionInvalid);
            await LinkRefundAsync(item, actorUserId, cancellationToken);
            if (!item.RefundId.HasValue)
                throw new ConflictAppException(AppErrorCodes.RefundPaymentRequired);
            await AppendHistoryAsync(item, actorUserId, cancellationToken);
            await returns.UpdateAsync(item.Id, item.Status, item.Note, item.RefundId, actorUserId, cancellationToken);
            await NotifyAsync(item, actorUserId, cancellationToken);
            await UnitOfWork.Save(cancellationToken);

            return item;
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    private async Task LinkRefundAsync(Entities.Orders.ReturnRecord item, Guid actorUserId, CancellationToken cancellationToken)
    {
        var payment = await orders.GetPaymentByOrderIdAsync(item.OrderId, cancellationToken) ?? throw new NotFoundAppException();
        if (payment.Status is not (PaymentStatuses.Paid or PaymentStatuses.PartiallyRefunded) || item.EstimatedRefund <= 0)
            return;
        var available = payment.Amount - await refunds.GetReservedAmountAsync(payment.Id, cancellationToken);
        if (available <= 0)
            return;
        var reason = "Return " + item.Id.ToString("N") + ": " + item.Reason;
        var refund = await CreateRefundAndReadAsync(new Entities.Orders.RefundRecord
        {
            Id = UnitOfWork.GeneratePrimaryKey(),
            PaymentId = payment.Id,
            OrderId = item.OrderId,
            SourceKind = RefundSources.ReturnedGoods,
            Amount = Math.Min(available, item.EstimatedRefund),
            Reason = reason[..Math.Min(reason.Length, 500)]
        }, actorUserId, cancellationToken);
        item.RefundId = refund.Id;
        item.Status = ReturnStates.RefundRequested;
    }

    private async Task<Entities.Orders.ReturnPolicy> ReadPolicyAsync(Guid shopId, CancellationToken cancellationToken)
    {
        var record = await returns.GetPolicyAsync(shopId, cancellationToken);

        return record is null ? new Entities.Orders.ReturnPolicy
        {
            ShopId = shopId
        }

        : JsonSerializer.Deserialize<Entities.Orders.ReturnPolicy>(record.PolicyJson) ?? throw new ConfigurationAppException();
    }

    private async Task EnsureShopAsync(Guid shopId, Guid actorUserId, bool manager, CancellationToken cancellationToken)
    {
        var allowed = manager ? await shops.CanManageMembershipsAsync(shopId, actorUserId, cancellationToken) : await shops.CanManageAsync(shopId, actorUserId, cancellationToken);
        if (!allowed)
            throw new ForbiddenAppException();
    }

    private Task AppendHistoryAsync(Entities.Orders.ReturnRecord item, Guid actorUserId, CancellationToken cancellationToken)
    {
        return returns.CreateHistoryAsync(UnitOfWork.GeneratePrimaryKey(), item.Id, item.Status, item.Note, item.RefundId, actorUserId, cancellationToken);
    }

    private Task NotifyAsync(Entities.Orders.ReturnRecord item, Guid actorUserId, CancellationToken cancellationToken)
    {
        return notifications.QueueAsync(item.OrderId, OrderNotificationMessages.ReturnTitle, OrderNotificationMessages.ReturnBody, [item.OrderNumber, item.ProductName, new FreshCart.Common.Notifications.OrderNotificationStatus
        {
            ResourceKey = OrderNotificationMessages.ReturnStatusPrefix + item.Status
        }], actorUserId, cancellationToken);
    }

    private static bool Eligible(Entities.Orders.ReturnItemContext item, Entities.Orders.ReturnPolicy policy)
    {
        return policy.Enabled && policy.WindowDays > 0 && policy.ProductIds.Contains(item.ProductId) && item.Status == OrderStatuses.Delivered && item.DeliveredAt.HasValue && DateTime.UtcNow <= item.DeliveredAt.Value.AddDays(policy.WindowDays);
    }

    private static decimal Round(decimal value)
    {
        return decimal.Round(value, 2, MidpointRounding.AwayFromZero);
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
}
