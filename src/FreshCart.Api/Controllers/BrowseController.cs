using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using Responses = FreshCart.Common.Responses;
using RequestModels = FreshCart.Common.Requests;
using System.Security.Claims;
using FreshCart.Common.Contracts;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.IService.Operations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreshCart.Api.Controllers;
/// <summary>Provides bounded catalog, owned order and authorized operator search pages.</summary>
/// <param name="lists">Lists.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Authorize]
public sealed class BrowseController(IListQueryService lists, IErrorLocalizer localizer, ILogger<BrowseController> logger, MapsterMapper.IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Reads the requested bounded products page.</summary>
    /// <param name="request">Page, size and documented search filters.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">A page with continuation availability.</response>
    /// <response code="400">Input, authorization or server failure.</response>
    /// <response code="401">Input, authorization or server failure.</response>
    /// <response code="403">Input, authorization or server failure.</response>
    /// <response code="500">Input, authorization or server failure.</response>
    /// <returns>The operation result.</returns>
    [AllowAnonymous]
    [HttpGet(ApiRoutes.BrowseProducts)]
    [ProducesResponseType(typeof(ApiResponse<PageResult<Responses.Get.Catalog.ProductResponse>>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Products([FromQuery] RequestModels.Get.Catalog.ProductsProductPageRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<RequestModels.Get.Catalog.ProductsProductPageRequest, DTOs.Catalog.ProductPageInput>(request);

            return CreateSuccessResponse(mapper.Map<PageResult<DTOs.Catalog.Product>, PageResult<Responses.Get.Catalog.ProductResponse>>(mapper.Map<PageResult<Entities.Catalog.Product>, PageResult<DTOs.Catalog.Product>>(await lists.ProductsAsync(requestDto, cancellationToken))));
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

    /// <summary>Reads the requested bounded mine page.</summary>
    /// <param name="request">Page, size and documented search filters.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">A page with continuation availability.</response>
    /// <response code="400">Input, authorization or server failure.</response>
    /// <response code="401">Input, authorization or server failure.</response>
    /// <response code="403">Input, authorization or server failure.</response>
    /// <response code="500">Input, authorization or server failure.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.BrowseMine)]
    [ProducesResponseType(typeof(ApiResponse<PageResult<Responses.Get.Orders.OrderSummaryResponse>>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Mine([FromQuery] RequestModels.Get.Orders.MineOrderPageRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<RequestModels.Get.Orders.MineOrderPageRequest, DTOs.Orders.OrderPageInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            return CreateSuccessResponse(mapper.Map<PageResult<DTOs.Orders.OrderSummary>, PageResult<Responses.Get.Orders.OrderSummaryResponse>>(mapper.Map<PageResult<Entities.Orders.OrderSummary>, PageResult<DTOs.Orders.OrderSummary>>(await lists.MineAsync(requestDto, Actor(), cancellationToken))));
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

    /// <summary>Reads the requested bounded orders page.</summary>
    /// <param name="request">Page, size and documented search filters.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">A page with continuation availability.</response>
    /// <response code="400">Input, authorization or server failure.</response>
    /// <response code="401">Input, authorization or server failure.</response>
    /// <response code="403">Input, authorization or server failure.</response>
    /// <response code="500">Input, authorization or server failure.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.BrowseOrders)]
    [ProducesResponseType(typeof(ApiResponse<PageResult<Responses.Get.Orders.OrderLookupResultResponse>>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Orders([FromQuery] RequestModels.Get.Orders.OrdersOrderPageRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<RequestModels.Get.Orders.OrdersOrderPageRequest, DTOs.Orders.OrderPageInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            return CreateSuccessResponse(mapper.Map<PageResult<DTOs.Orders.OrderLookupResult>, PageResult<Responses.Get.Orders.OrderLookupResultResponse>>(mapper.Map<PageResult<Entities.Orders.OrderLookupResult>, PageResult<DTOs.Orders.OrderLookupResult>>(await lists.OrdersAsync(requestDto, User.IsInRole(AppRoles.PlatformAdmin), cancellationToken))));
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

    /// <summary>Reads the requested bounded candidates page.</summary>
    /// <param name="shopId">Shop under owner or Manager authorization.</param>
    /// <param name="request">Page, size and documented search filters.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">A page with continuation availability.</response>
    /// <response code="400">Input, authorization or server failure.</response>
    /// <response code="401">Input, authorization or server failure.</response>
    /// <response code="403">Input, authorization or server failure.</response>
    /// <response code="500">Input, authorization or server failure.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.BrowseCandidates)]
    [ProducesResponseType(typeof(ApiResponse<PageResult<Responses.Get.Marketplace.ShopMemberCandidateResponse>>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Candidates([FromRoute] Guid shopId, [FromQuery] PageRequest request, CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            return CreateSuccessResponse(mapper.Map<PageResult<DTOs.Marketplace.ShopMemberCandidate>, PageResult<Responses.Get.Marketplace.ShopMemberCandidateResponse>>(mapper.Map<PageResult<Entities.Marketplace.ShopMemberCandidate>, PageResult<DTOs.Marketplace.ShopMemberCandidate>>(await lists.CandidatesAsync(shopId, request, Actor(), cancellationToken))));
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

    private Guid Actor()
    {
        return Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var id) ? id : throw new UnauthorizedAppException();
    }
}
