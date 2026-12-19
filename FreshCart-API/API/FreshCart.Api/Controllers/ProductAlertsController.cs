using AutoMapper;
using DeleteDTOs = FreshCart.Common.Requests.Delete;
using DTOs = FreshCart.Common.Dto;
using ResponseDTOs = FreshCart.Common.Responses;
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
/// <summary>Manages customer-owned opt-in stock and price notifications.</summary>
/// <param name="alerts">Alerts.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController, Authorize]
[Route(ApiRoutes.ProductAlerts)]
[ProducesResponseType(typeof(ApiResponse<object>), 400)]
[ProducesResponseType(typeof(ApiResponse<object>), 401)]
[ProducesResponseType(typeof(ApiResponse<object>), 404)]
[ProducesResponseType(typeof(ApiResponse<object>), 409)]
[ProducesResponseType(typeof(ApiResponse<object>), 500)]
public sealed class ProductAlertsController(IProductAlertService alerts, IErrorLocalizer localizer, ILogger<ProductAlertsController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Lists the customer's subscriptions and current public product state.</summary>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Shopping.ProductAlertResponse>>), 200)]
    public async Task<IActionResult> Get()
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await alerts.GetMineAsync(Actor());
            var response = mapper.Map<IReadOnlyList<DTOs.Shopping.ProductAlert>, IReadOnlyList<ResponseDTOs.Get.Shopping.ProductAlertResponse>>(serviceResult);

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

    /// <summary>Sets opt-in preferences for an active public pack or disables both alert types.</summary>
    /// <param name="variantId">Public product pack.</param>
    /// <param name="request">Stock and price preferences.</param>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.ProductAlertVariant)]
    [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
    public async Task<IActionResult> Set([FromRoute] Guid variantId, [FromBody] PutDTOs.Shopping.SetProductAlertRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Shopping.SetProductAlertRequest, DTOs.Shopping.ProductAlertInput>(request);

            await alerts.SetAsync(Actor(), variantId, requestDto);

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

    /// <summary>Removes one owned subscription even if its product is no longer listed.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <returns>The operation result.</returns>
    [HttpDelete(ApiRoutes.ProductAlertVariant)]
    [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
    public async Task<IActionResult> Delete([FromRoute] DeleteDTOs.Shopping.DeleteProductAlertRequest request)
    {
        try
        {
            var routeInput = mapper.Map<DeleteDTOs.Shopping.DeleteProductAlertRequest, DTOs.Shopping.DeleteProductAlertInput>(request);

            await alerts.DeleteAsync(Actor(), routeInput.VariantId);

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

    /// <summary>Deletes all of the customer's alert preferences.</summary>
    /// <returns>The operation result.</returns>
    [HttpDelete]
    [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
    public async Task<IActionResult> DeleteAll()
    {
        try
        {
            await alerts.DeleteAllAsync(Actor());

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

    private Guid Actor()
    {
        return Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var id) ? id : throw new UnauthorizedAppException();
    }
}
