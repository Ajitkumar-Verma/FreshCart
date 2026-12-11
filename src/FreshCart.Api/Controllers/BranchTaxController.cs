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
/// <summary>Manages branch GST configuration under shop management authorization.</summary>
/// <param name="taxes">Taxes.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Authorize]
[Route(ApiRoutes.BranchTax)]
public sealed class BranchTaxController(ITaxService taxes, IErrorLocalizer localizer, ILogger<BranchTaxController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Reads branch GST settings for an authorized shop owner, manager or administrator.</summary>
    /// <param name="shopId">Selected shop.</param>
    /// <param name="branchId">Selected branch.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">GST settings returned.</response>
    /// <response code="400">Invalid GST settings.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Shop management permission required.</response>
    /// <response code="404">The resource does not exist.</response>
    /// <response code="500">Tax settings could not be processed.</response>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Tax.BranchTaxSettingsResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Get([FromRoute] Guid shopId, [FromRoute] Guid branchId, CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await taxes.GetBranchAsync(shopId, branchId, GetActorId(), cancellationToken);
            var details = mapper.Map<Entities.Tax.BranchTaxSettings, DTOs.Tax.BranchTaxSettings>(serviceResult);
            var response = mapper.Map<DTOs.Tax.BranchTaxSettings, ResponseDTOs.Get.Tax.BranchTaxSettingsResponse>(details);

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

    /// <summary>Saves branch GST settings for an authorized shop owner, manager or administrator.</summary>
    /// <param name="shopId">Selected shop.</param>
    /// <param name="branchId">Selected branch.</param>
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
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Tax.BranchTaxSettingsResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Set([FromRoute] Guid shopId, [FromRoute] Guid branchId, [FromBody] PutDTOs.Tax.SetBranchTaxRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Tax.SetBranchTaxRequest, DTOs.Tax.BranchTaxInput>(request);
            var requestValue = mapper.Map<DTOs.Tax.BranchTaxInput, Entities.Tax.BranchTaxConfiguration>(requestDto);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await taxes.SetBranchAsync(shopId, branchId, requestValue, GetActorId(), cancellationToken);
            var details = mapper.Map<Entities.Tax.BranchTaxSettings, DTOs.Tax.BranchTaxSettings>(serviceResult);
            var response = mapper.Map<DTOs.Tax.BranchTaxSettings, ResponseDTOs.Get.Tax.BranchTaxSettingsResponse>(details);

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
