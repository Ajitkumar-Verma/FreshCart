using AutoMapper;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using ResponseDTOs = FreshCart.Common.Responses;
using PutDTOs = FreshCart.Common.Requests.Put;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.IService.Tax;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.Api.Controllers;
/// <summary>Manages product GST configuration under shop management authorization.</summary>
/// <param name="taxes">Taxes.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Authorize]
[Route(ApiRoutes.ProductTax)]
public sealed class ProductTaxController(ITaxService taxes, IErrorLocalizer localizer, ILogger<ProductTaxController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Reads product GST settings for an authorized shop owner, manager or administrator.</summary>
    /// <param name="productId">Selected product.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">GST settings returned.</response>
    /// <response code="400">Invalid GST settings.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Shop management permission required.</response>
    /// <response code="404">The resource does not exist.</response>
    /// <response code="500">Tax settings could not be processed.</response>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Tax.ProductTaxSettingsResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Get([FromRoute] Guid productId, CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await taxes.GetProductAsync(productId, GetActorId(), cancellationToken);
            var details = mapper.Map<Entities.Tax.ProductTaxSettings, DTOs.Tax.ProductTaxSettings>(serviceResult);
            var response = mapper.Map<DTOs.Tax.ProductTaxSettings, ResponseDTOs.Get.Tax.ProductTaxSettingsResponse>(details);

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

    /// <summary>Saves product GST settings for an authorized shop owner, manager or administrator.</summary>
    /// <param name="productId">Selected product.</param>
    /// <param name="request">Verified tax classification and seller settings.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">GST settings returned.</response>
    /// <response code="400">Invalid GST settings.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Shop management permission required.</response>
    /// <response code="404">The resource does not exist.</response>
    /// <response code="500">Tax settings could not be processed.</response>
    /// <returns>The operation result.</returns>
    [HttpPut]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Tax.ProductTaxSettingsResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Set([FromRoute] Guid productId, [FromBody] PutDTOs.Tax.SetProductTaxRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Tax.SetProductTaxRequest, DTOs.Tax.ProductTaxInput>(request);
            var requestValue = mapper.Map<DTOs.Tax.ProductTaxInput, Entities.Tax.ProductTaxConfiguration>(requestDto);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await taxes.SetProductAsync(productId, requestValue, GetActorId(), cancellationToken);
            var details = mapper.Map<Entities.Tax.ProductTaxSettings, DTOs.Tax.ProductTaxSettings>(serviceResult);
            var response = mapper.Map<DTOs.Tax.ProductTaxSettings, ResponseDTOs.Get.Tax.ProductTaxSettingsResponse>(details);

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
        return Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var id) ? id : throw new UnauthorizedAppException();
    }
}
