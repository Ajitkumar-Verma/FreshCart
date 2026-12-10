using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using Responses = FreshCart.Common.Responses;
using RequestModels = FreshCart.Common.Requests;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.Common.Marketplace;
using FreshCart.IService.Marketplace;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.Api.Controllers;
/// <summary>Manages shop delivery coverage and recurring slot templates.</summary>
/// <param name="delivery">Delivery.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
[Route(ApiRoutes.ShopBranchRoute)]
public sealed class DeliveryConfigurationController(IDeliveryConfigurationService delivery, IErrorLocalizer localizer, ILogger<DeliveryConfigurationController> logger, MapsterMapper.IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Lists delivery zones configured for a managed branch.</summary>
    /// <param name="shopId">Shop GUID.</param>
    /// <param name="branchId">Branch GUID.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Returns branch zones.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Shop access denied.</response>
    /// <response code="404">Branch not found.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.BranchDeliveryZones)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<Responses.Get.Marketplace.DeliveryZoneResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetZones(Guid shopId, Guid branchId, CancellationToken cancellationToken)
    {
        try
        {
            return CreateSuccessResponse(mapper.Map<IReadOnlyList<DTOs.Marketplace.DeliveryZone>, IReadOnlyList<Responses.Get.Marketplace.DeliveryZoneResponse>>(mapper.Map<IReadOnlyList<Entities.Marketplace.DeliveryZone>, IReadOnlyList<DTOs.Marketplace.DeliveryZone>>(await delivery.GetZonesForManagementAsync(shopId, branchId, GetActorId(), cancellationToken))));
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

    /// <summary>Creates a delivery zone for a managed branch.</summary>
    /// <param name="shopId">Shop GUID.</param>
    /// <param name="branchId">Branch GUID.</param>
    /// <param name="request">Zone name, postal code, fee, and minimum order.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="201">Zone created.</response>
    /// <response code="400">Zone data invalid.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Shop access denied.</response>
    /// <response code="404">Branch not found.</response>
    /// <returns>The operation result.</returns>
    [HttpPost(ApiRoutes.BranchDeliveryZones)]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Marketplace.DeliveryZoneResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateZone(Guid shopId, Guid branchId, [FromBody] RequestModels.Post.Marketplace.CreateZoneDeliveryZoneRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<RequestModels.Post.Marketplace.CreateZoneDeliveryZoneRequest, DTOs.Marketplace.DeliveryZoneInput>(request);

            var created = await delivery.CreateZoneAsync(shopId, branchId, requestDto, GetActorId(), cancellationToken);

            return StatusCode(StatusCodes.Status201Created, CreateSuccessEnvelope(mapper.Map<DTOs.Marketplace.DeliveryZone, Responses.Get.Marketplace.DeliveryZoneResponse>(mapper.Map<Entities.Marketplace.DeliveryZone, DTOs.Marketplace.DeliveryZone>(created)), StatusCodes.Status201Created));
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

    /// <summary>Updates a delivery zone.</summary>
    /// <param name="shopId">Shop GUID.</param>
    /// <param name="branchId">Branch GUID.</param>
    /// <param name="zoneId">Zone GUID.</param>
    /// <param name="request">Updated zone details.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Zone updated.</response>
    /// <response code="400">Zone data invalid.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Shop access denied.</response>
    /// <response code="404">Zone not found.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.BranchDeliveryZoneById)]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Marketplace.DeliveryZoneResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateZone(Guid shopId, Guid branchId, Guid zoneId, [FromBody] RequestModels.Put.Marketplace.UpdateZoneDeliveryZoneRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<RequestModels.Put.Marketplace.UpdateZoneDeliveryZoneRequest, DTOs.Marketplace.DeliveryZoneInput>(request);

            return CreateSuccessResponse(mapper.Map<DTOs.Marketplace.DeliveryZone, Responses.Get.Marketplace.DeliveryZoneResponse>(mapper.Map<Entities.Marketplace.DeliveryZone, DTOs.Marketplace.DeliveryZone>(await delivery.UpdateZoneAsync(shopId, branchId, zoneId, requestDto, GetActorId(), cancellationToken))));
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

    /// <summary>Soft-deletes a delivery zone.</summary>
    /// <param name="shopId">Shop GUID.</param>
    /// <param name="branchId">Branch GUID.</param>
    /// <param name="zoneId">Zone GUID.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Zone deleted.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Shop access denied.</response>
    /// <response code="404">Zone not found.</response>
    /// <returns>The operation result.</returns>
    [HttpDelete(ApiRoutes.BranchDeliveryZoneById)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> DeleteZone(Guid shopId, Guid branchId, Guid zoneId, CancellationToken cancellationToken)
    {
        try
        {
            await delivery.DeleteZoneAsync(shopId, branchId, zoneId, GetActorId(), cancellationToken);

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

    /// <summary>Lists recurring delivery slot templates for a branch.</summary>
    /// <param name="shopId">Shop GUID.</param>
    /// <param name="branchId">Branch GUID.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Returns active slot templates.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Shop access denied.</response>
    /// <response code="404">Branch not found.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.BranchDeliverySlots)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<Responses.Get.Marketplace.DeliverySlotResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSlots(Guid shopId, Guid branchId, CancellationToken cancellationToken)
    {
        try
        {
            return CreateSuccessResponse(mapper.Map<IReadOnlyList<DTOs.Marketplace.DeliverySlot>, IReadOnlyList<Responses.Get.Marketplace.DeliverySlotResponse>>(mapper.Map<IReadOnlyList<Entities.Marketplace.DeliverySlot>, IReadOnlyList<DTOs.Marketplace.DeliverySlot>>(await delivery.GetSlotsAsync(shopId, branchId, GetActorId(), cancellationToken))));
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

    /// <summary>Creates a recurring slot template for a branch.</summary>
    /// <param name="shopId">Shop GUID.</param>
    /// <param name="branchId">Branch GUID.</param>
    /// <param name="request">Start/end times and slot capacity.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="201">Slot template created.</response>
    /// <response code="400">Slot data invalid.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Shop access denied.</response>
    /// <response code="404">Branch not found.</response>
    /// <returns>The operation result.</returns>
    [HttpPost(ApiRoutes.BranchDeliverySlots)]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Marketplace.DeliverySlotResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateSlot(Guid shopId, Guid branchId, [FromBody] RequestModels.Post.Marketplace.CreateSlotDeliverySlotRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<RequestModels.Post.Marketplace.CreateSlotDeliverySlotRequest, DTOs.Marketplace.DeliverySlotInput>(request);

            var created = await delivery.CreateSlotAsync(shopId, branchId, requestDto, GetActorId(), cancellationToken);

            return StatusCode(StatusCodes.Status201Created, CreateSuccessEnvelope(mapper.Map<DTOs.Marketplace.DeliverySlot, Responses.Get.Marketplace.DeliverySlotResponse>(mapper.Map<Entities.Marketplace.DeliverySlot, DTOs.Marketplace.DeliverySlot>(created)), StatusCodes.Status201Created));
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

    /// <summary>Updates a recurring delivery slot template.</summary>
    /// <param name="shopId">Shop GUID.</param>
    /// <param name="branchId">Branch GUID.</param>
    /// <param name="slotId">Delivery slot GUID.</param>
    /// <param name="request">Updated slot details.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Slot updated.</response>
    /// <response code="400">Slot data invalid.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Shop access denied.</response>
    /// <response code="404">Slot not found.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.BranchDeliverySlotById)]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Marketplace.DeliverySlotResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateSlot(Guid shopId, Guid branchId, Guid slotId, [FromBody] RequestModels.Put.Marketplace.UpdateSlotDeliverySlotRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<RequestModels.Put.Marketplace.UpdateSlotDeliverySlotRequest, DTOs.Marketplace.DeliverySlotInput>(request);

            return CreateSuccessResponse(mapper.Map<DTOs.Marketplace.DeliverySlot, Responses.Get.Marketplace.DeliverySlotResponse>(mapper.Map<Entities.Marketplace.DeliverySlot, DTOs.Marketplace.DeliverySlot>(await delivery.UpdateSlotAsync(shopId, branchId, slotId, requestDto, GetActorId(), cancellationToken))));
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

    /// <summary>Soft-deletes a recurring delivery slot template.</summary>
    /// <param name="shopId">Shop GUID.</param>
    /// <param name="branchId">Branch GUID.</param>
    /// <param name="slotId">Delivery slot GUID.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Slot deleted.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Shop access denied.</response>
    /// <response code="404">Slot not found.</response>
    /// <returns>The operation result.</returns>
    [HttpDelete(ApiRoutes.BranchDeliverySlotById)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> DeleteSlot(Guid shopId, Guid branchId, Guid slotId, CancellationToken cancellationToken)
    {
        try
        {
            await delivery.DeleteSlotAsync(shopId, branchId, slotId, GetActorId(), cancellationToken);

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

    private Guid GetActorId()
    {
        var subject = User.FindFirstValue(TokenClaimNames.Subject);

        return Guid.TryParse(subject, out var actorId) ? actorId : throw new UnauthorizedAppException();
    }
}
