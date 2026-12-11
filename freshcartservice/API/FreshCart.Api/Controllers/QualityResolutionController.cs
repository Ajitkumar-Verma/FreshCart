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
using FreshCart.IService.Support;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreshCart.Api.Controllers;
/// <summary>Reviews structured quality reports with shop or administrator authorization.</summary>
/// <param name="support">Support.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController, Authorize]
[Route(ApiRoutes.QualityResolution)]
public sealed class QualityResolutionController(ISupportService support, IErrorLocalizer localizer, ILogger<QualityResolutionController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Records a quality outcome and explanation while retaining private evidence.</summary>
    /// <param name="caseId">Quality support case.</param>
    /// <param name="request">Resolution and customer-visible explanation.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    /// <returns>The operation result.</returns>
    [HttpPut]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Support.SupportCaseDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Resolve([FromRoute] Guid caseId, [FromBody] PutDTOs.Support.ResolveQualityIssueRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Support.ResolveQualityIssueRequest, DTOs.Support.QualityResolutionInput>(request);

            if (!Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var actor))
                throw new UnauthorizedAppException();
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await support.ResolveQualityAsync(caseId, requestDto, actor, User.IsInRole(AppRoles.PlatformAdmin), cancellationToken);
            var details = mapper.Map<Entities.Support.SupportCaseDetail, DTOs.Support.SupportCaseDetail>(serviceResult);
            var response = mapper.Map<DTOs.Support.SupportCaseDetail, ResponseDTOs.Get.Support.SupportCaseDetailResponse>(details);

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
