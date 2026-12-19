using AutoMapper;
using DeleteDTOs = FreshCart.Common.Requests.Delete;
using PutDTOs = FreshCart.Common.Requests.Put;
using DTOs = FreshCart.Common.Dto;
using ResponseDTOs = FreshCart.Common.Responses;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.Common.Notifications;
using FreshCart.IService.Notifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using GetDTOs = FreshCart.Common.Requests.Get;

namespace FreshCart.Api.Controllers;
/// <summary>Manages notifications for the authenticated user.</summary>
/// <param name="notifications">Notifications.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Authorize]
[Route(ApiRoutes.Notifications)]
public sealed class NotificationsController(INotificationService notifications, IErrorLocalizer localizer, ILogger<NotificationsController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Lists notifications owned by the current user.</summary>
    /// <response code="200">Returns the user's active notifications.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="500">Notifications could not be retrieved.</response>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Notifications.UserNotificationResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetMine()
    {
        try
        {
            var serviceResult = await notifications.GetMineAsync(GetActorId());
            var response = mapper.Map<IReadOnlyList<DTOs.Notifications.UserNotification>, IReadOnlyList<ResponseDTOs.Get.Notifications.UserNotificationResponse>>(serviceResult);

            return CreateSuccessResponse(response);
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

    /// <summary>Marks an owned notification as read.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <response code="200">Notification marked as read.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">An owned notification was not found.</response>
    /// <response code="500">Notification could not be updated.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.NotificationRead)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Notifications.UserNotificationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> MarkRead([FromRoute] PutDTOs.Notifications.NotificationMarkReadRequest request)
    {
        try
        {
            var routeInput = mapper.Map<PutDTOs.Notifications.NotificationMarkReadRequest, DTOs.Notifications.NotificationMarkReadInput>(request);

            var serviceResult = await notifications.MarkReadAsync(routeInput.NotificationId, GetActorId());
            var response = mapper.Map<DTOs.Notifications.UserNotification, ResponseDTOs.Get.Notifications.UserNotificationResponse>(serviceResult);

            return CreateSuccessResponse(response);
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

    /// <summary>Soft-deletes an owned notification.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <response code="200">Notification deleted.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">An owned notification was not found.</response>
    /// <response code="500">Notification could not be deleted.</response>
    /// <returns>The operation result.</returns>
    [HttpDelete(ApiRoutes.NotificationById)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([FromRoute] DeleteDTOs.Notifications.DeleteNotificationRequest request)
    {
        try
        {
            var routeInput = mapper.Map<DeleteDTOs.Notifications.DeleteNotificationRequest, DTOs.Notifications.DeleteNotificationInput>(request);

            await notifications.DeleteAsync(routeInput.NotificationId, GetActorId());

            return CreateSuccessResponse(true);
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

    /// <summary>Pages the signed-in user's active notifications with server-side search, read and type filters, and sorting.</summary>
    /// <param name="request">page (from 1), pageSize (1 to 100), query (title or message), sort (createdOn, title), direction (asc or desc), unread (true for unread only), kind (order or product) and since (a date, UTC; notifications created on or after it).</param>
    /// <response code="200">One page of notifications with the total number of matches.</response>
    /// <response code="400">The page, page size, query, sort, direction or a filter is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="500">The server could not retrieve the page.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.NotificationPage)]
    [ProducesResponseType(typeof(ApiResponse<PageResult<ResponseDTOs.Get.Notifications.UserNotificationResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetPage([FromQuery] GetDTOs.Notifications.SearchNotificationsRequest request)
    {
        try
        {
            var requestDto = mapper.Map<GetDTOs.Notifications.SearchNotificationsRequest, DTOs.Notifications.NotificationPageInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await notifications.GetPageAsync(GetActorId(), requestDto);

            return CreateSuccessResponse(mapper.Map<PageResult<DTOs.Notifications.UserNotification>, PageResult<ResponseDTOs.Get.Notifications.UserNotificationResponse>>(serviceResult));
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
