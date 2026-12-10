using Responses = FreshCart.Common.Responses;
using DTOs = FreshCart.Common.Dto;
using RequestModels = FreshCart.Common.Requests;
using FreshCart.Common.Auth;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.IService.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.Api.Controllers;
/// <summary>Provides self-service profile operations for the authenticated account.</summary>
/// <param name="users">Users.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Authorize]
[Route(ApiRoutes.Account)]
public sealed class AccountController(IUserManagementService users, IErrorLocalizer localizer, ILogger<AccountController> logger, MapsterMapper.IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Returns the authenticated user's own profile.</summary>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Returns the current profile and roles.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The current account is unavailable.</response>
    /// <response code="500">The profile could not be retrieved.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.AccountProfile)]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Auth.ManagedUserResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetProfile(CancellationToken cancellationToken)
    {
        try
        {
            return CreateSuccessResponse(await users.GetByIdAsync(GetActorId(), cancellationToken));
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

    /// <summary>Updates the authenticated user's email, display name, and phone number.</summary>
    /// <param name="request">Updated profile fields.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Profile updated.</response>
    /// <response code="400">Profile fields are invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The current account is unavailable.</response>
    /// <response code="409">Email address is already in use.</response>
    /// <response code="500">The profile could not be updated.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.AccountProfile)]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Auth.ManagedUserResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateProfile([FromBody] RequestModels.Put.Auth.UpdateProfileUserProfileRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<RequestModels.Put.Auth.UpdateProfileUserProfileRequest, DTOs.Auth.UserProfileInput>(request);

            var actorUserId = GetActorId();
            var update = new DTOs.Auth.UpdateManagedUserInput
            {
                Email = requestDto.Email,
                DisplayName = requestDto.DisplayName,
                PhoneNumber = requestDto.PhoneNumber
            };

            return CreateSuccessResponse(await users.UpdateAsync(actorUserId, update, actorUserId, cancellationToken));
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
