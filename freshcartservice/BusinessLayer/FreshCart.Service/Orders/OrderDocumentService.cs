using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.Common.Localization;
using FreshCart.IRepository.Marketplace;
using FreshCart.IRepository.Orders;
using FreshCart.IRepository.Shopping;
using FreshCart.IService.Orders;
using System.Text.Json;

namespace FreshCart.Service.Orders;
public sealed class OrderDocumentService(
    IOrderRepository orders,
    IShipmentTrackingRepository tracking,
    IOrderDocumentRepository documents,
    IRefundRepository refunds,
    IAddressRepository addresses,
    IShopRepository shops,
    IShopBranchRepository branches,
    IDeliveryConfigurationRepository delivery,
    IUnitOfWork unitOfWork,
    IErrorLocalizer localizer,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), IOrderDocumentService
{
    public async Task<DTOs.Orders.OrderPdf> GetVersionPdfAsync(Guid orderId, int revisionNumber, Guid actorUserId, bool isPlatformAdmin, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (revisionNumber < 0)
            throw new ValidationAppException();
        _ = await orders.GetByIdAsync(orderId, isPlatformAdmin ? null : actorUserId, cancellationToken) ?? throw new NotFoundAppException();

        var json = await documents.GetVersionAsync(orderId, revisionNumber, cancellationToken) ?? throw new NotFoundAppException();
        var document = JsonSerializer.Deserialize<Entities.Orders.OrderDocument>(json) ?? throw new InvalidOperationException("Invalid invoice version.");

        return new DTOs.Orders.OrderPdf
        {
            FileName = document.DocumentNumber + ".pdf",
            Content = OrderPdfRenderer.Render(document, localizer)
        };
    }

    public async Task CaptureAsync(Guid orderId, DTOs.Orders.CheckoutInput request, Guid? couponShopId, Guid actorUserId, Entities.Tax.CheckoutTaxSummary tax, CancellationToken cancellationToken = default)
    {
        var order = await orders.GetByIdAsync(orderId, actorUserId, cancellationToken) ?? throw new NotFoundAppException();

        var purchaser = await documents.GetRecipientAsync(orderId, cancellationToken) ?? throw new NotFoundAppException();
        var document = await BuildLegacyAsync(order, cancellationToken);
        document.CustomerName = purchaser.DisplayName;
        document.CustomerEmail = purchaser.Email;
        document.DeliveryAddress = await addresses.GetByIdAsync(actorUserId, request.AddressId, cancellationToken) ?? throw new NotFoundAppException();
        document.CouponCode = request.CouponCode?.Trim();
        document.HistoricalDetailsAvailable = true;
        foreach (var shipment in document.Shipments)
        {
            var selection = request.Shops.Single(item => item.ShopId == shipment.ShopId);
            var shop = await shops.GetByIdAsync(shipment.ShopId, cancellationToken) ?? throw new NotFoundAppException();

            var branch = await branches.GetByIdAsync(shipment.ShopId, selection.BranchId, cancellationToken) ?? throw new NotFoundAppException();

            var slot = await delivery.GetSlotByIdAsync(selection.BranchId, selection.DeliverySlotId, cancellationToken) ?? throw new NotFoundAppException();
            shipment.ShopName = shop.Name;
            shipment.BranchName = branch.Name;
            shipment.DispatchAddress = $"{branch.AddressLine}, {branch.City} {branch.PostalCode}";
            shipment.StartsAt = slot.StartsAt;
            shipment.EndsAt = slot.EndsAt;
        }

        AllocateDiscount(document, couponShopId);
        document.Tax = tax;
        foreach (var shipment in document.Shipments)
        {
            shipment.Tax = tax.Shipments.Single(item => item.ShopId == shipment.ShopId);
            shipment.DiscountAmount = shipment.Tax.DiscountAmount;
            shipment.GrandTotal = shipment.Tax.GrossAmount;
        }

        await documents.CreateSnapshotAsync(UnitOfWork.GeneratePrimaryKey(), orderId, JsonSerializer.Serialize(document), actorUserId, cancellationToken);
    }

    public async Task<Entities.Orders.OrderDocument> GetAsync(Guid orderId, Guid actorUserId, bool isPlatformAdmin, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var order = await orders.GetByIdAsync(orderId, isPlatformAdmin ? null : actorUserId, cancellationToken) ?? throw new NotFoundAppException();

        var snapshot = await documents.GetSnapshotAsync(orderId, cancellationToken);
        var document = snapshot is null ? await BuildLegacyAsync(order, cancellationToken) : JsonSerializer.Deserialize<Entities.Orders.OrderDocument>(snapshot) ?? throw new InvalidOperationException("Invalid saved order document.");
        document.Totals = order;
        var shopOrders = await orders.GetShopOrdersByOrderIdAsync(orderId, cancellationToken);
        foreach (var shipment in document.Shipments)
        {
            var current = shopOrders.SingleOrDefault(item => item.Id == shipment.ShopOrderId);
            if (current is not null)
                shipment.Status = current.Status;
            shipment.Tracking = await tracking.GetAsync(shipment.ShopOrderId, cancellationToken);
        }

        document.Payment = await orders.GetPaymentByOrderIdAsync(orderId, cancellationToken);
        if (document.Payment is not null)
        {
            document.AmountPaid = document.Payment.PaidAt.HasValue ? document.Payment.Amount : 0;
            document.AmountRefunded = await refunds.GetCompletedAmountAsync(document.Payment.Id, cancellationToken);
        }

        document.AmountPaid += await documents.GetBalanceReceiptsAsync(orderId, cancellationToken);
        document.AmountDue = order.OrderStatus == OrderStatuses.Cancelled ? 0 : Math.Max(0, order.GrandTotal - document.AmountPaid + document.AmountRefunded);
        document.Timeline = await documents.GetTimelineAsync(orderId, cancellationToken);

        return document;
    }

    public async Task<DTOs.Orders.OrderPdf> GetPdfAsync(Guid orderId, Guid actorUserId, bool isPlatformAdmin, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var document = await GetAsync(orderId, actorUserId, isPlatformAdmin, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        return new DTOs.Orders.OrderPdf
        {
            FileName = $"{document.DocumentNumber}.pdf",
            Content = OrderPdfRenderer.Render(document, localizer)
        };
    }

    private async Task<Entities.Orders.OrderDocument> BuildLegacyAsync(Entities.Orders.OrderSummary order, CancellationToken cancellationToken)
    {
        var shipments = new List<Entities.Orders.OrderShipmentDocument>();
        foreach (var shopOrder in await orders.GetShopOrdersByOrderIdAsync(order.Id, cancellationToken))
        {
            var items = await orders.GetItemsByShopOrderIdAsync(shopOrder.Id, cancellationToken);
            shipments.Add(new Entities.Orders.OrderShipmentDocument
            {
                ShopOrderId = shopOrder.Id,
                ShopId = shopOrder.ShopId,
                DeliveryDate = shopOrder.DeliveryDate,
                Status = shopOrder.Status,
                Subtotal = items.Sum(item => item.LineTotal),
                DeliveryFee = shopOrder.DeliveryFee,
                Items = items
            });
        }

        return new Entities.Orders.OrderDocument
        {
            OrderId = order.Id,
            DocumentNumber = $"FC-{order.Id:N}",
            IssuedAtUtc = order.CreatedOn,
            Totals = order,
            Shipments = shipments
        };
    }

    private static void AllocateDiscount(Entities.Orders.OrderDocument document, Guid? couponShopId)
    {
        var eligible = document.Shipments.Where(item => !couponShopId.HasValue || item.ShopId == couponShopId.Value).OrderBy(item => item.ShopId).ToList();
        var eligibleSubtotal = eligible.Sum(item => item.Subtotal);
        decimal cumulativeSubtotal = 0;
        decimal allocated = 0;
        foreach (var shipment in document.Shipments)
        {
            shipment.DiscountAmount = 0;
            shipment.GrandTotal = shipment.Subtotal + shipment.DeliveryFee;
        }

        foreach (var shipment in eligible)
        {
            cumulativeSubtotal += shipment.Subtotal;
            var target = eligibleSubtotal == 0 ? 0 : decimal.Round(document.Totals.DiscountAmount * cumulativeSubtotal / eligibleSubtotal, 2, MidpointRounding.AwayFromZero);
            shipment.DiscountAmount = target - allocated;
            shipment.GrandTotal -= shipment.DiscountAmount;
            allocated = target;
        }
    }
}
