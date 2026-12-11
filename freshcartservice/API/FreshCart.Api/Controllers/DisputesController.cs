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
[ApiController]
[Route(ApiRoutes.Disputes)]
[Authorize]
public sealed class DisputesController(IDisputeService disputes, IErrorLocalizer localizer, ILogger<DisputesController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Opens a dispute for a delivered order owned by the current customer.</summary>
    /// <param name="orderId">GUID of the delivered order.</param>
    /// <param name="request">Reason for the dispute.</param>
    /// <param name="cancellationToken">Cancels dispute creation.</param>
    /// <response code="201">The dispute was opened.</response>
    /// <response code="400">The dispute reason is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller does not own the order.</response>
    /// <response code="409">The order is not delivered or already has a dispute.</response>
    /// <response code="500">The dispute could not be created.</response>
    /// <returns>The operation result.</returns>
    [HttpPost("~/" + ApiRoutes.OrderDisputes)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Orders.OrderDisputeResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromRoute] Guid orderId, [FromBody] PostDTOs.Orders.CreateDisputeRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Orders.CreateDisputeRequest, DTOs.Orders.DisputeInput>(request);

            var result = await disputes.CreateAsync(orderId, requestDto, GetActorId(), cancellationToken);

            return CreateSuccessResponse(mapper.Map<DTOs.Orders.OrderDispute, ResponseDTOs.Get.Orders.OrderDisputeResponse>(mapper.Map<Entities.Orders.OrderDispute, DTOs.Orders.OrderDispute>(result)), StatusCodes.Status201Created);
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

    /// <summary>Lists pending and in-review disputes for platform administrators.</summary>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <response code="200">Returns open disputes.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Platform administrator access is required.</response>
    /// <response code="500">Disputes could not be retrieved.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.DisputesPending)]
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Orders.OrderDisputeResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetPending(CancellationToken cancellationToken)
    {
        try
        {
            var serviceResult = await disputes.GetPendingAsync(cancellationToken);
            var details = mapper.Map<IReadOnlyList<Entities.Orders.OrderDispute>, IReadOnlyList<DTOs.Orders.OrderDispute>>(serviceResult);
            var response = mapper.Map<IReadOnlyList<DTOs.Orders.OrderDispute>, IReadOnlyList<ResponseDTOs.Get.Orders.OrderDisputeResponse>>(details);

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

    /// <summary>Moves a dispute to review or records a final resolution.</summary>
    /// <param name="disputeId">GUID of the dispute.</param>
    /// <param name="request">New status and optional resolution text.</param>
    /// <param name="cancellationToken">Cancels dispute resolution.</param>
    /// <response code="200">The dispute status was updated.</response>
    /// <response code="400">Status or resolution text is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Platform administrator access is required.</response>
    /// <response code="404">The dispute is missing or already closed.</response>
    /// <response code="500">The dispute could not be updated.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.DisputeResolve)]
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Orders.OrderDisputeResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Resolve([FromRoute] Guid disputeId, [FromBody] PutDTOs.Orders.ResolveDisputeRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Orders.ResolveDisputeRequest, DTOs.Orders.DisputeResolutionInput>(request);

            var serviceResult = await disputes.ResolveAsync(disputeId, requestDto, GetActorId(), cancellationToken);
            var details = mapper.Map<Entities.Orders.OrderDispute, DTOs.Orders.OrderDispute>(serviceResult);
            var response = mapper.Map<DTOs.Orders.OrderDispute, ResponseDTOs.Get.Orders.OrderDisputeResponse>(details);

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
