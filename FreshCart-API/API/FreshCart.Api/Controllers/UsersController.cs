using AutoMapper;
using DeleteDTOs = FreshCart.Common.Requests.Delete;
using ResponseDTOs = FreshCart.Common.Responses;
using DTOs = FreshCart.Common.Dto;
using GetDTOs = FreshCart.Common.Requests.Get;
using PostDTOs = FreshCart.Common.Requests.Post;
using PutDTOs = FreshCart.Common.Requests.Put;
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
/// <summary>Manages user accounts for platform administrators.</summary>
/// <param name="users">Users.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Authorize(Roles = AppRoles.PlatformAdmin)]
[Route(ApiRoutes.Users)]
public sealed class UsersController(IUserManagementService users, IErrorLocalizer localizer, ILogger<UsersController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Lists active user accounts and their roles.</summary>
    /// <response code="200">Returns the active user accounts.</response>
    /// <response code="401">The caller is not authenticated.</response>
    /// <response code="403">The caller is not a platform administrator.</response>
    /// <response code="500">The server could not retrieve users.</response>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Auth.ManagedUserResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var usersResult = await users.GetAllAsync();

            return CreateSuccessResponse(mapper.Map<IReadOnlyList<DTOs.Auth.ManagedUser>, IReadOnlyList<ResponseDTOs.Get.Auth.ManagedUserResponse>>(usersResult));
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

    /// <summary>Pages active user accounts and their roles with server-side search and sorting.</summary>
    /// <param name="request">page (from 1), pageSize (1 to 100), query (name, email or phone), sort (name, email, phone, roles, createdOn) and direction (asc or desc).</param>
    /// <response code="200">Returns one page of user accounts with the total number of matches.</response>
    /// <response code="400">The page, page size, query, sort or direction is invalid.</response>
    /// <response code="401">The caller is not authenticated.</response>
    /// <response code="403">The caller is not a platform administrator.</response>
    /// <response code="500">The server could not retrieve users.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.UserPage)]
    [ProducesResponseType(typeof(ApiResponse<PageResult<ResponseDTOs.Get.Auth.ManagedUserResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetPage([FromQuery] GetDTOs.Auth.SearchUsersRequest request)
    {
        try
        {
            var requestDto = mapper.Map<GetDTOs.Auth.SearchUsersRequest, DTOs.Auth.UserPageInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var usersResult = await users.GetPageAsync(requestDto);

            return CreateSuccessResponse(mapper.Map<PageResult<DTOs.Auth.ManagedUser>, PageResult<ResponseDTOs.Get.Auth.ManagedUserResponse>>(usersResult));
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

    /// <summary>Gets one active user account.</summary>
    /// <param name="userId">GUID of the account to retrieve.</param>
    /// <response code="200">Returns the matching user.</response>
    /// <response code="401">The caller is not authenticated.</response>
    /// <response code="403">The caller is not a platform administrator.</response>
    /// <response code="404">No active user has that identifier.</response>
    /// <response code="500">The server could not retrieve the user.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.UserById)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Auth.ManagedUserResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetById([FromRoute] Guid userId)
    {
        try
        {
            var managedUser = await users.GetByIdAsync(userId);

            return CreateSuccessResponse(mapper.Map<DTOs.Auth.ManagedUser, ResponseDTOs.Get.Auth.ManagedUserResponse>(managedUser));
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

    /// <summary>Creates a user account and assigns Customer by default.</summary>
    /// <param name="request">Account fields and an optional allowed role.</param>
    /// <response code="201">The account was created.</response>
    /// <response code="400">The request is invalid or requests an unsupported role.</response>
    /// <response code="401">The caller is not authenticated.</response>
    /// <response code="403">The caller is not a platform administrator.</response>
    /// <response code="409">The email address is already registered.</response>
    /// <response code="500">The server could not create the user.</response>
    /// <returns>The operation result.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Auth.ManagedUserResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] PostDTOs.Auth.CreateManagedUserRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Auth.CreateManagedUserRequest, DTOs.Auth.CreateManagedUserInput>(request);

            var created = await users.CreateAsync(requestDto);

            return CreatedAtAction(nameof(GetById), new { userId = created.Id }, CreateSuccessEnvelope(mapper.Map<DTOs.Auth.ManagedUser, ResponseDTOs.Get.Auth.ManagedUserResponse>(created), StatusCodes.Status201Created));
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

    /// <summary>Updates a user's email, display name, and phone number.</summary>
    /// <param name="userId">GUID of the account to update.</param>
    /// <param name="request">The updated profile values.</param>
    /// <response code="200">The account was updated.</response>
    /// <response code="400">The request fields are invalid.</response>
    /// <response code="401">The caller is not authenticated.</response>
    /// <response code="403">The caller is not a platform administrator.</response>
    /// <response code="404">No active user has that identifier.</response>
    /// <response code="409">The email address is already registered.</response>
    /// <response code="500">The server could not update the user.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.UserById)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Auth.ManagedUserResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update([FromRoute] Guid userId, [FromBody] PutDTOs.Auth.UpdateManagedUserRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Auth.UpdateManagedUserRequest, DTOs.Auth.UpdateManagedUserInput>(request);

            var managedUser = await users.UpdateAsync(userId, requestDto, GetActorId());

            return CreateSuccessResponse(mapper.Map<DTOs.Auth.ManagedUser, ResponseDTOs.Get.Auth.ManagedUserResponse>(managedUser));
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

    /// <summary>Enables ShopStaff application access without replacing existing roles or granting shop membership.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <response code="200">Returns the account and its current roles; repeated requests are safe.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Only a platform administrator can grant application access.</response>
    /// <response code="404">The active account was not found.</response>
    /// <response code="500">Access could not be updated.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.UserShopDeskAccess)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Auth.ManagedUserResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> EnableShopDesk([FromRoute] PutDTOs.Auth.UserEnableShopDeskRequest request)
    {
        try
        {
            var routeInput = mapper.Map<PutDTOs.Auth.UserEnableShopDeskRequest, DTOs.Auth.UserEnableShopDeskInput>(request);

            var managedUser = await users.EnableShopDeskAsync(routeInput.UserId, GetActorId());

            return CreateSuccessResponse(mapper.Map<DTOs.Auth.ManagedUser, ResponseDTOs.Get.Auth.ManagedUserResponse>(managedUser));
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

    /// <summary>Soft-deletes a user account.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <response code="200">The account was soft-deleted.</response>
    /// <response code="401">The caller is not authenticated.</response>
    /// <response code="403">The caller is not a platform administrator.</response>
    /// <response code="404">No active user has that identifier.</response>
    /// <response code="409">The caller cannot delete their own account, or this is the last platform administrator.</response>
    /// <response code="500">The server could not delete the user.</response>
    /// <returns>The operation result.</returns>
    [HttpDelete(ApiRoutes.UserById)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Auth.UserDeletionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([FromRoute] DeleteDTOs.Auth.DeleteUserRequest request)
    {
        try
        {
            var routeInput = mapper.Map<DeleteDTOs.Auth.DeleteUserRequest, DTOs.Auth.DeleteUserInput>(request);

            await users.DeleteAsync(routeInput.UserId, GetActorId());

            return CreateSuccessResponse(new ResponseDTOs.Get.Auth.UserDeletionResponse(routeInput.UserId, true));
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
