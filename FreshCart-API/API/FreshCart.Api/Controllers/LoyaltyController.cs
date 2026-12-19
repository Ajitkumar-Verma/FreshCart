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
using GetDTOs = FreshCart.Common.Requests.Get;

namespace FreshCart.Api.Controllers;
/// <summary>Provides customer rewards and explicit seller participation.</summary>
/// <param name="loyalty">Loyalty.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController, Authorize]
[ProducesResponseType(typeof(ApiResponse<object>), 400)]
[ProducesResponseType(typeof(ApiResponse<object>), 401)]
[ProducesResponseType(typeof(ApiResponse<object>), 403)]
[ProducesResponseType(typeof(ApiResponse<object>), 404)]
[ProducesResponseType(typeof(ApiResponse<object>), 409)]
[ProducesResponseType(typeof(ApiResponse<object>), 500)]
public sealed class LoyaltyController(ILoyaltyService loyalty, IErrorLocalizer localizer, ILogger<LoyaltyController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Reads the signed-in customer's balance and latest 200 ledger entries.</summary>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.LoyaltyWallet)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Shopping.LoyaltyWalletResponse>), 200)]
    public async Task<IActionResult> Wallet()
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var wallet = await loyalty.GetWalletAsync(Actor());

            return CreateSuccessResponse(mapper.Map<DTOs.Shopping.LoyaltyWallet, ResponseDTOs.Get.Shopping.LoyaltyWalletResponse>(wallet));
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

    /// <summary>Reads participation for a shop the caller can manage.</summary>
    /// <param name="shopId">Managed shop.</param>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.ShopLoyalty)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Shopping.LoyaltyShopSettingsResponse>), 200)]
    public async Task<IActionResult> Shop([FromRoute] Guid shopId)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await loyalty.GetShopAsync(shopId, Actor());
            var response = mapper.Map<DTOs.Shopping.LoyaltyShopSettings, ResponseDTOs.Get.Shopping.LoyaltyShopSettingsResponse>(serviceResult);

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

    /// <summary>Lets an authorized shop manager opt into seller-funded discounts.</summary>
    /// <param name="shopId">Managed shop.</param>
    /// <param name="request">Explicit participation choice.</param>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.ShopLoyalty)]
    [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
    public async Task<IActionResult> SetShop([FromRoute] Guid shopId, [FromBody] PutDTOs.Shopping.SetShopLoyaltyParticipationRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Shopping.SetShopLoyaltyParticipationRequest, DTOs.Shopping.LoyaltyParticipationInput>(request);

            await loyalty.SetShopAsync(shopId, requestDto, Actor());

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

    private Guid Actor()
    {
        return Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var id) ? id : throw new UnauthorizedAppException();
    }

    /// <summary>Pages the signed-in customer's reward points history with server-side search, an earned or used filter, and sorting.</summary>
    /// <param name="request">page (from 1), pageSize (1 to 100), query (order number), sort (createdOn, points, order), direction (asc or desc) and type (earned or used).</param>
    /// <response code="200">One page of ledger entries with the total number of matches.</response>
    /// <response code="400">The page, page size, query, sort, direction or a filter is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="500">The server could not retrieve the page.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.LoyaltyLedgerPage)]
    [ProducesResponseType(typeof(ApiResponse<PageResult<ResponseDTOs.Get.Shopping.LoyaltyEntryResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetLedgerPage([FromQuery] GetDTOs.Shopping.SearchLoyaltyLedgerRequest request)
    {
        try
        {
            var requestDto = mapper.Map<GetDTOs.Shopping.SearchLoyaltyLedgerRequest, DTOs.Shopping.LoyaltyLedgerPageInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await loyalty.GetLedgerPageAsync(Actor(), requestDto);

            return CreateSuccessResponse(mapper.Map<PageResult<DTOs.Shopping.LoyaltyEntry>, PageResult<ResponseDTOs.Get.Shopping.LoyaltyEntryResponse>>(serviceResult));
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
