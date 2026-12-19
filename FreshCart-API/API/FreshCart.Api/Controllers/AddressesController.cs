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
using FreshCart.IService.Shopping;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using GetDTOs = FreshCart.Common.Requests.Get;

namespace FreshCart.Api.Controllers;
/// <summary>Manages delivery addresses for the authenticated customer.</summary>
/// <param name="addresses">Addresses.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Authorize]
[Route(ApiRoutes.Addresses)]
public sealed class AddressesController(IAddressService addresses, IErrorLocalizer localizer, ILogger<AddressesController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Lists addresses belonging to the authenticated user.</summary>
    /// <response code="200">Returns the user's delivery addresses.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="500">The server could not retrieve addresses.</response>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Shopping.AddressResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var serviceResult = await addresses.GetAllAsync(GetActorId());
            var response = mapper.Map<IReadOnlyList<DTOs.Shopping.Address>, IReadOnlyList<ResponseDTOs.Get.Shopping.AddressResponse>>(serviceResult);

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

    /// <summary>Gets one delivery address belonging to the authenticated user.</summary>
    /// <param name="addressId">GUID of the address.</param>
    /// <response code="200">Returns the address.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The address does not exist for this user.</response>
    /// <response code="500">The server could not retrieve the address.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.AddressById)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Shopping.AddressResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetById([FromRoute] Guid addressId)
    {
        try
        {
            var serviceResult = await addresses.GetByIdAsync(GetActorId(), addressId);
            var response = mapper.Map<DTOs.Shopping.Address, ResponseDTOs.Get.Shopping.AddressResponse>(serviceResult);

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

    /// <summary>Creates a delivery address for the authenticated user.</summary>
    /// <param name="request">Recipient and delivery location fields.</param>
    /// <response code="201">The address was created.</response>
    /// <response code="400">The address fields are invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="500">The server could not create the address.</response>
    /// <returns>The operation result.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Shopping.AddressResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] PostDTOs.Shopping.CreateAddressRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Shopping.CreateAddressRequest, DTOs.Shopping.AddressInput>(request);

            var created = await addresses.CreateAsync(GetActorId(), requestDto);

            return CreatedAtAction(nameof(GetById), new { addressId = created.Id }, CreateSuccessEnvelope(mapper.Map<DTOs.Shopping.Address, ResponseDTOs.Get.Shopping.AddressResponse>(created), StatusCodes.Status201Created));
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

    /// <summary>Updates an address belonging to the authenticated user.</summary>
    /// <param name="addressId">GUID of the address to update.</param>
    /// <param name="request">Updated recipient and delivery location fields.</param>
    /// <response code="200">The address was updated.</response>
    /// <response code="400">The address fields are invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The address does not exist for this user.</response>
    /// <response code="500">The server could not update the address.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.AddressById)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Shopping.AddressResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update([FromRoute] Guid addressId, [FromBody] PutDTOs.Shopping.UpdateAddressRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Shopping.UpdateAddressRequest, DTOs.Shopping.AddressInput>(request);

            var serviceResult = await addresses.UpdateAsync(GetActorId(), addressId, requestDto);
            var response = mapper.Map<DTOs.Shopping.Address, ResponseDTOs.Get.Shopping.AddressResponse>(serviceResult);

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

    /// <summary>Sets one of the user's addresses as the default delivery address.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <response code="200">The default address was changed.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The address does not exist for this user.</response>
    /// <response code="500">The server could not update the default address.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.AddressDefault)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Shopping.AddressResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SetDefault([FromRoute] PutDTOs.Shopping.SetDefaultAddressRequest request)
    {
        try
        {
            var routeInput = mapper.Map<PutDTOs.Shopping.SetDefaultAddressRequest, DTOs.Shopping.SetDefaultAddressInput>(request);

            var serviceResult = await addresses.SetDefaultAsync(GetActorId(), routeInput.AddressId);
            var response = mapper.Map<DTOs.Shopping.Address, ResponseDTOs.Get.Shopping.AddressResponse>(serviceResult);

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

    /// <summary>Soft-deletes an address belonging to the authenticated user.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <response code="200">The address was soft-deleted.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The address does not exist for this user.</response>
    /// <response code="500">The server could not delete the address.</response>
    /// <returns>The operation result.</returns>
    [HttpDelete(ApiRoutes.AddressById)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([FromRoute] DeleteDTOs.Shopping.DeleteAddressRequest request)
    {
        try
        {
            var routeInput = mapper.Map<DeleteDTOs.Shopping.DeleteAddressRequest, DTOs.Shopping.DeleteAddressInput>(request);

            await addresses.DeleteAsync(GetActorId(), routeInput.AddressId);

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

    private Guid GetActorId()
    {
        var subject = User.FindFirstValue(TokenClaimNames.Subject);

        return Guid.TryParse(subject, out var actorId) ? actorId : throw new UnauthorizedAppException();
    }

    /// <summary>Pages the signed-in user's active delivery addresses with server-side search and sorting.</summary>
    /// <param name="request">page (from 1), pageSize (1 to 100), query (label, recipient, street, city, postal code or phone), sort (default, label, recipient, city, postalCode) and direction (asc or desc).</param>
    /// <response code="200">One page of addresses with the total number of matches.</response>
    /// <response code="400">The page, page size, query, sort, direction or a filter is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="500">The server could not retrieve the page.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.AddressPage)]
    [ProducesResponseType(typeof(ApiResponse<PageResult<ResponseDTOs.Get.Shopping.AddressResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetPage([FromQuery] SortablePageRequest request)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await addresses.GetPageAsync(GetActorId(), request);

            return CreateSuccessResponse(mapper.Map<PageResult<DTOs.Shopping.Address>, PageResult<ResponseDTOs.Get.Shopping.AddressResponse>>(serviceResult));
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
