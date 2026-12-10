using System.Security.Claims;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.Common.Shopping;
using FreshCart.IService.Shopping;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreshCart.Api.Controllers;
/// <summary>Configures opt-in shopping reminders that never place orders.</summary>
/// <param name="wishlists">Wishlists.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
[ApiController, Authorize]
[Route(ApiRoutes.WishlistReminder)]
public sealed class WishlistRemindersController(IWishlistService wishlists, IErrorLocalizer localizer, ILogger<WishlistRemindersController> logger) : ApiControllerBase(localizer, logger)
{
    /// <summary>Sets or clears an owned wishlist reminder.</summary>
    /// <param name="wishlistId">Owned wishlist.</param>
    /// <param name="request">Reminder date and optional repeat interval.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    /// <returns>The operation result.</returns>
    [HttpPut]
    [ProducesResponseType(typeof(ApiResponse<Wishlist>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Set([FromRoute] Guid wishlistId, [FromBody] WishlistReminderRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return CreateSuccessResponse(await wishlists.SetReminderAsync(Actor(), wishlistId, request, cancellationToken));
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

    /// <summary>Acknowledges the expected date, clearing or advancing the reminder without an order.</summary>
    /// <param name="wishlistId">Owned wishlist.</param>
    /// <param name="request">Reminder date being acknowledged.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    /// <returns>The operation result.</returns>
    [HttpPost("complete")]
    [ProducesResponseType(typeof(ApiResponse<Wishlist>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Complete([FromRoute] Guid wishlistId, [FromBody] WishlistReminderRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return CreateSuccessResponse(await wishlists.CompleteReminderAsync(Actor(), wishlistId, request, cancellationToken));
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
