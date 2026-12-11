using AutoMapper;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using ResponseDTOs = FreshCart.Common.Responses;
using System.Security.Claims;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.IService.Operations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreshCart.Api.Controllers;
/// <summary>Reports restricted setup checks and coarse infrastructure health.</summary>
/// <param name="readiness">Readiness.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
public sealed class ReadinessController(IReadinessService readiness, IErrorLocalizer localizer, ILogger<ReadinessController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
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
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Operations.ReadinessReportResponse>), 200)]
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

            var serviceResult = await readiness.GetAsync(shopId, actor, User.IsInRole(AppRoles.PlatformAdmin), cancellationToken);
            var details = mapper.Map<Entities.Operations.ReadinessReport, DTOs.Operations.ReadinessReport>(serviceResult);
            var response = mapper.Map<DTOs.Operations.ReadinessReport, ResponseDTOs.Get.Operations.ReadinessReportResponse>(details);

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

    /// <summary>Reports that the API process is running.</summary>
    /// <response code="200">Readiness result returned.</response>
    /// <response code="500">Request is invalid, unavailable, unauthorized or could not be processed.</response>
    /// <returns>The operation result.</returns>
    [AllowAnonymous]
    [HttpGet(ApiRoutes.HealthLive)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Operations.HealthStatusResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public IActionResult Live()
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            return CreateSuccessResponse(mapper.Map<DTOs.Operations.HealthStatus, ResponseDTOs.Get.Operations.HealthStatusResponse>(mapper.Map<Entities.Operations.HealthStatus, DTOs.Operations.HealthStatus>(new Entities.Operations.HealthStatus { Ready = true })));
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
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Operations.HealthStatusResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 503)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Ready(CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            if (!await readiness.IsReadyAsync(cancellationToken))
                return CreateErrorResponse(new ServiceUnavailableAppException());

            return CreateSuccessResponse(mapper.Map<DTOs.Operations.HealthStatus, ResponseDTOs.Get.Operations.HealthStatusResponse>(mapper.Map<Entities.Operations.HealthStatus, DTOs.Operations.HealthStatus>(new Entities.Operations.HealthStatus { Ready = true })));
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
