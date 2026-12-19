using FreshCart.Common.Contracts;
using FreshCart.Service.Common;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Constants;
using FreshCart.Common.Persistence;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Marketplace;
using FreshCart.IRepository.Orders;
using FreshCart.IRepository.Inventory;
using FreshCart.IRepository.Shopping;
using FreshCart.Service.Shopping;
using FreshCart.IService.Orders;
using FreshCart.IService.Shopping;
using FreshCart.IService.Notifications;
using FreshCart.Common.Notifications;

namespace FreshCart.Service.Orders;
public sealed class OrderService(
    ICoreServices coreServices,
    IOrderRepository orders,
    IShopRepository shops,
    ICartRepository carts,
    IAddressRepository addresses,
    IInventoryRepository inventory,
    IShopBranchRepository branches,
    IDeliveryConfigurationRepository delivery,
    ICouponService coupons,
    ICartService customerCarts,
    IRazorpayGateway razorpay,
    IPaymentRecoveryService payments,
    ICheckoutAttemptService checkoutAttempts,
    IPurchaseReliabilityRepository reliability,
    IShipmentTrackingRepository tracking,
    IOrderDocumentService documents,
    IOrderNotificationService notifications,
    IDirectPurchaseService directPurchases,
    FreshCart.IService.Tax.ITaxService taxes,
    FreshCart.IService.Catalog.IProductService products,
    FreshCart.IRepository.Tax.ITaxRepository productTaxes,
    IOrderDocumentRepository invoiceRecords,
    IRefundRepository revisionRefunds,
    ILoyaltyService loyalty
)
    : ServiceBase(coreServices), IOrderService
{
    private static readonly string[] _weightUnits = ["kg", "g", "kilogram", "gram", "kilograms", "grams"];

    public async Task<DTOs.Orders.OrderDocument> ConfirmRevisionBalanceAsync(Guid orderId, DTOs.Orders.RevisionBalanceInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);

        try
        {
            Guard.ThrowIf<ValidationAppException>(string.IsNullOrWhiteSpace(request.ReceiptReference), AppErrorCodes.Validation);

            var document = await documents.GetAsync(unitOfWork, orderId, actorUserId, true);
            Guard.ThrowIf<ConflictAppException>(document.RevisionNumber == 0 || document.Totals.OrderStatus == OrderStatuses.Cancelled || document.Payment?.PaidAt is null, AppErrorCodes.Conflict);
            Guard.ThrowIf<ConflictAppException>(document.AmountDue > 0 && document.AmountDue != request.Amount, AppErrorCodes.CheckoutQuoteChanged);
            if (document.AmountDue > 0)
                await invoiceRecords.CreateBalanceReceiptAsync(unitOfWork, unitOfWork.GeneratePrimaryKey(), orderId, document.AmountDue, request.ReceiptReference.Trim(), actorUserId);
            await loyalty.ReconcileAsync(unitOfWork, orderId);
            var confirmed = await documents.GetAsync(unitOfWork, orderId, actorUserId, true);
            await unitOfWork.Save();

            return confirmed;
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<IReadOnlyList<DTOs.Orders.SubstitutionProposal>> GetSubstitutionsAsync(Guid shopOrderId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        var shipment = Guard.Found(await orders.GetShopOrderAsync(unitOfWork, shopOrderId));
        if (await orders.GetByIdAsync(unitOfWork, shipment.OrderId, actorUserId)is null)
            await EnsureCanManageAsync(unitOfWork, shipment.ShopId, actorUserId);

        var proposals = await orders.GetSubstitutionsAsync(unitOfWork, shopOrderId);

        return Mapper.Map<IReadOnlyList<DTOs.Orders.SubstitutionProposal>>(proposals);
    }

    public async Task ProposeSubstitutionAsync(Guid shopOrderId, DTOs.Orders.SubstitutionProposalInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);

        try
        {
            var linkage = Guard.Found(await orders.GetShopOrderAsync(unitOfWork, shopOrderId));
            Guard.Found(await orders.GetByIdAsync(unitOfWork, linkage.OrderId, null));

            var shipment = Guard.Found(await orders.GetShopOrderAsync(unitOfWork, shopOrderId));
            await EnsureCanManageAsync(unitOfWork, shipment.ShopId, actorUserId);
            Guard.ThrowIf<ConflictAppException>(shipment.Status > OrderStatuses.Preparing, AppErrorCodes.Conflict);
            var item = Guard.Found((await orders.GetItemsByShopOrderIdAsync(unitOfWork, shopOrderId)).SingleOrDefault(item => item.Id == request.OrderItemId));
            var weightAdjustment = request.ProductVariantId == item.ProductVariantId && request.Quantity.HasValue && request.Quantity.Value != item.Quantity;
            Guard.ThrowIf<ValidationAppException>((!weightAdjustment && item.SubstitutionPreference == SubstitutionPreferences.NoSubstitutions) || string.IsNullOrWhiteSpace(request.Reason), AppErrorCodes.Validation);
            Guard.ThrowIf<ValidationAppException>(weightAdjustment && !_weightUnits.Contains(item.UnitName.Trim().ToLowerInvariant()), AppErrorCodes.Validation);
            var proposedQuantity = request.Quantity ?? item.Quantity;
            Guard.ThrowIf<ValidationAppException>(proposedQuantity < PurchaseLimits.MinimumQuantity || proposedQuantity > PurchaseLimits.MaximumQuantity || decimal.Round(proposedQuantity, 3) != proposedQuantity, AppErrorCodes.Validation);
            Guard.ThrowIf<ConflictAppException>((await orders.GetSubstitutionsAsync(unitOfWork, shopOrderId)).Any(proposal => proposal.OrderItemId == item.Id && proposal.Status != 2), AppErrorCodes.AdjustmentAlreadyOpen);
            var variant = await products.GetVariantForStoreAsync(unitOfWork, request.ProductVariantId);
            var product = Guard.Found(await products.GetByIdAsync(unitOfWork, variant.ProductId));
            var order = Guard.Found(await orders.GetByIdAsync(unitOfWork, shipment.OrderId, null));
            Guard.ThrowIf<ValidationAppException>(product.ShopId != shipment.ShopId || (!weightAdjustment && variant.Id == item.ProductVariantId) || variant.CurrencyCode != order.CurrencyCode || variant.UnitName != item.UnitName || !weightAdjustment && item.MaximumSubstituteUnitPrice.HasValue && variant.UnitPrice > item.MaximumSubstituteUnitPrice.Value, AppErrorCodes.Validation);
            var proposal = new Entities.Orders.SubstitutionProposal
            {
                Id = unitOfWork.GeneratePrimaryKey(),
                ShopOrderId = shopOrderId,
                OrderItemId = item.Id,
                ProductVariantId = variant.Id,
                OriginalProductName = item.ProductName,
                ProductName = product.Name,
                UnitName = variant.UnitName,
                Quantity = proposedQuantity,
                UnitPrice = weightAdjustment ? item.UnitPrice : variant.UnitPrice,
                Reason = request.Reason.Trim()
            };
            var settings = Guard.ThrowIfNull<ConflictAppException, Entities.Tax.ProductTaxSettings>(await productTaxes.GetProductByVariantAsync(unitOfWork, variant.Id), AppErrorCodes.GstConfigurationMissing);
            var preview = Mapper.Map<Entities.Orders.OrderDocument>(await documents.GetAsync(unitOfWork, order.Id, actorUserId, true));
            if (weightAdjustment)
            {
                var originalTax = Guard.ThrowIfNull<ConflictAppException, Entities.Tax.OrderTaxLine>(preview.Tax?.Shipments.Single(entry => entry.ShopId == shipment.ShopId).Items.Single(entry => entry.ProductVariantId == item.ProductVariantId), AppErrorCodes.Conflict);
                settings = new Entities.Tax.ProductTaxSettings
                {
                    GstRate = originalTax.GstRate,
                    HsnCode = originalTax.HsnCode,
                    IsConfigured = originalTax.IsConfigured
                };
            }

            proposal.PreviousGrandTotal = order.GrandTotal;
            proposal.GstRate = settings.GstRate;
            proposal.HsnCode = settings.HsnCode;
            InvoiceRevisionCalculator.Replace(preview, shopOrderId, item.Id, proposal, settings, Clock.GetUtcNow().UtcDateTime);
            proposal.ProposedGrandTotal = preview.Totals.GrandTotal;
            await orders.CreateSubstitutionAsync(unitOfWork, proposal, actorUserId);
            await notifications.QueueAsync(unitOfWork, order.Id, OrderNotificationMessages.AdjustmentTitle, OrderNotificationMessages.AdjustmentBody, [order.OrderNumber, "Approval needed: " + proposal.ProductName], actorUserId, "Open your order to review the proposed quantity and total. Your payment has not changed.");
            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task DecideSubstitutionAsync(Guid shopOrderId, Guid proposalId, bool approve, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);

        try
        {
            var linkage = Guard.Found(await orders.GetShopOrderAsync(unitOfWork, shopOrderId));
            Guard.Found(await orders.GetByIdAsync(unitOfWork, linkage.OrderId, null));

            var shipment = Guard.Found(await orders.GetShopOrderAsync(unitOfWork, shopOrderId));
            var order = Guard.Found(await orders.GetByIdAsync(unitOfWork, shipment.OrderId, actorUserId));

            var proposal = Guard.Found((await orders.GetSubstitutionsAsync(unitOfWork, shopOrderId)).SingleOrDefault(item => item.Id == proposalId));
            var status = (byte)(approve ? 1 : 2);
            if (proposal.Status == status)
            {
                return;
            }

            Guard.ThrowIf<ConflictAppException>(shipment.Status > OrderStatuses.Preparing || proposal.Status != 0, AppErrorCodes.Conflict);
            if (approve)
            {
                var item = (await orders.GetItemsByShopOrderIdAsync(unitOfWork, shopOrderId)).Single(item => item.Id == proposal.OrderItemId);
                var variant = await products.GetVariantForStoreAsync(unitOfWork, proposal.ProductVariantId);
                Guard.ThrowIf<ConflictAppException>(variant.Id != item.ProductVariantId && variant.UnitPrice != proposal.UnitPrice, AppErrorCodes.CheckoutQuoteChanged);
                var purchaseDocument = Mapper.Map<Entities.Orders.OrderDocument>(await documents.GetAsync(unitOfWork, order.Id, actorUserId, false));
                var replacementTax = await productTaxes.GetProductByVariantAsync(unitOfWork, variant.Id);
                if (variant.Id == item.ProductVariantId)
                {
                    var originalTax = Guard.ThrowIfNull<ConflictAppException, Entities.Tax.OrderTaxLine>(purchaseDocument.Tax?.Shipments.Single(entry => entry.ShopId == shipment.ShopId).Items.Single(entry => entry.ProductVariantId == item.ProductVariantId), AppErrorCodes.Conflict);
                    replacementTax = new Entities.Tax.ProductTaxSettings
                    {
                        GstRate = originalTax.GstRate,
                        HsnCode = originalTax.HsnCode,
                        IsConfigured = originalTax.IsConfigured
                    };
                }

                replacementTax = Guard.ThrowIfNull<ConflictAppException, Entities.Tax.ProductTaxSettings>(replacementTax, AppErrorCodes.GstConfigurationMissing);
                Guard.ThrowIf<ConflictAppException>(order.GrandTotal != proposal.PreviousGrandTotal || replacementTax.GstRate != proposal.GstRate || replacementTax.HsnCode != proposal.HsnCode, AppErrorCodes.CheckoutQuoteChanged);
                var payment = Guard.Found(await orders.GetPaymentByOrderIdAsync(unitOfWork, order.Id));
                Guard.ThrowIf<ConflictAppException>(payment.Method == PaymentMethods.Razorpay && !payment.PaidAt.HasValue, AppErrorCodes.AdjustmentPaymentPending);
                Guard.ThrowIf<ConflictAppException>((await revisionRefunds.GetByOrderAsync(unitOfWork, order.Id)).Any(refund => refund.Status == RefundStatuses.Pending), AppErrorCodes.AdjustmentRefundPending);
                var original = Guard.ThrowIfNull<ConflictAppException, Entities.Inventory.InventoryItem>(await inventory.GetByBranchAndVariantAsync(unitOfWork, shipment.ShopBranchId, item.ProductVariantId!.Value), AppErrorCodes.Conflict);
                Guard.ThrowIfNot<ConflictAppException>(await inventory.UpdateQuantityAsync(unitOfWork, original.Id, item.Quantity, actorUserId), AppErrorCodes.Conflict);
                await inventory.CreateMovementAsync(unitOfWork, unitOfWork.GeneratePrimaryKey(), original.Id, item.Quantity, InventoryMovementReasons.Cancellation, "Substituted " + order.OrderNumber, actorUserId);

                var stock = Guard.ThrowIfNull<ConflictAppException, Entities.Inventory.InventoryItem>(await inventory.GetByBranchAndVariantAsync(unitOfWork, shipment.ShopBranchId, variant.Id), AppErrorCodes.Conflict);
                Guard.ThrowIfNot<ConflictAppException>(await inventory.UpdateQuantityAsync(unitOfWork, stock.Id, -proposal.Quantity, actorUserId), AppErrorCodes.Conflict);
                await inventory.CreateMovementAsync(unitOfWork, unitOfWork.GeneratePrimaryKey(), stock.Id, -proposal.Quantity, InventoryMovementReasons.Sale, "Approved adjustment " + order.OrderNumber, actorUserId);
                InvoiceRevisionCalculator.Replace(purchaseDocument, shopOrderId, item.Id, proposal, replacementTax, Clock.GetUtcNow().UtcDateTime);
                Guard.ThrowIf<ConflictAppException>(purchaseDocument.Totals.GrandTotal != proposal.ProposedGrandTotal, AppErrorCodes.CheckoutQuoteChanged);
                var revisedItem = purchaseDocument.Shipments.Single(entry => entry.ShopOrderId == shopOrderId).Items.Single(entry => entry.Id == item.Id);
                await invoiceRecords.ReviseItemAsync(unitOfWork, revisedItem, actorUserId);

                await invoiceRecords.ReviseTotalsAsync(unitOfWork, purchaseDocument.Totals, actorUserId);
                if (payment.Method == PaymentMethods.CashOnDelivery && !payment.PaidAt.HasValue)
                    await invoiceRecords.RevisePendingCashAsync(unitOfWork, order.Id, purchaseDocument.Totals.GrandTotal, actorUserId);
                else if (payment.PaidAt.HasValue)
                {
                    var netPaid = purchaseDocument.AmountPaid - purchaseDocument.AmountRefunded;
                    var credit = Math.Max(0, netPaid - purchaseDocument.Totals.GrandTotal);
                    Guard.ThrowIf<ConflictAppException>(credit > payment.Amount - await revisionRefunds.GetReservedAmountAsync(unitOfWork, payment.Id), AppErrorCodes.RefundAmountExceedsAvailable);
                    if (credit > 0)
                    {
                        Guard.ThrowIfNot<ConflictAppException>(await revisionRefunds.CreateAsync(unitOfWork, new Entities.Orders.RefundRecord
                        {
                            Id = unitOfWork.GeneratePrimaryKey(),
                            PaymentId = payment.Id,
                            OrderId = order.Id,
                            SourceKind = RefundSources.PriceRevision,
                            Amount = credit,
                            Reason = purchaseDocument.RevisionReason!,
                            Status = RefundStatuses.Pending
                        }, actorUserId), AppErrorCodes.Conflict);
                    }
                }

                purchaseDocument.AmountDue = Math.Max(0, purchaseDocument.Totals.GrandTotal - purchaseDocument.AmountPaid + purchaseDocument.AmountRefunded);
                await invoiceRecords.CreateRevisionAsync(unitOfWork, purchaseDocument, unitOfWork.GeneratePrimaryKey(), actorUserId);
            }

            Guard.ThrowIfNot<ConflictAppException>(await orders.DecideSubstitutionAsync(unitOfWork, proposalId, status, actorUserId), AppErrorCodes.Conflict);
            await orders.CreateStatusHistoryAsync(unitOfWork, unitOfWork.GeneratePrimaryKey(), order.Id, shopOrderId, shipment.Status, "Customer substitution decision", actorUserId, (approve ? "Approved: " : "Declined: ") + proposal.ProductName);
            await notifications.QueueAsync(unitOfWork, order.Id, OrderNotificationMessages.AdjustmentTitle, OrderNotificationMessages.AdjustmentBody, [order.OrderNumber, (approve ? "Adjustment approved: " : "Adjustment declined: ") + proposal.ProductName], actorUserId);
            await loyalty.ReconcileAsync(unitOfWork, shipment.OrderId);
            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<IReadOnlyList<DTOs.Orders.OrderSummary>> GetMineAsync(Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        var mine = await orders.GetByUserAsync(unitOfWork, actorUserId);

        return Mapper.Map<IReadOnlyList<DTOs.Orders.OrderSummary>>(mine);
    }

    public async Task<IReadOnlyList<DTOs.Orders.OrderLookupResult>> SearchAsync(string? query, bool isPlatformAdmin)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        Guard.ThrowIfNot<ForbiddenAppException>(isPlatformAdmin, AppErrorCodes.Forbidden);

        var found = await orders.SearchAsync(unitOfWork, LookupQuery.Normalize(query), LookupPolicy.ResultLimit);

        return Mapper.Map<IReadOnlyList<DTOs.Orders.OrderLookupResult>>(found);
    }

    public async Task<DTOs.Orders.OrderSummary> CheckoutAsync(DTOs.Orders.CheckoutInput request, Guid actorUserId)
    {
        return Mapper.Map<DTOs.Orders.OrderSummary>(await CheckoutCoreAsync(request, null, actorUserId));
    }

    public async Task<DTOs.Orders.OrderSummary> CheckoutDirectAsync(DTOs.Orders.DirectCheckoutInput request, Guid actorUserId)
    {
        return Mapper.Map<DTOs.Orders.OrderSummary>(await CheckoutCoreAsync(request, request, actorUserId));
    }

    public async Task<DTOs.Orders.CheckoutQuote> PreviewDirectAsync(DTOs.Orders.DirectCheckoutInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<DTOs.Orders.CheckoutQuote>((await PrepareCheckoutAsync(unitOfWork, request, request, actorUserId)).Quote);
    }

    public async Task<DTOs.Orders.PaymentRecord> ConfirmRazorpayPaymentAsync(Guid orderId, DTOs.Orders.RazorpayVerificationInput request, Guid actorUserId)
    {
        return await payments.VerifyAsync(orderId, request, actorUserId);
    }

    public async Task<DTOs.Orders.CheckoutRequestStatus> GetCheckoutStatusAsync(Guid requestId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        var attempt = Guard.Found(await reliability.GetAttemptAsync(unitOfWork, actorUserId, requestId));

        var now = Clock.GetUtcNow().UtcDateTime;
        var status = new Entities.Orders.CheckoutRequestStatus
        {
            RequestId = requestId,
            Completed = attempt.State == CheckoutReliability.Completed,
            InProgress = attempt.State == CheckoutReliability.Processing && attempt.LeaseUntil > now,
            NeedsReconciliation = attempt.State == CheckoutReliability.Uncertain,
            Order = attempt.State == CheckoutReliability.Completed ? await ReplayCheckoutAsync(unitOfWork, Mapper.Map<DTOs.Orders.CheckoutAttempt>(attempt)) : null
        };

        return Mapper.Map<DTOs.Orders.CheckoutRequestStatus>(status);
    }

    public async Task<DTOs.Orders.OrderDetail> GetByIdAsync(Guid orderId, Guid actorUserId, bool isPlatformAdmin, bool isShopOperator)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        var order = await orders.GetByIdAsync(unitOfWork, orderId, isPlatformAdmin ? null : actorUserId);
        var fullAccess = order is not null;
        var shopOrders = await orders.GetShopOrdersByOrderIdAsync(unitOfWork, orderId);
        var visibleShops = new List<Entities.Orders.ShopOrderSummary>();
        foreach (var shopOrder in shopOrders)
        {
            if (fullAccess || isShopOperator && await shops.CanManageAsync(unitOfWork, shopOrder.ShopId, actorUserId))
                visibleShops.Add(shopOrder);
        }

        if (!fullAccess)
        {
            Guard.ThrowIf<NotFoundAppException>(visibleShops.Count == 0, AppErrorCodes.NotFound);
            order = Guard.Found(await orders.GetByIdAsync(unitOfWork, orderId, null));
        }

        var detail = new Entities.Orders.OrderDetail
        {
            Id = order!.Id,
            PaymentMethod = order.PaymentMethod,
            IncludedGstAmount = order.IncludedGstAmount,
            OrderNumber = order.OrderNumber,
            OrderStatus = order.OrderStatus,
            PaymentStatus = order.PaymentStatus,
            Subtotal = order.Subtotal,
            DeliveryFee = order.DeliveryFee,
            RewardsRedeemed = fullAccess ? order.RewardsRedeemed : 0,
            RewardsEligible = fullAccess && order.RewardsEligible,
            DiscountAmount = order.DiscountAmount,
            GrandTotal = order.GrandTotal,
            CurrencyCode = order.CurrencyCode,
            CreatedOn = order.CreatedOn
        };
        var shopDetails = new List<Entities.Orders.ShopOrderDetail>();
        foreach (var shopOrder in visibleShops)
        {
            shopDetails.Add(new Entities.Orders.ShopOrderDetail
            {
                Id = shopOrder.Id,
                OrderId = shopOrder.OrderId,
                ShopId = shopOrder.ShopId,
                ShopBranchId = shopOrder.ShopBranchId,
                DeliveryDate = shopOrder.DeliveryDate,
                Status = shopOrder.Status,
                DeliveryFee = shopOrder.DeliveryFee,
                OrderNumber = shopOrder.OrderNumber,
                ShopOrderTotal = shopOrder.ShopOrderTotal,
                CreatedOn = shopOrder.CreatedOn,
                Tracking = await tracking.GetAsync(unitOfWork, shopOrder.Id),
                Items = await orders.GetItemsByShopOrderIdAsync(unitOfWork, shopOrder.Id)
            });
        }

        detail.ShopOrders = shopDetails;
        if (!fullAccess)
        {
            // Shop operators receive only their fulfillment rows and pre-discount amounts.
            // Customer-wide coupon and payment totals are available to the owner and platform admin.
            detail.Subtotal = shopDetails.SelectMany(shop => shop.Items).Sum(item => item.LineTotal);
            detail.DeliveryFee = shopDetails.Sum(shop => shop.DeliveryFee);
            detail.DiscountAmount = 0;
            detail.GrandTotal = detail.Subtotal + detail.DeliveryFee;
            detail.IsShopScoped = true;
        }

        var result = Mapper.Map<DTOs.Orders.OrderDetail>(detail);
        if (fullAccess)
        {
            result.Document = await documents.GetAsync(unitOfWork, orderId, actorUserId, isPlatformAdmin);
        }

        return result;
    }

    public async Task<DTOs.Orders.ReorderResult> ReorderAsync(Guid orderId, Guid actorUserId)
    {
        var order = await GetByIdAsync(orderId, actorUserId, isPlatformAdmin: false, isShopOperator: false);
        var unavailableProducts = new List<string>();
        foreach (var item in order.ShopOrders.SelectMany(shopOrder => shopOrder.Items))
        {
            if (!item.ProductVariantId.HasValue)
            {
                unavailableProducts.Add(item.ProductName);
                continue;
            }

            try
            {
                await customerCarts.AddItemAsync(actorUserId, item.ProductVariantId.Value, new DTOs.Shopping.CartItemInput
                {
                    Quantity = item.Quantity
                });
            }
            catch (NotFoundAppException)
            {
                unavailableProducts.Add(item.ProductName);
            }
        }

        return new DTOs.Orders.ReorderResult
        {
            Cart = await customerCarts.GetAsync(actorUserId),
            UnavailableProducts = unavailableProducts
        };
    }

    public async Task<DTOs.Orders.PaymentRecord> GetPaymentAsync(Guid orderId, Guid actorUserId, bool isPlatformAdmin)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        var order = await orders.GetByIdAsync(unitOfWork, orderId, isPlatformAdmin ? null : actorUserId);
        Guard.ThrowIf<ForbiddenAppException>(order is null && !isPlatformAdmin, AppErrorCodes.Forbidden);
        Guard.ThrowIf<NotFoundAppException>(order is null, AppErrorCodes.NotFound);

        return Mapper.Map<DTOs.Orders.PaymentRecord>(Guard.Found(await orders.GetPaymentByOrderIdAsync(unitOfWork, orderId)));
    }

    public async Task<DTOs.Orders.PaymentRecord> ConfirmCashPaymentAsync(Guid orderId, DTOs.Orders.CashPaymentConfirmationInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);

        try
        {
            Guard.ThrowIf<ValidationAppException>(string.IsNullOrWhiteSpace(request.ReceiptReference), AppErrorCodes.Validation);

            var order = Guard.Found(await orders.GetByIdAsync(unitOfWork, orderId, null));
            Guard.ThrowIf<ConflictAppException>(order.OrderStatus != OrderStatuses.Delivered || order.PaymentStatus != PaymentStatuses.Pending, AppErrorCodes.CashPaymentNotConfirmable);
            var shipments = await orders.GetShopOrdersByOrderIdAsync(unitOfWork, orderId);
            Guard.ThrowIf<ConflictAppException>(shipments.Count == 0 || !shipments.Any(shipment => shipment.Status == OrderStatuses.Delivered) || shipments.Any(shipment => shipment.Status is not OrderStatuses.Delivered and not OrderStatuses.Cancelled), AppErrorCodes.CashPaymentNotConfirmable);
            var payment = Guard.Found(await orders.GetPaymentByOrderIdAsync(unitOfWork, orderId));
            Guard.ThrowIf<ConflictAppException>(payment.Method != PaymentMethods.CashOnDelivery || payment.Status != PaymentStatuses.Pending, AppErrorCodes.CashPaymentNotConfirmable);
            var updatedPayment = Guard.ThrowIfNull<ConflictAppException, Entities.Orders.PaymentRecord>(await ConfirmCashPaymentAndReadAsync(unitOfWork, orderId, request.ReceiptReference.Trim(), actorUserId), AppErrorCodes.CashPaymentConfirmationConflict);
            Guard.ThrowIfNot<ConflictAppException>(await orders.SetOrderPaymentStatusAsync(unitOfWork, orderId, PaymentStatuses.Paid, actorUserId), AppErrorCodes.CashPaymentConfirmationConflict);
            await notifications.QueueAsync(unitOfWork, orderId, OrderNotificationMessages.PaymentTitle, OrderNotificationMessages.PaymentBody, [order.OrderNumber], actorUserId);
            await loyalty.ReconcileAsync(unitOfWork, orderId);
            var confirmedPayment = Mapper.Map<DTOs.Orders.PaymentRecord>(updatedPayment);

            await unitOfWork.Save();

            return confirmedPayment;
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<PageResult<DTOs.Orders.ShopOrderSummary>> GetShopOrderPageAsync(Guid shopId, DTOs.Orders.ShopOrderPageInput request, Guid actorUserId)
    {
        var page = PageArguments.From(request, ListSortKeys.ShopOrders);

        await using var unitOfWork = await InitialiseUnitOfWork();

        await EnsureCanManageAsync(unitOfWork, shopId, actorUserId);

        var rows = await orders.GetShopOrderPageAsync(unitOfWork, page, shopId, request.Status);

        return rows.Map(row => Mapper.Map<Entities.Orders.ShopOrderPageRecord, DTOs.Orders.ShopOrderSummary>(row));
    }

    public async Task<IReadOnlyList<DTOs.Orders.ShopOrderSummary>> GetShopOrdersAsync(Guid shopId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        await EnsureCanManageAsync(unitOfWork, shopId, actorUserId);

        var shopOrders = await orders.GetShopOrdersAsync(unitOfWork, shopId);

        return Mapper.Map<IReadOnlyList<DTOs.Orders.ShopOrderSummary>>(shopOrders);
    }

    public async Task<DTOs.Orders.ShopOrderSummary> UpdateShopOrderStatusAsync(Guid shopId, Guid shopOrderId, DTOs.Orders.OrderStatusInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);

        try
        {
            await EnsureCanManageAsync(unitOfWork, shopId, actorUserId);

            var linkage = Guard.Found(await orders.GetShopOrderAsync(unitOfWork, shopOrderId));
            Guard.Found(await orders.GetByIdAsync(unitOfWork, linkage.OrderId, null));

            var shopOrder = Guard.Found(await orders.GetShopOrderAsync(unitOfWork, shopOrderId));
            Guard.ThrowIf<NotFoundAppException>(shopOrder.ShopId != shopId, AppErrorCodes.NotFound);
            if (shopOrder.Status == request.Status)
            {
                return Mapper.Map<DTOs.Orders.ShopOrderSummary>(shopOrder);
            }

            Guard.ThrowIfNot<ConflictAppException>(IsAllowedTransition(shopOrder.Status, request.Status), AppErrorCodes.OrderStatusTransitionInvalid);
            Guard.ThrowIf<ConflictAppException>(request.Status is >= OrderStatuses.Ready and <= OrderStatuses.Delivered && (await orders.GetSubstitutionsAsync(unitOfWork, shopOrderId)).Any(proposal => proposal.Status == 0), AppErrorCodes.Conflict);
            var changed = await orders.UpdateShopOrderStatusAsync(unitOfWork, shopOrderId, request.Status, actorUserId);
            Guard.ThrowIfNot<ConflictAppException>(changed, AppErrorCodes.OrderStatusUpdateConflict);
            if (request.Status == OrderStatuses.Cancelled)
            {
                var stockLines = await orders.GetStockLinesByShopOrderIdAsync(unitOfWork, shopOrderId);
                await RestoreStockAsync(unitOfWork, stockLines, OrderNotes.ShopOrderCancelled, actorUserId);
            }

            var customerNote = string.IsNullOrWhiteSpace(request.CustomerNote) ? null : request.CustomerNote.Trim();
            await orders.CreateStatusHistoryAsync(unitOfWork, unitOfWork.GeneratePrimaryKey(), shopOrder.OrderId, shopOrderId, request.Status, request.Note?.Trim(), actorUserId, customerNote);
            await SynchronizeOrderStatusAsync(unitOfWork, shopOrder.OrderId, request.Note?.Trim(), actorUserId);
            var shop = Guard.Found(await shops.GetByIdAsync(unitOfWork, shopId));
            await notifications.QueueAsync(unitOfWork, shopOrder.OrderId, OrderNotificationMessages.StatusTitle, OrderNotificationMessages.StatusBody, [shopOrder.OrderNumber, shop.Name, OrderNotificationStatus.Order(shopOrder.Status), OrderNotificationStatus.Order(request.Status), shopOrder.DeliveryDate, Clock.GetUtcNow().UtcDateTime], actorUserId, customerNote);
            await loyalty.ReconcileAsync(unitOfWork, shopOrder.OrderId);
            var updated = Mapper.Map<DTOs.Orders.ShopOrderSummary>(Guard.Found(await orders.GetShopOrderAsync(unitOfWork, shopOrderId)));
            await unitOfWork.Save();

            return updated;
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Orders.OrderSummary> CancelAsync(Guid orderId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            var order = Guard.Found(await orders.GetByIdAsync(unitOfWork, orderId, actorUserId));
            Guard.ThrowIf<ConflictAppException>(order.OrderStatus is not OrderStatuses.New and not OrderStatuses.Confirmed, AppErrorCodes.OrderCannotBeCancelled);
            var shopOrders = await orders.GetShopOrdersByOrderIdAsync(unitOfWork, orderId);
            Guard.ThrowIf<ConflictAppException>(shopOrders.Any(shopOrder => shopOrder.Status is not OrderStatuses.New and not OrderStatuses.Confirmed), AppErrorCodes.OrderCannotBeCancelled);
            Guard.ThrowIfNot<ConflictAppException>(await orders.SetOrderStatusAsync(unitOfWork, orderId, OrderStatuses.Cancelled, actorUserId), AppErrorCodes.OrderCancellationConflict);
            foreach (var shopOrder in shopOrders)
            {
                Guard.ThrowIfNot<ConflictAppException>(await orders.UpdateShopOrderStatusAsync(unitOfWork, shopOrder.Id, OrderStatuses.Cancelled, actorUserId), AppErrorCodes.OrderCancellationConflict);
                await orders.CreateStatusHistoryAsync(unitOfWork, unitOfWork.GeneratePrimaryKey(), orderId, shopOrder.Id, OrderStatuses.Cancelled, OrderNotes.CancelledByCustomer, actorUserId);
            }

            Guard.ThrowIf<ConflictAppException>(order.PaymentStatus == PaymentStatuses.Pending && (!await orders.SetPaymentStatusAsync(unitOfWork, orderId, PaymentStatuses.Cancelled, actorUserId) || !await orders.SetOrderPaymentStatusAsync(unitOfWork, orderId, PaymentStatuses.Cancelled, actorUserId)), AppErrorCodes.OrderCancellationConflict);
            var stockLines = await orders.GetStockLinesByOrderIdAsync(unitOfWork, orderId);
            await RestoreStockAsync(unitOfWork, stockLines, OrderNotes.CancelledByCustomer, actorUserId);
            await orders.CreateStatusHistoryAsync(unitOfWork, unitOfWork.GeneratePrimaryKey(), orderId, null, OrderStatuses.Cancelled, OrderNotes.CancelledByCustomer, actorUserId);
            await notifications.QueueAsync(unitOfWork, orderId, OrderNotificationMessages.CancelledTitle, OrderNotificationMessages.CancelledBody, [order.OrderNumber, OrderNotificationStatus.Order(order.OrderStatus), Clock.GetUtcNow().UtcDateTime], actorUserId);
            await loyalty.ReconcileAsync(unitOfWork, orderId);
            var cancelled = Mapper.Map<DTOs.Orders.OrderSummary>(Guard.Found(await orders.GetByIdAsync(unitOfWork, orderId, actorUserId)));
            await unitOfWork.Save();

            return cancelled;
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Orders.CheckoutQuote> PreviewAsync(DTOs.Orders.CheckoutInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<DTOs.Orders.CheckoutQuote>((await PrepareCheckoutAsync(unitOfWork, request, null, actorUserId)).Quote);
    }

    /// <summary>How many times the order transaction runs when SQL Server picks it as a deadlock victim.</summary>
    private const int MaximumDeadlockAttempts = 4;

    /// <summary>Runs the checkout workflow: a read-only preliminary phase, the durable attempt claim in its own transaction, then the serializable order transaction that also contains the gateway call.</summary>
    /// <param name="request">The checkout selections.</param>
    /// <param name="directRequest">The direct-purchase request when the checkout buys one variant; otherwise null.</param>
    /// <param name="actorUserId">Identifier of the account performing the action.</param>
    /// <returns>The created order, or the saved order when the request identity was already completed.</returns>
    private async Task<Entities.Orders.OrderSummary> CheckoutCoreAsync(DTOs.Orders.CheckoutInput request, DTOs.Orders.DirectCheckoutInput? directRequest, Guid actorUserId)
    {
        Guard.ThrowIf<ValidationAppException>(request.AddressId == Guid.Empty || request.PaymentMethod is not (PaymentMethods.CashOnDelivery or PaymentMethods.Razorpay), AppErrorCodes.Validation);
        Guid requestId;
        string requestHash;
        DTOs.Orders.CheckoutQuote initialQuote;
        string snapshotHash;

        // Preliminary read-only phase. Its unit of work is disposed before the attempt is claimed so that it holds no
        // lock on the checkout attempt row, which the claim commits in a transaction of its own.
        await using (var previewUnitOfWork = await InitialiseUnitOfWork())
        {
            requestId = request.RequestId ?? previewUnitOfWork.GeneratePrimaryKey();
            Guard.ThrowIf<ValidationAppException>(requestId == Guid.Empty, AppErrorCodes.Validation);
            requestHash = Hash(JsonSerializer.Serialize(new DTOs.Orders.CheckoutIdentityPayload
            {
                RewardPoints = request.RewardPoints,
                AddressId = request.AddressId,
                CouponCode = request.CouponCode?.Trim().ToUpperInvariant(),
                PaymentMethod = request.PaymentMethod,
                SelectedProductVariantIds = request.SelectedProductVariantIds?.OrderBy(id => id).ToArray(),
                Shops = request.Shops.OrderBy(item => item.ShopId).ToArray(),
                Item = directRequest?.Item
            }));
            var previous = await checkoutAttempts.GetAsync(actorUserId, requestId, requestHash);
            if (previous?.State == CheckoutReliability.Completed)
                return await ReplayCheckoutAsync(previewUnitOfWork, previous);
            Guard.ThrowIf<ConflictAppException>(previous?.State == CheckoutReliability.Processing && previous.LeaseUntil > Clock.GetUtcNow().UtcDateTime, AppErrorCodes.CheckoutInProgress);
            var initial = await PrepareCheckoutAsync(previewUnitOfWork, request, directRequest, actorUserId);
            snapshotHash = SnapshotHash(initial);
            initialQuote = Mapper.Map<DTOs.Orders.CheckoutQuote>(initial.Quote);
            if (request.PaymentMethod == PaymentMethods.Razorpay && !razorpay.GetAvailability().RazorpayAvailable)
                throw new PaymentUnavailableAppException(AppErrorCodes.PaymentNotConfigured);
        }

        // The claim commits in its own transaction, before the order transaction opens.
        var attempt = await checkoutAttempts.ClaimAsync(actorUserId, requestId, requestHash, snapshotHash, initialQuote, request.PaymentMethod);
        if (attempt.State == CheckoutReliability.Completed)
        {
            await using var replayUnitOfWork = await InitialiseUnitOfWork();

            return await ReplayCheckoutAsync(replayUnitOfWork, attempt);
        }

        var committed = false;
        var externalAttempted = false;
        string? resolvedGatewayId = attempt.GatewayOrderId;
        for (var attemptNumber = 1; ; attemptNumber++)
        {
            await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
            try
            {
                // Take each shop's loyalty row lock (update lock, held to the end of the transaction) before anything else is read,
                // in shop order. Checkouts of the same shop then queue here instead of deadlocking later, when one holds the
                // capacity and stock ranges it read and another holds the lock the first needs.
                foreach (var lockedShopId in request.Shops.Select(selection => selection.ShopId).Distinct().Order())
                {
                    await loyalty.IsShopEnabledAsync(unitOfWork, lockedShopId);
                }

                await checkoutAttempts.EnsureLeaseAsync(unitOfWork, attempt);
                var prepared = await PrepareCheckoutAsync(unitOfWork, request, directRequest, actorUserId);
                Guard.ThrowIf<ConflictAppException>(SnapshotHash(prepared) != attempt.SnapshotHash, AppErrorCodes.CheckoutQuoteChanged);
                var cart = prepared.Cart;
                var checkoutLines = prepared.Lines;
                var appliedCoupon = prepared.Coupon;
                var subtotal = prepared.Quote.Subtotal;
                var deliveryFee = prepared.Quote.DeliveryFee;
                var discount = prepared.Quote.DiscountAmount;
                var grandTotal = prepared.Quote.GrandTotal;
                var currencyCodes = new[]
                {
                    prepared.Quote.CurrencyCode
                };
                var orderId = attempt.OrderId;
                var orderNumber = CreateOrderNumber(orderId);
                var order = new Entities.Orders.OrderCreateCommand
                {
                    Id = orderId,
                    OrderNumber = orderNumber,
                    UserId = actorUserId,
                    AddressId = request.AddressId,
                    OrderStatus = OrderStatuses.New,
                    PaymentStatus = PaymentStatuses.Pending,
                    Subtotal = subtotal,
                    DeliveryFee = deliveryFee,
                    RewardsRedeemed = prepared.Quote.RewardPoints,
                    RewardsEligible = prepared.Quote.RewardsEligible,
                    DiscountAmount = discount,
                    GrandTotal = grandTotal,
                    CurrencyCode = currencyCodes[0].ToUpperInvariant()
                };
                await orders.CreateAsync(unitOfWork, order, actorUserId);
                await loyalty.RegisterOrderAsync(unitOfWork, actorUserId, orderId, orderNumber, order.RewardsRedeemed, order.RewardsEligible);
                foreach (var line in checkoutLines.OrderBy(line => line.Selection.DeliverySlotId))
                {
                    var shopOrderId = await CreateShopOrderHeaderAsync(unitOfWork, new Entities.Orders.ShopOrderCreateCommand
                    {
                        Id = unitOfWork.GeneratePrimaryKey(),
                        OrderId = orderId,
                        ShopId = line.ShopId,
                        BranchId = line.Selection.BranchId,
                        DeliverySlotId = line.Selection.DeliverySlotId,
                        DeliveryDate = line.Selection.DeliveryDate,
                        DeliveryFee = line.DeliveryFee,
                        DeliveryInstructions = prepared.DeliveryInstructions
                    }, actorUserId);
                    foreach (var item in line.Items)
                    {
                        var stock = Guard.ThrowIfNull<ConflictAppException, Entities.Inventory.InventoryItem>(await inventory.GetByBranchAndVariantAsync(unitOfWork, line.Selection.BranchId, item.ProductVariantId), AppErrorCodes.CheckoutInventoryChanged);
                        Guard.ThrowIf<ConflictAppException>(stock.QuantityOnHand < item.Quantity, AppErrorCodes.CheckoutInventoryChanged);
                        var lineTotal = RoundMoney(item.UnitPrice * item.Quantity);
                        await orders.CreateItemAsync(unitOfWork, new Entities.Orders.OrderItemCreateCommand
                        {
                            Id = unitOfWork.GeneratePrimaryKey(),
                            ShopOrderId = shopOrderId,
                            ProductVariantId = item.ProductVariantId,
                            ProductName = item.ProductName,
                            UnitName = item.UnitName,
                            Origin = item.Origin,
                            Season = item.Season,
                            Grade = item.Grade,
                            PackedOn = item.PackedOn,
                            StorageInstructions = item.StorageInstructions,
                            CertificationName = item.CertificationName,
                            CertificationReference = item.CertificationReference,
                            Quantity = item.Quantity,
                            UnitPrice = item.UnitPrice,
                            LineTotal = lineTotal,
                            SubstitutionPreference = prepared.SubstitutionPreferences.TryGetValue(item.ProductVariantId, out var substitution) ? substitution.Preference : SubstitutionPreferences.NoSubstitutions,
                            MaximumSubstituteUnitPrice = prepared.SubstitutionPreferences.TryGetValue(item.ProductVariantId, out substitution) ? substitution.MaximumUnitPrice : null
                        }, actorUserId);
                        Guard.ThrowIfNot<ConflictAppException>(await inventory.UpdateQuantityAsync(unitOfWork, stock.Id, -item.Quantity, actorUserId), AppErrorCodes.CheckoutInventoryChanged);
                        await inventory.CreateMovementAsync(unitOfWork, unitOfWork.GeneratePrimaryKey(), stock.Id, -item.Quantity, InventoryMovementReasons.Sale, orderNumber, actorUserId);
                        Guard.ThrowIf<ConflictAppException>(cart is not null && !await carts.SoftDeleteItemAsync(unitOfWork, cart.Id, item.ProductVariantId, actorUserId), AppErrorCodes.CheckoutCartChanged);
                    }
                }

                string? razorpayOrderId = null;
                string? razorpayKeyId = null;
                if (request.PaymentMethod == PaymentMethods.Razorpay)
                {
                    if (resolvedGatewayId is not null || attempt.NeedsReconciliation)
                    {
                        externalAttempted = true;
                        var existing = Guard.ThrowIfNull<ConflictAppException, DTOs.Orders.GatewayOrderDetails>(resolvedGatewayId is not null ? await razorpay.GetOrderAsync(resolvedGatewayId) : await razorpay.FindOrderAsync(orderNumber), AppErrorCodes.PaymentCreationPending);
                        Guard.ThrowIf<ConflictAppException>(existing.Receipt != orderNumber || existing.Amount != decimal.ToInt64(grandTotal * 100m) || existing.Currency != currencyCodes[0], AppErrorCodes.RazorpayPaymentMismatch);
                        resolvedGatewayId = existing.Id;
                    }
                    else
                    {
                        externalAttempted = true;
                        var gatewayOrder = await razorpay.CreateOrderAsync(grandTotal, currencyCodes[0], orderNumber);
                        resolvedGatewayId = gatewayOrder.Id;
                    }

                    razorpayOrderId = resolvedGatewayId;
                    razorpayKeyId = razorpay.GetPublicKeyId();
                }

                await orders.CreatePaymentAsync(unitOfWork, new Entities.Orders.PaymentCreateCommand
                {
                    Id = unitOfWork.GeneratePrimaryKey(),
                    OrderId = orderId,
                    Method = request.PaymentMethod,
                    Status = PaymentStatuses.Pending,
                    Amount = grandTotal,
                    GatewayReference = razorpayOrderId
                }, actorUserId);
                if (appliedCoupon is not null)
                {
                    await orders.CreateCouponUsageAsync(unitOfWork, new Entities.Orders.CouponUsageCreateCommand
                    {
                        Id = unitOfWork.GeneratePrimaryKey(),
                        CouponId = appliedCoupon.Id,
                        OrderId = orderId,
                        UserId = actorUserId,
                        DiscountAmount = discount
                    }, actorUserId);
                }

                await orders.CreateStatusHistoryAsync(unitOfWork, unitOfWork.GeneratePrimaryKey(), orderId, null, OrderStatuses.New, null, actorUserId);
                await documents.CaptureAsync(unitOfWork, orderId, request, appliedCoupon?.ShopId, actorUserId, Mapper.Map<DTOs.Tax.CheckoutTaxSummary>(prepared.Quote.Tax!));
                await notifications.QueueAsync(unitOfWork, orderId, OrderNotificationMessages.PlacedTitle, OrderNotificationMessages.PlacedBody, [orderNumber, order.CurrencyCode, grandTotal], actorUserId);
                await checkoutAttempts.SetStateAsync(unitOfWork, attempt, CheckoutReliability.Completed, resolvedGatewayId);
                var createdOrder = Guard.Found(await orders.GetByIdAsync(unitOfWork, orderId, actorUserId));
                createdOrder.CheckoutRequestId = requestId;
                createdOrder.RazorpayOrderId = razorpayOrderId;
                createdOrder.RazorpayKeyId = razorpayKeyId;
                await unitOfWork.Save();
                committed = true;

                return createdOrder;
            }
            catch (Exception exception)
            {
                await unitOfWork.Rollback();
                if (!committed)
                {
                    // SQL Server rolled the victim back and nothing outside the database has happened, so run the whole order transaction again.
                    if (DatabaseErrors.IsDeadlockVictim(exception) && !externalAttempted && attemptNumber < MaximumDeadlockAttempts)
                    {
                        await Task.Delay(TimeSpan.FromMilliseconds(Random.Shared.Next(25, 100) * attemptNumber));

                        continue;
                    }

                    var uncertain = attempt.NeedsReconciliation || exception is PaymentUnavailableAppException { OutcomeUncertain: true } || externalAttempted && exception is not PaymentUnavailableAppException;
                    // The order transaction is rolled back above, so the outcome is recorded in a unit of work of its own.
                    await checkoutAttempts.SetStateAsync(attempt, resolvedGatewayId is not null ? CheckoutReliability.GatewayReady : uncertain ? CheckoutReliability.Uncertain : CheckoutReliability.Retryable, resolvedGatewayId);
                }

                throw;
            }
        }
    }

    /// <summary>Loads the order saved by a completed checkout attempt.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="attempt">The completed checkout attempt.</param>
    /// <returns>The saved order with the gateway details of the attempt.</returns>
    private async Task<Entities.Orders.OrderSummary> ReplayCheckoutAsync(IUnitOfWork unitOfWork, DTOs.Orders.CheckoutAttempt attempt)
    {
        var order = Guard.Found(await orders.GetByIdAsync(unitOfWork, attempt.OrderId, attempt.UserId));
        order.CheckoutRequestId = attempt.RequestId;
        order.RazorpayOrderId = attempt.GatewayOrderId;
        order.RazorpayKeyId = attempt.GatewayOrderId is null ? null : razorpay.GetPublicKeyId();

        return order;
    }

    /// <summary>Computes the uppercase hexadecimal SHA-256 hash of a value.</summary>
    /// <param name="value">The text to hash.</param>
    /// <returns>The hash.</returns>
    private static string Hash(string value)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    }

    /// <summary>Computes a stable hash of the prepared checkout so a changed quote can be detected.</summary>
    /// <param name="prepared">The prepared checkout.</param>
    /// <returns>The snapshot hash.</returns>
    private static string SnapshotHash(OrderServicePreparedCheckout prepared)
    {
        prepared.Lines = prepared.Lines.OrderBy(line => line.ShopId).ToList();
        foreach (var line in prepared.Lines)
            line.Items = line.Items.OrderBy(item => item.ProductVariantId).ToList();

        return Hash(JsonSerializer.Serialize(new
        {
            prepared.Quote,
            prepared.Lines,
            prepared.DeliveryInstructions,
            SubstitutionPreferences = prepared.SubstitutionPreferences.OrderBy(pair => pair.Key).ToArray()
        }));
    }

    /// <summary>Returns the quantities of cancelled lines to branch stock and records the inventory movements.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="lines">The stock lines to restore.</param>
    /// <param name="notes">The note stored on each movement.</param>
    /// <param name="actorUserId">Identifier of the account performing the action.</param>
    /// <returns>A task that completes when the stock is restored.</returns>
    private async Task RestoreStockAsync(IUnitOfWork unitOfWork, IReadOnlyList<Entities.Orders.OrderStockLine> lines, string notes, Guid actorUserId)
    {
        foreach (var line in lines)
        {
            var stock = Guard.ThrowIfNull<ConflictAppException, Entities.Inventory.InventoryItem>(await inventory.GetByBranchAndVariantAsync(unitOfWork, line.ShopBranchId, line.ProductVariantId), AppErrorCodes.StockRestoreConflict);
            Guard.ThrowIfNot<ConflictAppException>(await inventory.UpdateQuantityAsync(unitOfWork, stock.Id, line.Quantity, actorUserId), AppErrorCodes.StockRestoreConflict);
            await inventory.CreateMovementAsync(unitOfWork, unitOfWork.GeneratePrimaryKey(), stock.Id, line.Quantity, InventoryMovementReasons.Cancellation, notes, actorUserId);
        }
    }

    /// <summary>Moves the order status in line with the statuses of its shop orders.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="orderId">Order identifier.</param>
    /// <param name="note">The optional note stored in the status history.</param>
    /// <param name="actorUserId">Identifier of the account performing the action.</param>
    /// <returns>A task that completes when the order is synchronised.</returns>
    private async Task SynchronizeOrderStatusAsync(IUnitOfWork unitOfWork, Guid orderId, string? note, Guid actorUserId)
    {
        var childOrders = await orders.GetShopOrdersByOrderIdAsync(unitOfWork, orderId);
        if (childOrders.Count == 0)
            return;
        byte? desiredStatus = null;
        if (childOrders.All(childOrder => childOrder.Status == OrderStatuses.Cancelled))
        {
            desiredStatus = OrderStatuses.Cancelled;
        }
        else if (childOrders.All(childOrder => childOrder.Status is OrderStatuses.Delivered or OrderStatuses.Cancelled) && childOrders.Any(childOrder => childOrder.Status == OrderStatuses.Delivered))
        {
            desiredStatus = OrderStatuses.Delivered;
        }
        else
        {
            desiredStatus = Math.Min(childOrders.Where(childOrder => childOrder.Status != OrderStatuses.Cancelled).Select(childOrder => childOrder.Status).Max(), OrderStatuses.OutForDelivery);
        }

        var customerOrder = Guard.Found(await orders.GetByIdAsync(unitOfWork, orderId, null));
        if (customerOrder.OrderStatus == desiredStatus)
            return;
        var mayAdvance = desiredStatus == OrderStatuses.Cancelled || desiredStatus == OrderStatuses.Delivered || customerOrder.OrderStatus == OrderStatuses.Delivered || GetStatusRank(desiredStatus.Value) > GetStatusRank(customerOrder.OrderStatus);
        if (!mayAdvance)
            return;
        Guard.ThrowIfNot<ConflictAppException>(await orders.SetOrderStatusAsync(unitOfWork, orderId, desiredStatus.Value, actorUserId), AppErrorCodes.OrderStatusSyncConflict);
        Guard.ThrowIf<ConflictAppException>(desiredStatus == OrderStatuses.Cancelled && customerOrder.PaymentStatus == PaymentStatuses.Pending && (!await orders.SetPaymentStatusAsync(unitOfWork, orderId, PaymentStatuses.Cancelled, actorUserId) || !await orders.SetOrderPaymentStatusAsync(unitOfWork, orderId, PaymentStatuses.Cancelled, actorUserId)), AppErrorCodes.OrderStatusSyncConflict);
        await orders.CreateStatusHistoryAsync(unitOfWork, unitOfWork.GeneratePrimaryKey(), orderId, null, desiredStatus.Value, note, actorUserId);
    }

    /// <summary>Ranks an order status so progress can be compared.</summary>
    /// <param name="status">The order status.</param>
    /// <returns>The rank, or -1 for a status outside the normal flow.</returns>
    private static int GetStatusRank(byte status)
    {
        return status switch
        {
            OrderStatuses.New => 0,
            OrderStatuses.Confirmed => 1,
            OrderStatuses.Preparing => 2,
            OrderStatuses.Ready => 3,
            OrderStatuses.OutForDelivery => 4,
            OrderStatuses.Delivered => 5,
            _ => -1
        };
    }

    /// <summary>Requires that the actor may manage the shop.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopId">Shop identifier.</param>
    /// <param name="actorUserId">Identifier of the account performing the action.</param>
    /// <returns>A task that completes when access is confirmed.</returns>
    private async Task EnsureCanManageAsync(IUnitOfWork unitOfWork, Guid shopId, Guid actorUserId)
    {
        Guard.ThrowIfNot<ForbiddenAppException>(await shops.CanManageAsync(unitOfWork, shopId, actorUserId), AppErrorCodes.Forbidden);
    }

    /// <summary>Tells whether a shop order may move between two statuses.</summary>
    /// <param name="current">The current status.</param>
    /// <param name="next">The requested status.</param>
    /// <returns>True when the transition is allowed.</returns>
    private static bool IsAllowedTransition(byte current, byte next)
    {
        return (current, next) switch
        {
            (OrderStatuses.New, OrderStatuses.Confirmed) => true,
            (OrderStatuses.New, OrderStatuses.Cancelled) => true,
            (OrderStatuses.Confirmed, OrderStatuses.Preparing) => true,
            (OrderStatuses.Confirmed, OrderStatuses.Cancelled) => true,
            (OrderStatuses.Preparing, OrderStatuses.Ready) => true,
            (OrderStatuses.Ready, OrderStatuses.OutForDelivery) => true,
            (OrderStatuses.OutForDelivery, OrderStatuses.Delivered) => true,
            _ => false
        };
    }

    /// <summary>Requires exactly one valid delivery selection for each shop in the cart.</summary>
    /// <param name="shopIds">The shops present in the items.</param>
    /// <param name="selections">The delivery selections of the request.</param>
    /// <returns>Nothing; throws a validation error when the selections do not match.</returns>
    private static void ValidateShopSelections(IEnumerable<Guid> shopIds, IReadOnlyList<DTOs.Orders.ShopCheckoutSelectionInput> selections)
    {
        Guard.ThrowIf<ValidationAppException>(selections is null || selections.Count == 0 || selections.Any(selection => selection is null || selection.ShopId == Guid.Empty || selection.BranchId == Guid.Empty || selection.DeliverySlotId == Guid.Empty || selection.DeliveryDate == default) || selections.Select(selection => selection.ShopId).Distinct().Count() != selections.Count || !shopIds.Order().SequenceEqual(selections.Select(selection => selection.ShopId).Order()), AppErrorCodes.Validation);
    }

    /// <summary>Rounds an amount to two decimals, away from zero.</summary>
    /// <param name="amount">The amount to round.</param>
    /// <returns>The rounded amount.</returns>
    private static decimal RoundMoney(decimal amount)
    {
        return decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>Builds the customer-visible order number from the order identifier.</summary>
    /// <param name="orderId">Order identifier.</param>
    /// <returns>The order number.</returns>
    private static string CreateOrderNumber(Guid orderId)
    {
        return OrderNumberSettings.Prefix + orderId.ToString("N")[..OrderNumberSettings.IdentifierLength].ToUpperInvariant();
    }

    /// <summary>Validates the cart or direct item, delivery selections, stock, coupon, rewards and tax, and builds the checkout quote.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="request">The request data.</param>
    /// <param name="directRequest">The direct-purchase request, or null to use the saved cart.</param>
    /// <param name="actorUserId">Identifier of the account performing the action.</param>
    /// <returns>The prepared checkout with its quote.</returns>
    private async Task<OrderServicePreparedCheckout> PrepareCheckoutAsync(IUnitOfWork unitOfWork, DTOs.Orders.CheckoutInput request, DTOs.Orders.DirectCheckoutInput? directRequest, Guid actorUserId)
    {
        Guard.ThrowIf<ValidationAppException>(request.AddressId == Guid.Empty || request.PaymentMethod is not (PaymentMethods.CashOnDelivery or PaymentMethods.Razorpay), AppErrorCodes.Validation);
        Entities.Shopping.Cart? cart = null;
        IReadOnlyList<Entities.Shopping.CartItem> items;
        if (directRequest is null)
        {
            cart = Guard.ThrowIfNull<ConflictAppException, Entities.Shopping.Cart>(await carts.GetByUserIdAsync(unitOfWork, actorUserId), AppErrorCodes.CheckoutCartUnavailable);

            items = CartSelection.Apply(await carts.GetItemsAsync(unitOfWork, cart.Id), request.SelectedProductVariantIds);
        }
        else
        {
            Guard.ThrowIf<ValidationAppException>(request.SelectedProductVariantIds is not null, AppErrorCodes.Validation);
            items = new[]
            {
                Mapper.Map<Entities.Shopping.CartItem>(await directPurchases.GetItemAsync(unitOfWork, directRequest.Item))
            };
        }

        Guard.ThrowIf<ConflictAppException>(items.Count == 0 || items.Any(item => !item.IsAvailable || item.Quantity <= 0 || item.ShopId == Guid.Empty), AppErrorCodes.CheckoutItemsUnavailable);
        var requestedPreferences = request.SubstitutionPreferences ?? Array.Empty<DTOs.Orders.CheckoutItemSubstitutionPreferenceInput>();
        Guard.ThrowIf<ValidationAppException>(requestedPreferences.Count != requestedPreferences.Select(item => item.ProductVariantId).Distinct().Count() || requestedPreferences.Any(item => item.Preference > SubstitutionPreferences.AllowWithinPriceLimit) || requestedPreferences.Any(preference => !items.Any(item => item.ProductVariantId == preference.ProductVariantId)), AppErrorCodes.Validation);
        var substitutionPreferences = requestedPreferences.ToDictionary(item => item.ProductVariantId);
        foreach (var preference in requestedPreferences)
        {
            Guard.ThrowIf<ValidationAppException>(preference.Preference == SubstitutionPreferences.AllowWithinPriceLimit ? !preference.MaximumUnitPrice.HasValue || preference.MaximumUnitPrice.Value <= 0 || preference.MaximumUnitPrice.Value != decimal.Round(preference.MaximumUnitPrice.Value, 2) || preference.MaximumUnitPrice.Value < items.Single(item => item.ProductVariantId == preference.ProductVariantId).UnitPrice : preference.MaximumUnitPrice.HasValue, AppErrorCodes.Validation);
        }

        var address = Guard.Found(await addresses.GetByIdAsync(unitOfWork, actorUserId, request.AddressId));
        var groups = items.GroupBy(item => item.ShopId).ToList();
        ValidateShopSelections(groups.Select(group => group.Key), request.Shops);
        var currencyCodes = items.Select(item => item.CurrencyCode).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        Guard.ThrowIf<ConflictAppException>(currencyCodes.Length != 1 || string.IsNullOrWhiteSpace(currencyCodes[0]), AppErrorCodes.CheckoutCurrencyMismatch);
        var shopSelections = request.Shops.ToDictionary(selection => selection.ShopId);
        var now = Clock.GetUtcNow().UtcDateTime;
        var checkoutLines = new List<OrderServiceCheckoutLine>();
        decimal subtotal = 0;
        decimal deliveryFee = 0;
        foreach (var group in groups)
        {
            var selection = shopSelections[group.Key];
            var branch = Guard.ThrowIfNull<ValidationAppException, Entities.Marketplace.ShopBranch>(await branches.GetByIdAsync(unitOfWork, group.Key, selection.BranchId), AppErrorCodes.Validation);
            Guard.ThrowIfNot<ConflictAppException>(branch.IsActive, AppErrorCodes.CheckoutBranchInactive);
            var slot = Guard.ThrowIfNull<ValidationAppException, Entities.Marketplace.DeliverySlot>(await delivery.GetSlotByIdAsync(unitOfWork, selection.BranchId, selection.DeliverySlotId), AppErrorCodes.Validation);
            Guard.ThrowIfNot<ConflictAppException>(slot.IsActive, AppErrorCodes.CheckoutDeliverySlotInactive);
            var utcToday = DateOnly.FromDateTime(now);
            Guard.ThrowIf<ConflictAppException>(selection.DeliveryDate < utcToday || selection.DeliveryDate > utcToday.AddDays(DeliveryPolicy.MaximumAdvanceDays) || selection.DeliveryDate == utcToday && slot.StartsAt <= now.TimeOfDay, AppErrorCodes.CheckoutDeliveryTimeUnavailable);
            var availableSlots = await delivery.GetAvailableSlotsAsync(unitOfWork, selection.BranchId, selection.DeliveryDate);
            Guard.ThrowIfNot<ConflictAppException>(availableSlots.Any(candidate => candidate.Id == selection.DeliverySlotId && candidate.AvailableCapacity > 0), AppErrorCodes.DeliverySlotCapacityReached);
            var zone = Guard.ThrowIfNull<ConflictAppException, Entities.Marketplace.DeliveryZone>((await delivery.GetZonesByPostalCodeAsync(unitOfWork, address.PostalCode)).SingleOrDefault(candidate => candidate.ShopBranchId == selection.BranchId), AppErrorCodes.CheckoutAddressNotServed);
            var shopSubtotal = group.Sum(item => RoundMoney(item.UnitPrice * item.Quantity));
            Guard.ThrowIf<ConflictAppException>(shopSubtotal < zone.MinimumOrder, AppErrorCodes.CheckoutMinimumOrderNotMet);
            subtotal += shopSubtotal;
            deliveryFee += zone.DeliveryFee;
            checkoutLines.Add(new OrderServiceCheckoutLine
            {
                ShopId = group.Key,
                Selection = selection,
                DeliveryFee = zone.DeliveryFee,
                Items = group.ToList()
            });
            foreach (var item in group)
            {
                var stock = Guard.ThrowIfNull<ConflictAppException, Entities.Inventory.InventoryItem>(await inventory.GetByBranchAndVariantAsync(unitOfWork, selection.BranchId, item.ProductVariantId), AppErrorCodes.CheckoutInventoryNotConfigured);
                Guard.ThrowIf<ConflictAppException>(stock.QuantityOnHand < item.Quantity, AppErrorCodes.CheckoutInsufficientStock);
            }
        }

        var discount = 0m;
        DTOs.Shopping.Coupon? appliedCoupon = null;
        if (!string.IsNullOrWhiteSpace(request.CouponCode))
        {
            appliedCoupon = await coupons.ValidateAsync(unitOfWork, request.CouponCode, subtotal, null, allowShopSpecific: true);
            var eligibleSubtotal = appliedCoupon.ShopId.HasValue ? checkoutLines.Where(line => line.ShopId == appliedCoupon.ShopId.Value).SelectMany(line => line.Items).Sum(item => RoundMoney(item.UnitPrice * item.Quantity)) : subtotal;
            Guard.ThrowIf<ConflictAppException>(appliedCoupon.ShopId.HasValue && eligibleSubtotal == 0, AppErrorCodes.CheckoutCouponNotApplicable);
            Guard.ThrowIf<ConflictAppException>(eligibleSubtotal < appliedCoupon.MinimumOrder, AppErrorCodes.CheckoutCouponMinimumNotMet);
            discount = appliedCoupon.DiscountType == DiscountTypes.Percentage ? RoundMoney(eligibleSubtotal * appliedCoupon.DiscountValue / 100m) : appliedCoupon.DiscountValue;
            discount = Math.Min(discount, eligibleSubtotal);
        }

        Guard.ThrowIf<ValidationAppException>(request.RewardPoints < 0, AppErrorCodes.Validation);
        Guard.ThrowIf<ValidationAppException>(request.RewardPoints > 0 && appliedCoupon is not null, AppErrorCodes.LoyaltyCouponConflict);
        var rewardsEligible = appliedCoupon is null && currencyCodes[0].Equals(LoyaltyPolicy.Currency, StringComparison.OrdinalIgnoreCase);
        foreach (var shopId in checkoutLines.Select(line => line.ShopId).Distinct())
            rewardsEligible &= await loyalty.IsShopEnabledAsync(unitOfWork, shopId);
        var rewardsAvailable = rewardsEligible ? await loyalty.GetAvailableAsync(unitOfWork, actorUserId) : 0;
        var maximumRewardPoints = (int)Math.Min(rewardsAvailable, decimal.Floor(subtotal * LoyaltyPolicy.RedemptionPercent / 100m));
        Guard.ThrowIf<ConflictAppException>(request.RewardPoints > maximumRewardPoints, rewardsEligible ? AppErrorCodes.LoyaltyBalanceChanged : AppErrorCodes.LoyaltyNotEligible);
        discount += request.RewardPoints;
        var taxShipments = checkoutLines.Select(line => new DTOs.Tax.TaxShipmentInput
        {
            ShopId = line.ShopId,
            BranchId = line.Selection.BranchId,
            DeliveryFee = line.DeliveryFee,
            Items = Mapper.Map<IReadOnlyList<Entities.Shopping.CartItem>, IReadOnlyList<DTOs.Shopping.CartItem>>(line.Items)
        }).ToArray();
        var tax = await taxes.CalculateAsync(unitOfWork, taxShipments, Mapper.Map<DTOs.Shopping.Address>(address), discount, appliedCoupon?.ShopId);
        var grandTotal = RoundMoney(subtotal + deliveryFee - discount);
        Guard.ThrowIf<ValidationAppException>(request.PaymentMethod == PaymentMethods.Razorpay && grandTotal <= 0, AppErrorCodes.Validation);

        return new OrderServicePreparedCheckout
        {
            Cart = cart,
            DeliveryInstructions = address.DeliveryInstructions,
            Lines = checkoutLines,
            SubstitutionPreferences = substitutionPreferences,
            Coupon = appliedCoupon,
            Quote = new Entities.Orders.CheckoutQuote
            {
                RewardsEligible = rewardsEligible,
                RewardsAvailable = rewardsAvailable,
                MaximumRewardPoints = maximumRewardPoints,
                RewardPoints = request.RewardPoints,
                EstimatedPointsEarned = rewardsEligible ? (int)decimal.Floor(Math.Max(0, subtotal - discount) / LoyaltyPolicy.SpendPerPoint) : 0,
                Tax = Mapper.Map<Entities.Tax.CheckoutTaxSummary>(tax),
                Subtotal = subtotal,
                DeliveryFee = deliveryFee,
                DiscountAmount = discount,
                GrandTotal = grandTotal,
                CurrencyCode = currencyCodes[0].ToUpperInvariant()
            }
        };
    }

    /// <summary>Marks a cash payment as received and reads it back.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="orderId">Order identifier.</param>
    /// <param name="receiptReference">The receipt reference issued for the cash.</param>
    /// <param name="actorUserId">Identifier of the account performing the action.</param>
    /// <returns>The updated payment, or null when the confirmation lost a race with another one.</returns>
    private async Task<Entities.Orders.PaymentRecord?> ConfirmCashPaymentAndReadAsync(IUnitOfWork unitOfWork, Guid orderId, string receiptReference, Guid actorUserId)
    {
        _ = Guard.Found(await orders.GetPaymentByOrderIdAsync(unitOfWork, orderId));

        var changed = await orders.ConfirmCashPaymentAsync(unitOfWork, orderId, receiptReference, actorUserId);
        if (!changed)
        {
            var payment = await orders.GetPaymentByOrderIdAsync(unitOfWork, orderId);

            return payment?.Method == PaymentMethods.CashOnDelivery && payment.Status == PaymentStatuses.Paid ? payment : null;
        }

        return Guard.Found(await orders.GetPaymentByOrderIdAsync(unitOfWork, orderId));
    }

    /// <summary>Creates a shop order header and requires that it was written.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopOrder">The shop order to create.</param>
    /// <param name="actorUserId">Identifier of the account performing the action.</param>
    /// <returns>The identifier of the created shop order.</returns>
    private async Task<Guid> CreateShopOrderHeaderAsync(IUnitOfWork unitOfWork, Entities.Orders.ShopOrderCreateCommand shopOrder, Guid actorUserId)
    {
        var changed = await orders.CreateShopOrderAsync(unitOfWork, shopOrder, actorUserId);
        Guard.ThrowIfNot<ConflictAppException>(changed, AppErrorCodes.Conflict);

        return shopOrder.Id;
    }
}
