using AutoMapper;
using DTOs = FreshCart.Common.Dto;
using ResponseDTOs = FreshCart.Common.Responses;
using PostDTOs = FreshCart.Common.Requests.Post;
using PutDTOs = FreshCart.Common.Requests.Put;
using System.Security.Claims;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.IService.Shopping;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreshCart.Api.Controllers;
/// <summary>Configures opt-in shopping reminders that never place orders.</summary>
/// <param name="wishlists">Wishlists.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController, Authorize]
[Route(ApiRoutes.WishlistReminder)]
public sealed class WishlistRemindersController(IWishlistService wishlists, IErrorLocalizer localizer, ILogger<WishlistRemindersController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Sets or clears an owned wishlist reminder.</summary>
    /// <param name="wishlistId">Owned wishlist.</param>
    /// <param name="request">Reminder date and optional repeat interval.</param>
    /// <returns>The operation result.</returns>
    [HttpPut]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Shopping.WishlistResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Set([FromRoute] Guid wishlistId, [FromBody] PutDTOs.Shopping.SetWishlistReminderRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Shopping.SetWishlistReminderRequest, DTOs.Shopping.WishlistReminderInput>(request);

            var serviceResult = await wishlists.SetReminderAsync(Actor(), wishlistId, requestDto);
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

    /// <summary>Acknowledges the expected date, clearing or advancing the reminder without an order.</summary>
    /// <param name="wishlistId">Owned wishlist.</param>
    /// <param name="request">Reminder date being acknowledged.</param>
    /// <returns>The operation result.</returns>
    [HttpPost("complete")]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Shopping.WishlistResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Complete([FromRoute] Guid wishlistId, [FromBody] PostDTOs.Shopping.CompleteWishlistReminderRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Shopping.CompleteWishlistReminderRequest, DTOs.Shopping.WishlistReminderInput>(request);

            var serviceResult = await wishlists.CompleteReminderAsync(Actor(), wishlistId, requestDto);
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

    private Guid Actor()
    {
        return Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var id) ? id : throw new UnauthorizedAppException();
    }
}
