using AutoMapper;
using DeleteDTOs = FreshCart.Common.Requests.Delete;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using ResponseDTOs = FreshCart.Common.Responses;
using PostDTOs = FreshCart.Common.Requests.Post;
using System.Security.Claims;
using FreshCart.Common.Auth;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.IService.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FreshCart.Api.Controllers;
/// <summary>Provides owned email verification and immediate session revocation.</summary>
/// <param name="accounts">Accounts.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Authorize]
public sealed class AccountSecurityController(IAccountSecurityService accounts, IErrorLocalizer localizer, ILogger<AccountSecurityController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Reads current email verification status.</summary>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">The security operation completed.</response>
    /// <response code="400">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="401">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="404">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="429">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="500">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="503">The input, session, configuration or service could not complete this operation.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.EmailVerification)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Auth.EmailVerificationStatusResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 429)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    [ProducesResponseType(typeof(ApiResponse<object>), 503)]
    public async Task<IActionResult> Verification(CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await accounts.GetVerificationAsync(Actor(), cancellationToken);
            var details = mapper.Map<Entities.Auth.EmailVerificationStatus, DTOs.Auth.EmailVerificationStatus>(serviceResult);
            var response = mapper.Map<DTOs.Auth.EmailVerificationStatus, ResponseDTOs.Get.Auth.EmailVerificationStatusResponse>(details);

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

    /// <summary>Sends a bounded, expiring email verification link.</summary>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">The security operation completed.</response>
    /// <response code="400">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="401">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="404">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="429">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="500">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="503">The input, session, configuration or service could not complete this operation.</response>
    /// <returns>The operation result.</returns>
    [EnableRateLimiting(PasswordPolicy.RateLimitPolicy)]
    [HttpPost(ApiRoutes.EmailVerificationSend)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Auth.VerificationSendResultResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 429)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    [ProducesResponseType(typeof(ApiResponse<object>), 503)]
    public async Task<IActionResult> SendVerification(CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            await accounts.SendVerificationAsync(Actor(), cancellationToken);

            return CreateSuccessResponse(mapper.Map<DTOs.Auth.VerificationSendResult, ResponseDTOs.Get.Auth.VerificationSendResultResponse>(mapper.Map<Entities.Auth.VerificationSendResult, DTOs.Auth.VerificationSendResult>(new Entities.Auth.VerificationSendResult { Sent = true })));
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

    /// <summary>Confirms the current email once using the unexpired account-bound link.</summary>
    /// <param name="request">Validated input or owned session identifier.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">The security operation completed.</response>
    /// <response code="400">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="401">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="404">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="429">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="500">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="503">The input, session, configuration or service could not complete this operation.</response>
    /// <returns>The operation result.</returns>
    [AllowAnonymous]
    [EnableRateLimiting(PasswordPolicy.RateLimitPolicy)]
    [HttpPost(ApiRoutes.EmailVerify)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Auth.VerificationResultResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 429)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    [ProducesResponseType(typeof(ApiResponse<object>), 503)]
    public async Task<IActionResult> VerifyEmail([FromBody] PostDTOs.Auth.VerifyEmailRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Auth.VerifyEmailRequest, DTOs.Auth.VerifyEmailInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            await accounts.VerifyEmailAsync(requestDto, cancellationToken);

            return CreateSuccessResponse(mapper.Map<DTOs.Auth.VerificationResult, ResponseDTOs.Get.Auth.VerificationResultResponse>(mapper.Map<Entities.Auth.VerificationResult, DTOs.Auth.VerificationResult>(new Entities.Auth.VerificationResult { Verified = true })));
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

    /// <summary>Lists owned active sessions without tokens or hashes.</summary>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">The security operation completed.</response>
    /// <response code="400">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="401">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="404">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="429">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="500">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="503">The input, session, configuration or service could not complete this operation.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.AccountSessions)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Auth.AccountSessionResponse>>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 429)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    [ProducesResponseType(typeof(ApiResponse<object>), 503)]
    public async Task<IActionResult> Sessions(CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await accounts.GetSessionsAsync(Actor(), CurrentSession(), cancellationToken);
            var details = mapper.Map<IReadOnlyList<Entities.Auth.AccountSession>, IReadOnlyList<DTOs.Auth.AccountSession>>(serviceResult);
            var response = mapper.Map<IReadOnlyList<DTOs.Auth.AccountSession>, IReadOnlyList<ResponseDTOs.Get.Auth.AccountSessionResponse>>(details);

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

    /// <summary>Ends one other owned session, including outstanding access tokens.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">The security operation completed.</response>
    /// <response code="400">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="401">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="404">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="429">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="500">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="503">The input, session, configuration or service could not complete this operation.</response>
    /// <returns>The operation result.</returns>
    [HttpDelete(ApiRoutes.AccountSession)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Auth.SessionRevocationResultResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 429)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    [ProducesResponseType(typeof(ApiResponse<object>), 503)]
    public async Task<IActionResult> RevokeSession([FromRoute] DeleteDTOs.Auth.AccountRevokeSessionRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var routeInput = mapper.Map<DeleteDTOs.Auth.AccountRevokeSessionRequest, DTOs.Auth.AccountRevokeSessionInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            await accounts.RevokeSessionsAsync(Actor(), CurrentSession(), routeInput.SessionId, cancellationToken);

            return CreateSuccessResponse(mapper.Map<DTOs.Auth.SessionRevocationResult, ResponseDTOs.Get.Auth.SessionRevocationResultResponse>(mapper.Map<Entities.Auth.SessionRevocationResult, DTOs.Auth.SessionRevocationResult>(new Entities.Auth.SessionRevocationResult { Revoked = true })));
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

    /// <summary>Ends every session except the current one.</summary>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">The security operation completed.</response>
    /// <response code="400">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="401">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="404">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="429">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="500">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="503">The input, session, configuration or service could not complete this operation.</response>
    /// <returns>The operation result.</returns>
    [HttpDelete(ApiRoutes.AccountOtherSessions)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Auth.SessionRevocationResultResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 429)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    [ProducesResponseType(typeof(ApiResponse<object>), 503)]
    public async Task<IActionResult> RevokeOthers(CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            await accounts.RevokeSessionsAsync(Actor(), CurrentSession(), null, cancellationToken);

            return CreateSuccessResponse(mapper.Map<DTOs.Auth.SessionRevocationResult, ResponseDTOs.Get.Auth.SessionRevocationResultResponse>(mapper.Map<Entities.Auth.SessionRevocationResult, DTOs.Auth.SessionRevocationResult>(new Entities.Auth.SessionRevocationResult { Revoked = true })));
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

    private Guid CurrentSession()
    {
        return Guid.TryParse(User.FindFirstValue(TokenClaimNames.SessionId), out var id) ? id : throw new UnauthorizedAppException();
    }
}
