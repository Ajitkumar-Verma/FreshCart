using System.Security.Claims;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.Common.Operations;
using FreshCart.IService.Operations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreshCart.Api.Controllers;
/// <summary>Reports restricted setup checks and coarse infrastructure health.</summary>
/// <param name="readiness">Readiness.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
[ApiController]
public sealed class ReadinessController(IReadinessService readiness, IErrorLocalizer localizer, ILogger<ReadinessController> logger) : ApiControllerBase(localizer, logger)
{
    /// <summary>Reads setup checks for an administrator or the selected shop manager.</summary>
    /// <param name="shopId">Optional authorized shop; omission is restricted to platform administrators.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Readiness result returned.</response>
    /// <response code="400">Request is invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="401">Request is invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="403">Request is invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="500">Request is invalid, unavailable, unauthorized or could not be processed.</response>
    /// <returns>The operation result.</returns>
    [Authorize]
    [HttpGet(ApiRoutes.Readiness)]
    [ProducesResponseType(typeof(ApiResponse<ReadinessReport>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Get([FromQuery] Guid? shopId, CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            if (shopId == Guid.Empty)
                throw new ValidationAppException();
            var actor = Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var id) ? id : throw new UnauthorizedAppException();

            return CreateSuccessResponse(await readiness.GetAsync(shopId, actor, User.IsInRole(AppRoles.PlatformAdmin), cancellationToken));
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

    /// <summary>Reports that the API process is running.</summary>
    /// <response code="200">Readiness result returned.</response>
    /// <response code="500">Request is invalid, unavailable, unauthorized or could not be processed.</response>
    /// <returns>The operation result.</returns>
    [AllowAnonymous]
    [HttpGet(ApiRoutes.HealthLive)]
    [ProducesResponseType(typeof(ApiResponse<HealthStatus>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public IActionResult Live()
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            return CreateSuccessResponse(new HealthStatus { Ready = true });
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

    /// <summary>Reports coarse database and schema readiness without exposing configuration.</summary>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Readiness result returned.</response>
    /// <response code="503">Request is invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="500">Request is invalid, unavailable, unauthorized or could not be processed.</response>
    /// <returns>The operation result.</returns>
    [AllowAnonymous]
    [HttpGet(ApiRoutes.HealthReady)]
    [ProducesResponseType(typeof(ApiResponse<HealthStatus>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 503)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Ready(CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            if (!await readiness.IsReadyAsync(cancellationToken))
                return CreateErrorResponse(new ServiceUnavailableAppException());

            return CreateSuccessResponse(new HealthStatus { Ready = true });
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
