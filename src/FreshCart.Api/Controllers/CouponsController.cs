using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using Responses = FreshCart.Common.Responses;
using RequestModels = FreshCart.Common.Requests;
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
public sealed class CouponsController(ICouponService coupons, IErrorLocalizer localizer, ILogger<CouponsController> logger, MapsterMapper.IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Lists eligible offers for a selected direct-purchase variant without using the customer's cart.</summary>
    /// <param name="request">Selected product variant and quantity.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Eligible offers for the selected item.</response>
    /// <response code="400">The variant or quantity is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The product is no longer publicly available.</response>
    /// <response code="500">Offers could not be loaded.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.CouponDirect)]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<Responses.Get.Shopping.CouponOfferResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetDirectOffers([FromQuery] RequestModels.Get.Orders.GetDirectOffersDirectPurchaseRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<RequestModels.Get.Orders.GetDirectOffersDirectPurchaseRequest, DTOs.Orders.DirectPurchaseInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            return CreateSuccessResponse(mapper.Map<IReadOnlyList<DTOs.Shopping.CouponOffer>, IReadOnlyList<Responses.Get.Shopping.CouponOfferResponse>>(mapper.Map<IReadOnlyList<Entities.Shopping.CouponOffer>, IReadOnlyList<DTOs.Shopping.CouponOffer>>(await coupons.GetDirectAvailableAsync(requestDto, cancellationToken))));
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

    /// <summary>Lists active coupons belonging to shops the authenticated actor can manage.</summary>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Active managed-shop coupons.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">A shop-owner or platform-administrator role is required.</response>
    /// <response code="500">Coupons could not be loaded.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.CouponManaged)]
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.PlatformAdmin)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<Responses.Get.Shopping.CouponResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetManaged(CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            return CreateSuccessResponse(mapper.Map<IReadOnlyList<DTOs.Shopping.Coupon>, IReadOnlyList<Responses.Get.Shopping.CouponResponse>>(mapper.Map<IReadOnlyList<Entities.Shopping.Coupon>, IReadOnlyList<DTOs.Shopping.Coupon>>(await coupons.GetManagedAsync(GetActorId(), cancellationToken))));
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

    /// <summary>Lists offers eligible for the signed-in customer's cart or selected cart variants.</summary>
    /// <param name="selectedProductVariantIds">Optional cart variant IDs; omitted means the entire cart.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Eligible offers, sorted by estimated savings.</response>
    /// <response code="400">The selection is empty, duplicated, or invalid.</response>
    /// <response code="409">A selected cart item was removed.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="500">Offers could not be loaded.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.CouponAvailable)]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<Responses.Get.Shopping.CouponOfferResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> GetAvailable([FromQuery] Guid[]? selectedProductVariantIds, CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            return CreateSuccessResponse(mapper.Map<IReadOnlyList<DTOs.Shopping.CouponOffer>, IReadOnlyList<Responses.Get.Shopping.CouponOfferResponse>>(mapper.Map<IReadOnlyList<Entities.Shopping.CouponOffer>, IReadOnlyList<DTOs.Shopping.CouponOffer>>(await coupons.GetAvailableAsync(GetActorId(), cancellationToken, Request.Query.ContainsKey("selectedProductVariantIds") ? selectedProductVariantIds ?? Array.Empty<Guid>() : null))));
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

    /// <summary>Lists coupon records for platform administration.</summary>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Returns active coupons.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Platform administrator role is required.</response>
    /// <response code="500">Coupons could not be retrieved.</response>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<Responses.Get.Shopping.CouponResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        try
        {
            return CreateSuccessResponse(mapper.Map<IReadOnlyList<DTOs.Shopping.Coupon>, IReadOnlyList<Responses.Get.Shopping.CouponResponse>>(mapper.Map<IReadOnlyList<Entities.Shopping.Coupon>, IReadOnlyList<DTOs.Shopping.Coupon>>(await coupons.GetAllAsync(cancellationToken))));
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

    /// <summary>Validates a coupon for a subtotal and optional shop.</summary>
    /// <param name="code">Coupon code.</param>
    /// <param name="subtotal">Current order subtotal.</param>
    /// <param name="shopId">Optional applicable shop GUID.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Coupon can be used for this subtotal.</response>
    /// <response code="400">Subtotal or code is invalid.</response>
    /// <response code="404">Coupon was not found.</response>
    /// <response code="409">Coupon is expired, inactive, below minimum, or for another shop.</response>
    /// <response code="500">Coupon could not be validated.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.CouponValidate)]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Shopping.CouponResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Validate([FromQuery] string code, [FromQuery] decimal subtotal, [FromQuery] Guid? shopId, CancellationToken cancellationToken)
    {
        try
        {
            return CreateSuccessResponse(mapper.Map<DTOs.Shopping.Coupon, Responses.Get.Shopping.CouponResponse>(mapper.Map<Entities.Shopping.Coupon, DTOs.Shopping.Coupon>(await coupons.ValidateAsync(code, subtotal, shopId, cancellationToken))));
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

    /// <summary>Creates a platform coupon or a shop coupon for a managed shop.</summary>
    /// <param name="request">Coupon rules and optional shop scope.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="201">Coupon created.</response>
    /// <response code="400">Coupon rules are invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage the requested coupon scope.</response>
    /// <response code="409">Coupon code already exists.</response>
    /// <response code="500">Coupon could not be created.</response>
    /// <returns>The operation result.</returns>
    [HttpPost]
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.PlatformAdmin)]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Shopping.CouponResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] RequestModels.Post.Shopping.CreateCouponRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<RequestModels.Post.Shopping.CreateCouponRequest, DTOs.Shopping.CouponInput>(request);

            var created = await coupons.CreateAsync(requestDto, GetActorId(), User.IsInRole(AppRoles.PlatformAdmin), cancellationToken);

            return StatusCode(StatusCodes.Status201Created, CreateSuccessEnvelope(mapper.Map<DTOs.Shopping.Coupon, Responses.Get.Shopping.CouponResponse>(mapper.Map<Entities.Shopping.Coupon, DTOs.Shopping.Coupon>(created)), StatusCodes.Status201Created));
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

    /// <summary>Updates a coupon record.</summary>
    /// <param name="couponId">Coupon GUID.</param>
    /// <param name="request">Updated coupon rules.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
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
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Shopping.CouponResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update([FromRoute] Guid couponId, [FromBody] RequestModels.Put.Shopping.UpdateCouponRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<RequestModels.Put.Shopping.UpdateCouponRequest, DTOs.Shopping.CouponInput>(request);

            return CreateSuccessResponse(mapper.Map<DTOs.Shopping.Coupon, Responses.Get.Shopping.CouponResponse>(mapper.Map<Entities.Shopping.Coupon, DTOs.Shopping.Coupon>(await coupons.UpdateAsync(couponId, requestDto, GetActorId(), User.IsInRole(AppRoles.PlatformAdmin), cancellationToken))));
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

    /// <summary>Soft-deletes a coupon.</summary>
    /// <param name="couponId">Coupon GUID.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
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
    public async Task<IActionResult> Delete([FromRoute] Guid couponId, CancellationToken cancellationToken)
    {
        try
        {
            await coupons.DeleteAsync(couponId, GetActorId(), User.IsInRole(AppRoles.PlatformAdmin), cancellationToken);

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
}
