using System.Security.Claims;
using FreshCart.Common.Catalog;
using FreshCart.Common.Contracts;
using FreshCart.Common.Orders;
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
[ApiController]
[Authorize]
public sealed class BrowseController(IListQueryService lists, IErrorLocalizer localizer, ILogger<BrowseController> logger) : ApiControllerBase(localizer, logger)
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
    [ProducesResponseType(typeof(ApiResponse<PageResult<Product>>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Products([FromQuery] ProductPageRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return CreateSuccessResponse(await lists.ProductsAsync(request, cancellationToken));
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
    [ProducesResponseType(typeof(ApiResponse<PageResult<OrderSummary>>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Mine([FromQuery] OrderPageRequest request, CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            return CreateSuccessResponse(await lists.MineAsync(request, Actor(), cancellationToken));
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
    [ProducesResponseType(typeof(ApiResponse<PageResult<OrderLookupResult>>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Orders([FromQuery] OrderPageRequest request, CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            return CreateSuccessResponse(await lists.OrdersAsync(request, User.IsInRole(AppRoles.PlatformAdmin), cancellationToken));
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
    [ProducesResponseType(typeof(ApiResponse<PageResult<ShopMemberCandidate>>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Candidates([FromRoute] Guid shopId, [FromQuery] PageRequest request, CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            return CreateSuccessResponse(await lists.CandidatesAsync(shopId, request, Actor(), cancellationToken));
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
