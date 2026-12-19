using AutoMapper;
using GetDTOs = FreshCart.Common.Requests.Get;
using DTOs = FreshCart.Common.Dto;
using ResponseDTOs = FreshCart.Common.Responses;
using PostDTOs = FreshCart.Common.Requests.Post;
using PutDTOs = FreshCart.Common.Requests.Put;
using System.Security.Claims;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.IService.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreshCart.Api.Controllers;
/// <summary>Applies configured return eligibility and authorized physical-return workflows.</summary>
/// <param name="returns">Returns.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Authorize]
public sealed class ReturnsController(IReturnService returns, IErrorLocalizer localizer, ILogger<ReturnsController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Reads the selected shop return policy.</summary>
    /// <param name="shopId">Authorized resource identifier or validated request.</param>
    /// <response code="200">Return workflow result.</response>
    /// <response code="400">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="401">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="403">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="404">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="409">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="500">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.ReturnPolicy)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Orders.ReturnPolicyResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Policy([FromRoute] Guid shopId)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            var actor = Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var id) ? id : throw new UnauthorizedAppException();

            var serviceResult = await returns.GetPolicyAsync(shopId, actor);
            var response = mapper.Map<DTOs.Orders.ReturnPolicy, ResponseDTOs.Get.Orders.ReturnPolicyResponse>(serviceResult);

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

    /// <summary>Saves explicit return policy under owner or Manager authorization.</summary>
    /// <param name="shopId">Authorized resource identifier or validated request.</param>
    /// <param name="request">Authorized resource identifier or validated request.</param>
    /// <response code="200">Return workflow result.</response>
    /// <response code="400">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="401">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="403">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="404">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="409">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="500">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.ReturnPolicy)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Orders.ReturnPolicyResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> SavePolicy([FromRoute] Guid shopId, [FromBody] PutDTOs.Orders.SaveReturnPolicyRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Orders.SaveReturnPolicyRequest, DTOs.Orders.ReturnPolicyInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            var actor = Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var id) ? id : throw new UnauthorizedAppException();

            var serviceResult = await returns.SetPolicyAsync(shopId, requestDto, actor);
            var response = mapper.Map<DTOs.Orders.ReturnPolicy, ResponseDTOs.Get.Orders.ReturnPolicyResponse>(serviceResult);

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

    /// <summary>Reads owned order return requests and current item eligibility.</summary>
    /// <param name="orderId">Authorized resource identifier or validated request.</param>
    /// <response code="200">Return workflow result.</response>
    /// <response code="400">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="401">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="403">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="404">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="409">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="500">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.CustomerReturns)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Orders.ReturnOverviewResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Mine([FromRoute] Guid orderId)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            var actor = Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var id) ? id : throw new UnauthorizedAppException();

            var serviceResult = await returns.GetMineAsync(orderId, actor);
            var response = mapper.Map<DTOs.Orders.ReturnOverview, ResponseDTOs.Get.Orders.ReturnOverviewResponse>(serviceResult);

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

    /// <summary>Requests a return for a delivered, eligible purchased quantity.</summary>
    /// <param name="orderId">Authorized resource identifier or validated request.</param>
    /// <param name="request">Authorized resource identifier or validated request.</param>
    /// <response code="200">Return workflow result.</response>
    /// <response code="400">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="401">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="403">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="404">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="409">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="500">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <returns>The operation result.</returns>
    [HttpPost(ApiRoutes.CustomerReturns)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Orders.ReturnRecordResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> CreateRequest([FromRoute] Guid orderId, [FromBody] PostDTOs.Orders.CreateReturnRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Orders.CreateReturnRequest, DTOs.Orders.ReturnCreateInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            var actor = Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var id) ? id : throw new UnauthorizedAppException();

            var serviceResult = await returns.RequestAsync(orderId, requestDto, actor);
            var response = mapper.Map<DTOs.Orders.ReturnRecord, ResponseDTOs.Get.Orders.ReturnRecordResponse>(serviceResult);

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

    /// <summary>Pages the return requests of an authorized shop with server-side search, status filter and sorting.</summary>
    /// <param name="shopId">Shop GUID.</param>
    /// <param name="request">page (from 1), pageSize (1 to 100), query (order number, product or reason), sort (order, product, quantity, refund, status, createdOn), direction (asc or desc) and status (0 to 4).</param>
    /// <response code="200">Returns one page of return requests with the total number of matches.</response>
    /// <response code="400">The page, page size, query, sort, direction or filter is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage this shop.</response>
    /// <response code="500">The return requests could not be retrieved.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.ShopReturnPage)]
    [ProducesResponseType(typeof(ApiResponse<PageResult<ResponseDTOs.Get.Orders.ReturnRecordResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ShopPage([FromRoute] Guid shopId, [FromQuery] GetDTOs.Orders.SearchShopReturnsRequest request)
    {
        try
        {
            var requestDto = mapper.Map<GetDTOs.Orders.SearchShopReturnsRequest, DTOs.Orders.ReturnPageInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            var actor = Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var id) ? id : throw new UnauthorizedAppException();

            var serviceResult = await returns.GetShopPageAsync(shopId, requestDto, actor);
            var response = mapper.Map<PageResult<DTOs.Orders.ReturnRecord>, PageResult<ResponseDTOs.Get.Orders.ReturnRecordResponse>>(serviceResult);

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

    /// <summary>Lists return requests for an authorized shop.</summary>
    /// <param name="shopId">Authorized resource identifier or validated request.</param>
    /// <response code="200">Return workflow result.</response>
    /// <response code="400">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="401">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="403">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="404">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="409">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="500">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.ShopReturns)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Orders.ReturnRecordResponse>>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Shop([FromRoute] Guid shopId)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            var actor = Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var id) ? id : throw new UnauthorizedAppException();

            var serviceResult = await returns.GetShopAsync(shopId, actor);
            var response = mapper.Map<IReadOnlyList<DTOs.Orders.ReturnRecord>, IReadOnlyList<ResponseDTOs.Get.Orders.ReturnRecordResponse>>(serviceResult);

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

    /// <summary>Reviews or receives a return and links a pending refund when money is refundable.</summary>
    /// <param name="shopId">Authorized resource identifier or validated request.</param>
    /// <param name="returnId">Authorized resource identifier or validated request.</param>
    /// <param name="request">Authorized resource identifier or validated request.</param>
    /// <response code="200">Return workflow result.</response>
    /// <response code="400">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="401">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="403">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="404">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="409">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="500">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.ReturnById)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Orders.ReturnRecordResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Update([FromRoute] Guid shopId, [FromRoute] Guid returnId, [FromBody] PutDTOs.Orders.UpdateReturnRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Orders.UpdateReturnRequest, DTOs.Orders.ReturnUpdateInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            var actor = Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var id) ? id : throw new UnauthorizedAppException();

            var serviceResult = await returns.UpdateAsync(shopId, returnId, requestDto, actor);
            var response = mapper.Map<DTOs.Orders.ReturnRecord, ResponseDTOs.Get.Orders.ReturnRecordResponse>(serviceResult);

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

    /// <summary>Requests the owned received return refund without duplicating an existing refund link.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <response code="200">Return workflow result.</response>
    /// <response code="400">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="401">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="403">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="404">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="409">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="500">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <returns>The operation result.</returns>
    [HttpPost(ApiRoutes.ReturnRefund)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Orders.ReturnRecordResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Refund([FromRoute] PostDTOs.Orders.ReturnsRefundRequest request)
    {
        try
        {
            var routeInput = mapper.Map<PostDTOs.Orders.ReturnsRefundRequest, DTOs.Orders.ReturnsRefundInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            var actor = Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var id) ? id : throw new UnauthorizedAppException();

            var serviceResult = await returns.RequestRefundAsync(routeInput.OrderId, routeInput.ReturnId, actor);
            var response = mapper.Map<DTOs.Orders.ReturnRecord, ResponseDTOs.Get.Orders.ReturnRecordResponse>(serviceResult);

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
}
