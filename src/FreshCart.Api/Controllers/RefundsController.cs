using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.Common.Orders;
using FreshCart.IService.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.Api.Controllers;
/// <summary>Allows customers to request refunds and platform staff to record external settlement.</summary>
/// <param name="refunds">Refunds.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
[ApiController]
[Route(ApiRoutes.Refunds)]
[Authorize]
public sealed class RefundsController(IRefundService refunds, IErrorLocalizer localizer, ILogger<RefundsController> logger) : ApiControllerBase(localizer, logger)
{
    /// <summary>Lists the requesting customer's refund history for one owned order.</summary>
    /// <param name="orderId">Owned customer order.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Refund history returned.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">Owned order not found.</response>
    /// <response code="500">History could not be retrieved.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.OrderRefunds)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<RefundRecord>>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> GetMine([FromRoute] Guid orderId, CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            return CreateSuccessResponse(await refunds.GetMineAsync(orderId, GetActorId(), cancellationToken));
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

    /// <summary>Requests a refund against a payment owned by the authenticated customer.</summary>
    /// <param name="orderId">Order GUID.</param>
    /// <param name="request">Requested amount and reason.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="201">Pending refund request created.</response>
    /// <response code="400">Amount or reason is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The order or payment was not found.</response>
    /// <response code="409">Payment is not refundable or the amount exceeds the remaining balance.</response>
    /// <response code="500">Refund request could not be created.</response>
    /// <returns>The operation result.</returns>
    [HttpPost(ApiRoutes.OrderRefunds)]
    [ProducesResponseType(typeof(ApiResponse<RefundRecord>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateRequest([FromRoute] Guid orderId, [FromBody] RefundRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var created = await refunds.RequestAsync(orderId, request, GetActorId(), cancellationToken);

            return StatusCode(StatusCodes.Status201Created, CreateSuccessEnvelope(created, StatusCodes.Status201Created));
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

    /// <summary>Lists refund requests awaiting settlement.</summary>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Returns pending refund requests.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Platform administrator role is required.</response>
    /// <response code="500">Pending refunds could not be retrieved.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.RefundsPending, Name = nameof(GetPending))]
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<RefundRecord>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetPending(CancellationToken cancellationToken)
    {
        try
        {
            return CreateSuccessResponse(await refunds.GetPendingAsync(cancellationToken));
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

    /// <summary>Records the result of processing a refund externally.</summary>
    /// <param name="refundId">Refund request GUID.</param>
    /// <param name="request">Completed or rejected result and optional external reference.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Settlement result recorded.</response>
    /// <response code="400">Settlement data is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Platform administrator role is required.</response>
    /// <response code="404">Refund request was not found.</response>
    /// <response code="409">Refund is no longer pending.</response>
    /// <response code="500">Settlement result could not be recorded.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.RefundSettlement)]
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    [ProducesResponseType(typeof(ApiResponse<RefundRecord>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Settle([FromRoute] Guid refundId, [FromBody] RefundSettlementRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return CreateSuccessResponse(await refunds.SettleAsync(refundId, request, GetActorId(), cancellationToken));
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
        var subject = User.FindFirstValue(TokenClaimNames.Subject);

        return Guid.TryParse(subject, out var actorId) ? actorId : throw new UnauthorizedAppException();
    }
}
