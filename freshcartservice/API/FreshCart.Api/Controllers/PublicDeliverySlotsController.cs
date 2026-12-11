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
[ApiController]
[AllowAnonymous]
[Route(ApiRoutes.DeliverySlotsPublic)]
public sealed class PublicDeliverySlotsController(IDeliveryConfigurationService delivery, IErrorLocalizer localizer, ILogger<PublicDeliverySlotsController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Lists dated delivery slots and their remaining order capacity for a branch.</summary>
    /// <param name="branchId">Branch GUID.</param>
    /// <param name="date">UTC service date.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Marketplace.DeliverySlotAvailabilityResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(Guid branchId, DateOnly date, CancellationToken cancellationToken)
    {
        try
        {
            var slots = await delivery.GetAvailableSlotsAsync(branchId, date, cancellationToken);

            return CreateSuccessResponse(mapper.Map<IReadOnlyList<DTOs.Marketplace.DeliverySlotAvailability>, IReadOnlyList<ResponseDTOs.Get.Marketplace.DeliverySlotAvailabilityResponse>>(mapper.Map<IReadOnlyList<Entities.Marketplace.DeliverySlotAvailability>, IReadOnlyList<DTOs.Marketplace.DeliverySlotAvailability>>(slots.Where(slot => slot.AvailableCapacity > 0).ToArray())));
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
