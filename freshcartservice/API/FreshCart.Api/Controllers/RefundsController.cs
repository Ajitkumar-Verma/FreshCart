using AutoMapper;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using ResponseDTOs = FreshCart.Common.Responses;
using PostDTOs = FreshCart.Common.Requests.Post;
using PutDTOs = FreshCart.Common.Requests.Put;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.IService.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.Api.Controllers;
/// <summary>Allows customers to request refunds and platform staff to record external settlement.</summary>
/// <param name="refunds">Refunds.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Route(ApiRoutes.Refunds)]
[Authorize]
public sealed class RefundsController(IRefundService refunds, IErrorLocalizer localizer, ILogger<RefundsController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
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
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Orders.RefundRecordResponse>>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> GetMine([FromRoute] Guid orderId, CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await refunds.GetMineAsync(orderId, GetActorId(), cancellationToken);
            var details = mapper.Map<IReadOnlyList<Entities.Orders.RefundRecord>, IReadOnlyList<DTOs.Orders.RefundRecord>>(serviceResult);
            var response = mapper.Map<IReadOnlyList<DTOs.Orders.RefundRecord>, IReadOnlyList<ResponseDTOs.Get.Orders.RefundRecordResponse>>(details);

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
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Orders.RefundRecordResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateRequest([FromRoute] Guid orderId, [FromBody] PostDTOs.Orders.CreateRefundRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Orders.CreateRefundRequest, DTOs.Orders.RefundInput>(request);

            var created = await refunds.RequestAsync(orderId, requestDto, GetActorId(), cancellationToken);

            return StatusCode(StatusCodes.Status201Created, CreateSuccessEnvelope(mapper.Map<DTOs.Orders.RefundRecord, ResponseDTOs.Get.Orders.RefundRecordResponse>(mapper.Map<Entities.Orders.RefundRecord, DTOs.Orders.RefundRecord>(created)), StatusCodes.Status201Created));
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
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Orders.RefundRecordResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetPending(CancellationToken cancellationToken)
    {
        try
        {
            var serviceResult = await refunds.GetPendingAsync(cancellationToken);
            var details = mapper.Map<IReadOnlyList<Entities.Orders.RefundRecord>, IReadOnlyList<DTOs.Orders.RefundRecord>>(serviceResult);
            var response = mapper.Map<IReadOnlyList<DTOs.Orders.RefundRecord>, IReadOnlyList<ResponseDTOs.Get.Orders.RefundRecordResponse>>(details);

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
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Orders.RefundRecordResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Settle([FromRoute] Guid refundId, [FromBody] PutDTOs.Orders.SettleRefundRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Orders.SettleRefundRequest, DTOs.Orders.RefundSettlementInput>(request);

            var serviceResult = await refunds.SettleAsync(refundId, requestDto, GetActorId(), cancellationToken);
            var details = mapper.Map<Entities.Orders.RefundRecord, DTOs.Orders.RefundRecord>(serviceResult);
            var response = mapper.Map<DTOs.Orders.RefundRecord, ResponseDTOs.Get.Orders.RefundRecordResponse>(details);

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

    private Guid GetActorId()
    {
        var subject = User.FindFirstValue(TokenClaimNames.Subject);

        return Guid.TryParse(subject, out var actorId) ? actorId : throw new UnauthorizedAppException();
    }
}
