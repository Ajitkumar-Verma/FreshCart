using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.Common.Orders;
using FreshCart.IService.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreshCart.Api.Controllers;
/// <summary>Reports payment methods currently configured for checkout.</summary>
/// <param name="gateway">Gateway.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
[ApiController]
[Authorize]
[Route(ApiRoutes.PaymentOptions)]
public sealed class PaymentOptionsController(IRazorpayGateway gateway, IErrorLocalizer localizer, ILogger<PaymentOptionsController> logger) : ApiControllerBase(localizer, logger)
{
    /// <summary>Returns payment availability without exposing gateway credentials.</summary>
    /// <response code="200">Payment method availability.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="500">Availability could not be read.</response>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PaymentAvailability>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public IActionResult Get()
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            return CreateSuccessResponse(gateway.GetAvailability());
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
