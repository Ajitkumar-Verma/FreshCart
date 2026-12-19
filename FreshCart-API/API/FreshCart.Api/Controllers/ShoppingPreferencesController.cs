using AutoMapper;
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
/// <summary>Manages the customer's optional category-based shopping suggestions.</summary>
/// <param name="suggestions">Suggestions.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController, Authorize]
[Route(ApiRoutes.ShoppingPreferences)]
[ProducesResponseType(typeof(ApiResponse<object>), 400)]
[ProducesResponseType(typeof(ApiResponse<object>), 401)]
[ProducesResponseType(typeof(ApiResponse<object>), 500)]
public sealed class ShoppingPreferencesController(IShoppingSuggestionService suggestions, IErrorLocalizer localizer, ILogger<ShoppingPreferencesController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Reads the customer's explicit recommendation preference, defaulting to disabled.</summary>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Shopping.ShoppingPreferenceResponse>), 200)]
    public async Task<IActionResult> Get()
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await suggestions.GetAsync(Actor());
            var response = mapper.Map<DTOs.Shopping.ShoppingPreference, ResponseDTOs.Get.Shopping.ShoppingPreferenceResponse>(serviceResult);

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

    /// <summary>Saves the customer's explicit opt-in or opt-out.</summary>
    /// <param name="request">Recommendation preference.</param>
    /// <returns>The operation result.</returns>
    [HttpPut]
    [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
    public async Task<IActionResult> Set([FromBody] PutDTOs.Shopping.SetShoppingPreferenceRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Shopping.SetShoppingPreferenceRequest, DTOs.Shopping.ShoppingPreferenceInput>(request);

            await suggestions.SetAsync(Actor(), requestDto);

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

    /// <summary>Deletes the stored recommendation preference and returns to suggestions disabled.</summary>
    /// <returns>The operation result.</returns>
    [HttpDelete]
    [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
    public async Task<IActionResult> Delete()
    {
        try
        {
            await suggestions.DeleteAsync(Actor());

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

    /// <summary>Returns available public products in the opted-in customer's purchased categories.</summary>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.ShoppingSuggestions)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Catalog.ProductResponse>>), 200)]
    public async Task<IActionResult> Suggested()
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await suggestions.SuggestAsync(Actor());
            var response = mapper.Map<IReadOnlyList<DTOs.Catalog.Product>, IReadOnlyList<ResponseDTOs.Get.Catalog.ProductResponse>>(serviceResult);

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
