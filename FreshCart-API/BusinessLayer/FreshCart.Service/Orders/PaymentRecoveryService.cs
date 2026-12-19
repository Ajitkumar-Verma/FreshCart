using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Orders;
using FreshCart.IService.Notifications;
using FreshCart.IService.Orders;
using FreshCart.Service.Common;
using Microsoft.Extensions.Logging;

namespace FreshCart.Service.Orders;
public sealed class PaymentRecoveryService(
    ICoreServices coreServices,
    IOrderRepository orders,
    IPurchaseReliabilityRepository reliability,
    IRazorpayGateway gateway,
    IOrderNotificationService notifications,
    ILogger<PaymentRecoveryService> logger,
    FreshCart.IService.Shopping.ILoyaltyService loyalty
)
    : ServiceBase(coreServices), IPaymentRecoveryService
{
    public async Task<DTOs.Orders.OrderSummary> ResumeAsync(Guid orderId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        var order = Guard.Found(await orders.GetByIdAsync(unitOfWork, orderId, actorUserId));

        var payment = Guard.Found(await orders.GetPaymentByOrderIdAsync(unitOfWork, orderId));
        Guard.ThrowIf<ConflictAppException>(payment.Method != PaymentMethods.Razorpay || order.OrderStatus == OrderStatuses.Cancelled, AppErrorCodes.PaymentCannotResume);
        if (payment.Status != PaymentStatuses.Pending)
            return Mapper.Map<DTOs.Orders.OrderSummary>(order);
        Guard.ThrowIf<ConflictAppException>(string.IsNullOrWhiteSpace(payment.GatewayOrderId), AppErrorCodes.PaymentNotReady);
        var providerOrder = await gateway.GetOrderAsync(payment.GatewayOrderId!);
        ValidateOrder(providerOrder, order);
        var captured = await gateway.GetCapturedPaymentsAsync(payment.GatewayOrderId!);
        if (captured.Count > 0)
        {
            // The payment is applied in its own committed unit of work; this one only read, so it holds no locks.
            await ApplyAsync(captured.Single(), null, null);

            return Mapper.Map<DTOs.Orders.OrderSummary>(Guard.Found(await orders.GetByIdAsync(unitOfWork, orderId, actorUserId)));
        }

        Guard.ThrowIf<ConflictAppException>(providerOrder.Status == "paid", AppErrorCodes.PaymentNotReady);
        order = Guard.Found(await orders.GetByIdAsync(unitOfWork, orderId, actorUserId));

        payment = Guard.Found(await orders.GetPaymentByOrderIdAsync(unitOfWork, orderId));
        Guard.ThrowIf<ConflictAppException>(order.OrderStatus == OrderStatuses.Cancelled || order.OrderStatus > OrderStatuses.Confirmed, AppErrorCodes.PaymentCannotResume);
        if (payment.Status == PaymentStatuses.Pending)
        {
            order.RazorpayOrderId = payment.GatewayOrderId;
            order.RazorpayKeyId = gateway.GetPublicKeyId();
        }

        return Mapper.Map<DTOs.Orders.OrderSummary>(order);
    }

    public async Task<DTOs.Orders.PaymentRecord> VerifyAsync(Guid orderId, DTOs.Orders.RazorpayVerificationInput request, Guid actorUserId)
    {
        Entities.Orders.OrderSummary order;
        Entities.Orders.PaymentRecord payment;
        await using (var unitOfWork = await InitialiseUnitOfWork())
        {
            order = Guard.Found(await orders.GetByIdAsync(unitOfWork, orderId, actorUserId));

            payment = Guard.Found(await orders.GetPaymentByOrderIdAsync(unitOfWork, orderId));
        }

        Guard.ThrowIfNot<ValidationAppException>(gateway.VerifyPaymentSignature(request.RazorpayOrderId, request.RazorpayPaymentId, request.RazorpaySignature), AppErrorCodes.Validation);
        Guard.ThrowIf<ConflictAppException>(payment.Method != PaymentMethods.Razorpay || payment.GatewayOrderId != request.RazorpayOrderId, AppErrorCodes.RazorpayPaymentMismatch);
        var providerOrder = await gateway.GetOrderAsync(request.RazorpayOrderId);
        ValidateOrder(providerOrder, order);
        var captured = Guard.ThrowIfNull<ConflictAppException, DTOs.Orders.GatewayPayment>((await gateway.GetCapturedPaymentsAsync(request.RazorpayOrderId)).SingleOrDefault(item => item.Id == request.RazorpayPaymentId), AppErrorCodes.PaymentNotReady);

        return Mapper.Map<DTOs.Orders.PaymentRecord>(await ApplyAsync(captured, null, null));
    }

    public async Task ProcessWebhookAsync(byte[] body, string signature, string eventId)
    {
        Guard.ThrowIf<ValidationAppException>(body.Length > CheckoutReliability.WebhookMaximumBytes || string.IsNullOrWhiteSpace(eventId) || eventId.Length > CheckoutReliability.MaximumEventIdLength, AppErrorCodes.WebhookInvalid);
        Guard.ThrowIfNot<UnauthorizedAppException>(gateway.VerifyWebhookSignature(body, signature), AppErrorCodes.WebhookInvalid);
        DTOs.Orders.GatewayPayment captured;
        try
        {
            using var json = JsonDocument.Parse(body);
            var kind = json.RootElement.GetProperty("event").GetString();
            if (kind is not (CheckoutReliability.PaymentCapturedEvent or CheckoutReliability.OrderPaidEvent))
                return;
            var item = json.RootElement.GetProperty("payload").GetProperty("payment").GetProperty("entity");
            captured = new DTOs.Orders.GatewayPayment
            {
                Id = item.GetProperty("id").GetString()!,
                OrderId = item.GetProperty("order_id").GetString()!,
                Amount = item.GetProperty("amount").GetInt64(),
                Currency = item.GetProperty("currency").GetString()!,
                Status = item.GetProperty("status").GetString()!
            };
        }
        catch (Exception exception)when (exception is JsonException or KeyNotFoundException or InvalidOperationException or FormatException)
        {
            throw new ValidationAppException(AppErrorCodes.WebhookInvalid);
        }

        await ApplyAsync(captured, eventId, Convert.ToHexString(SHA256.HashData(body)));
    }

    public async Task ReconcilePendingAsync()
    {
        if (!gateway.GetAvailability().RazorpayAvailable)
            return;
        IReadOnlyList<Entities.Orders.PaymentRecord> candidates;
        await using (var unitOfWork = await InitialiseUnitOfWork())
        {
            candidates = await reliability.GetReconciliationCandidatesAsync(unitOfWork, CheckoutReliability.ReconciliationBatchSize);
        }

        foreach (var payment in candidates)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(payment.GatewayOrderId))
                    continue;
                var captured = await gateway.GetCapturedPaymentsAsync(payment.GatewayOrderId);
                if (captured.Count == 1)
                    await ApplyAsync(captured[0], null, null);
            }
            catch (Exception exception)
            {
                logger.LogWarning(exception, "Payment reconciliation could not complete for order {OrderId}.", payment.OrderId);
            }
            finally
            {
                await MarkReconciledAsync(payment.Id);
            }
        }
    }

    /// <summary>Marks a payment as checked by reconciliation in its own committed unit of work.</summary>
    /// <param name="paymentId">Payment identifier.</param>
    /// <returns>A task that completes when the payment is marked.</returns>
    private async Task MarkReconciledAsync(Guid paymentId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();
        try
        {
            await reliability.MarkReconciledAsync(unitOfWork, paymentId);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    /// <summary>Applies a captured gateway payment to the order in one serializable unit of work, recording the webhook event once.</summary>
    /// <param name="captured">The captured payment reported by the gateway.</param>
    /// <param name="eventId">The webhook event identifier, or null when the payment was found by polling.</param>
    /// <param name="bodyHash">The hash of the webhook body, or null when there is no event.</param>
    /// <returns>The confirmed payment record.</returns>
    private async Task<Entities.Orders.PaymentRecord> ApplyAsync(DTOs.Orders.GatewayPayment captured, string? eventId, string? bodyHash)
    {
        Guard.ThrowIf<ValidationAppException>(string.IsNullOrWhiteSpace(captured.Id) || captured.Id.Length > 80 || string.IsNullOrWhiteSpace(captured.OrderId) || captured.OrderId.Length > 80 || captured.Status != CheckoutReliability.Captured, AppErrorCodes.WebhookInvalid);
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            var found = await reliability.GetPaymentByGatewayAsync(unitOfWork, captured.OrderId) ?? throw new PaymentUnavailableAppException(AppErrorCodes.PaymentNotReady);
            var order = Guard.Found(await orders.GetByIdAsync(unitOfWork, found.OrderId, null));

            var ownerId = await reliability.GetOrderOwnerAsync(unitOfWork, order.Id);
            if (eventId is not null)
            {
                var existing = await reliability.GetWebhookAsync(unitOfWork, eventId);
                Guard.ThrowIf<ConflictAppException>(existing is not null && existing.BodyHash != bodyHash, AppErrorCodes.WebhookInvalid);
                if (existing is not null)
                {
                    return Guard.Found(await orders.GetPaymentByOrderIdAsync(unitOfWork, order.Id));
                }
            }

            var payment = Guard.Found(await reliability.GetPaymentByGatewayAsync(unitOfWork, captured.OrderId));
            Guard.ThrowIf<ConflictAppException>(captured.Amount != decimal.ToInt64(payment.Amount * 100m) || !string.Equals(captured.Currency, order.CurrencyCode, StringComparison.OrdinalIgnoreCase), AppErrorCodes.RazorpayPaymentMismatch);
            if (payment.Status is PaymentStatuses.Pending or PaymentStatuses.Cancelled)
            {
                payment = Guard.ThrowIfNull<ConflictAppException, Entities.Orders.PaymentRecord>(await ConfirmRazorpayPaymentAndReadAsync(unitOfWork, order.Id, captured.Id, ownerId), AppErrorCodes.PaymentConfirmationConflict);
                Guard.ThrowIfNot<ConflictAppException>(await orders.SetOrderPaymentStatusAsync(unitOfWork, order.Id, PaymentStatuses.Paid, ownerId), AppErrorCodes.PaymentConfirmationConflict);
                await notifications.QueueAsync(unitOfWork, order.Id, OrderNotificationMessages.PaymentTitle, OrderNotificationMessages.PaymentBody, [order.OrderNumber], ownerId);
            }
            else
            {
                Guard.ThrowIf<ConflictAppException>(payment.GatewayReference != captured.Id, AppErrorCodes.RazorpayPaymentMismatch);
            }

            await loyalty.ReconcileAsync(unitOfWork, order.Id);
            if (eventId is not null)
                await reliability.CreateWebhookAsync(unitOfWork, unitOfWork.GeneratePrimaryKey(), eventId, bodyHash!, order.Id);
            await unitOfWork.Save();

            return payment;
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    /// <summary>Requires that the gateway order matches the receipt, amount and currency of the order.</summary>
    /// <param name="provider">The order reported by the gateway.</param>
    /// <param name="order">The order saved in the database.</param>
    /// <returns>Nothing; throws a conflict when they differ.</returns>
    private static void ValidateOrder(DTOs.Orders.GatewayOrderDetails provider, Entities.Orders.OrderSummary order)
    {
        Guard.ThrowIf<ConflictAppException>(provider.Receipt != order.OrderNumber || provider.Amount != decimal.ToInt64(order.GrandTotal * 100m) || !string.Equals(provider.Currency, order.CurrencyCode, StringComparison.OrdinalIgnoreCase), AppErrorCodes.RazorpayPaymentMismatch);
    }

    /// <summary>Confirms a Razorpay payment and reads it back.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="orderId">Order identifier.</param>
    /// <param name="paymentId">The gateway payment identifier.</param>
    /// <param name="actorUserId">Identifier of the account performing the action.</param>
    /// <returns>The confirmed payment, or null when the confirmation lost a race.</returns>
    private async Task<Entities.Orders.PaymentRecord?> ConfirmRazorpayPaymentAndReadAsync(IUnitOfWork unitOfWork, Guid orderId, string paymentId, Guid actorUserId)
    {
        _ = Guard.Found(await orders.GetPaymentByOrderIdAsync(unitOfWork, orderId));

        var changed = await orders.ConfirmRazorpayPaymentAsync(unitOfWork, orderId, paymentId, actorUserId);
        if (!changed)
            return null;

        return Guard.Found(await orders.GetPaymentByOrderIdAsync(unitOfWork, orderId));
    }
}
