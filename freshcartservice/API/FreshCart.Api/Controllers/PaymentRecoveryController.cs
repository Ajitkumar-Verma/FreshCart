using AutoMapper;
using PostDTOs = FreshCart.Common.Requests.Post;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using ResponseDTOs = FreshCart.Common.Responses;
using System.Security.Claims;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.IService.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreshCart.Api.Controllers;
/// <summary>Recovers owned pending payments and accepts authenticated provider events.</summary>
/// <param name="payments">Payments.</param>
/// <param name="orders">Orders.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
public sealed class PaymentRecoveryController(IPaymentRecoveryService payments, IOrderService orders, IErrorLocalizer localizer, ILogger<PaymentRecoveryController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Reconciles an owned order and returns its existing gateway checkout when payment is still pending.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Existing order and current payment or checkout details.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="404">Owned order not found.</response>
    /// <response code="409">Payment cannot be resumed or is not ready.</response>
    /// <response code="503">The provider is unavailable.</response>
    /// <response code="500">Recovery could not complete.</response>
    /// <returns>The operation result.</returns>
    [Authorize]
    [HttpPost(ApiRoutes.Orders + "/" + ApiRoutes.OrderPaymentResume)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Orders.OrderSummaryResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 503)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Resume([FromRoute] PostDTOs.Orders.PaymentRecoveryResumeRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var routeInput = mapper.Map<PostDTOs.Orders.PaymentRecoveryResumeRequest, DTOs.Orders.PaymentRecoveryResumeInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await payments.ResumeAsync(routeInput.OrderId, GetActorId(), cancellationToken);
            var details = mapper.Map<Entities.Orders.OrderSummary, DTOs.Orders.OrderSummary>(serviceResult);
            var response = mapper.Map<DTOs.Orders.OrderSummary, ResponseDTOs.Get.Orders.OrderSummaryResponse>(details);

            return CreateSuccessResponse(response);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (AppException exception)
        {
            return CreateErrorResponse(exception);
        }
        catch (Exception exception)
        {
            return CreateInternalErrorResponse(exception);
        }
    }

    /// <summary>Reads a checkout result after reconnecting without resubmitting the purchase.</summary>
    /// <param name="requestId">Client-generated checkout request identity.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Owned checkout status and completed order when available.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="404">Owned request not found.</response>
    /// <response code="500">Status could not be retrieved.</response>
    /// <returns>The operation result.</returns>
    [Authorize]
    [HttpGet(ApiRoutes.Orders + "/" + ApiRoutes.CheckoutRequestStatus)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Orders.CheckoutRequestStatusResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> GetRequestStatus([FromRoute] Guid requestId, CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await orders.GetCheckoutStatusAsync(requestId, GetActorId(), cancellationToken);
            var details = mapper.Map<Entities.Orders.CheckoutRequestStatus, DTOs.Orders.CheckoutRequestStatus>(serviceResult);
            var response = mapper.Map<DTOs.Orders.CheckoutRequestStatus, ResponseDTOs.Get.Orders.CheckoutRequestStatusResponse>(details);

            return CreateSuccessResponse(response);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (AppException exception)
        {
            return CreateErrorResponse(exception);
        }
        catch (Exception exception)
        {
            return CreateInternalErrorResponse(exception);
        }
    }

    /// <summary>Verifies raw Razorpay events and idempotently records captured payments.</summary>
    /// <param name="signature">HMAC-SHA256 of the exact request bytes using the webhook secret.</param>
    /// <param name="eventId">Provider event identity for duplicate handling.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Supported event processed, duplicate acknowledged, or unrelated event ignored.</response>
    /// <response code="400">Payload or event identity is invalid.</response>
    /// <response code="401">Webhook signature is invalid.</response>
    /// <response code="409">Event conflicts with the recorded order/payment.</response>
    /// <response code="413">Payload exceeds the configured bound.</response>
    /// <response code="503">A local payment is not ready; provider should retry.</response>
    /// <response code="500">Processing failed; provider should retry.</response>
    /// <returns>The operation result.</returns>
    [AllowAnonymous]
    [HttpPost(ApiRoutes.Payments + "/" + ApiRoutes.RazorpayWebhook)]
    [RequestSizeLimit(CheckoutReliability.WebhookMaximumBytes)]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 413)]
    [ProducesResponseType(typeof(ApiResponse<object>), 503)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Webhook([FromHeader(Name = CheckoutReliability.WebhookSignatureHeader)] string signature, [FromHeader(Name = CheckoutReliability.WebhookEventHeader)] string eventId, CancellationToken cancellationToken)
    {
        try
        {
            using var bytes = new MemoryStream();
            var buffer = new byte[8192];
            int count;
            while ((count = await Request.Body.ReadAsync(buffer, cancellationToken)) > 0)
            {
                if (bytes.Length + count > CheckoutReliability.WebhookMaximumBytes)
                    throw new ValidationAppException(AppErrorCodes.WebhookInvalid);
                await bytes.WriteAsync(buffer.AsMemory(0, count), cancellationToken);
            }

            await payments.ProcessWebhookAsync(bytes.ToArray(), signature, eventId, cancellationToken);

            return CreateSuccessResponse(new DTOs.Orders.WebhookAcknowledgement());
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (AppException exception)
        {
            return CreateErrorResponse(exception);
        }
        catch (Exception exception)
        {
            return CreateInternalErrorResponse(exception);
        }
    }

    private Guid GetActorId()
    {
        return Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var id) ? id : throw new UnauthorizedAppException();
    }
}
