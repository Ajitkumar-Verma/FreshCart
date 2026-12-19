using AutoMapper;
using GetDTOs = FreshCart.Common.Requests.Get;
using PostDTOs = FreshCart.Common.Requests.Post;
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

namespace FreshCart.Api.Controllers;
/// <summary>Monitors queued order emails for platform administrators.</summary>
/// <param name="notifications">Notifications.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Authorize(Roles = AppRoles.PlatformAdmin)]
[Route(ApiRoutes.OrderEmails)]
public sealed class OrderEmailsController(IOrderNotificationService notifications, IErrorLocalizer localizer, ILogger<OrderEmailsController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Pages the email delivery records with server-side search, status filter and sorting.</summary>
    /// <param name="request">page (from 1), pageSize (1 to 100), query (recipient or subject), sort (subject, recipient, status, attempts, createdOn), direction (asc or desc) and status (0 to 3).</param>
    /// <response code="200">Returns one page of email delivery records with the total number of matches.</response>
    /// <response code="400">The page, page size, query, sort, direction or filter is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Platform administrator role is required.</response>
    /// <response code="500">The email delivery records could not be retrieved.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.OrderEmailPage)]
    [ProducesResponseType(typeof(ApiResponse<PageResult<ResponseDTOs.Get.Notifications.OrderEmailResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetPage([FromQuery] GetDTOs.Notifications.SearchOrderEmailsRequest request)
    {
        try
        {
            var requestDto = mapper.Map<GetDTOs.Notifications.SearchOrderEmailsRequest, DTOs.Notifications.OrderEmailPageInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await notifications.GetPageAsync(requestDto);
            var response = mapper.Map<PageResult<DTOs.Notifications.OrderEmail>, PageResult<ResponseDTOs.Get.Notifications.OrderEmailResponse>>(serviceResult);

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

    /// <summary>Lists the latest 200 email delivery records.</summary>
    /// <response code="200">Delivery records with status and attempt count.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Platform administrator role is required.</response>
    /// <response code="500">Delivery records could not be retrieved.</response>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Notifications.OrderEmailResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Get()
    {
        try
        {
            var serviceResult = await notifications.GetRecentAsync();
            var response = mapper.Map<IReadOnlyList<DTOs.Notifications.OrderEmail>, IReadOnlyList<ResponseDTOs.Get.Notifications.OrderEmailResponse>>(serviceResult);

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

    /// <summary>Requeues one failed order email without changing its notification or order state.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <returns>The operation result.</returns>
    [HttpPost("{emailId:guid}/retry")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Retry([FromRoute] PostDTOs.Notifications.OrderEmailsRetryRequest request)
    {
        try
        {
            var routeInput = mapper.Map<PostDTOs.Notifications.OrderEmailsRetryRequest, DTOs.Notifications.OrderEmailsRetryInput>(request);

            var subject = User.FindFirstValue(TokenClaimNames.Subject);
            if (!Guid.TryParse(subject, out var actorUserId))
                throw new UnauthorizedAppException();
            await notifications.RetryFailedAsync(routeInput.EmailId, actorUserId);

            return CreateSuccessResponse(new { routeInput.EmailId, queued = true });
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
