using AutoMapper;
using ResponseDTOs = FreshCart.Common.Responses;
using DTOs = FreshCart.Common.Dto;
using PostDTOs = FreshCart.Common.Requests.Post;
using FreshCart.Common.Auth;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.IService.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreshCart.Api.Controllers;
/// <summary>Creates platform administrator accounts.</summary>
/// <param name="authService">Auth Service.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Route(ApiRoutes.SuperUsers)]
public sealed class SuperUsersController(IAuthService authService, IErrorLocalizer localizer, ILogger<SuperUsersController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Creates another platform administrator account.</summary>
    /// <param name="request">The email, password, and display name for the new administrator.</param>
    /// <param name="cancellationToken">Cancels the create request.</param>
    /// <response code="200">The administrator was created and a token was issued.</response>
    /// <response code="400">The request fields failed validation.</response>
    /// <response code="401">The caller is not authenticated.</response>
    /// <response code="403">The authenticated caller lacks the platform administrator role.</response>
    /// <response code="409">The email address is already in use.</response>
    /// <response code="500">The server could not complete the request.</response>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Auth.AuthResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] PostDTOs.Auth.CreateSuperUserRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Auth.CreateSuperUserRequest, DTOs.Auth.CreateSuperUserInput>(request);

            var authentication = await authService.CreatePlatformAdminAsync(requestDto, cancellationToken);

            return CreateSuccessResponse(mapper.Map<DTOs.Auth.Authentication, ResponseDTOs.Get.Auth.AuthResponse>(authentication));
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

    /// <summary>Creates the initial platform administrator during deployment bootstrap.</summary>
    /// <param name="request">The email, password, and display name for the initial administrator.</param>
    /// <param name="bootstrapKey">The deployment bootstrap secret supplied in the configured request header.</param>
    /// <param name="cancellationToken">Cancels the bootstrap request.</param>
    /// <response code="200">The initial administrator was created and a token was issued.</response>
    /// <response code="400">The request fields failed validation.</response>
    /// <response code="403">The bootstrap key is missing, invalid, or not configured.</response>
    /// <response code="409">Bootstrap has already been completed, or the email is in use.</response>
    /// <response code="500">The server could not complete bootstrap.</response>
    /// <returns>The operation result.</returns>
    [AllowAnonymous]
    [HttpPost(ApiRoutes.BootstrapSuperUser)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Auth.AuthResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Bootstrap([FromBody] PostDTOs.Auth.BootstrapSuperUserRequest request, [FromHeader(Name = HttpHeaderNames.BootstrapKey)] string? bootstrapKey, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Auth.BootstrapSuperUserRequest, DTOs.Auth.CreateSuperUserInput>(request);

            var authentication = await authService.BootstrapPlatformAdminAsync(requestDto, bootstrapKey, cancellationToken);

            return CreateSuccessResponse(mapper.Map<DTOs.Auth.Authentication, ResponseDTOs.Get.Auth.AuthResponse>(authentication));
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
