using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Validation;
using FreshCart.Common.Persistence;
using FreshCart.Common.Localization;
using FreshCart.IRepository.Marketplace;
using FreshCart.IRepository.Orders;
using FreshCart.IRepository.Shopping;
using FreshCart.IService.Orders;
using FreshCart.Service.Common;
using System.Text.Json;

namespace FreshCart.Service.Orders;
public sealed class OrderDocumentService(
    ICoreServices coreServices,
    IOrderRepository orders,
    IShipmentTrackingRepository tracking,
    IOrderDocumentRepository documents,
    IRefundRepository refunds,
    IAddressRepository addresses,
    IShopRepository shops,
    IShopBranchRepository branches,
    IDeliveryConfigurationRepository delivery,
    IErrorLocalizer localizer
)
    : ServiceBase(coreServices), IOrderDocumentService
{
    public async Task<DTOs.Files.FileContent> GetVersionPdfAsync(Guid orderId, int revisionNumber, Guid actorUserId, bool isPlatformAdmin)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        Guard.ThrowIf<ValidationAppException>(revisionNumber < 0, AppErrorCodes.Validation);
        _ = Guard.Found(await orders.GetByIdAsync(unitOfWork, orderId, isPlatformAdmin ? null : actorUserId));

        var json = Guard.Found(await documents.GetVersionAsync(unitOfWork, orderId, revisionNumber));
        var document = JsonSerializer.Deserialize<Entities.Orders.OrderDocument>(json) ?? throw new InvalidOperationException("Invalid invoice version.");

        return new DTOs.Files.FileContent
        {
            FileName = document.DocumentNumber + ".pdf",
            ContentType = HttpResponsePolicy.PdfContentType,
            Content = OrderPdfRenderer.Render(document, localizer, Clock.GetUtcNow().UtcDateTime)
        };
    }

    public async Task CaptureAsync(IUnitOfWork unitOfWork, Guid orderId, DTOs.Orders.CheckoutInput request, Guid? couponShopId, Guid actorUserId, DTOs.Tax.CheckoutTaxSummary taxSummary)
    {
        var tax = Mapper.Map<Entities.Tax.CheckoutTaxSummary>(taxSummary);
        var order = Guard.Found(await orders.GetByIdAsync(unitOfWork, orderId, actorUserId));

        var purchaser = Guard.Found(await documents.GetRecipientAsync(unitOfWork, orderId));
        var document = await BuildLegacyAsync(unitOfWork, order);
        document.CustomerName = purchaser.DisplayName;
        document.CustomerEmail = purchaser.Email;
        document.DeliveryAddress = Guard.Found(await addresses.GetByIdAsync(unitOfWork, actorUserId, request.AddressId));
        document.CouponCode = request.CouponCode?.Trim();
        document.HistoricalDetailsAvailable = true;
        foreach (var shipment in document.Shipments)
        {
            var selection = request.Shops.Single(item => item.ShopId == shipment.ShopId);
            var shop = Guard.Found(await shops.GetByIdAsync(unitOfWork, shipment.ShopId));

            var branch = Guard.Found(await branches.GetByIdAsync(unitOfWork, shipment.ShopId, selection.BranchId));

            var slot = Guard.Found(await delivery.GetSlotByIdAsync(unitOfWork, selection.BranchId, selection.DeliverySlotId));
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

        await documents.CreateSnapshotAsync(unitOfWork, unitOfWork.GeneratePrimaryKey(), orderId, JsonSerializer.Serialize(document), actorUserId);
    }

    public async Task<DTOs.Orders.OrderDocument> GetAsync(Guid orderId, Guid actorUserId, bool isPlatformAdmin)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return await GetAsync(unitOfWork, orderId, actorUserId, isPlatformAdmin);
    }

    public async Task<DTOs.Orders.OrderDocument> GetAsync(IUnitOfWork unitOfWork, Guid orderId, Guid actorUserId, bool isPlatformAdmin)
    {
        var document = await LoadAsync(unitOfWork, orderId, actorUserId, isPlatformAdmin);

        return Mapper.Map<DTOs.Orders.OrderDocument>(document);
    }

    public async Task<DTOs.Files.FileContent> GetPdfAsync(Guid orderId, Guid actorUserId, bool isPlatformAdmin)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        var document = await LoadAsync(unitOfWork, orderId, actorUserId, isPlatformAdmin);

        return new DTOs.Files.FileContent
        {
            FileName = $"{document.DocumentNumber}.pdf",
            ContentType = HttpResponsePolicy.PdfContentType,
            Content = OrderPdfRenderer.Render(document, localizer, Clock.GetUtcNow().UtcDateTime)
        };
    }

    /// <summary>Loads the saved order document, or rebuilds it from live rows, and refreshes its live status, payment and timeline.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="orderId">Order identifier.</param>
    /// <param name="actorUserId">Identifier of the account performing the action.</param>
    /// <param name="isPlatformAdmin">True when the actor is a platform administrator.</param>
    /// <returns>The current order document.</returns>
    private async Task<Entities.Orders.OrderDocument> LoadAsync(IUnitOfWork unitOfWork, Guid orderId, Guid actorUserId, bool isPlatformAdmin)
    {
        var order = Guard.Found(await orders.GetByIdAsync(unitOfWork, orderId, isPlatformAdmin ? null : actorUserId));

        var snapshot = await documents.GetSnapshotAsync(unitOfWork, orderId);
        var document = snapshot is null ? await BuildLegacyAsync(unitOfWork, order) : JsonSerializer.Deserialize<Entities.Orders.OrderDocument>(snapshot) ?? throw new InvalidOperationException("Invalid saved order document.");
        document.Totals = order;
        var shopOrders = await orders.GetShopOrdersByOrderIdAsync(unitOfWork, orderId);
        foreach (var shipment in document.Shipments)
        {
            var current = shopOrders.SingleOrDefault(item => item.Id == shipment.ShopOrderId);
            if (current is not null)
                shipment.Status = current.Status;
            shipment.Tracking = await tracking.GetAsync(unitOfWork, shipment.ShopOrderId);
        }

        document.Payment = await orders.GetPaymentByOrderIdAsync(unitOfWork, orderId);
        if (document.Payment is not null)
        {
            document.AmountPaid = document.Payment.PaidAt.HasValue ? document.Payment.Amount : 0;
            document.AmountRefunded = await refunds.GetCompletedAmountAsync(unitOfWork, document.Payment.Id);
        }

        document.AmountPaid += await documents.GetBalanceReceiptsAsync(unitOfWork, orderId);
        document.AmountDue = order.OrderStatus == OrderStatuses.Cancelled ? 0 : Math.Max(0, order.GrandTotal - document.AmountPaid + document.AmountRefunded);
        document.Timeline = await documents.GetTimelineAsync(unitOfWork, orderId);

        return document;
    }

    /// <summary>Builds an order document from live rows for orders that have no saved snapshot.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="order">The order the document describes.</param>
    /// <returns>The reconstructed document.</returns>
    private async Task<Entities.Orders.OrderDocument> BuildLegacyAsync(IUnitOfWork unitOfWork, Entities.Orders.OrderSummary order)
    {
        var shipments = new List<Entities.Orders.OrderShipmentDocument>();
        foreach (var shopOrder in await orders.GetShopOrdersByOrderIdAsync(unitOfWork, order.Id))
        {
            var items = await orders.GetItemsByShopOrderIdAsync(unitOfWork, shopOrder.Id);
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

    /// <summary>Spreads the order discount over the eligible shipments in proportion to their subtotals.</summary>
    /// <param name="document">The document whose shipments receive the discount.</param>
    /// <param name="couponShopId">The shop a shop-specific coupon applies to, or null for all shops.</param>
    /// <returns>Nothing; the shipments are updated in place.</returns>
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
