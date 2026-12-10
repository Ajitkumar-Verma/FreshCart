using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using Responses = FreshCart.Common.Responses;
using RequestModels = FreshCart.Common.Requests;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.IService.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.Api.Controllers;
/// <summary>Records externally collected invoice balances with administrator authorization.</summary>
/// <param name="orders">Orders.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController, Authorize(Roles = AppRoles.PlatformAdmin)]
[Route(ApiRoutes.OrderRevisionBalance)]
public sealed class OrderRevisionBalancesController(IOrderService orders, IErrorLocalizer localizer, ILogger<OrderRevisionBalancesController> logger, MapsterMapper.IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Records the full outstanding balance after actual collection.</summary>
    /// <param name="orderId">Order to reconcile.</param>
    /// <param name="request">External collection receipt.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    /// <returns>The operation result.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Orders.OrderDocumentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Confirm([FromRoute] Guid orderId, [FromBody] RequestModels.Post.Orders.ConfirmRevisionBalanceRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<RequestModels.Post.Orders.ConfirmRevisionBalanceRequest, DTOs.Orders.RevisionBalanceInput>(request);

            if (!Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var actor))
                throw new UnauthorizedAppException();

            return CreateSuccessResponse(mapper.Map<DTOs.Orders.OrderDocument, Responses.Get.Orders.OrderDocumentResponse>(mapper.Map<Entities.Orders.OrderDocument, DTOs.Orders.OrderDocument>(await orders.ConfirmRevisionBalanceAsync(orderId, requestDto, actor, cancellationToken))));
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
