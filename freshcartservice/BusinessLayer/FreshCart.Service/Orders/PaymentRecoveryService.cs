using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using FreshCart.Common.Validation;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;
using FreshCart.IService.Notifications;
using FreshCart.IService.Orders;
using Microsoft.Extensions.Logging;

namespace FreshCart.Service.Orders;
public sealed class PaymentRecoveryService(
    IOrderRepository orders,
    IPurchaseReliabilityRepository reliability,
    IUnitOfWork unitOfWork,
    IRazorpayGateway gateway,
    IOrderNotificationService notifications,
    ILogger<PaymentRecoveryService> logger,
    FreshCart.IService.Shopping.ILoyaltyService loyalty,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), IPaymentRecoveryService
{
    public async Task<Entities.Orders.OrderSummary> ResumeAsync(Guid orderId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var order = await orders.GetByIdAsync(orderId, actorUserId, cancellationToken) ?? throw new NotFoundAppException();

        var payment = await orders.GetPaymentByOrderIdAsync(orderId, cancellationToken) ?? throw new NotFoundAppException();
        if (payment.Method != PaymentMethods.Razorpay || order.OrderStatus == OrderStatuses.Cancelled)
            throw new ConflictAppException(AppErrorCodes.PaymentCannotResume);
        if (payment.Status != PaymentStatuses.Pending)
            return order;
        if (string.IsNullOrWhiteSpace(payment.GatewayOrderId))
            throw new ConflictAppException(AppErrorCodes.PaymentNotReady);
        var providerOrder = await gateway.GetOrderAsync(payment.GatewayOrderId, cancellationToken);
        ValidateOrder(providerOrder, order);
        var captured = await gateway.GetCapturedPaymentsAsync(payment.GatewayOrderId, cancellationToken);
        if (captured.Count > 0)
        {
            await ApplyAsync(captured.Single(), null, null, cancellationToken);

            return await orders.GetByIdAsync(orderId, actorUserId, cancellationToken) ?? throw new NotFoundAppException();
        }

        if (providerOrder.Status == "paid")
            throw new ConflictAppException(AppErrorCodes.PaymentNotReady);
        order = await orders.GetByIdAsync(orderId, actorUserId, cancellationToken) ?? throw new NotFoundAppException();

        payment = await orders.GetPaymentByOrderIdAsync(orderId, cancellationToken) ?? throw new NotFoundAppException();
        if (order.OrderStatus == OrderStatuses.Cancelled || order.OrderStatus > OrderStatuses.Confirmed)
            throw new ConflictAppException(AppErrorCodes.PaymentCannotResume);
        if (payment.Status == PaymentStatuses.Pending)
        {
            order.RazorpayOrderId = payment.GatewayOrderId;
            order.RazorpayKeyId = gateway.GetPublicKeyId();
        }

        return order;
    }

    public async Task<Entities.Orders.PaymentRecord> VerifyAsync(Guid orderId, DTOs.Orders.RazorpayVerificationInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var order = await orders.GetByIdAsync(orderId, actorUserId, cancellationToken) ?? throw new NotFoundAppException();

        var payment = await orders.GetPaymentByOrderIdAsync(orderId, cancellationToken) ?? throw new NotFoundAppException();
        if (!gateway.VerifyPaymentSignature(request.RazorpayOrderId, request.RazorpayPaymentId, request.RazorpaySignature))
            throw new ValidationAppException();
        if (payment.Method != PaymentMethods.Razorpay || payment.GatewayOrderId != request.RazorpayOrderId)
            throw new ConflictAppException(AppErrorCodes.RazorpayPaymentMismatch);
        var providerOrder = await gateway.GetOrderAsync(request.RazorpayOrderId, cancellationToken);
        ValidateOrder(providerOrder, order);
        var captured = (await gateway.GetCapturedPaymentsAsync(request.RazorpayOrderId, cancellationToken)).SingleOrDefault(item => item.Id == request.RazorpayPaymentId) ?? throw new ConflictAppException(AppErrorCodes.PaymentNotReady);

        return await ApplyAsync(captured, null, null, cancellationToken);
    }

    public async Task ProcessWebhookAsync(byte[] body, string signature, string eventId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (body.Length > CheckoutReliability.WebhookMaximumBytes || string.IsNullOrWhiteSpace(eventId) || eventId.Length > CheckoutReliability.MaximumEventIdLength)
            throw new ValidationAppException(AppErrorCodes.WebhookInvalid);
        if (!gateway.VerifyWebhookSignature(body, signature))
            throw new UnauthorizedAppException(AppErrorCodes.WebhookInvalid);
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

        await ApplyAsync(captured, eventId, Convert.ToHexString(SHA256.HashData(body)), cancellationToken);
    }

    public async Task ReconcilePendingAsync(CancellationToken cancellationToken = default)
    {
        if (!gateway.GetAvailability().RazorpayAvailable)
            return;
        foreach (var payment in await reliability.GetReconciliationCandidatesAsync(CheckoutReliability.ReconciliationBatchSize, cancellationToken))
        {
            try
            {
                if (string.IsNullOrWhiteSpace(payment.GatewayOrderId))
                    continue;
                var captured = await gateway.GetCapturedPaymentsAsync(payment.GatewayOrderId, cancellationToken);
                if (captured.Count == 1)
                    await ApplyAsync(captured[0], null, null, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.LogWarning(exception, "Payment reconciliation could not complete for order {OrderId}.", payment.OrderId);
            }
            finally
            {
                if (!cancellationToken.IsCancellationRequested)
                    await reliability.MarkReconciledAsync(payment.Id, cancellationToken);
            }
        }
    }

    private async Task<Entities.Orders.PaymentRecord> ApplyAsync(DTOs.Orders.GatewayPayment captured, string? eventId, string? bodyHash, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(captured.Id) || captured.Id.Length > 80 || string.IsNullOrWhiteSpace(captured.OrderId) || captured.OrderId.Length > 80 || captured.Status != CheckoutReliability.Captured)
            throw new ValidationAppException(AppErrorCodes.WebhookInvalid);
        var found = await reliability.GetPaymentByGatewayAsync(captured.OrderId, cancellationToken) ?? throw new PaymentUnavailableAppException(AppErrorCodes.PaymentNotReady);
        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            var order = await orders.GetByIdAsync(found.OrderId, null, cancellationToken) ?? throw new NotFoundAppException();

            var ownerId = await reliability.GetOrderOwnerAsync(order.Id, cancellationToken);
            if (eventId is not null)
            {
                var existing = await reliability.GetWebhookAsync(eventId, cancellationToken);
                if (existing is not null && existing.BodyHash != bodyHash)
                    throw new ConflictAppException(AppErrorCodes.WebhookInvalid);
                if (existing is not null)
                {
                    await UnitOfWork.Save(cancellationToken);

                    return await orders.GetPaymentByOrderIdAsync(order.Id, cancellationToken) ?? throw new NotFoundAppException();
                }
            }

            var payment = await reliability.GetPaymentByGatewayAsync(captured.OrderId, cancellationToken) ?? throw new NotFoundAppException();
            if (captured.Amount != decimal.ToInt64(payment.Amount * 100m) || !string.Equals(captured.Currency, order.CurrencyCode, StringComparison.OrdinalIgnoreCase))
                throw new ConflictAppException(AppErrorCodes.RazorpayPaymentMismatch);
            if (payment.Status is PaymentStatuses.Pending or PaymentStatuses.Cancelled)
            {
                payment = await ConfirmRazorpayPaymentAndReadAsync(order.Id, captured.Id, ownerId, cancellationToken) ?? throw new ConflictAppException(AppErrorCodes.PaymentConfirmationConflict);
                if (!await orders.SetOrderPaymentStatusAsync(order.Id, PaymentStatuses.Paid, ownerId, cancellationToken))
                    throw new ConflictAppException(AppErrorCodes.PaymentConfirmationConflict);
                await notifications.QueueAsync(order.Id, OrderNotificationMessages.PaymentTitle, OrderNotificationMessages.PaymentBody, [order.OrderNumber], ownerId, cancellationToken);
            }
            else if (payment.GatewayReference != captured.Id)
                throw new ConflictAppException(AppErrorCodes.RazorpayPaymentMismatch);
            await loyalty.ReconcileAsync(order.Id, cancellationToken);
            if (eventId is not null)
                await reliability.CreateWebhookAsync(UnitOfWork.GeneratePrimaryKey(), eventId, bodyHash!, order.Id, cancellationToken);
            await UnitOfWork.Save(cancellationToken);

            return payment;
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    private static void ValidateOrder(DTOs.Orders.GatewayOrderDetails provider, Entities.Orders.OrderSummary order)
    {
        if (provider.Receipt != order.OrderNumber || provider.Amount != decimal.ToInt64(order.GrandTotal * 100m) || !string.Equals(provider.Currency, order.CurrencyCode, StringComparison.OrdinalIgnoreCase))
            throw new ConflictAppException(AppErrorCodes.RazorpayPaymentMismatch);
    }

    private async Task<Entities.Orders.PaymentRecord?> ConfirmRazorpayPaymentAndReadAsync(Guid orderId, string paymentId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            _ = Guard.Found(await orders.GetPaymentByOrderIdAsync(orderId, cancellationToken));

            var changed = await orders.ConfirmRazorpayPaymentAsync(orderId, paymentId, actorUserId, cancellationToken);
            if (!changed)
            {
                if (ownsTransaction)
                {
                    await UnitOfWork.Save(cancellationToken);
                }

                return null;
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
}
