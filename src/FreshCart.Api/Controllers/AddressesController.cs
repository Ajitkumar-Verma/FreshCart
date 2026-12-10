using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using Responses = FreshCart.Common.Responses;
using RequestModels = FreshCart.Common.Requests;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.IService.Shopping;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.Api.Controllers;
/// <summary>Manages delivery addresses for the authenticated customer.</summary>
/// <param name="addresses">Addresses.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Authorize]
[Route(ApiRoutes.Addresses)]
public sealed class AddressesController(IAddressService addresses, IErrorLocalizer localizer, ILogger<AddressesController> logger, MapsterMapper.IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Lists addresses belonging to the authenticated user.</summary>
    /// <param name="cancellationToken">Cancels the address query.</param>
    /// <response code="200">Returns the user's delivery addresses.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="500">The server could not retrieve addresses.</response>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<Responses.Get.Shopping.AddressResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        try
        {
            return CreateSuccessResponse(mapper.Map<IReadOnlyList<DTOs.Shopping.Address>, IReadOnlyList<Responses.Get.Shopping.AddressResponse>>(mapper.Map<IReadOnlyList<Entities.Shopping.Address>, IReadOnlyList<DTOs.Shopping.Address>>(await addresses.GetAllAsync(GetActorId(), cancellationToken))));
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

    /// <summary>Gets one delivery address belonging to the authenticated user.</summary>
    /// <param name="addressId">GUID of the address.</param>
    /// <param name="cancellationToken">Cancels the address query.</param>
    /// <response code="200">Returns the address.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The address does not exist for this user.</response>
    /// <response code="500">The server could not retrieve the address.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.AddressById)]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Shopping.AddressResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetById([FromRoute] Guid addressId, CancellationToken cancellationToken)
    {
        try
        {
            return CreateSuccessResponse(mapper.Map<DTOs.Shopping.Address, Responses.Get.Shopping.AddressResponse>(mapper.Map<Entities.Shopping.Address, DTOs.Shopping.Address>(await addresses.GetByIdAsync(GetActorId(), addressId, cancellationToken))));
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

    /// <summary>Creates a delivery address for the authenticated user.</summary>
    /// <param name="request">Recipient and delivery location fields.</param>
    /// <param name="cancellationToken">Cancels address creation.</param>
    /// <response code="201">The address was created.</response>
    /// <response code="400">The address fields are invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="500">The server could not create the address.</response>
    /// <returns>The operation result.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Shopping.AddressResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] RequestModels.Post.Shopping.CreateAddressRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<RequestModels.Post.Shopping.CreateAddressRequest, DTOs.Shopping.AddressInput>(request);

            var created = await addresses.CreateAsync(GetActorId(), requestDto, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { addressId = created.Id }, CreateSuccessEnvelope(mapper.Map<DTOs.Shopping.Address, Responses.Get.Shopping.AddressResponse>(mapper.Map<Entities.Shopping.Address, DTOs.Shopping.Address>(created)), StatusCodes.Status201Created));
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

    /// <summary>Updates an address belonging to the authenticated user.</summary>
    /// <param name="addressId">GUID of the address to update.</param>
    /// <param name="request">Updated recipient and delivery location fields.</param>
    /// <param name="cancellationToken">Cancels address update.</param>
    /// <response code="200">The address was updated.</response>
    /// <response code="400">The address fields are invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The address does not exist for this user.</response>
    /// <response code="500">The server could not update the address.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.AddressById)]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Shopping.AddressResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update([FromRoute] Guid addressId, [FromBody] RequestModels.Put.Shopping.UpdateAddressRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<RequestModels.Put.Shopping.UpdateAddressRequest, DTOs.Shopping.AddressInput>(request);

            return CreateSuccessResponse(mapper.Map<DTOs.Shopping.Address, Responses.Get.Shopping.AddressResponse>(mapper.Map<Entities.Shopping.Address, DTOs.Shopping.Address>(await addresses.UpdateAsync(GetActorId(), addressId, requestDto, cancellationToken))));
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

    /// <summary>Sets one of the user's addresses as the default delivery address.</summary>
    /// <param name="addressId">GUID of the address to make default.</param>
    /// <param name="cancellationToken">Cancels the default selection.</param>
    /// <response code="200">The default address was changed.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The address does not exist for this user.</response>
    /// <response code="500">The server could not update the default address.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.AddressDefault)]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Shopping.AddressResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SetDefault([FromRoute] Guid addressId, CancellationToken cancellationToken)
    {
        try
        {
            return CreateSuccessResponse(mapper.Map<DTOs.Shopping.Address, Responses.Get.Shopping.AddressResponse>(mapper.Map<Entities.Shopping.Address, DTOs.Shopping.Address>(await addresses.SetDefaultAsync(GetActorId(), addressId, cancellationToken))));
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

    /// <summary>Soft-deletes an address belonging to the authenticated user.</summary>
    /// <param name="addressId">GUID of the address to remove.</param>
    /// <param name="cancellationToken">Cancels address deletion.</param>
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
    public async Task<IActionResult> Delete([FromRoute] Guid addressId, CancellationToken cancellationToken)
    {
        try
        {
            await addresses.DeleteAsync(GetActorId(), addressId, cancellationToken);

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
