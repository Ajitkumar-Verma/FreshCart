using GetDTOs = FreshCart.Common.Requests.Get;
using AutoMapper;
using DeleteDTOs = FreshCart.Common.Requests.Delete;
using DTOs = FreshCart.Common.Dto;
using ResponseDTOs = FreshCart.Common.Responses;
using PostDTOs = FreshCart.Common.Requests.Post;
using PutDTOs = FreshCart.Common.Requests.Put;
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
public sealed class DeliveryConfigurationController(IDeliveryConfigurationService delivery, IErrorLocalizer localizer, ILogger<DeliveryConfigurationController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Lists delivery zones configured for a managed branch.</summary>
    /// <param name="shopId">Shop GUID.</param>
    /// <param name="branchId">Branch GUID.</param>
    /// <response code="200">Returns branch zones.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Shop access denied.</response>
    /// <response code="404">Branch not found.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.BranchDeliveryZones)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Marketplace.DeliveryZoneResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetZones(Guid shopId, Guid branchId)
    {
        try
        {
            var serviceResult = await delivery.GetZonesForManagementAsync(shopId, branchId, GetActorId());
            var response = mapper.Map<IReadOnlyList<DTOs.Marketplace.DeliveryZone>, IReadOnlyList<ResponseDTOs.Get.Marketplace.DeliveryZoneResponse>>(serviceResult);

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

    /// <summary>Creates a delivery zone for a managed branch.</summary>
    /// <param name="shopId">Shop GUID.</param>
    /// <param name="branchId">Branch GUID.</param>
    /// <param name="request">Zone name, postal code, fee, and minimum order.</param>
    /// <response code="201">Zone created.</response>
    /// <response code="400">Zone data invalid.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Shop access denied.</response>
    /// <response code="404">Branch not found.</response>
    /// <returns>The operation result.</returns>
    [HttpPost(ApiRoutes.BranchDeliveryZones)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Marketplace.DeliveryZoneResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateZone(Guid shopId, Guid branchId, [FromBody] PostDTOs.Marketplace.CreateDeliveryZoneRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Marketplace.CreateDeliveryZoneRequest, DTOs.Marketplace.DeliveryZoneInput>(request);

            var created = await delivery.CreateZoneAsync(shopId, branchId, requestDto, GetActorId());

            return StatusCode(StatusCodes.Status201Created, CreateSuccessEnvelope(mapper.Map<DTOs.Marketplace.DeliveryZone, ResponseDTOs.Get.Marketplace.DeliveryZoneResponse>(created), StatusCodes.Status201Created));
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
    /// <response code="200">Zone updated.</response>
    /// <response code="400">Zone data invalid.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Shop access denied.</response>
    /// <response code="404">Zone not found.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.BranchDeliveryZoneById)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Marketplace.DeliveryZoneResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateZone(Guid shopId, Guid branchId, Guid zoneId, [FromBody] PutDTOs.Marketplace.UpdateDeliveryZoneRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Marketplace.UpdateDeliveryZoneRequest, DTOs.Marketplace.DeliveryZoneInput>(request);

            var serviceResult = await delivery.UpdateZoneAsync(shopId, branchId, zoneId, requestDto, GetActorId());
            var response = mapper.Map<DTOs.Marketplace.DeliveryZone, ResponseDTOs.Get.Marketplace.DeliveryZoneResponse>(serviceResult);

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

    /// <summary>Soft-deletes a delivery zone.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <response code="200">Zone deleted.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Shop access denied.</response>
    /// <response code="404">Zone not found.</response>
    /// <returns>The operation result.</returns>
    [HttpDelete(ApiRoutes.BranchDeliveryZoneById)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> DeleteZone([FromRoute] DeleteDTOs.Marketplace.DeleteDeliveryZoneRequest request)
    {
        try
        {
            var routeInput = mapper.Map<DeleteDTOs.Marketplace.DeleteDeliveryZoneRequest, DTOs.Marketplace.DeleteDeliveryZoneInput>(request);

            await delivery.DeleteZoneAsync(routeInput.ShopId, routeInput.BranchId, routeInput.ZoneId, GetActorId());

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
    /// <response code="200">Returns active slot templates.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Shop access denied.</response>
    /// <response code="404">Branch not found.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.BranchDeliverySlots)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Marketplace.DeliverySlotResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSlots(Guid shopId, Guid branchId)
    {
        try
        {
            var serviceResult = await delivery.GetSlotsAsync(shopId, branchId, GetActorId());
            var response = mapper.Map<IReadOnlyList<DTOs.Marketplace.DeliverySlot>, IReadOnlyList<ResponseDTOs.Get.Marketplace.DeliverySlotResponse>>(serviceResult);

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

    /// <summary>Creates a recurring slot template for a branch.</summary>
    /// <param name="shopId">Shop GUID.</param>
    /// <param name="branchId">Branch GUID.</param>
    /// <param name="request">Start/end times and slot capacity.</param>
    /// <response code="201">Slot template created.</response>
    /// <response code="400">Slot data invalid.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Shop access denied.</response>
    /// <response code="404">Branch not found.</response>
    /// <returns>The operation result.</returns>
    [HttpPost(ApiRoutes.BranchDeliverySlots)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Marketplace.DeliverySlotResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateSlot(Guid shopId, Guid branchId, [FromBody] PostDTOs.Marketplace.CreateDeliverySlotRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Marketplace.CreateDeliverySlotRequest, DTOs.Marketplace.DeliverySlotInput>(request);

            var created = await delivery.CreateSlotAsync(shopId, branchId, requestDto, GetActorId());

            return StatusCode(StatusCodes.Status201Created, CreateSuccessEnvelope(mapper.Map<DTOs.Marketplace.DeliverySlot, ResponseDTOs.Get.Marketplace.DeliverySlotResponse>(created), StatusCodes.Status201Created));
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
    /// <response code="200">Slot updated.</response>
    /// <response code="400">Slot data invalid.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Shop access denied.</response>
    /// <response code="404">Slot not found.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.BranchDeliverySlotById)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Marketplace.DeliverySlotResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateSlot(Guid shopId, Guid branchId, Guid slotId, [FromBody] PutDTOs.Marketplace.UpdateDeliverySlotRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Marketplace.UpdateDeliverySlotRequest, DTOs.Marketplace.DeliverySlotInput>(request);

            var serviceResult = await delivery.UpdateSlotAsync(shopId, branchId, slotId, requestDto, GetActorId());
            var response = mapper.Map<DTOs.Marketplace.DeliverySlot, ResponseDTOs.Get.Marketplace.DeliverySlotResponse>(serviceResult);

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

    /// <summary>Soft-deletes a recurring delivery slot template.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <response code="200">Slot deleted.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Shop access denied.</response>
    /// <response code="404">Slot not found.</response>
    /// <returns>The operation result.</returns>
    [HttpDelete(ApiRoutes.BranchDeliverySlotById)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> DeleteSlot([FromRoute] DeleteDTOs.Marketplace.DeleteDeliverySlotRequest request)
    {
        try
        {
            var routeInput = mapper.Map<DeleteDTOs.Marketplace.DeleteDeliverySlotRequest, DTOs.Marketplace.DeleteDeliverySlotInput>(request);

            await delivery.DeleteSlotAsync(routeInput.ShopId, routeInput.BranchId, routeInput.SlotId, GetActorId());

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

    /// <summary>Pages the delivery zones of a managed branch with search, status filter and sorting.</summary>
    /// <param name="shopId">Shop GUID.</param>
    /// <param name="branchId">Branch GUID.</param>
    /// <param name="request">page (from 1), pageSize (1 to 100), query (name or postal code), sort (name, postalCode, deliveryFee, minimumOrder, isActive), direction (asc or desc) and isActive.</param>
    /// <response code="200">Returns one page of branch zones with the total number of matches.</response>
    /// <response code="400">The page, page size, query, sort, direction or a filter is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Shop access denied.</response>
    /// <response code="500">Zones could not be read.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.BranchDeliveryZonePage)]
    [ProducesResponseType(typeof(ApiResponse<PageResult<ResponseDTOs.Get.Marketplace.DeliveryZoneResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetZonePage([FromRoute] Guid shopId, [FromRoute] Guid branchId, [FromQuery] GetDTOs.Validation.SearchActiveRequest request)
    {
        try
        {
            var requestDto = mapper.Map<GetDTOs.Validation.SearchActiveRequest, DTOs.Validation.ActivePageInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await delivery.GetZonePageAsync(shopId, branchId, requestDto, GetActorId());

            return CreateSuccessResponse(mapper.Map<PageResult<DTOs.Marketplace.DeliveryZone>, PageResult<ResponseDTOs.Get.Marketplace.DeliveryZoneResponse>>(serviceResult));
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

    /// <summary>Pages the delivery slots of a managed branch with search, status filter and sorting.</summary>
    /// <param name="shopId">Shop GUID.</param>
    /// <param name="branchId">Branch GUID.</param>
    /// <param name="request">page (from 1), pageSize (1 to 100), query (HH:mm start or end time), sort (startsAt, endsAt, capacity, isActive), direction (asc or desc) and isActive.</param>
    /// <response code="200">Returns one page of branch slots with the total number of matches.</response>
    /// <response code="400">The page, page size, query, sort, direction or a filter is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Shop access denied.</response>
    /// <response code="500">Slots could not be read.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.BranchDeliverySlotPage)]
    [ProducesResponseType(typeof(ApiResponse<PageResult<ResponseDTOs.Get.Marketplace.DeliverySlotResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetSlotPage([FromRoute] Guid shopId, [FromRoute] Guid branchId, [FromQuery] GetDTOs.Validation.SearchActiveRequest request)
    {
        try
        {
            var requestDto = mapper.Map<GetDTOs.Validation.SearchActiveRequest, DTOs.Validation.ActivePageInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await delivery.GetSlotPageAsync(shopId, branchId, requestDto, GetActorId());

            return CreateSuccessResponse(mapper.Map<PageResult<DTOs.Marketplace.DeliverySlot>, PageResult<ResponseDTOs.Get.Marketplace.DeliverySlotResponse>>(serviceResult));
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
