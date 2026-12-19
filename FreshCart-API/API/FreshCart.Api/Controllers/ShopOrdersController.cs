using AutoMapper;
using GetDTOs = FreshCart.Common.Requests.Get;
using DTOs = FreshCart.Common.Dto;
using ResponseDTOs = FreshCart.Common.Responses;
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
/// <summary>Allows shop staff to view and fulfill orders assigned to their shop.</summary>
/// <param name="orders">Orders.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
[Route(ApiRoutes.ShopOrders)]
public sealed class ShopOrdersController(IOrderService orders, IErrorLocalizer localizer, ILogger<ShopOrdersController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Pages the orders assigned to the selected shop with server-side search, status filter and sorting.</summary>
    /// <param name="shopId">Shop GUID.</param>
    /// <param name="request">page (from 1), pageSize (1 to 100), query (order number or branch), sort (order, status, delivery, branch, total, createdOn), direction (asc or desc) and status (0 to 6).</param>
    /// <response code="200">Returns one page of shop orders with the total number of matches.</response>
    /// <response code="400">The page, page size, query, sort, direction or filter is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage this shop.</response>
    /// <response code="500">The shop orders could not be retrieved.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.ShopOrderPage)]
    [ProducesResponseType(typeof(ApiResponse<PageResult<ResponseDTOs.Get.Orders.ShopOrderSummaryResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetPage([FromRoute] Guid shopId, [FromQuery] GetDTOs.Orders.SearchShopOrdersRequest request)
    {
        try
        {
            var requestDto = mapper.Map<GetDTOs.Orders.SearchShopOrdersRequest, DTOs.Orders.ShopOrderPageInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await orders.GetShopOrderPageAsync(shopId, requestDto, GetActorId());
            var response = mapper.Map<PageResult<DTOs.Orders.ShopOrderSummary>, PageResult<ResponseDTOs.Get.Orders.ShopOrderSummaryResponse>>(serviceResult);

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

    /// <summary>Lists the orders assigned to the selected shop.</summary>
    /// <param name="shopId">Shop GUID.</param>
    /// <response code="200">Returns shop orders.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage this shop.</response>
    /// <response code="500">Shop orders could not be retrieved.</response>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Orders.ShopOrderSummaryResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByShop([FromRoute] Guid shopId)
    {
        try
        {
            var serviceResult = await orders.GetShopOrdersAsync(shopId, GetActorId());
            var response = mapper.Map<IReadOnlyList<DTOs.Orders.ShopOrderSummary>, IReadOnlyList<ResponseDTOs.Get.Orders.ShopOrderSummaryResponse>>(serviceResult);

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

    /// <summary>Updates fulfillment state for one shop order.</summary>
    /// <param name="shopId">Shop GUID.</param>
    /// <param name="shopOrderId">Shop order GUID.</param>
    /// <param name="request">Next status and optional note.</param>
    /// <response code="200">The shop order status changed.</response>
    /// <response code="400">The status request is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage this shop.</response>
    /// <response code="404">The shop order does not exist.</response>
    /// <response code="409">The requested transition is not allowed.</response>
    /// <response code="500">The status could not be changed.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.ShopOrderStatus)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Orders.ShopOrderSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateStatus([FromRoute] Guid shopId, [FromRoute] Guid shopOrderId, [FromBody] PutDTOs.Orders.UpdateOrderStatusRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Orders.UpdateOrderStatusRequest, DTOs.Orders.OrderStatusInput>(request);

            var serviceResult = await orders.UpdateShopOrderStatusAsync(shopId, shopOrderId, requestDto, GetActorId());
            var response = mapper.Map<DTOs.Orders.ShopOrderSummary, ResponseDTOs.Get.Orders.ShopOrderSummaryResponse>(serviceResult);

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
