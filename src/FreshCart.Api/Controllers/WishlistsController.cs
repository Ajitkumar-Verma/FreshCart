using AutoMapper;
using DeleteDTOs = FreshCart.Common.Requests.Delete;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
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
    /// <param name="cancellationToken">Cancels the wishlist query.</param>
    /// <response code="200">Returns the user's wishlists.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="500">The server could not retrieve wishlists.</response>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Shopping.WishlistResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        try
        {
            var serviceResult = await wishlists.GetAllAsync(GetActorId(), cancellationToken);
            var details = mapper.Map<IReadOnlyList<Entities.Shopping.Wishlist>, IReadOnlyList<DTOs.Shopping.Wishlist>>(serviceResult);
            var response = mapper.Map<IReadOnlyList<DTOs.Shopping.Wishlist>, IReadOnlyList<ResponseDTOs.Get.Shopping.WishlistResponse>>(details);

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

    /// <summary>Creates a named wishlist.</summary>
    /// <param name="request">The wishlist name.</param>
    /// <param name="cancellationToken">Cancels wishlist creation.</param>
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
    public async Task<IActionResult> Create([FromBody] PostDTOs.Shopping.CreateWishlistRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Shopping.CreateWishlistRequest, DTOs.Shopping.WishlistInput>(request);

            var created = await wishlists.CreateAsync(GetActorId(), requestDto, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { wishlistId = created.Id }, CreateSuccessEnvelope(mapper.Map<DTOs.Shopping.Wishlist, ResponseDTOs.Get.Shopping.WishlistResponse>(mapper.Map<Entities.Shopping.Wishlist, DTOs.Shopping.Wishlist>(created)), StatusCodes.Status201Created));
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

    /// <summary>Gets one wishlist owned by the authenticated user.</summary>
    /// <param name="wishlistId">GUID of the wishlist.</param>
    /// <param name="cancellationToken">Cancels the wishlist query.</param>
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
    public async Task<IActionResult> GetById([FromRoute] Guid wishlistId, CancellationToken cancellationToken)
    {
        try
        {
            var serviceResult = await wishlists.GetByIdAsync(GetActorId(), wishlistId, cancellationToken);
            var details = mapper.Map<Entities.Shopping.Wishlist, DTOs.Shopping.Wishlist>(serviceResult);
            var response = mapper.Map<DTOs.Shopping.Wishlist, ResponseDTOs.Get.Shopping.WishlistResponse>(details);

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

    /// <summary>Renames a wishlist owned by the authenticated user.</summary>
    /// <param name="wishlistId">GUID of the wishlist to rename.</param>
    /// <param name="request">The new wishlist name.</param>
    /// <param name="cancellationToken">Cancels the update.</param>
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
    public async Task<IActionResult> Update([FromRoute] Guid wishlistId, [FromBody] PutDTOs.Shopping.UpdateWishlistRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Shopping.UpdateWishlistRequest, DTOs.Shopping.WishlistInput>(request);

            var serviceResult = await wishlists.UpdateAsync(GetActorId(), wishlistId, requestDto, cancellationToken);
            var details = mapper.Map<Entities.Shopping.Wishlist, DTOs.Shopping.Wishlist>(serviceResult);
            var response = mapper.Map<DTOs.Shopping.Wishlist, ResponseDTOs.Get.Shopping.WishlistResponse>(details);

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

    /// <summary>Soft-deletes a wishlist owned by the authenticated user.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <param name="cancellationToken">Cancels deletion.</param>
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
    public async Task<IActionResult> Delete([FromRoute] DeleteDTOs.Shopping.DeleteWishlistRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var routeInput = mapper.Map<DeleteDTOs.Shopping.DeleteWishlistRequest, DTOs.Shopping.DeleteWishlistInput>(request);

            await wishlists.DeleteAsync(GetActorId(), routeInput.WishlistId, cancellationToken);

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

    /// <summary>Lists currently visible products saved in the wishlist.</summary>
    /// <param name="wishlistId">GUID of the wishlist.</param>
    /// <param name="cancellationToken">Cancels the wishlist item query.</param>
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
    public async Task<IActionResult> GetItems([FromRoute] Guid wishlistId, CancellationToken cancellationToken)
    {
        try
        {
            var serviceResult = await wishlists.GetItemsAsync(GetActorId(), wishlistId, cancellationToken);
            var details = mapper.Map<IReadOnlyList<Entities.Shopping.WishlistItem>, IReadOnlyList<DTOs.Shopping.WishlistItem>>(serviceResult);
            var response = mapper.Map<IReadOnlyList<DTOs.Shopping.WishlistItem>, IReadOnlyList<ResponseDTOs.Get.Shopping.WishlistItemResponse>>(details);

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

    /// <summary>Adds a currently visible product to a user's wishlist.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <param name="cancellationToken">Cancels the wishlist update.</param>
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
    public async Task<IActionResult> AddItem([FromRoute] PostDTOs.Shopping.WishlistAddItemRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var routeInput = mapper.Map<PostDTOs.Shopping.WishlistAddItemRequest, DTOs.Shopping.WishlistAddItemInput>(request);

            await wishlists.AddItemAsync(GetActorId(), routeInput.WishlistId, routeInput.ProductId, cancellationToken);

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

    /// <summary>Updates a saved product quantity in a wishlist.</summary>
    /// <param name="wishlistId">GUID of the wishlist.</param>
    /// <param name="productId">GUID of the saved product.</param>
    /// <param name="request">The requested saved quantity.</param>
    /// <param name="cancellationToken">Cancels the update.</param>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.WishlistItemByProduct)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateItemQuantity([FromRoute] Guid wishlistId, [FromRoute] Guid productId, [FromBody] PutDTOs.Shopping.UpdateWishlistItemQuantityRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Shopping.UpdateWishlistItemQuantityRequest, DTOs.Shopping.WishlistItemInput>(request);

            await wishlists.UpdateItemQuantityAsync(GetActorId(), wishlistId, productId, requestDto, cancellationToken);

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

    /// <summary>Soft-deletes a product entry from a wishlist.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <param name="cancellationToken">Cancels the wishlist update.</param>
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
    public async Task<IActionResult> RemoveItem([FromRoute] DeleteDTOs.Shopping.WishlistRemoveItemRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var routeInput = mapper.Map<DeleteDTOs.Shopping.WishlistRemoveItemRequest, DTOs.Shopping.WishlistRemoveItemInput>(request);

            await wishlists.RemoveItemAsync(GetActorId(), routeInput.WishlistId, routeInput.ProductId, cancellationToken);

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
