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
/// <summary>Manages the authenticated customer's shopping cart.</summary>
/// <param name="carts">Carts.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Authorize]
[Route(ApiRoutes.Cart)]
public sealed class CartController(ICartService carts, IErrorLocalizer localizer, ILogger<CartController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Returns the authenticated user's cart and current item totals.</summary>
    /// <param name="cancellationToken">Cancels the cart query.</param>
    /// <response code="200">Returns the user's cart.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="500">The server could not retrieve the cart.</response>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Shopping.CartResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        try
        {
            var serviceResult = await carts.GetAsync(GetActorId(), cancellationToken);
            var details = mapper.Map<Entities.Shopping.Cart, DTOs.Shopping.Cart>(serviceResult);
            var response = mapper.Map<DTOs.Shopping.Cart, ResponseDTOs.Get.Shopping.CartResponse>(details);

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

    /// <summary>Adds a quantity of a currently visible product variant to the cart.</summary>
    /// <param name="productVariantId">GUID of the sellable product variant.</param>
    /// <param name="request">The quantity to add.</param>
    /// <param name="cancellationToken">Cancels the cart update.</param>
    /// <response code="200">Returns the updated cart.</response>
    /// <response code="400">The quantity or variant is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The product variant is not publicly available.</response>
    /// <response code="500">The server could not update the cart.</response>
    /// <returns>The operation result.</returns>
    [HttpPost(ApiRoutes.CartItemByVariant)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Shopping.CartResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AddItem([FromRoute] Guid productVariantId, [FromBody] PostDTOs.Shopping.AddCartItemRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Shopping.AddCartItemRequest, DTOs.Shopping.CartItemInput>(request);

            var serviceResult = await carts.AddItemAsync(GetActorId(), productVariantId, requestDto, cancellationToken);
            var details = mapper.Map<Entities.Shopping.Cart, DTOs.Shopping.Cart>(serviceResult);
            var response = mapper.Map<DTOs.Shopping.Cart, ResponseDTOs.Get.Shopping.CartResponse>(details);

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

    /// <summary>Sets the quantity for one variant already in the cart.</summary>
    /// <param name="productVariantId">GUID of the product variant.</param>
    /// <param name="request">The replacement quantity.</param>
    /// <param name="cancellationToken">Cancels the cart update.</param>
    /// <response code="200">Returns the updated cart.</response>
    /// <response code="400">The quantity is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The cart item does not exist.</response>
    /// <response code="500">The server could not update the cart.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.CartItemByVariant)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Shopping.CartResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateItem([FromRoute] Guid productVariantId, [FromBody] PutDTOs.Shopping.UpdateCartItemRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Shopping.UpdateCartItemRequest, DTOs.Shopping.CartItemInput>(request);

            var serviceResult = await carts.UpdateItemAsync(GetActorId(), productVariantId, requestDto, cancellationToken);
            var details = mapper.Map<Entities.Shopping.Cart, DTOs.Shopping.Cart>(serviceResult);
            var response = mapper.Map<DTOs.Shopping.Cart, ResponseDTOs.Get.Shopping.CartResponse>(details);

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

    /// <summary>Soft-deletes a product variant from the cart.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <param name="cancellationToken">Cancels the cart update.</param>
    /// <response code="200">Returns the updated cart.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The cart item does not exist.</response>
    /// <response code="500">The server could not update the cart.</response>
    /// <returns>The operation result.</returns>
    [HttpDelete(ApiRoutes.CartItemByVariant)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Shopping.CartResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RemoveItem([FromRoute] DeleteDTOs.Shopping.CartRemoveItemRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var routeInput = mapper.Map<DeleteDTOs.Shopping.CartRemoveItemRequest, DTOs.Shopping.CartRemoveItemInput>(request);

            var serviceResult = await carts.RemoveItemAsync(GetActorId(), routeInput.ProductVariantId, cancellationToken);
            var details = mapper.Map<Entities.Shopping.Cart, DTOs.Shopping.Cart>(serviceResult);
            var response = mapper.Map<DTOs.Shopping.Cart, ResponseDTOs.Get.Shopping.CartResponse>(details);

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
