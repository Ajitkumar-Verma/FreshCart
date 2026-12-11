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
    /// <param name="cancellationToken">Request cancellation.</param>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.LoyaltyWallet)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Shopping.LoyaltyWalletResponse>), 200)]
    public async Task<IActionResult> Wallet(CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var wallet = await loyalty.GetWalletAsync(Actor(), cancellationToken);

            return CreateSuccessResponse(mapper.Map<DTOs.Shopping.LoyaltyWallet, ResponseDTOs.Get.Shopping.LoyaltyWalletResponse>(wallet));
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

    /// <summary>Reads participation for a shop the caller can manage.</summary>
    /// <param name="shopId">Managed shop.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.ShopLoyalty)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Shopping.LoyaltyShopSettingsResponse>), 200)]
    public async Task<IActionResult> Shop([FromRoute] Guid shopId, CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await loyalty.GetShopAsync(shopId, Actor(), cancellationToken);
            var details = mapper.Map<Entities.Shopping.LoyaltyShopSettings, DTOs.Shopping.LoyaltyShopSettings>(serviceResult);
            var response = mapper.Map<DTOs.Shopping.LoyaltyShopSettings, ResponseDTOs.Get.Shopping.LoyaltyShopSettingsResponse>(details);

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

    /// <summary>Lets an authorized shop manager opt into seller-funded discounts.</summary>
    /// <param name="shopId">Managed shop.</param>
    /// <param name="request">Explicit participation choice.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.ShopLoyalty)]
    [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
    public async Task<IActionResult> SetShop([FromRoute] Guid shopId, [FromBody] PutDTOs.Shopping.SetShopLoyaltyParticipationRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Shopping.SetShopLoyaltyParticipationRequest, DTOs.Shopping.LoyaltyParticipationInput>(request);

            await loyalty.SetShopAsync(shopId, requestDto, Actor(), cancellationToken);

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

    private Guid Actor()
    {
        return Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var id) ? id : throw new UnauthorizedAppException();
    }
}
