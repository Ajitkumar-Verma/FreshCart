using FreshCart.Common.Contracts;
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
    ICoreServices coreServices,
    IReturnRepository returns,
    IOrderRepository orders,
    IShopRepository shops,
    IProductRepository products,
    IOrderDocumentService documents,
    IRefundRepository refunds,
    IOrderNotificationService notifications
)
    : ServiceBase(coreServices), IReturnService
{
    public async Task<DTOs.Orders.ReturnPolicy> GetPolicyAsync(Guid shopId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        await EnsureShopAsync(unitOfWork, shopId, actorUserId, false);

        var policy = await ReadPolicyAsync(unitOfWork, shopId);
        policy.CanEdit = await shops.CanManageMembershipsAsync(unitOfWork, shopId, actorUserId);

        return Mapper.Map<DTOs.Orders.ReturnPolicy>(policy);
    }

    public async Task<DTOs.Orders.ReturnPolicy> SetPolicyAsync(Guid shopId, DTOs.Orders.ReturnPolicyInput input, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            var request = Mapper.Map<Entities.Orders.ReturnPolicy>(input);
            await EnsureShopAsync(unitOfWork, shopId, actorUserId, true);

            request.ShopId = shopId;
            request.CanEdit = false;
            request.Instructions = request.Instructions.Trim();
            request.Rules = request.Rules.Trim();
            request.ProductIds = request.ProductIds.Distinct().ToArray();
            Guard.ThrowIf<ValidationAppException>(request.WindowDays is < 0 or > 365 || request.Enabled && (request.WindowDays == 0 || request.ProductIds.Count == 0 || request.Instructions.Length == 0 || request.Rules.Length == 0), AppErrorCodes.ReturnPolicyInvalid);

            foreach (var productId in request.ProductIds)
            {
                Guard.ThrowIf<ValidationAppException>(await products.GetShopIdAsync(unitOfWork, productId) != shopId, AppErrorCodes.ReturnPolicyInvalid);
            }

            var existing = await returns.GetPolicyAsync(unitOfWork, shopId);
            var json = JsonSerializer.Serialize(request);
            if (existing is null)
            {
                await returns.CreatePolicyAsync(unitOfWork, unitOfWork.GeneratePrimaryKey(), shopId, json, actorUserId);
            }
            else
            {
                await returns.UpdatePolicyAsync(unitOfWork, shopId, json, actorUserId);
            }

            await unitOfWork.Save();

            request.CanEdit = true;

            return Mapper.Map<DTOs.Orders.ReturnPolicy>(request);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Orders.ReturnOverview> GetMineAsync(Guid orderId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        _ = Guard.Found(await orders.GetByIdAsync(unitOfWork, orderId, actorUserId));

        var requests = await returns.GetByOrderAsync(unitOfWork, orderId);
        foreach (var record in requests)
        {
            record.History = await returns.GetHistoryAsync(unitOfWork, record.Id);
        }

        var now = Clock.GetUtcNow().UtcDateTime;
        var options = new List<Entities.Orders.ReturnOption>();
        foreach (var item in await returns.GetItemsAsync(unitOfWork, orderId))
        {
            var policy = await ReadPolicyAsync(unitOfWork, item.ShopId);
            var available = item.Quantity - requests.Where(record => record.OrderItemId == item.OrderItemId && record.Status != ReturnStates.Rejected).Sum(record => record.Quantity);
            if (!Eligible(item, policy, now) || available <= 0)
            {
                continue;
            }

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

        var overview = new Entities.Orders.ReturnOverview
        {
            Requests = requests,
            EligibleItems = options
        };

        return Mapper.Map<DTOs.Orders.ReturnOverview>(overview);
    }

    public async Task<DTOs.Orders.ReturnRecord> RequestAsync(Guid orderId, DTOs.Orders.ReturnCreateInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            _ = Guard.Found(await orders.GetByIdAsync(unitOfWork, orderId, actorUserId));

            var item = Guard.Found((await returns.GetItemsAsync(unitOfWork, orderId)).SingleOrDefault(item => item.OrderItemId == request.OrderItemId));
            var policy = await ReadPolicyAsync(unitOfWork, item.ShopId);
            var existing = (await returns.GetByOrderAsync(unitOfWork, orderId)).Where(record => record.Status != ReturnStates.Rejected).ToArray();
            var sameItem = existing.Where(record => record.OrderItemId == item.OrderItemId).ToArray();
            var remaining = item.Quantity - sameItem.Sum(record => record.Quantity);
            Guard.ThrowIf<ConflictAppException>(!Eligible(item, policy, Clock.GetUtcNow().UtcDateTime) || request.Quantity <= 0 || request.Quantity > remaining || string.IsNullOrWhiteSpace(request.Reason), AppErrorCodes.ReturnNotEligible);

            var document = await documents.GetAsync(unitOfWork, orderId, actorUserId, false);
            var shipment = document.Shipments.Single(shipment => shipment.ShopOrderId == item.ShopOrderId);
            Guard.ThrowIfNot<ConflictAppException>(shipment.DiscountAmount.HasValue, AppErrorCodes.ReturnNotEligible);

            var tax = shipment.Tax?.Items.SingleOrDefault(line => line.ProductVariantId == item.ProductVariantId);
            var net = tax?.GrossAmount ?? Round(item.LineTotal - (shipment.Subtotal == 0 ? 0 : shipment.DiscountAmount!.Value * item.LineTotal / shipment.Subtotal));
            var remainingItemValue = Math.Max(0, net - sameItem.Sum(record => record.EstimatedRefund));
            var remainingShopValue = Math.Max(0, shipment.Subtotal - shipment.DiscountAmount!.Value - existing.Where(record => record.ShopOrderId == item.ShopOrderId).Sum(record => record.EstimatedRefund));
            var estimate = Math.Min(remainingShopValue, Math.Min(remainingItemValue, request.Quantity == remaining ? remainingItemValue : Round(net * request.Quantity / item.Quantity)));
            var result = Mapper.Map<Entities.Orders.ReturnRecord>(request);
            result.Id = unitOfWork.GeneratePrimaryKey();
            result.OrderId = orderId;
            result.ShopOrderId = item.ShopOrderId;
            result.Reason = result.Reason.Trim();
            result.EstimatedRefund = estimate;

            await returns.CreateAsync(unitOfWork, result, actorUserId);
            await AppendHistoryAsync(unitOfWork, result, actorUserId);

            result = Guard.Found(await returns.GetAsync(unitOfWork, result.Id));

            await NotifyAsync(unitOfWork, result, actorUserId);

            var created = Mapper.Map<DTOs.Orders.ReturnRecord>(result);

            await unitOfWork.Save();

            return created;
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<PageResult<DTOs.Orders.ReturnRecord>> GetShopPageAsync(Guid shopId, DTOs.Orders.ReturnPageInput request, Guid actorUserId)
    {
        var page = PageArguments.From(request, ListSortKeys.ShopReturns);

        await using var unitOfWork = await InitialiseUnitOfWork();

        await EnsureShopAsync(unitOfWork, shopId, actorUserId, false);

        var rows = await returns.GetShopPageAsync(unitOfWork, page, shopId, request.Status);
        foreach (var row in rows.Items)
        {
            row.History = await returns.GetHistoryAsync(unitOfWork, row.Id);
        }

        return rows.Map(row => Mapper.Map<Entities.Orders.ReturnPageRecord, DTOs.Orders.ReturnRecord>(row));
    }

    public async Task<IReadOnlyList<DTOs.Orders.ReturnRecord>> GetShopAsync(Guid shopId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        await EnsureShopAsync(unitOfWork, shopId, actorUserId, false);

        var items = await returns.GetByShopAsync(unitOfWork, shopId);
        foreach (var item in items)
        {
            item.History = await returns.GetHistoryAsync(unitOfWork, item.Id);
        }

        return Mapper.Map<IReadOnlyList<DTOs.Orders.ReturnRecord>>(items);
    }

    public async Task<DTOs.Orders.ReturnRecord> UpdateAsync(Guid shopId, Guid returnId, DTOs.Orders.ReturnUpdateInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            await EnsureShopAsync(unitOfWork, shopId, actorUserId, false);

            var existing = Guard.Found(await returns.GetAsync(unitOfWork, returnId));
            Guard.ThrowIf<NotFoundAppException>(existing.ShopId != shopId, AppErrorCodes.NotFound);

            _ = Guard.Found(await orders.GetByIdAsync(unitOfWork, existing.OrderId, null));

            existing = Guard.Found(await returns.GetAsync(unitOfWork, returnId));
            if (existing.Status == request.Status)
            {
                var unchanged = Mapper.Map<DTOs.Orders.ReturnRecord>(existing);

                await unitOfWork.Save();

                return unchanged;
            }

            var allowed = existing.Status == ReturnStates.Requested && request.Status is ReturnStates.Approved or ReturnStates.Rejected || existing.Status == ReturnStates.Approved && request.Status is ReturnStates.Received or ReturnStates.Rejected;
            Guard.ThrowIf<ConflictAppException>(!allowed || request.Status == ReturnStates.Rejected && string.IsNullOrWhiteSpace(request.Note), AppErrorCodes.ReturnTransitionInvalid);

            existing.Status = request.Status;
            existing.Note = request.Note?.Trim();
            await AppendHistoryAsync(unitOfWork, existing, actorUserId);
            if (existing.Status == ReturnStates.Received)
            {
                await LinkRefundAsync(unitOfWork, existing, actorUserId);
                if (existing.Status == ReturnStates.RefundRequested)
                {
                    await AppendHistoryAsync(unitOfWork, existing, actorUserId);
                }
            }

            await returns.UpdateAsync(unitOfWork, existing.Id, existing.Status, existing.Note, existing.RefundId, actorUserId);
            await NotifyAsync(unitOfWork, existing, actorUserId);

            var updated = Mapper.Map<DTOs.Orders.ReturnRecord>(existing);

            await unitOfWork.Save();

            return updated;
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Orders.ReturnRecord> RequestRefundAsync(Guid orderId, Guid returnId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            _ = Guard.Found(await orders.GetByIdAsync(unitOfWork, orderId, actorUserId));

            var item = Guard.Found(await returns.GetAsync(unitOfWork, returnId));
            Guard.ThrowIf<NotFoundAppException>(item.OrderId != orderId, AppErrorCodes.NotFound);
            if (item.RefundId.HasValue)
            {
                var linked = Mapper.Map<DTOs.Orders.ReturnRecord>(item);

                await unitOfWork.Save();

                return linked;
            }

            Guard.ThrowIf<ConflictAppException>(item.Status != ReturnStates.Received, AppErrorCodes.ReturnTransitionInvalid);

            await LinkRefundAsync(unitOfWork, item, actorUserId);
            Guard.ThrowIfNot<ConflictAppException>(item.RefundId.HasValue, AppErrorCodes.RefundPaymentRequired);

            await AppendHistoryAsync(unitOfWork, item, actorUserId);
            await returns.UpdateAsync(unitOfWork, item.Id, item.Status, item.Note, item.RefundId, actorUserId);
            await NotifyAsync(unitOfWork, item, actorUserId);

            var refunded = Mapper.Map<DTOs.Orders.ReturnRecord>(item);

            await unitOfWork.Save();

            return refunded;
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    /// <summary>Creates a pending refund for a received return when the payment allows it and links it to the return.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="item">Return being refunded; its refund link and status are updated.</param>
    /// <param name="actorUserId">User performing the operation.</param>
    /// <returns>A task that completes when the refund is linked, or immediately when no refund is possible.</returns>
    private async Task LinkRefundAsync(IUnitOfWork unitOfWork, Entities.Orders.ReturnRecord item, Guid actorUserId)
    {
        var payment = Guard.Found(await orders.GetPaymentByOrderIdAsync(unitOfWork, item.OrderId));
        if (payment.Status is not (PaymentStatuses.Paid or PaymentStatuses.PartiallyRefunded) || item.EstimatedRefund <= 0)
        {
            return;
        }

        var available = payment.Amount - await refunds.GetReservedAmountAsync(unitOfWork, payment.Id);
        if (available <= 0)
        {
            return;
        }

        var reason = "Return " + item.Id.ToString("N") + ": " + item.Reason;
        var refund = await CreateRefundAndReadAsync(unitOfWork, new Entities.Orders.RefundRecord
        {
            Id = unitOfWork.GeneratePrimaryKey(),
            PaymentId = payment.Id,
            OrderId = item.OrderId,
            SourceKind = RefundSources.ReturnedGoods,
            Amount = Math.Min(available, item.EstimatedRefund),
            Reason = reason[..Math.Min(reason.Length, 500)]
        }, actorUserId);
        item.RefundId = refund.Id;
        item.Status = ReturnStates.RefundRequested;
    }

    /// <summary>Reads a shop's return policy, or a disabled default when none is saved.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="shopId">Shop whose policy is read.</param>
    /// <returns>The shop's return policy.</returns>
    private async Task<Entities.Orders.ReturnPolicy> ReadPolicyAsync(IUnitOfWork unitOfWork, Guid shopId)
    {
        var record = await returns.GetPolicyAsync(unitOfWork, shopId);
        if (record is null)
        {
            return new Entities.Orders.ReturnPolicy
            {
                ShopId = shopId
            };
        }

        return Guard.ThrowIfNull<ConfigurationAppException, Entities.Orders.ReturnPolicy>(JsonSerializer.Deserialize<Entities.Orders.ReturnPolicy>(record.PolicyJson), AppErrorCodes.InternalError);
    }

    /// <summary>Confirms the actor can manage the shop, or its memberships when a manager is required.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="shopId">Shop being accessed.</param>
    /// <param name="actorUserId">User performing the operation.</param>
    /// <param name="manager">True when membership-level management is required.</param>
    /// <returns>A task that completes when access is confirmed.</returns>
    private async Task EnsureShopAsync(IUnitOfWork unitOfWork, Guid shopId, Guid actorUserId, bool manager)
    {
        var allowed = manager ? await shops.CanManageMembershipsAsync(unitOfWork, shopId, actorUserId) : await shops.CanManageAsync(unitOfWork, shopId, actorUserId);
        Guard.ThrowIfNot<ForbiddenAppException>(allowed, AppErrorCodes.Forbidden);
    }

    /// <summary>Appends the return's current state to its append-only history.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="item">Return whose state is recorded.</param>
    /// <param name="actorUserId">User performing the operation.</param>
    /// <returns>A task that completes when the history row is written.</returns>
    private Task AppendHistoryAsync(IUnitOfWork unitOfWork, Entities.Orders.ReturnRecord item, Guid actorUserId)
    {
        return returns.CreateHistoryAsync(unitOfWork, unitOfWork.GeneratePrimaryKey(), item.Id, item.Status, item.Note, item.RefundId, actorUserId);
    }

    /// <summary>Queues the customer notification for a return status change in the caller's unit of work.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="item">Return whose status changed.</param>
    /// <param name="actorUserId">User performing the operation.</param>
    /// <returns>A task that completes when the notification is queued.</returns>
    private Task NotifyAsync(IUnitOfWork unitOfWork, Entities.Orders.ReturnRecord item, Guid actorUserId)
    {
        return notifications.QueueAsync(unitOfWork, item.OrderId, OrderNotificationMessages.ReturnTitle, OrderNotificationMessages.ReturnBody, [item.OrderNumber, item.ProductName, new FreshCart.Common.Notifications.OrderNotificationStatus
        {
            ResourceKey = OrderNotificationMessages.ReturnStatusPrefix + item.Status
        }], actorUserId);
    }

    /// <summary>Tests whether a delivered item can currently be returned under the shop's policy.</summary>
    /// <param name="item">Delivered order item context.</param>
    /// <param name="policy">Return policy of the item's shop.</param>
    /// <param name="now">The current UTC time of the operation.</param>
    /// <returns>True when the item is within the return window and covered by the policy.</returns>
    private static bool Eligible(Entities.Orders.ReturnItemContext item, Entities.Orders.ReturnPolicy policy, DateTime now)
    {
        return policy.Enabled && policy.WindowDays > 0 && policy.ProductIds.Contains(item.ProductId) && item.Status == OrderStatuses.Delivered && item.DeliveredAt.HasValue && now <= item.DeliveredAt.Value.AddDays(policy.WindowDays);
    }

    /// <summary>Rounds a money value to two decimals, away from zero.</summary>
    /// <param name="value">Value to round.</param>
    /// <returns>The rounded value.</returns>
    private static decimal Round(decimal value)
    {
        return decimal.Round(value, 2, MidpointRounding.AwayFromZero);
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
}
