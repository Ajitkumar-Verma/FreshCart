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
using FreshCart.IService.Shopping;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using GetDTOs = FreshCart.Common.Requests.Get;

namespace FreshCart.Api.Controllers;
/// <summary>Manages favorites and named wishlists for the authenticated user.</summary>
/// <param name="wishlists">Wishlists.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Authorize]
[Route(ApiRoutes.Wishlists)]
public sealed class WishlistsController(IWishlistService wishlists, IErrorLocalizer localizer, ILogger<WishlistsController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Lists wishlists owned by the authenticated user.</summary>
    /// <response code="200">Returns the user's wishlists.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="500">The server could not retrieve wishlists.</response>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Shopping.WishlistResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var serviceResult = await wishlists.GetAllAsync(GetActorId());
            var response = mapper.Map<IReadOnlyList<DTOs.Shopping.Wishlist>, IReadOnlyList<ResponseDTOs.Get.Shopping.WishlistResponse>>(serviceResult);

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

    /// <summary>Creates a named wishlist.</summary>
    /// <param name="request">The wishlist name.</param>
    /// <response code="201">The wishlist was created.</response>
    /// <response code="400">The wishlist name is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="409">The user already has a wishlist with this name.</response>
    /// <response code="500">The server could not create the wishlist.</response>
    /// <returns>The operation result.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Shopping.WishlistResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] PostDTOs.Shopping.CreateWishlistRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Shopping.CreateWishlistRequest, DTOs.Shopping.WishlistInput>(request);

            var created = await wishlists.CreateAsync(GetActorId(), requestDto);

            return CreatedAtAction(nameof(GetById), new { wishlistId = created.Id }, CreateSuccessEnvelope(mapper.Map<DTOs.Shopping.Wishlist, ResponseDTOs.Get.Shopping.WishlistResponse>(created), StatusCodes.Status201Created));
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

    /// <summary>Gets one wishlist owned by the authenticated user.</summary>
    /// <param name="wishlistId">GUID of the wishlist.</param>
    /// <response code="200">Returns the wishlist.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The wishlist does not exist for this user.</response>
    /// <response code="500">The server could not retrieve the wishlist.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.WishlistById)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Shopping.WishlistResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetById([FromRoute] Guid wishlistId)
    {
        try
        {
            var serviceResult = await wishlists.GetByIdAsync(GetActorId(), wishlistId);
            var response = mapper.Map<DTOs.Shopping.Wishlist, ResponseDTOs.Get.Shopping.WishlistResponse>(serviceResult);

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

    /// <summary>Renames a wishlist owned by the authenticated user.</summary>
    /// <param name="wishlistId">GUID of the wishlist to rename.</param>
    /// <param name="request">The new wishlist name.</param>
    /// <response code="200">The wishlist was renamed.</response>
    /// <response code="400">The name is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The wishlist does not exist for this user.</response>
    /// <response code="409">The user already has a wishlist with this name.</response>
    /// <response code="500">The server could not update the wishlist.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.WishlistById)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Shopping.WishlistResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update([FromRoute] Guid wishlistId, [FromBody] PutDTOs.Shopping.UpdateWishlistRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Shopping.UpdateWishlistRequest, DTOs.Shopping.WishlistInput>(request);

            var serviceResult = await wishlists.UpdateAsync(GetActorId(), wishlistId, requestDto);
            var response = mapper.Map<DTOs.Shopping.Wishlist, ResponseDTOs.Get.Shopping.WishlistResponse>(serviceResult);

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

    /// <summary>Soft-deletes a wishlist owned by the authenticated user.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <response code="200">The wishlist was soft-deleted.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The wishlist does not exist for this user.</response>
    /// <response code="500">The server could not delete the wishlist.</response>
    /// <returns>The operation result.</returns>
    [HttpDelete(ApiRoutes.WishlistById)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([FromRoute] DeleteDTOs.Shopping.DeleteWishlistRequest request)
    {
        try
        {
            var routeInput = mapper.Map<DeleteDTOs.Shopping.DeleteWishlistRequest, DTOs.Shopping.DeleteWishlistInput>(request);

            await wishlists.DeleteAsync(GetActorId(), routeInput.WishlistId);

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

    /// <summary>Lists currently visible products saved in the wishlist.</summary>
    /// <param name="wishlistId">GUID of the wishlist.</param>
    /// <response code="200">Returns saved products.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The wishlist does not exist for this user.</response>
    /// <response code="500">The server could not retrieve wishlist items.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.WishlistItems)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Shopping.WishlistItemResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetItems([FromRoute] Guid wishlistId)
    {
        try
        {
            var serviceResult = await wishlists.GetItemsAsync(GetActorId(), wishlistId);
            var response = mapper.Map<IReadOnlyList<DTOs.Shopping.WishlistItem>, IReadOnlyList<ResponseDTOs.Get.Shopping.WishlistItemResponse>>(serviceResult);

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

    /// <summary>Adds a currently visible product to a user's wishlist.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <response code="200">The wishlist item was saved.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The wishlist or product does not exist.</response>
    /// <response code="500">The server could not save the wishlist item.</response>
    /// <returns>The operation result.</returns>
    [HttpPost(ApiRoutes.WishlistItemByProduct)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AddItem([FromRoute] PostDTOs.Shopping.WishlistAddItemRequest request)
    {
        try
        {
            var routeInput = mapper.Map<PostDTOs.Shopping.WishlistAddItemRequest, DTOs.Shopping.WishlistAddItemInput>(request);

            await wishlists.AddItemAsync(GetActorId(), routeInput.WishlistId, routeInput.ProductId);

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

    /// <summary>Updates a saved product quantity in a wishlist.</summary>
    /// <param name="wishlistId">GUID of the wishlist.</param>
    /// <param name="productId">GUID of the saved product.</param>
    /// <param name="request">The requested saved quantity.</param>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.WishlistItemByProduct)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateItemQuantity([FromRoute] Guid wishlistId, [FromRoute] Guid productId, [FromBody] PutDTOs.Shopping.UpdateWishlistItemQuantityRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Shopping.UpdateWishlistItemQuantityRequest, DTOs.Shopping.WishlistItemInput>(request);

            await wishlists.UpdateItemQuantityAsync(GetActorId(), wishlistId, productId, requestDto);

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

    /// <summary>Soft-deletes a product entry from a wishlist.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <response code="200">The product was removed from the wishlist.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The wishlist item does not exist.</response>
    /// <response code="500">The server could not remove the wishlist item.</response>
    /// <returns>The operation result.</returns>
    [HttpDelete(ApiRoutes.WishlistItemByProduct)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RemoveItem([FromRoute] DeleteDTOs.Shopping.WishlistRemoveItemRequest request)
    {
        try
        {
            var routeInput = mapper.Map<DeleteDTOs.Shopping.WishlistRemoveItemRequest, DTOs.Shopping.WishlistRemoveItemInput>(request);

            await wishlists.RemoveItemAsync(GetActorId(), routeInput.WishlistId, routeInput.ProductId);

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

    /// <summary>Pages the signed-in user's wishlists with server-side search and sorting.</summary>
    /// <param name="request">page (from 1), pageSize (1 to 100), query (name), sort (createdOn, name, reminderOn) and direction (asc or desc).</param>
    /// <response code="200">One page of wishlists with the total number of matches.</response>
    /// <response code="400">The page, page size, query, sort, direction or a filter is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="500">The server could not retrieve the page.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.WishlistPage)]
    [ProducesResponseType(typeof(ApiResponse<PageResult<ResponseDTOs.Get.Shopping.WishlistResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetPage([FromQuery] SortablePageRequest request)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await wishlists.GetPageAsync(GetActorId(), request);

            return CreateSuccessResponse(mapper.Map<PageResult<DTOs.Shopping.Wishlist>, PageResult<ResponseDTOs.Get.Shopping.WishlistResponse>>(serviceResult));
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

    /// <summary>Pages the currently visible products saved in one of the signed-in user's wishlists with server-side search and sorting.</summary>
    /// <param name="wishlistId">GUID of the wishlist.</param>
    /// <param name="request">page (from 1), pageSize (1 to 100), query (product name), sort (addedAt, name, price) and direction (asc or desc).</param>
    /// <response code="200">One page of saved products with the total number of matches.</response>
    /// <response code="400">The page, page size, query, sort, direction or a filter is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The wishlist does not exist for this user.</response>
    /// <response code="500">The server could not retrieve the page.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.WishlistItemsPage)]
    [ProducesResponseType(typeof(ApiResponse<PageResult<ResponseDTOs.Get.Shopping.WishlistItemResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetItemsPage([FromRoute] Guid wishlistId, [FromQuery] SortablePageRequest request)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await wishlists.GetItemsPageAsync(GetActorId(), wishlistId, request);

            return CreateSuccessResponse(mapper.Map<PageResult<DTOs.Shopping.WishlistItem>, PageResult<ResponseDTOs.Get.Shopping.WishlistItemResponse>>(serviceResult));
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
