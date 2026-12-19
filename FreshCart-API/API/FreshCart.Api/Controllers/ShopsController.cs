using AutoMapper;
using DeleteDTOs = FreshCart.Common.Requests.Delete;
using DTOs = FreshCart.Common.Dto;
using ResponseDTOs = FreshCart.Common.Responses;
using PostDTOs = FreshCart.Common.Requests.Post;
using PutDTOs = FreshCart.Common.Requests.Put;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.Common.Marketplace;
using FreshCart.IService.Marketplace;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using GetDTOs = FreshCart.Common.Requests.Get;

namespace FreshCart.Api.Controllers;
/// <summary>Provides storefront shop discovery and shop-owner administration.</summary>
/// <param name="shops">Shops.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Route(ApiRoutes.Shops)]
public sealed class ShopsController(IShopService shops, IErrorLocalizer localizer, ILogger<ShopsController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Lists active approved shops.</summary>
    /// <response code="200">Returns approved shops.</response>
    /// <response code="500">The server could not retrieve shops.</response>
    /// <returns>The operation result.</returns>
    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Marketplace.ShopResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetApproved()
    {
        try
        {
            var serviceResult = await shops.GetApprovedAsync();
            var response = mapper.Map<IReadOnlyList<DTOs.Marketplace.Shop>, IReadOnlyList<ResponseDTOs.Get.Marketplace.ShopResponse>>(serviceResult);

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

    /// <summary>Lists shops the authenticated user owns or manages.</summary>
    /// <response code="200">Returns the user's managed shops.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="500">The server could not retrieve shops.</response>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
    [HttpGet(ApiRoutes.ShopsMine)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Marketplace.ShopResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetManaged()
    {
        try
        {
            var serviceResult = await shops.GetManagedAsync(GetActorId());
            var response = mapper.Map<IReadOnlyList<DTOs.Marketplace.Shop>, IReadOnlyList<ResponseDTOs.Get.Marketplace.ShopResponse>>(serviceResult);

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

    /// <summary>Gets a shop managed by the authenticated user.</summary>
    /// <param name="shopId">GUID of the shop to retrieve.</param>
    /// <response code="200">Returns the requested shop.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage this shop.</response>
    /// <response code="404">The shop does not exist.</response>
    /// <response code="500">The server could not retrieve the shop.</response>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
    [HttpGet(ApiRoutes.ShopById)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Marketplace.ShopResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetById([FromRoute] Guid shopId)
    {
        try
        {
            var serviceResult = await shops.GetManagedByIdAsync(shopId, GetActorId());
            var response = mapper.Map<DTOs.Marketplace.Shop, ResponseDTOs.Get.Marketplace.ShopResponse>(serviceResult);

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

    /// <summary>Creates a shop that requires platform approval before appearing in storefronts.</summary>
    /// <param name="request">Shop name, URL slug, and optional description.</param>
    /// <response code="201">The shop was created in pending approval state.</response>
    /// <response code="400">The request is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller is not permitted to create a shop.</response>
    /// <response code="409">The shop slug is already in use.</response>
    /// <response code="500">The server could not create the shop.</response>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.PlatformAdmin)]
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Marketplace.ShopResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] PostDTOs.Marketplace.CreateShopRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Marketplace.CreateShopRequest, DTOs.Marketplace.ShopInput>(request);

            var created = await shops.CreateAsync(requestDto, GetActorId());

            return CreatedAtAction(nameof(GetById), new { shopId = created.Id }, CreateSuccessEnvelope(mapper.Map<DTOs.Marketplace.Shop, ResponseDTOs.Get.Marketplace.ShopResponse>(created), StatusCodes.Status201Created));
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

    /// <summary>Updates the profile of a shop managed by the authenticated user.</summary>
    /// <param name="shopId">GUID of the shop to update.</param>
    /// <param name="request">The updated shop fields.</param>
    /// <response code="200">The shop was updated.</response>
    /// <response code="400">The request is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage this shop.</response>
    /// <response code="404">The shop does not exist.</response>
    /// <response code="409">The shop slug is already in use.</response>
    /// <response code="500">The server could not update the shop.</response>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
    [HttpPut(ApiRoutes.ShopById)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Marketplace.ShopResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update([FromRoute] Guid shopId, [FromBody] PutDTOs.Marketplace.UpdateShopRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Marketplace.UpdateShopRequest, DTOs.Marketplace.ShopInput>(request);

            var serviceResult = await shops.UpdateAsync(shopId, requestDto, GetActorId());
            var response = mapper.Map<DTOs.Marketplace.Shop, ResponseDTOs.Get.Marketplace.ShopResponse>(serviceResult);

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

    /// <summary>Approves, suspends, or returns a shop to pending approval.</summary>
    /// <param name="shopId">GUID of the shop whose status is changing.</param>
    /// <param name="request">The desired shop status.</param>
    /// <response code="200">The status was updated.</response>
    /// <response code="400">The requested status is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller is not a platform administrator.</response>
    /// <response code="404">The shop does not exist.</response>
    /// <response code="500">The server could not update the status.</response>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    [HttpPut(ApiRoutes.ShopStatus)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Marketplace.ShopResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SetStatus([FromRoute] Guid shopId, [FromBody] PutDTOs.Marketplace.SetShopStatusRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Marketplace.SetShopStatusRequest, DTOs.Marketplace.ShopStatusInput>(request);

            var serviceResult = await shops.SetStatusAsync(shopId, requestDto.Status, GetActorId());
            var response = mapper.Map<DTOs.Marketplace.Shop, ResponseDTOs.Get.Marketplace.ShopResponse>(serviceResult);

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

    /// <summary>Sets the platform commission percentage for one shop.</summary>
    /// <param name="shopId">GUID of the shop to update.</param>
    /// <param name="request">The new commission percentage, between 0 and 100.</param>
    /// <response code="200">The commission percentage was updated.</response>
    /// <response code="400">The percentage is outside the supported range.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Platform administrator access is required.</response>
    /// <response code="404">The shop does not exist.</response>
    /// <response code="500">The fee could not be updated.</response>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    [HttpPut(ApiRoutes.ShopPlatformFee)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Marketplace.ShopResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SetPlatformFee([FromRoute] Guid shopId, [FromBody] PutDTOs.Marketplace.SetPlatformFeeRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Marketplace.SetPlatformFeeRequest, DTOs.Marketplace.PlatformFeeInput>(request);

            var serviceResult = await shops.SetPlatformFeeAsync(shopId, requestDto.PlatformFeePercent, GetActorId());
            var response = mapper.Map<DTOs.Marketplace.Shop, ResponseDTOs.Get.Marketplace.ShopResponse>(serviceResult);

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

    /// <summary>Soft-deletes a shop managed by the authenticated user.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <response code="200">The shop was soft-deleted.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage this shop.</response>
    /// <response code="404">The shop does not exist.</response>
    /// <response code="500">The server could not delete the shop.</response>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
    [HttpDelete(ApiRoutes.ShopById)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([FromRoute] DeleteDTOs.Marketplace.DeleteShopRequest request)
    {
        try
        {
            var routeInput = mapper.Map<DeleteDTOs.Marketplace.DeleteShopRequest, DTOs.Marketplace.DeleteShopInput>(request);

            await shops.DeleteAsync(routeInput.ShopId, GetActorId());

            return CreateSuccessResponse(true);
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

    /// <summary>Pages active approved shops for storefront discovery with server-side search and sorting.</summary>
    /// <param name="request">page (from 1), pageSize (1 to 100), query (name or description), sort (name, createdOn) and direction (asc or desc).</param>
    /// <response code="200">One page of approved shops with the total number of matches.</response>
    /// <response code="400">The page, page size, query, sort, direction or a filter is invalid.</response>
    /// <response code="500">The server could not retrieve the page.</response>
    /// <returns>The operation result.</returns>
    [AllowAnonymous]
    [HttpGet(ApiRoutes.ShopsApprovedPage)]
    [ProducesResponseType(typeof(ApiResponse<PageResult<ResponseDTOs.Get.Marketplace.ShopResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetApprovedPage([FromQuery] SortablePageRequest request)
    {
        try
        {
            var serviceResult = await shops.GetApprovedPageAsync(request);

            return CreateSuccessResponse(mapper.Map<PageResult<DTOs.Marketplace.Shop>, PageResult<ResponseDTOs.Get.Marketplace.ShopResponse>>(serviceResult));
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

    /// <summary>Pages the shops the authenticated user owns, manages or administers with server-side search, status filter and sorting.</summary>
    /// <param name="request">page (from 1), pageSize (1 to 100), query (name or slug), sort (name, slug, status), direction (asc or desc) and status (0 pending, 1 approved, 2 suspended).</param>
    /// <response code="200">Returns one page of managed shops with the total number of matches.</response>
    /// <response code="400">The page, page size, query, sort, direction or a filter is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">A shop-owner, shop-staff or platform-administrator role is required.</response>
    /// <response code="500">The server could not retrieve shops.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.ShopsMinePage)]
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
    [ProducesResponseType(typeof(ApiResponse<PageResult<ResponseDTOs.Get.Marketplace.ShopResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetManagedPage([FromQuery] GetDTOs.Marketplace.SearchManagedShopsRequest request)
    {
        try
        {
            var requestDto = mapper.Map<GetDTOs.Marketplace.SearchManagedShopsRequest, DTOs.Marketplace.ManagedShopPageInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await shops.GetManagedPageAsync(requestDto, GetActorId());

            return CreateSuccessResponse(mapper.Map<PageResult<DTOs.Marketplace.Shop>, PageResult<ResponseDTOs.Get.Marketplace.ShopResponse>>(serviceResult));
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
