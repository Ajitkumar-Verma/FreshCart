using AutoMapper;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using ResponseDTOs = FreshCart.Common.Responses;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.Common.Marketplace;
using FreshCart.IService.Marketplace;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreshCart.Api.Controllers;
/// <summary>Finds delivery coverage for a customer postal code.</summary>
/// <param name="delivery">Delivery.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Route(ApiRoutes.DeliveryZonesPublic)]
public sealed class DeliveryZonesController(IDeliveryConfigurationService delivery, IErrorLocalizer localizer, ILogger<DeliveryZonesController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Lists approved shop zones that serve the supplied postal code.</summary>
    /// <param name="postalCode">Postal code to check.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Returns matching delivery zones.</response>
    /// <response code="400">Postal code is invalid.</response>
    /// <response code="500">Coverage could not be retrieved.</response>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Marketplace.DeliveryZoneResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByPostalCode([FromQuery] string postalCode, CancellationToken cancellationToken)
    {
        try
        {
            var serviceResult = await delivery.GetZonesByPostalCodeAsync(postalCode, cancellationToken);
            var details = mapper.Map<IReadOnlyList<Entities.Marketplace.DeliveryZone>, IReadOnlyList<DTOs.Marketplace.DeliveryZone>>(serviceResult);
            var response = mapper.Map<IReadOnlyList<DTOs.Marketplace.DeliveryZone>, IReadOnlyList<ResponseDTOs.Get.Marketplace.DeliveryZoneResponse>>(details);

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
}
