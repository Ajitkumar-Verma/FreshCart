using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using AutoMapper;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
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
using System.Data;
using FreshCart.Common.Notifications;

namespace FreshCart.Service.Orders;
public sealed class OrderService(
    IOrderRepository orders,
    IShopRepository shops,
    ICartRepository carts,
    IAddressRepository addresses,
    IInventoryRepository inventory,
    IShopBranchRepository branches,
    IDeliveryConfigurationRepository delivery,
    ICouponService coupons,
    ICartService customerCarts,
    IUnitOfWork unitOfWork,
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
    ILoyaltyService loyalty,
    IMapper mapper,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), IOrderService
{
    public async Task<Entities.Orders.OrderDocument> ConfirmRevisionBalanceAsync(Guid orderId, DTOs.Orders.RevisionBalanceInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (string.IsNullOrWhiteSpace(request.ReceiptReference))
            throw new ValidationAppException();
        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            var document = await documents.GetAsync(orderId, actorUserId, true, cancellationToken);
            if (document.RevisionNumber == 0 || document.Totals.OrderStatus == OrderStatuses.Cancelled || document.Payment?.PaidAt is null)
                throw new ConflictAppException();
            if (document.AmountDue > 0 && document.AmountDue != request.Amount)
                throw new ConflictAppException(AppErrorCodes.CheckoutQuoteChanged);
            if (document.AmountDue > 0)
                await invoiceRecords.CreateBalanceReceiptAsync(UnitOfWork.GeneratePrimaryKey(), orderId, document.AmountDue, request.ReceiptReference.Trim(), actorUserId, cancellationToken);
            await loyalty.ReconcileAsync(orderId, cancellationToken);
            await UnitOfWork.Save(cancellationToken);

            return await documents.GetAsync(orderId, actorUserId, true, cancellationToken);
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    public async Task<IReadOnlyList<Entities.Orders.SubstitutionProposal>> GetSubstitutionsAsync(Guid shopOrderId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var shipment = await orders.GetShopOrderAsync(shopOrderId, cancellationToken) ?? throw new NotFoundAppException();
        if (await orders.GetByIdAsync(shipment.OrderId, actorUserId, cancellationToken)is null)
            await EnsureCanManageAsync(shipment.ShopId, actorUserId, cancellationToken);

        return await orders.GetSubstitutionsAsync(shopOrderId, cancellationToken);
    }

    public async Task ProposeSubstitutionAsync(Guid shopOrderId, DTOs.Orders.SubstitutionProposalInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var linkage = await orders.GetShopOrderAsync(shopOrderId, cancellationToken) ?? throw new NotFoundAppException();
        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            _ = await orders.GetByIdAsync(linkage.OrderId, null, cancellationToken) ?? throw new NotFoundAppException();

            var shipment = await orders.GetShopOrderAsync(shopOrderId, cancellationToken) ?? throw new NotFoundAppException();
            await EnsureCanManageAsync(shipment.ShopId, actorUserId, cancellationToken);
            if (shipment.Status > OrderStatuses.Preparing)
                throw new ConflictAppException();
            var item = (await orders.GetItemsByShopOrderIdAsync(shopOrderId, cancellationToken)).SingleOrDefault(item => item.Id == request.OrderItemId) ?? throw new NotFoundAppException();
            var weightAdjustment = request.ProductVariantId == item.ProductVariantId && request.Quantity.HasValue && request.Quantity.Value != item.Quantity;
            if ((!weightAdjustment && item.SubstitutionPreference == SubstitutionPreferences.NoSubstitutions) || string.IsNullOrWhiteSpace(request.Reason))
                throw new ValidationAppException();
            if (weightAdjustment && !new[]
            {
                "kg",
                "g",
                "kilogram",
                "gram",
                "kilograms",
                "grams"
            }.Contains(item.UnitName.Trim().ToLowerInvariant()))
                throw new ValidationAppException();
            var proposedQuantity = request.Quantity ?? item.Quantity;
            if (proposedQuantity < PurchaseLimits.MinimumQuantity || proposedQuantity > PurchaseLimits.MaximumQuantity || decimal.Round(proposedQuantity, 3) != proposedQuantity)
                throw new ValidationAppException();
            if ((await orders.GetSubstitutionsAsync(shopOrderId, cancellationToken)).Any(proposal => proposal.OrderItemId == item.Id && proposal.Status != 2))
                throw new ConflictAppException(AppErrorCodes.AdjustmentAlreadyOpen);
            var variant = await products.GetVariantForStoreAsync(request.ProductVariantId, cancellationToken);
            var product = await products.GetByIdAsync(variant.ProductId, cancellationToken) ?? throw new NotFoundAppException();
            var order = await orders.GetByIdAsync(shipment.OrderId, null, cancellationToken) ?? throw new NotFoundAppException();
            if (product.ShopId != shipment.ShopId || (!weightAdjustment && variant.Id == item.ProductVariantId) || variant.CurrencyCode != order.CurrencyCode || variant.UnitName != item.UnitName || !weightAdjustment && item.MaximumSubstituteUnitPrice.HasValue && variant.UnitPrice > item.MaximumSubstituteUnitPrice.Value)
                throw new ValidationAppException();
            var proposal = new Entities.Orders.SubstitutionProposal
            {
                Id = UnitOfWork.GeneratePrimaryKey(),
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
            var settings = await productTaxes.GetProductByVariantAsync(variant.Id, cancellationToken) ?? throw new ConflictAppException(AppErrorCodes.GstConfigurationMissing);
            var preview = await documents.GetAsync(order.Id, actorUserId, true, cancellationToken);
            if (weightAdjustment)
            {
                var originalTax = preview.Tax?.Shipments.Single(entry => entry.ShopId == shipment.ShopId).Items.Single(entry => entry.ProductVariantId == item.ProductVariantId) ?? throw new ConflictAppException();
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
            InvoiceRevisionCalculator.Replace(preview, shopOrderId, item.Id, proposal, settings);
            proposal.ProposedGrandTotal = preview.Totals.GrandTotal;
            await orders.CreateSubstitutionAsync(proposal, actorUserId, cancellationToken);
            await notifications.QueueAsync(order.Id, OrderNotificationMessages.AdjustmentTitle, OrderNotificationMessages.AdjustmentBody, [order.OrderNumber, "Approval needed: " + proposal.ProductName], actorUserId, cancellationToken, "Open your order to review the proposed quantity and total. Your payment has not changed.");
            await UnitOfWork.Save(cancellationToken);
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    public async Task DecideSubstitutionAsync(Guid shopOrderId, Guid proposalId, bool approve, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var linkage = await orders.GetShopOrderAsync(shopOrderId, cancellationToken) ?? throw new NotFoundAppException();
        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            _ = await orders.GetByIdAsync(linkage.OrderId, null, cancellationToken) ?? throw new NotFoundAppException();

            var shipment = await orders.GetShopOrderAsync(shopOrderId, cancellationToken) ?? throw new NotFoundAppException();

            var order = await orders.GetByIdAsync(shipment.OrderId, actorUserId, cancellationToken) ?? throw new NotFoundAppException();

            var proposal = (await orders.GetSubstitutionsAsync(shopOrderId, cancellationToken)).SingleOrDefault(item => item.Id == proposalId) ?? throw new NotFoundAppException();
            var status = (byte)(approve ? 1 : 2);
            if (proposal.Status == status)
            {
                await UnitOfWork.Save(cancellationToken);

                return;
            }

            if (shipment.Status > OrderStatuses.Preparing || proposal.Status != 0)
                throw new ConflictAppException();
            if (approve)
            {
                var item = (await orders.GetItemsByShopOrderIdAsync(shopOrderId, cancellationToken)).Single(item => item.Id == proposal.OrderItemId);
                var variant = await products.GetVariantForStoreAsync(proposal.ProductVariantId, cancellationToken);
                if (variant.Id != item.ProductVariantId && variant.UnitPrice != proposal.UnitPrice)
                    throw new ConflictAppException(AppErrorCodes.CheckoutQuoteChanged);
                var purchaseDocument = await documents.GetAsync(order.Id, actorUserId, false, cancellationToken);
                var replacementTax = await productTaxes.GetProductByVariantAsync(variant.Id, cancellationToken);
                if (variant.Id == item.ProductVariantId)
                {
                    var originalTax = purchaseDocument.Tax?.Shipments.Single(entry => entry.ShopId == shipment.ShopId).Items.Single(entry => entry.ProductVariantId == item.ProductVariantId) ?? throw new ConflictAppException();
                    replacementTax = new Entities.Tax.ProductTaxSettings
                    {
                        GstRate = originalTax.GstRate,
                        HsnCode = originalTax.HsnCode,
                        IsConfigured = originalTax.IsConfigured
                    };
                }

                if (replacementTax is null)
                    throw new ConflictAppException(AppErrorCodes.GstConfigurationMissing);
                if (order.GrandTotal != proposal.PreviousGrandTotal || replacementTax.GstRate != proposal.GstRate || replacementTax.HsnCode != proposal.HsnCode)
                    throw new ConflictAppException(AppErrorCodes.CheckoutQuoteChanged);
                var payment = await orders.GetPaymentByOrderIdAsync(order.Id, cancellationToken) ?? throw new NotFoundAppException();
                if (payment.Method == PaymentMethods.Razorpay && !payment.PaidAt.HasValue)
                    throw new ConflictAppException(AppErrorCodes.AdjustmentPaymentPending);
                if ((await revisionRefunds.GetByOrderAsync(order.Id, cancellationToken)).Any(refund => refund.Status == RefundStatuses.Pending))
                    throw new ConflictAppException(AppErrorCodes.AdjustmentRefundPending);
                var original = await inventory.GetByBranchAndVariantAsync(shipment.ShopBranchId, item.ProductVariantId!.Value, cancellationToken) ?? throw new ConflictAppException();
                if (!await inventory.UpdateQuantityAsync(original.Id, item.Quantity, actorUserId, cancellationToken))
                    throw new ConflictAppException();
                await inventory.CreateMovementAsync(UnitOfWork.GeneratePrimaryKey(), original.Id, item.Quantity, InventoryMovementReasons.Cancellation, "Substituted " + order.OrderNumber, actorUserId, cancellationToken);

                var stock = await inventory.GetByBranchAndVariantAsync(shipment.ShopBranchId, variant.Id, cancellationToken) ?? throw new ConflictAppException();
                if (!await inventory.UpdateQuantityAsync(stock.Id, -proposal.Quantity, actorUserId, cancellationToken))
                    throw new ConflictAppException();
                await inventory.CreateMovementAsync(UnitOfWork.GeneratePrimaryKey(), stock.Id, -proposal.Quantity, InventoryMovementReasons.Sale, "Approved adjustment " + order.OrderNumber, actorUserId, cancellationToken);
                InvoiceRevisionCalculator.Replace(purchaseDocument, shopOrderId, item.Id, proposal, replacementTax);
                if (purchaseDocument.Totals.GrandTotal != proposal.ProposedGrandTotal)
                    throw new ConflictAppException(AppErrorCodes.CheckoutQuoteChanged);
                var revisedItem = purchaseDocument.Shipments.Single(entry => entry.ShopOrderId == shopOrderId).Items.Single(entry => entry.Id == item.Id);
                await invoiceRecords.ReviseItemAsync(revisedItem, actorUserId, cancellationToken);

                await invoiceRecords.ReviseTotalsAsync(purchaseDocument.Totals, actorUserId, cancellationToken);
                if (payment.Method == PaymentMethods.CashOnDelivery && !payment.PaidAt.HasValue)
                    await invoiceRecords.RevisePendingCashAsync(order.Id, purchaseDocument.Totals.GrandTotal, actorUserId, cancellationToken);
                else if (payment.PaidAt.HasValue)
                {
                    var netPaid = purchaseDocument.AmountPaid - purchaseDocument.AmountRefunded;
                    var credit = Math.Max(0, netPaid - purchaseDocument.Totals.GrandTotal);
                    if (credit > payment.Amount - await revisionRefunds.GetReservedAmountAsync(payment.Id, cancellationToken))
                        throw new ConflictAppException(AppErrorCodes.RefundAmountExceedsAvailable);
                    if (credit > 0)
                        if (!await revisionRefunds.CreateAsync(new Entities.Orders.RefundRecord
                        {
                            Id = UnitOfWork.GeneratePrimaryKey(),
                            PaymentId = payment.Id,
                            OrderId = order.Id,
                            SourceKind = RefundSources.PriceRevision,
                            Amount = credit,
                            Reason = purchaseDocument.RevisionReason!,
                            Status = RefundStatuses.Pending
                        }, actorUserId, cancellationToken))
            {
                throw new ConflictAppException();
            }
                }

                purchaseDocument.AmountDue = Math.Max(0, purchaseDocument.Totals.GrandTotal - purchaseDocument.AmountPaid + purchaseDocument.AmountRefunded);
                await invoiceRecords.CreateRevisionAsync(purchaseDocument, UnitOfWork.GeneratePrimaryKey(), actorUserId, cancellationToken);
            }

            if (!await orders.DecideSubstitutionAsync(proposalId, status, actorUserId, cancellationToken))
                throw new ConflictAppException();
            await orders.CreateStatusHistoryAsync(UnitOfWork.GeneratePrimaryKey(), order.Id, shopOrderId, shipment.Status, "Customer substitution decision", actorUserId, cancellationToken, (approve ? "Approved: " : "Declined: ") + proposal.ProductName);
            await notifications.QueueAsync(order.Id, OrderNotificationMessages.AdjustmentTitle, OrderNotificationMessages.AdjustmentBody, [order.OrderNumber, (approve ? "Adjustment approved: " : "Adjustment declined: ") + proposal.ProductName], actorUserId, cancellationToken);
            await loyalty.ReconcileAsync(shipment.OrderId, cancellationToken);
            await UnitOfWork.Save(cancellationToken);
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    public async Task<IReadOnlyList<Entities.Orders.OrderSummary>> GetMineAsync(Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await orders.GetByUserAsync(actorUserId, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Orders.OrderLookupResult>> SearchAsync(string? query, bool isPlatformAdmin, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (!isPlatformAdmin)
            throw new ForbiddenAppException();

        return await orders.SearchAsync(LookupQuery.Normalize(query), LookupPolicy.ResultLimit, cancellationToken);
    }

    public async Task<Entities.Orders.OrderSummary> CheckoutAsync(DTOs.Orders.CheckoutInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await CheckoutCoreAsync(request, null, actorUserId, cancellationToken);
    }

    public async Task<Entities.Orders.OrderSummary> CheckoutDirectAsync(DTOs.Orders.DirectCheckoutInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await CheckoutCoreAsync(request, request, actorUserId, cancellationToken);
    }

    public async Task<Entities.Orders.CheckoutQuote> PreviewDirectAsync(DTOs.Orders.DirectCheckoutInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return (await PrepareCheckoutAsync(request, request, actorUserId, cancellationToken)).Quote;
    }

    private async Task<Entities.Orders.OrderSummary> CheckoutCoreAsync(DTOs.Orders.CheckoutInput request, DTOs.Orders.DirectCheckoutInput? directRequest, Guid actorUserId, CancellationToken cancellationToken)
    {
        if (request.AddressId == Guid.Empty || request.PaymentMethod is not (PaymentMethods.CashOnDelivery or PaymentMethods.Razorpay))
            throw new ValidationAppException();
        var requestId = request.RequestId ?? UnitOfWork.GeneratePrimaryKey();
        if (requestId == Guid.Empty)
            throw new ValidationAppException();
        var requestHash = Hash(JsonSerializer.Serialize(new DTOs.Orders.CheckoutIdentityPayload
        {
            RewardPoints = request.RewardPoints,
            AddressId = request.AddressId,
            CouponCode = request.CouponCode?.Trim().ToUpperInvariant(),
            PaymentMethod = request.PaymentMethod,
            SelectedProductVariantIds = request.SelectedProductVariantIds?.OrderBy(id => id).ToArray(),
            Shops = request.Shops.OrderBy(item => item.ShopId).ToArray(),
            Item = directRequest?.Item
        }));
        var previous = await checkoutAttempts.GetAsync(actorUserId, requestId, requestHash, cancellationToken);
        if (previous?.State == CheckoutReliability.Completed)
            return await ReplayCheckoutAsync(previous, cancellationToken);
        if (previous?.State == CheckoutReliability.Processing && previous.LeaseUntil > DateTime.UtcNow)
            throw new ConflictAppException(AppErrorCodes.CheckoutInProgress);
        var initial = await PrepareCheckoutAsync(request, directRequest, actorUserId, cancellationToken);
        var snapshotHash = SnapshotHash(initial);
        if (request.PaymentMethod == PaymentMethods.Razorpay && !razorpay.GetAvailability().RazorpayAvailable)
            throw new PaymentUnavailableAppException(AppErrorCodes.PaymentNotConfigured);
        var attempt = await checkoutAttempts.ClaimAsync(actorUserId, requestId, requestHash, snapshotHash, initial.Quote, request.PaymentMethod, cancellationToken);
        if (attempt.State == CheckoutReliability.Completed)
            return await ReplayCheckoutAsync(attempt, cancellationToken);
        Guid createdOrderId;
        var committed = false;
        var externalAttempted = false;
        string? resolvedGatewayId = attempt.GatewayOrderId;
        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            await checkoutAttempts.EnsureLeaseAsync(attempt, cancellationToken);
            var prepared = await PrepareCheckoutAsync(request, directRequest, actorUserId, cancellationToken);
            if (SnapshotHash(prepared) != attempt.SnapshotHash)
                throw new ConflictAppException(AppErrorCodes.CheckoutQuoteChanged);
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
            createdOrderId = orderId;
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
            await orders.CreateAsync(order, actorUserId, cancellationToken);
            await loyalty.RegisterOrderAsync(actorUserId, orderId, orderNumber, order.RewardsRedeemed, order.RewardsEligible, cancellationToken);
            foreach (var line in checkoutLines.OrderBy(line => line.Selection.DeliverySlotId))
            {
                var shopOrderId = await CreateShopOrderHeaderAsync(new Entities.Orders.ShopOrderCreateCommand
                {
                    Id = UnitOfWork.GeneratePrimaryKey(),
                    OrderId = orderId,
                    ShopId = line.ShopId,
                    BranchId = line.Selection.BranchId,
                    DeliverySlotId = line.Selection.DeliverySlotId,
                    DeliveryDate = line.Selection.DeliveryDate,
                    DeliveryFee = line.DeliveryFee,
                    DeliveryInstructions = prepared.DeliveryInstructions
                }, actorUserId, cancellationToken);
                foreach (var item in line.Items)
                {
                    var stock = await inventory.GetByBranchAndVariantAsync(line.Selection.BranchId, item.ProductVariantId, cancellationToken) ?? throw new ConflictAppException(AppErrorCodes.CheckoutInventoryChanged);
                    if (stock.QuantityOnHand < item.Quantity)
                        throw new ConflictAppException(AppErrorCodes.CheckoutInventoryChanged);
                    var lineTotal = RoundMoney(item.UnitPrice * item.Quantity);
                    await orders.CreateItemAsync(new Entities.Orders.OrderItemCreateCommand
                    {
                        Id = UnitOfWork.GeneratePrimaryKey(),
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
                    }, actorUserId, cancellationToken);
                    if (!await inventory.UpdateQuantityAsync(stock.Id, -item.Quantity, actorUserId, cancellationToken))
                        throw new ConflictAppException(AppErrorCodes.CheckoutInventoryChanged);
                    await inventory.CreateMovementAsync(UnitOfWork.GeneratePrimaryKey(), stock.Id, -item.Quantity, InventoryMovementReasons.Sale, orderNumber, actorUserId, cancellationToken);
                    if (cart is not null && !await carts.SoftDeleteItemAsync(cart.Id, item.ProductVariantId, actorUserId, cancellationToken))
                        throw new ConflictAppException(AppErrorCodes.CheckoutCartChanged);
                }
            }

            string? razorpayOrderId = null;
            string? razorpayKeyId = null;
            if (request.PaymentMethod == PaymentMethods.Razorpay)
            {
                if (resolvedGatewayId is not null || attempt.NeedsReconciliation)
                {
                    externalAttempted = true;
                    var existing = resolvedGatewayId is not null ? await razorpay.GetOrderAsync(resolvedGatewayId, cancellationToken) : await razorpay.FindOrderAsync(orderNumber, cancellationToken);
                    if (existing is null)
                        throw new ConflictAppException(AppErrorCodes.PaymentCreationPending);
                    if (existing.Receipt != orderNumber || existing.Amount != decimal.ToInt64(grandTotal * 100m) || existing.Currency != currencyCodes[0])
                        throw new ConflictAppException(AppErrorCodes.RazorpayPaymentMismatch);
                    resolvedGatewayId = existing.Id;
                }
                else
                {
                    externalAttempted = true;
                    var gatewayOrder = await razorpay.CreateOrderAsync(grandTotal, currencyCodes[0], orderNumber, cancellationToken);
                    resolvedGatewayId = gatewayOrder.Id;
                }

                razorpayOrderId = resolvedGatewayId;
                razorpayKeyId = razorpay.GetPublicKeyId();
            }

            await orders.CreatePaymentAsync(new Entities.Orders.PaymentCreateCommand
            {
                Id = UnitOfWork.GeneratePrimaryKey(),
                OrderId = orderId,
                Method = request.PaymentMethod,
                Status = PaymentStatuses.Pending,
                Amount = grandTotal,
                GatewayReference = razorpayOrderId
            }, actorUserId, cancellationToken);
            if (appliedCoupon is not null)
            {
                await orders.CreateCouponUsageAsync(new Entities.Orders.CouponUsageCreateCommand
                {
                    Id = UnitOfWork.GeneratePrimaryKey(),
                    CouponId = appliedCoupon.Id,
                    OrderId = orderId,
                    UserId = actorUserId,
                    DiscountAmount = discount
                }, actorUserId, cancellationToken);
            }

            await orders.CreateStatusHistoryAsync(UnitOfWork.GeneratePrimaryKey(), orderId, null, OrderStatuses.New, null, actorUserId, cancellationToken);
            await documents.CaptureAsync(orderId, request, appliedCoupon?.ShopId, actorUserId, prepared.Quote.Tax!, cancellationToken);
            await notifications.QueueAsync(orderId, OrderNotificationMessages.PlacedTitle, OrderNotificationMessages.PlacedBody, [orderNumber, order.CurrencyCode, grandTotal], actorUserId, cancellationToken);
            await checkoutAttempts.SetStateAsync(attempt, CheckoutReliability.Completed, resolvedGatewayId, cancellationToken);
            await UnitOfWork.Save(cancellationToken);
            committed = true;
            var createdOrder = await orders.GetByIdAsync(createdOrderId, actorUserId, cancellationToken) ?? throw new NotFoundAppException();
            createdOrder.CheckoutRequestId = requestId;
            createdOrder.RazorpayOrderId = razorpayOrderId;
            createdOrder.RazorpayKeyId = razorpayKeyId;

            return createdOrder;
        }
        catch (Exception exception)
        {
            await UnitOfWork.Rollback();
            if (!committed)
            {
                var uncertain = attempt.NeedsReconciliation || exception is PaymentUnavailableAppException { OutcomeUncertain: true } || externalAttempted && exception is not PaymentUnavailableAppException;
                await checkoutAttempts.SetStateAsync(attempt, resolvedGatewayId is not null ? CheckoutReliability.GatewayReady : uncertain ? CheckoutReliability.Uncertain : CheckoutReliability.Retryable, resolvedGatewayId, CancellationToken.None);
            }

            throw;
        }
    }

    private async Task<Entities.Orders.OrderSummary> ReplayCheckoutAsync(Entities.Orders.CheckoutAttempt attempt, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(attempt.OrderId, attempt.UserId, cancellationToken) ?? throw new NotFoundAppException();
        order.CheckoutRequestId = attempt.RequestId;
        order.RazorpayOrderId = attempt.GatewayOrderId;
        order.RazorpayKeyId = attempt.GatewayOrderId is null ? null : razorpay.GetPublicKeyId();

        return order;
    }

    private static string Hash(string value)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    }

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

    public async Task<Entities.Orders.PaymentRecord> ConfirmRazorpayPaymentAsync(Guid orderId, DTOs.Orders.RazorpayVerificationInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await payments.VerifyAsync(orderId, request, actorUserId, cancellationToken);
    }

    public async Task<Entities.Orders.CheckoutRequestStatus> GetCheckoutStatusAsync(Guid requestId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var attempt = await reliability.GetAttemptAsync(actorUserId, requestId, cancellationToken) ?? throw new NotFoundAppException();

        return new Entities.Orders.CheckoutRequestStatus
        {
            RequestId = requestId,
            Completed = attempt.State == CheckoutReliability.Completed,
            InProgress = attempt.State == CheckoutReliability.Processing && attempt.LeaseUntil > DateTime.UtcNow,
            NeedsReconciliation = attempt.State == CheckoutReliability.Uncertain,
            Order = attempt.State == CheckoutReliability.Completed ? await ReplayCheckoutAsync(attempt, cancellationToken) : null
        };
    }

    public async Task<Entities.Orders.OrderDetail> GetByIdAsync(Guid orderId, Guid actorUserId, bool isPlatformAdmin, bool isShopOperator, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var order = await orders.GetByIdAsync(orderId, isPlatformAdmin ? null : actorUserId, cancellationToken);
        var fullAccess = order is not null;
        var shopOrders = await orders.GetShopOrdersByOrderIdAsync(orderId, cancellationToken);
        var visibleShops = new List<Entities.Orders.ShopOrderSummary>();
        foreach (var shopOrder in shopOrders)
        {
            if (fullAccess || isShopOperator && await shops.CanManageAsync(shopOrder.ShopId, actorUserId, cancellationToken))
                visibleShops.Add(shopOrder);
        }

        if (!fullAccess)
        {
            if (visibleShops.Count == 0)
                throw new NotFoundAppException();
            order = await orders.GetByIdAsync(orderId, null, cancellationToken) ?? throw new NotFoundAppException();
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
                Tracking = await tracking.GetAsync(shopOrder.Id, cancellationToken),
                Items = await orders.GetItemsByShopOrderIdAsync(shopOrder.Id, cancellationToken)
            });
        }

        detail.ShopOrders = shopDetails;
        if (fullAccess)
        {
            detail.Document = await documents.GetAsync(orderId, actorUserId, isPlatformAdmin, cancellationToken);
        }
        else
        {
            // Shop operators receive only their fulfillment rows and pre-discount amounts.
            // Customer-wide coupon and payment totals are available to the owner and platform admin.
            detail.Subtotal = shopDetails.SelectMany(shop => shop.Items).Sum(item => item.LineTotal);
            detail.DeliveryFee = shopDetails.Sum(shop => shop.DeliveryFee);
            detail.DiscountAmount = 0;
            detail.GrandTotal = detail.Subtotal + detail.DeliveryFee;
            detail.IsShopScoped = true;
        }

        return detail;
    }

    public async Task<Entities.Orders.ReorderResult> ReorderAsync(Guid orderId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var order = await GetByIdAsync(orderId, actorUserId, isPlatformAdmin: false, isShopOperator: false, cancellationToken);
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
                }, cancellationToken);
            }
            catch (NotFoundAppException)
            {
                unavailableProducts.Add(item.ProductName);
            }
        }

        return new Entities.Orders.ReorderResult
        {
            Cart = await customerCarts.GetAsync(actorUserId, cancellationToken),
            UnavailableProducts = unavailableProducts
        };
    }

    public async Task<Entities.Orders.PaymentRecord> GetPaymentAsync(Guid orderId, Guid actorUserId, bool isPlatformAdmin, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var order = await orders.GetByIdAsync(orderId, isPlatformAdmin ? null : actorUserId, cancellationToken);
        if (order is null)
        {
            if (!isPlatformAdmin)
                throw new ForbiddenAppException();
            throw new NotFoundAppException();
        }

        return await orders.GetPaymentByOrderIdAsync(orderId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task<Entities.Orders.PaymentRecord> ConfirmCashPaymentAsync(Guid orderId, DTOs.Orders.CashPaymentConfirmationInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (string.IsNullOrWhiteSpace(request.ReceiptReference))
            throw new ValidationAppException();
        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            var order = await orders.GetByIdAsync(orderId, null, cancellationToken) ?? throw new NotFoundAppException();
            if (order.OrderStatus != OrderStatuses.Delivered || order.PaymentStatus != PaymentStatuses.Pending)
                throw new ConflictAppException(AppErrorCodes.CashPaymentNotConfirmable);
            var shipments = await orders.GetShopOrdersByOrderIdAsync(orderId, cancellationToken);
            if (shipments.Count == 0 || !shipments.Any(shipment => shipment.Status == OrderStatuses.Delivered) || shipments.Any(shipment => shipment.Status is not OrderStatuses.Delivered and not OrderStatuses.Cancelled))
                throw new ConflictAppException(AppErrorCodes.CashPaymentNotConfirmable);
            var payment = await orders.GetPaymentByOrderIdAsync(orderId, cancellationToken) ?? throw new NotFoundAppException();
            if (payment.Method != PaymentMethods.CashOnDelivery || payment.Status != PaymentStatuses.Pending)
                throw new ConflictAppException(AppErrorCodes.CashPaymentNotConfirmable);
            var updatedPayment = await ConfirmCashPaymentAndReadAsync(orderId, request.ReceiptReference.Trim(), actorUserId, cancellationToken);
            if (updatedPayment is null)
                throw new ConflictAppException(AppErrorCodes.CashPaymentConfirmationConflict);
            if (!await orders.SetOrderPaymentStatusAsync(orderId, PaymentStatuses.Paid, actorUserId, cancellationToken))
                throw new ConflictAppException(AppErrorCodes.CashPaymentConfirmationConflict);
            await notifications.QueueAsync(orderId, OrderNotificationMessages.PaymentTitle, OrderNotificationMessages.PaymentBody, [order.OrderNumber], actorUserId, cancellationToken);
            await loyalty.ReconcileAsync(orderId, cancellationToken);
            await UnitOfWork.Save(cancellationToken);

            return updatedPayment;
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    public async Task<IReadOnlyList<Entities.Orders.ShopOrderSummary>> GetShopOrdersAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureCanManageAsync(shopId, actorUserId, cancellationToken);

        return await orders.GetShopOrdersAsync(shopId, cancellationToken);
    }

    public async Task<Entities.Orders.ShopOrderSummary> UpdateShopOrderStatusAsync(Guid shopId, Guid shopOrderId, DTOs.Orders.OrderStatusInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureCanManageAsync(shopId, actorUserId, cancellationToken);
        var linkage = await orders.GetShopOrderAsync(shopOrderId, cancellationToken) ?? throw new NotFoundAppException();
        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            _ = await orders.GetByIdAsync(linkage.OrderId, null, cancellationToken) ?? throw new NotFoundAppException();

            var shopOrder = await orders.GetShopOrderAsync(shopOrderId, cancellationToken) ?? throw new NotFoundAppException();
            if (shopOrder.ShopId != shopId)
                throw new NotFoundAppException();
            if (shopOrder.Status == request.Status)
            {
                await UnitOfWork.Save(cancellationToken);

                return shopOrder;
            }

            if (!IsAllowedTransition(shopOrder.Status, request.Status))
                throw new ConflictAppException(AppErrorCodes.OrderStatusTransitionInvalid);
            if (request.Status is >= OrderStatuses.Ready and <= OrderStatuses.Delivered && (await orders.GetSubstitutionsAsync(shopOrderId, cancellationToken)).Any(proposal => proposal.Status == 0))
                throw new ConflictAppException();
            var changed = await orders.UpdateShopOrderStatusAsync(shopOrderId, request.Status, actorUserId, cancellationToken);
            if (!changed)
                throw new ConflictAppException(AppErrorCodes.OrderStatusUpdateConflict);
            if (request.Status == OrderStatuses.Cancelled)
            {
                var stockLines = await orders.GetStockLinesByShopOrderIdAsync(shopOrderId, cancellationToken);
                await RestoreStockAsync(stockLines, OrderNotes.ShopOrderCancelled, actorUserId, cancellationToken);
            }

            var customerNote = string.IsNullOrWhiteSpace(request.CustomerNote) ? null : request.CustomerNote.Trim();
            await orders.CreateStatusHistoryAsync(UnitOfWork.GeneratePrimaryKey(), shopOrder.OrderId, shopOrderId, request.Status, request.Note?.Trim(), actorUserId, cancellationToken, customerNote);
            await SynchronizeOrderStatusAsync(shopOrder.OrderId, request.Note?.Trim(), actorUserId, cancellationToken);
            var shop = await shops.GetByIdAsync(shopId, cancellationToken) ?? throw new NotFoundAppException();
            await notifications.QueueAsync(shopOrder.OrderId, OrderNotificationMessages.StatusTitle, OrderNotificationMessages.StatusBody, [shopOrder.OrderNumber, shop.Name, OrderNotificationStatus.Order(shopOrder.Status), OrderNotificationStatus.Order(request.Status), shopOrder.DeliveryDate, DateTime.UtcNow], actorUserId, cancellationToken, customerNote);
            await loyalty.ReconcileAsync(shopOrder.OrderId, cancellationToken);
            await UnitOfWork.Save(cancellationToken);
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }

        return await orders.GetShopOrderAsync(shopOrderId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task<Entities.Orders.OrderSummary> CancelAsync(Guid orderId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            var order = await orders.GetByIdAsync(orderId, actorUserId, cancellationToken) ?? throw new NotFoundAppException();
            if (order.OrderStatus is not OrderStatuses.New and not OrderStatuses.Confirmed)
                throw new ConflictAppException(AppErrorCodes.OrderCannotBeCancelled);
            var shopOrders = await orders.GetShopOrdersByOrderIdAsync(orderId, cancellationToken);
            if (shopOrders.Any(shopOrder => shopOrder.Status is not OrderStatuses.New and not OrderStatuses.Confirmed))
                throw new ConflictAppException(AppErrorCodes.OrderCannotBeCancelled);
            if (!await orders.SetOrderStatusAsync(orderId, OrderStatuses.Cancelled, actorUserId, cancellationToken))
                throw new ConflictAppException(AppErrorCodes.OrderCancellationConflict);
            foreach (var shopOrder in shopOrders)
            {
                if (!await orders.UpdateShopOrderStatusAsync(shopOrder.Id, OrderStatuses.Cancelled, actorUserId, cancellationToken))
                    throw new ConflictAppException(AppErrorCodes.OrderCancellationConflict);
                await orders.CreateStatusHistoryAsync(UnitOfWork.GeneratePrimaryKey(), orderId, shopOrder.Id, OrderStatuses.Cancelled, OrderNotes.CancelledByCustomer, actorUserId, cancellationToken);
            }

            if (order.PaymentStatus == PaymentStatuses.Pending && (!await orders.SetPaymentStatusAsync(orderId, PaymentStatuses.Cancelled, actorUserId, cancellationToken) || !await orders.SetOrderPaymentStatusAsync(orderId, PaymentStatuses.Cancelled, actorUserId, cancellationToken)))
                throw new ConflictAppException(AppErrorCodes.OrderCancellationConflict);
            var stockLines = await orders.GetStockLinesByOrderIdAsync(orderId, cancellationToken);
            await RestoreStockAsync(stockLines, OrderNotes.CancelledByCustomer, actorUserId, cancellationToken);
            await orders.CreateStatusHistoryAsync(UnitOfWork.GeneratePrimaryKey(), orderId, null, OrderStatuses.Cancelled, OrderNotes.CancelledByCustomer, actorUserId, cancellationToken);
            await notifications.QueueAsync(orderId, OrderNotificationMessages.CancelledTitle, OrderNotificationMessages.CancelledBody, [order.OrderNumber, OrderNotificationStatus.Order(order.OrderStatus), DateTime.UtcNow], actorUserId, cancellationToken);
            await loyalty.ReconcileAsync(orderId, cancellationToken);
            await UnitOfWork.Save(cancellationToken);
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }

        return await orders.GetByIdAsync(orderId, actorUserId, cancellationToken) ?? throw new NotFoundAppException();
    }

    private async Task RestoreStockAsync(IReadOnlyList<Entities.Orders.OrderStockLine> lines, string notes, Guid actorUserId, CancellationToken cancellationToken)
    {
        foreach (var line in lines)
        {
            var stock = await inventory.GetByBranchAndVariantAsync(line.ShopBranchId, line.ProductVariantId, cancellationToken) ?? throw new ConflictAppException(AppErrorCodes.StockRestoreConflict);
            if (!await inventory.UpdateQuantityAsync(stock.Id, line.Quantity, actorUserId, cancellationToken))
                throw new ConflictAppException(AppErrorCodes.StockRestoreConflict);
            await inventory.CreateMovementAsync(UnitOfWork.GeneratePrimaryKey(), stock.Id, line.Quantity, InventoryMovementReasons.Cancellation, notes, actorUserId, cancellationToken);
        }
    }

    private async Task SynchronizeOrderStatusAsync(Guid orderId, string? note, Guid actorUserId, CancellationToken cancellationToken)
    {
        var childOrders = await orders.GetShopOrdersByOrderIdAsync(orderId, cancellationToken);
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

        var customerOrder = await orders.GetByIdAsync(orderId, null, cancellationToken) ?? throw new NotFoundAppException();
        if (customerOrder.OrderStatus == desiredStatus)
            return;
        var mayAdvance = desiredStatus == OrderStatuses.Cancelled || desiredStatus == OrderStatuses.Delivered || customerOrder.OrderStatus == OrderStatuses.Delivered || GetStatusRank(desiredStatus.Value) > GetStatusRank(customerOrder.OrderStatus);
        if (!mayAdvance)
            return;
        if (!await orders.SetOrderStatusAsync(orderId, desiredStatus.Value, actorUserId, cancellationToken))
            throw new ConflictAppException(AppErrorCodes.OrderStatusSyncConflict);
        if (desiredStatus == OrderStatuses.Cancelled && customerOrder.PaymentStatus == PaymentStatuses.Pending && (!await orders.SetPaymentStatusAsync(orderId, PaymentStatuses.Cancelled, actorUserId, cancellationToken) || !await orders.SetOrderPaymentStatusAsync(orderId, PaymentStatuses.Cancelled, actorUserId, cancellationToken)))
            throw new ConflictAppException(AppErrorCodes.OrderStatusSyncConflict);
        await orders.CreateStatusHistoryAsync(UnitOfWork.GeneratePrimaryKey(), orderId, null, desiredStatus.Value, note, actorUserId, cancellationToken);
    }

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

    private async Task EnsureCanManageAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken)
    {
        if (!await shops.CanManageAsync(shopId, actorUserId, cancellationToken))
            throw new ForbiddenAppException();
    }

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

    private static void ValidateShopSelections(IEnumerable<Guid> shopIds, IReadOnlyList<DTOs.Orders.ShopCheckoutSelectionInput> selections)
    {
        if (selections is null || selections.Count == 0 || selections.Any(selection => selection is null || selection.ShopId == Guid.Empty || selection.BranchId == Guid.Empty || selection.DeliverySlotId == Guid.Empty || selection.DeliveryDate == default) || selections.Select(selection => selection.ShopId).Distinct().Count() != selections.Count || !shopIds.Order().SequenceEqual(selections.Select(selection => selection.ShopId).Order()))
            throw new ValidationAppException();
    }

    private static decimal RoundMoney(decimal amount)
    {
        return decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
    }

    private static string CreateOrderNumber(Guid orderId)
    {
        return OrderNumberSettings.Prefix + orderId.ToString("N")[..OrderNumberSettings.IdentifierLength].ToUpperInvariant();
    }

    public async Task<Entities.Orders.CheckoutQuote> PreviewAsync(DTOs.Orders.CheckoutInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return (await PrepareCheckoutAsync(request, null, actorUserId, cancellationToken)).Quote;
    }

    private async Task<OrderServicePreparedCheckout> PrepareCheckoutAsync(DTOs.Orders.CheckoutInput request, DTOs.Orders.DirectCheckoutInput? directRequest, Guid actorUserId, CancellationToken cancellationToken)
    {
        if (request.AddressId == Guid.Empty || request.PaymentMethod is not (PaymentMethods.CashOnDelivery or PaymentMethods.Razorpay))
            throw new ValidationAppException();
        Entities.Shopping.Cart? cart = null;
        IReadOnlyList<Entities.Shopping.CartItem> items;
        if (directRequest is null)
        {
            cart = await carts.GetByUserIdAsync(actorUserId, cancellationToken) ?? throw new ConflictAppException(AppErrorCodes.CheckoutCartUnavailable);

            items = CartSelection.Apply(await carts.GetItemsAsync(cart.Id, cancellationToken), request.SelectedProductVariantIds);
        }
        else
        {
            if (request.SelectedProductVariantIds is not null)
                throw new ValidationAppException();
            items = new[]
            {
                await directPurchases.GetItemAsync(directRequest.Item, cancellationToken)
            };
        }

        if (items.Count == 0 || items.Any(item => !item.IsAvailable || item.Quantity <= 0 || item.ShopId == Guid.Empty))
            throw new ConflictAppException(AppErrorCodes.CheckoutItemsUnavailable);
        var requestedPreferences = request.SubstitutionPreferences ?? Array.Empty<DTOs.Orders.CheckoutItemSubstitutionPreferenceInput>();
        if (requestedPreferences.Count != requestedPreferences.Select(item => item.ProductVariantId).Distinct().Count() || requestedPreferences.Any(item => item.Preference > SubstitutionPreferences.AllowWithinPriceLimit) || requestedPreferences.Any(preference => !items.Any(item => item.ProductVariantId == preference.ProductVariantId)))
            throw new ValidationAppException();
        var substitutionPreferences = requestedPreferences.ToDictionary(item => item.ProductVariantId);
        foreach (var preference in requestedPreferences)
        {
            if (preference.Preference == SubstitutionPreferences.AllowWithinPriceLimit ? !preference.MaximumUnitPrice.HasValue || preference.MaximumUnitPrice.Value <= 0 || preference.MaximumUnitPrice.Value != decimal.Round(preference.MaximumUnitPrice.Value, 2) || preference.MaximumUnitPrice.Value < items.Single(item => item.ProductVariantId == preference.ProductVariantId).UnitPrice : preference.MaximumUnitPrice.HasValue)
                throw new ValidationAppException();
        }

        var address = await addresses.GetByIdAsync(actorUserId, request.AddressId, cancellationToken) ?? throw new NotFoundAppException();
        var groups = items.GroupBy(item => item.ShopId).ToList();
        ValidateShopSelections(groups.Select(group => group.Key), request.Shops);
        var currencyCodes = items.Select(item => item.CurrencyCode).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        if (currencyCodes.Length != 1 || string.IsNullOrWhiteSpace(currencyCodes[0]))
            throw new ConflictAppException(AppErrorCodes.CheckoutCurrencyMismatch);
        var shopSelections = request.Shops.ToDictionary(selection => selection.ShopId);
        var checkoutLines = new List<OrderServiceCheckoutLine>();
        decimal subtotal = 0;
        decimal deliveryFee = 0;
        foreach (var group in groups)
        {
            var selection = shopSelections[group.Key];
            var branch = await branches.GetByIdAsync(group.Key, selection.BranchId, cancellationToken) ?? throw new ValidationAppException();
            if (!branch.IsActive)
                throw new ConflictAppException(AppErrorCodes.CheckoutBranchInactive);
            var slot = await delivery.GetSlotByIdAsync(selection.BranchId, selection.DeliverySlotId, cancellationToken) ?? throw new ValidationAppException();
            if (!slot.IsActive)
                throw new ConflictAppException(AppErrorCodes.CheckoutDeliverySlotInactive);
            var utcToday = DateOnly.FromDateTime(DateTime.UtcNow);
            if (selection.DeliveryDate < utcToday || selection.DeliveryDate > utcToday.AddDays(DeliveryPolicy.MaximumAdvanceDays) || selection.DeliveryDate == utcToday && slot.StartsAt <= DateTime.UtcNow.TimeOfDay)
                throw new ConflictAppException(AppErrorCodes.CheckoutDeliveryTimeUnavailable);
            var availableSlots = await delivery.GetAvailableSlotsAsync(selection.BranchId, selection.DeliveryDate, cancellationToken);
            if (!availableSlots.Any(candidate => candidate.Id == selection.DeliverySlotId && candidate.AvailableCapacity > 0))
                throw new ConflictAppException(AppErrorCodes.DeliverySlotCapacityReached);
            var zone = (await delivery.GetZonesByPostalCodeAsync(address.PostalCode, cancellationToken)).SingleOrDefault(candidate => candidate.ShopBranchId == selection.BranchId) ?? throw new ConflictAppException(AppErrorCodes.CheckoutAddressNotServed);
            var shopSubtotal = group.Sum(item => RoundMoney(item.UnitPrice * item.Quantity));
            if (shopSubtotal < zone.MinimumOrder)
                throw new ConflictAppException(AppErrorCodes.CheckoutMinimumOrderNotMet);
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
                var stock = await inventory.GetByBranchAndVariantAsync(selection.BranchId, item.ProductVariantId, cancellationToken) ?? throw new ConflictAppException(AppErrorCodes.CheckoutInventoryNotConfigured);
                if (stock.QuantityOnHand < item.Quantity)
                    throw new ConflictAppException(AppErrorCodes.CheckoutInsufficientStock);
            }
        }

        var discount = 0m;
        Entities.Shopping.Coupon? appliedCoupon = null;
        if (!string.IsNullOrWhiteSpace(request.CouponCode))
        {
            appliedCoupon = await coupons.ValidateAsync(request.CouponCode, subtotal, null, cancellationToken, allowShopSpecific: true);
            var eligibleSubtotal = appliedCoupon.ShopId.HasValue ? checkoutLines.Where(line => line.ShopId == appliedCoupon.ShopId.Value).SelectMany(line => line.Items).Sum(item => RoundMoney(item.UnitPrice * item.Quantity)) : subtotal;
            if (appliedCoupon.ShopId.HasValue && eligibleSubtotal == 0)
                throw new ConflictAppException(AppErrorCodes.CheckoutCouponNotApplicable);
            if (eligibleSubtotal < appliedCoupon.MinimumOrder)
                throw new ConflictAppException(AppErrorCodes.CheckoutCouponMinimumNotMet);
            discount = appliedCoupon.DiscountType == DiscountTypes.Percentage ? RoundMoney(eligibleSubtotal * appliedCoupon.DiscountValue / 100m) : appliedCoupon.DiscountValue;
            discount = Math.Min(discount, eligibleSubtotal);
        }

        if (request.RewardPoints < 0)
            throw new ValidationAppException();
        if (request.RewardPoints > 0 && appliedCoupon is not null)
            throw new ValidationAppException(AppErrorCodes.LoyaltyCouponConflict);
        var rewardsEligible = appliedCoupon is null && currencyCodes[0].Equals(LoyaltyPolicy.Currency, StringComparison.OrdinalIgnoreCase);
        foreach (var shopId in checkoutLines.Select(line => line.ShopId).Distinct())
            rewardsEligible &= await loyalty.IsShopEnabledAsync(shopId, cancellationToken);
        var rewardsAvailable = rewardsEligible ? await loyalty.GetAvailableAsync(actorUserId, cancellationToken) : 0;
        var maximumRewardPoints = (int)Math.Min(rewardsAvailable, decimal.Floor(subtotal * LoyaltyPolicy.RedemptionPercent / 100m));
        if (request.RewardPoints > maximumRewardPoints)
            throw new ConflictAppException(rewardsEligible ? AppErrorCodes.LoyaltyBalanceChanged : AppErrorCodes.LoyaltyNotEligible);
        discount += request.RewardPoints;
        var taxShipments = checkoutLines.Select(line => new DTOs.Tax.TaxShipmentInput
        {
            ShopId = line.ShopId,
            BranchId = line.Selection.BranchId,
            DeliveryFee = line.DeliveryFee,
            Items = mapper.Map<IReadOnlyList<Entities.Shopping.CartItem>, IReadOnlyList<DTOs.Shopping.CartItem>>(line.Items)
        }).ToArray();
        var tax = await taxes.CalculateAsync(taxShipments, address, discount, appliedCoupon?.ShopId, cancellationToken);
        var grandTotal = RoundMoney(subtotal + deliveryFee - discount);
        if (request.PaymentMethod == PaymentMethods.Razorpay && grandTotal <= 0)
            throw new ValidationAppException();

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
                Tax = tax,
                Subtotal = subtotal,
                DeliveryFee = deliveryFee,
                DiscountAmount = discount,
                GrandTotal = grandTotal,
                CurrencyCode = currencyCodes[0].ToUpperInvariant()
            }
        };
    }

    private async Task<Entities.Orders.PaymentRecord?> ConfirmCashPaymentAndReadAsync(Guid orderId, string receiptReference, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            _ = Guard.Found(await orders.GetPaymentByOrderIdAsync(orderId, cancellationToken));

            var changed = await orders.ConfirmCashPaymentAsync(orderId, receiptReference, actorUserId, cancellationToken);
            if (!changed)
            {
                var payment = await orders.GetPaymentByOrderIdAsync(orderId, cancellationToken);

                Entities.Orders.PaymentRecord? confirmedPayment = payment?.Method == PaymentMethods.CashOnDelivery && payment.Status == PaymentStatuses.Paid ? payment : null;

                if (ownsTransaction)
                {
                    await UnitOfWork.Save(cancellationToken);
                }

                return confirmedPayment;
            }

            Entities.Orders.PaymentRecord? result = Guard.Found(await orders.GetPaymentByOrderIdAsync(orderId, cancellationToken));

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

    private async Task<Guid> CreateShopOrderHeaderAsync(Entities.Orders.ShopOrderCreateCommand shopOrder, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            var changed = await orders.CreateShopOrderAsync(shopOrder, actorUserId, cancellationToken);
            if (!changed)
            {
                throw new ConflictAppException();
            }

            Guid confirmedPayment = shopOrder.Id;

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return confirmedPayment;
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
