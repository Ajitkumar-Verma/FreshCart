using System.Security.Claims;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.Common.Shopping;
using FreshCart.IService.Shopping;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreshCart.Api.Controllers;

/// <summary>Manages customer-owned opt-in stock and price notifications.</summary>
[ApiController, Authorize]
[Route(ApiRoutes.ProductAlerts)]
[ProducesResponseType(typeof(ApiResponse<object>), 400)]
[ProducesResponseType(typeof(ApiResponse<object>), 401)]
[ProducesResponseType(typeof(ApiResponse<object>), 404)]
[ProducesResponseType(typeof(ApiResponse<object>), 409)]
[ProducesResponseType(typeof(ApiResponse<object>), 500)]
public sealed class ProductAlertsController(IProductAlertService alerts, IErrorLocalizer localizer, ILogger<ProductAlertsController> logger) : ApiControllerBase(localizer, logger)
{
    /// <summary>Lists the customer's subscriptions and current public product state.</summary>
    /// <param name="cancellationToken">Request cancellation.</param>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ProductAlert>>), 200)]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        try { Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore; return CreateSuccessResponse(await alerts.GetMineAsync(Actor(), cancellationToken)); }
        catch (OperationCanceledException) { throw; }
        catch (AppException exception) { return CreateErrorResponse(exception); }
        catch (Exception exception) { return CreateInternalErrorResponse(exception); }
    }

    /// <summary>Sets opt-in preferences for an active public pack or disables both alert types.</summary>
    /// <param name="variantId">Public product pack.</param>
    /// <param name="request">Stock and price preferences.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    [HttpPut(ApiRoutes.ProductAlertVariant)]
    [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
    public async Task<IActionResult> Set([FromRoute] Guid variantId, [FromBody] ProductAlertRequest request, CancellationToken cancellationToken)
    {
        try { await alerts.SetAsync(Actor(), variantId, request, cancellationToken); return CreateSuccessResponse(true); }
        catch (OperationCanceledException) { throw; }
        catch (AppException exception) { return CreateErrorResponse(exception); }
        catch (Exception exception) { return CreateInternalErrorResponse(exception); }
    }

    /// <summary>Removes one owned subscription even if its product is no longer listed.</summary>
    /// <param name="variantId">Subscribed pack.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    [HttpDelete(ApiRoutes.ProductAlertVariant)]
    [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
    public async Task<IActionResult> Delete([FromRoute] Guid variantId, CancellationToken cancellationToken)
    {
        try { await alerts.DeleteAsync(Actor(), variantId, cancellationToken); return CreateSuccessResponse(true); }
        catch (OperationCanceledException) { throw; }
        catch (AppException exception) { return CreateErrorResponse(exception); }
        catch (Exception exception) { return CreateInternalErrorResponse(exception); }
    }

    /// <summary>Deletes all of the customer's alert preferences.</summary>
    /// <param name="cancellationToken">Request cancellation.</param>
    [HttpDelete]
    [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
    public async Task<IActionResult> DeleteAll(CancellationToken cancellationToken)
    {
        try { await alerts.DeleteAllAsync(Actor(), cancellationToken); return CreateSuccessResponse(true); }
        catch (OperationCanceledException) { throw; }
        catch (AppException exception) { return CreateErrorResponse(exception); }
        catch (Exception exception) { return CreateInternalErrorResponse(exception); }
    }
    private Guid Actor() => Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var id) ? id : throw new UnauthorizedAppException();
}
