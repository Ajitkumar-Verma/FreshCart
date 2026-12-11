using AutoMapper;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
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
    /// <param name="cancellationToken">Request cancellation.</param>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Shopping.ShoppingPreferenceResponse>), 200)]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await suggestions.GetAsync(Actor(), cancellationToken);
            var details = mapper.Map<Entities.Shopping.ShoppingPreference, DTOs.Shopping.ShoppingPreference>(serviceResult);
            var response = mapper.Map<DTOs.Shopping.ShoppingPreference, ResponseDTOs.Get.Shopping.ShoppingPreferenceResponse>(details);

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

    /// <summary>Saves the customer's explicit opt-in or opt-out.</summary>
    /// <param name="request">Recommendation preference.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    /// <returns>The operation result.</returns>
    [HttpPut]
    [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
    public async Task<IActionResult> Set([FromBody] PutDTOs.Shopping.SetShoppingPreferenceRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Shopping.SetShoppingPreferenceRequest, DTOs.Shopping.ShoppingPreferenceInput>(request);
            var requestValue = mapper.Map<DTOs.Shopping.ShoppingPreferenceInput, Entities.Shopping.ShoppingPreference>(requestDto);

            await suggestions.SetAsync(Actor(), requestValue, cancellationToken);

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

    /// <summary>Deletes the stored recommendation preference and returns to suggestions disabled.</summary>
    /// <param name="cancellationToken">Request cancellation.</param>
    /// <returns>The operation result.</returns>
    [HttpDelete]
    [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
    public async Task<IActionResult> Delete(CancellationToken cancellationToken)
    {
        try
        {
            await suggestions.DeleteAsync(Actor(), cancellationToken);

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

    /// <summary>Returns available public products in the opted-in customer's purchased categories.</summary>
    /// <param name="cancellationToken">Request cancellation.</param>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.ShoppingSuggestions)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Catalog.ProductResponse>>), 200)]
    public async Task<IActionResult> Suggested(CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await suggestions.SuggestAsync(Actor(), cancellationToken);
            var details = mapper.Map<IReadOnlyList<Entities.Catalog.Product>, IReadOnlyList<DTOs.Catalog.Product>>(serviceResult);
            var response = mapper.Map<IReadOnlyList<DTOs.Catalog.Product>, IReadOnlyList<ResponseDTOs.Get.Catalog.ProductResponse>>(details);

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

    private Guid Actor()
    {
        return Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var id) ? id : throw new UnauthorizedAppException();
    }
}
