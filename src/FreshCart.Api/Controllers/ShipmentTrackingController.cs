using System.Security.Claims;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.Common.Orders;
using FreshCart.IService.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreshCart.Api.Controllers;
/// <summary>Manages manual shipment tracking within authorized shops.</summary>
/// <param name="tracking">Tracking.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
[ApiController]
[Authorize]
[Route(ApiRoutes.ShipmentTracking)]
public sealed class ShipmentTrackingController(IShipmentTrackingService tracking, IErrorLocalizer localizer, ILogger<ShipmentTrackingController> logger) : ApiControllerBase(localizer, logger)
{
    /// <summary>Reads tracking metadata for an authorized shop shipment.</summary>
    /// <param name="shopId">Managed shop.</param>
    /// <param name="shopOrderId">Shipment within that shop.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Shipment tracking returned.</response>
    /// <response code="400">Request cannot be processed or is not permitted.</response>
    /// <response code="401">Request cannot be processed or is not permitted.</response>
    /// <response code="403">Request cannot be processed or is not permitted.</response>
    /// <response code="404">Request cannot be processed or is not permitted.</response>
    /// <response code="409">Request cannot be processed or is not permitted.</response>
    /// <response code="500">Request cannot be processed or is not permitted.</response>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<ShipmentTracking>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Get([FromRoute] Guid shopId, [FromRoute] Guid shopOrderId, CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            var actor = Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var id) ? id : throw new UnauthorizedAppException();

            return CreateSuccessResponse(await tracking.GetAsync(shopId, shopOrderId, actor, cancellationToken));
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

    /// <summary>Updates tracking metadata for an authorized shop shipment.</summary>
    /// <param name="shopId">Managed shop.</param>
    /// <param name="shopOrderId">Shipment within that shop.</param>
    /// <param name="request">Carrier, safe tracking URL, exception and delivery confirmation.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Shipment tracking returned.</response>
    /// <response code="400">Request cannot be processed or is not permitted.</response>
    /// <response code="401">Request cannot be processed or is not permitted.</response>
    /// <response code="403">Request cannot be processed or is not permitted.</response>
    /// <response code="404">Request cannot be processed or is not permitted.</response>
    /// <response code="409">Request cannot be processed or is not permitted.</response>
    /// <response code="500">Request cannot be processed or is not permitted.</response>
    /// <returns>The operation result.</returns>
    [HttpPut]
    [ProducesResponseType(typeof(ApiResponse<ShipmentTracking>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Set([FromRoute] Guid shopId, [FromRoute] Guid shopOrderId, [FromBody] ShipmentTrackingRequest request, CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            var actor = Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var id) ? id : throw new UnauthorizedAppException();

            return CreateSuccessResponse(await tracking.SetAsync(shopId, shopOrderId, request, actor, cancellationToken));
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
}
