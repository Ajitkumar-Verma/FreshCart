using AutoMapper;
using DeleteDTOs = FreshCart.Common.Requests.Delete;
using DTOs = FreshCart.Common.Dto;
using ResponseDTOs = FreshCart.Common.Responses;
using GetDTOs = FreshCart.Common.Requests.Get;
using PostDTOs = FreshCart.Common.Requests.Post;
using PutDTOs = FreshCart.Common.Requests.Put;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.IService.Shopping;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.Api.Controllers;
/// <summary>Validates coupons for customers and manages coupon records.</summary>
/// <param name="coupons">Coupons.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Route(ApiRoutes.Coupons)]
public sealed class CouponsController(ICouponService coupons, IErrorLocalizer localizer, ILogger<CouponsController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Lists eligible offers for a selected direct-purchase variant without using the customer's cart.</summary>
    /// <param name="request">Selected product variant and quantity.</param>
    /// <response code="200">Eligible offers for the selected item.</response>
    /// <response code="400">The variant or quantity is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The product is no longer publicly available.</response>
    /// <response code="500">Offers could not be loaded.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.CouponDirect)]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Shopping.CouponOfferResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetDirectOffers([FromQuery] GetDTOs.Orders.GetDirectOffersRequest request)
    {
        try
        {
            var requestDto = mapper.Map<GetDTOs.Orders.GetDirectOffersRequest, DTOs.Orders.DirectPurchaseInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await coupons.GetDirectAvailableAsync(requestDto);
            var response = mapper.Map<IReadOnlyList<DTOs.Shopping.CouponOffer>, IReadOnlyList<ResponseDTOs.Get.Shopping.CouponOfferResponse>>(serviceResult);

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

    /// <summary>Lists active coupons belonging to shops the authenticated actor can manage.</summary>
    /// <response code="200">Active managed-shop coupons.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">A shop-owner or platform-administrator role is required.</response>
    /// <response code="500">Coupons could not be loaded.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.CouponManaged)]
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.PlatformAdmin)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Shopping.CouponResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetManaged()
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await coupons.GetManagedAsync(GetActorId());
            var response = mapper.Map<IReadOnlyList<DTOs.Shopping.Coupon>, IReadOnlyList<ResponseDTOs.Get.Shopping.CouponResponse>>(serviceResult);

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

    /// <summary>Lists offers eligible for the signed-in customer's cart or selected cart variants.</summary>
    /// <param name="selectedProductVariantIds">Optional cart variant IDs; omitted means the entire cart.</param>
    /// <response code="200">Eligible offers, sorted by estimated savings.</response>
    /// <response code="400">The selection is empty, duplicated, or invalid.</response>
    /// <response code="409">A selected cart item was removed.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="500">Offers could not be loaded.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.CouponAvailable)]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Shopping.CouponOfferResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> GetAvailable([FromQuery] Guid[]? selectedProductVariantIds)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await coupons.GetAvailableAsync(GetActorId(), Request.Query.ContainsKey("selectedProductVariantIds") ? selectedProductVariantIds ?? Array.Empty<Guid>() : null);
            var response = mapper.Map<IReadOnlyList<DTOs.Shopping.CouponOffer>, IReadOnlyList<ResponseDTOs.Get.Shopping.CouponOfferResponse>>(serviceResult);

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

    /// <summary>Lists coupon records for platform administration.</summary>
    /// <response code="200">Returns active coupons.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Platform administrator role is required.</response>
    /// <response code="500">Coupons could not be retrieved.</response>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Shopping.CouponResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var serviceResult = await coupons.GetAllAsync();
            var response = mapper.Map<IReadOnlyList<DTOs.Shopping.Coupon>, IReadOnlyList<ResponseDTOs.Get.Shopping.CouponResponse>>(serviceResult);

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

    /// <summary>Validates a coupon for a subtotal and optional shop.</summary>
    /// <param name="code">Coupon code.</param>
    /// <param name="subtotal">Current order subtotal.</param>
    /// <param name="shopId">Optional applicable shop GUID.</param>
    /// <response code="200">Coupon can be used for this subtotal.</response>
    /// <response code="400">Subtotal or code is invalid.</response>
    /// <response code="404">Coupon was not found.</response>
    /// <response code="409">Coupon is expired, inactive, below minimum, or for another shop.</response>
    /// <response code="500">Coupon could not be validated.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.CouponValidate)]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Shopping.CouponResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Validate([FromQuery] string code, [FromQuery] decimal subtotal, [FromQuery] Guid? shopId)
    {
        try
        {
            var serviceResult = await coupons.ValidateAsync(code, subtotal, shopId);
            var response = mapper.Map<DTOs.Shopping.Coupon, ResponseDTOs.Get.Shopping.CouponResponse>(serviceResult);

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

    /// <summary>Creates a platform coupon or a shop coupon for a managed shop.</summary>
    /// <param name="request">Coupon rules and optional shop scope.</param>
    /// <response code="201">Coupon created.</response>
    /// <response code="400">Coupon rules are invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage the requested coupon scope.</response>
    /// <response code="409">Coupon code already exists.</response>
    /// <response code="500">Coupon could not be created.</response>
    /// <returns>The operation result.</returns>
    [HttpPost]
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.PlatformAdmin)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Shopping.CouponResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] PostDTOs.Shopping.CreateCouponRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Shopping.CreateCouponRequest, DTOs.Shopping.CouponInput>(request);

            var created = await coupons.CreateAsync(requestDto, GetActorId(), User.IsInRole(AppRoles.PlatformAdmin));

            return StatusCode(StatusCodes.Status201Created, CreateSuccessEnvelope(mapper.Map<DTOs.Shopping.Coupon, ResponseDTOs.Get.Shopping.CouponResponse>(created), StatusCodes.Status201Created));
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

    /// <summary>Updates a coupon record.</summary>
    /// <param name="couponId">Coupon GUID.</param>
    /// <param name="request">Updated coupon rules.</param>
    /// <response code="200">Coupon updated.</response>
    /// <response code="400">Coupon rules are invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage this coupon.</response>
    /// <response code="404">Coupon was not found.</response>
    /// <response code="409">Coupon code already exists.</response>
    /// <response code="500">Coupon could not be updated.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.CouponById)]
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.PlatformAdmin)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Shopping.CouponResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update([FromRoute] Guid couponId, [FromBody] PutDTOs.Shopping.UpdateCouponRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Shopping.UpdateCouponRequest, DTOs.Shopping.CouponInput>(request);

            var serviceResult = await coupons.UpdateAsync(couponId, requestDto, GetActorId(), User.IsInRole(AppRoles.PlatformAdmin));
            var response = mapper.Map<DTOs.Shopping.Coupon, ResponseDTOs.Get.Shopping.CouponResponse>(serviceResult);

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

    /// <summary>Soft-deletes a coupon.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <response code="200">Coupon deleted.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage this coupon.</response>
    /// <response code="404">Coupon was not found.</response>
    /// <response code="500">Coupon could not be deleted.</response>
    /// <returns>The operation result.</returns>
    [HttpDelete(ApiRoutes.CouponById)]
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.PlatformAdmin)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([FromRoute] DeleteDTOs.Shopping.DeleteCouponsRequest request)
    {
        try
        {
            var routeInput = mapper.Map<DeleteDTOs.Shopping.DeleteCouponsRequest, DTOs.Shopping.DeleteCouponsInput>(request);

            await coupons.DeleteAsync(routeInput.CouponId, GetActorId(), User.IsInRole(AppRoles.PlatformAdmin));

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

    /// <summary>Pages coupon records for platform administration with search, status filter and sorting.</summary>
    /// <param name="request">page (from 1), pageSize (1 to 100), query (code), sort (code, discount, minimumOrder, endsAt, isActive, createdOn), direction (asc or desc) and isActive.</param>
    /// <response code="200">Returns one page of coupons with the total number of matches.</response>
    /// <response code="400">The page, page size, query, sort, direction or a filter is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Platform administrator role is required.</response>
    /// <response code="500">Coupons could not be retrieved.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.CouponPage)]
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    [ProducesResponseType(typeof(ApiResponse<PageResult<ResponseDTOs.Get.Shopping.CouponResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetPage([FromQuery] GetDTOs.Validation.SearchActiveRequest request)
    {
        try
        {
            var requestDto = mapper.Map<GetDTOs.Validation.SearchActiveRequest, DTOs.Validation.ActivePageInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await coupons.GetPageAsync(requestDto);

            return CreateSuccessResponse(mapper.Map<PageResult<DTOs.Shopping.Coupon>, PageResult<ResponseDTOs.Get.Shopping.CouponResponse>>(serviceResult));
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

    /// <summary>Pages coupons belonging to shops the authenticated actor can manage, with search, status filter and sorting.</summary>
    /// <param name="request">page (from 1), pageSize (1 to 100), query (code), sort (code, discount, minimumOrder, endsAt, isActive, createdOn), direction (asc or desc) and isActive.</param>
    /// <response code="200">Returns one page of managed-shop coupons with the total number of matches.</response>
    /// <response code="400">The page, page size, query, sort, direction or a filter is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">A shop-owner or platform-administrator role is required.</response>
    /// <response code="500">Coupons could not be loaded.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.CouponManagedPage)]
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.PlatformAdmin)]
    [ProducesResponseType(typeof(ApiResponse<PageResult<ResponseDTOs.Get.Shopping.CouponResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetManagedPage([FromQuery] GetDTOs.Validation.SearchActiveRequest request)
    {
        try
        {
            var requestDto = mapper.Map<GetDTOs.Validation.SearchActiveRequest, DTOs.Validation.ActivePageInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await coupons.GetManagedPageAsync(requestDto, GetActorId());

            return CreateSuccessResponse(mapper.Map<PageResult<DTOs.Shopping.Coupon>, PageResult<ResponseDTOs.Get.Shopping.CouponResponse>>(serviceResult));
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
