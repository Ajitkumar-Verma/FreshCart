using AutoMapper;
using ResponseDTOs = FreshCart.Common.Responses;
using DTOs = FreshCart.Common.Dto;
using PostDTOs = FreshCart.Common.Requests.Post;
using FreshCart.Common.Auth;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.IService.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace FreshCart.Api.Controllers;
/// <summary>Provides registration, sign-in, session renewal, and password management.</summary>
/// <param name="authService">Auth Service.</param>
/// <param name="passwords">Passwords.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Route(ApiRoutes.Auth)]
public sealed class AuthController(IAuthService authService, IPasswordService passwords, IErrorLocalizer localizer, ILogger<AuthController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    private readonly IErrorLocalizer passwordLocalizer = localizer;

    /// <summary>Requests a password reset email without disclosing whether the account exists.</summary>
    /// <param name="request">The account email address.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The request was accepted with a generic confirmation.</response>
    /// <response code="400">The email is invalid.</response>
    /// <response code="429">The request limit was reached.</response>
    /// <response code="500">Recovery is unconfigured or the server could not complete the request.</response>
    /// <returns>The operation result.</returns>
    [AllowAnonymous]
    [HttpPost(ApiRoutes.AuthForgotPassword)]
    [EnableRateLimiting(PasswordPolicy.RateLimitPolicy)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ForgotPassword([FromBody] PostDTOs.Auth.ForgotPasswordRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Auth.ForgotPasswordRequest, DTOs.Auth.ForgotPasswordInput>(request);

            await passwords.ForgotAsync(requestDto, cancellationToken);

            return PasswordSuccess(PasswordPolicy.ForgotAccepted);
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

    /// <summary>Resets a password using an emailed token and revokes previous sessions.</summary>
    /// <param name="request">The email, reset token, and new password.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The password changed; sign in again.</response>
    /// <response code="400">The password or reset token is invalid, expired, or used.</response>
    /// <response code="429">The request limit was reached.</response>
    /// <response code="500">The server could not update the password.</response>
    /// <returns>The operation result.</returns>
    [AllowAnonymous]
    [HttpPost(ApiRoutes.AuthResetPassword)]
    [EnableRateLimiting(PasswordPolicy.RateLimitPolicy)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ResetPassword([FromBody] PostDTOs.Auth.ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Auth.ResetPasswordRequest, DTOs.Auth.ResetPasswordInput>(request);

            await passwords.ResetAsync(requestDto, cancellationToken);

            return PasswordSuccess(PasswordPolicy.PasswordUpdated);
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

    /// <summary>Changes the signed-in account password after verifying its current password.</summary>
    /// <param name="request">The current password and a different new password.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The password changed; sign in again.</response>
    /// <response code="400">The current or new password is invalid.</response>
    /// <response code="401">The session is absent or revoked.</response>
    /// <response code="429">The request limit was reached.</response>
    /// <response code="500">The server could not update the password.</response>
    /// <returns>The operation result.</returns>
    [Authorize]
    [HttpPost(ApiRoutes.AuthChangePassword)]
    [EnableRateLimiting(PasswordPolicy.RateLimitPolicy)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ChangePassword([FromBody] PostDTOs.Auth.ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Auth.ChangePasswordRequest, DTOs.Auth.ChangePasswordInput>(request);

            if (!Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var userId))
                throw new UnauthorizedAppException();
            await passwords.ChangeAsync(userId, requestDto, cancellationToken);

            return PasswordSuccess(PasswordPolicy.PasswordUpdated);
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

    private IActionResult PasswordSuccess(string messageCode)
    {
        Response.Headers.CacheControl = HttpResponsePolicy.NoStore;

        return CreateSuccessResponse(new { message = passwordLocalizer.GetMessage(messageCode, Request.Headers[HttpHeaderNames.AcceptLanguage].FirstOrDefault()) });
    }

    /// <summary>Registers a customer account and returns a JWT access token.</summary>
    /// <param name="request">The email, password, display name, and optional phone number for the new account.</param>
    /// <param name="cancellationToken">Cancels the registration request.</param>
    /// <response code="200">The account was created and an access token was issued.</response>
    /// <response code="400">The request fields failed validation.</response>
    /// <response code="409">An account already uses this email address.</response>
    /// <response code="500">The server could not complete registration.</response>
    /// <returns>The operation result.</returns>
    [AllowAnonymous]
    [HttpPost(ApiRoutes.AuthRegister)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Auth.AuthResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Register([FromBody] PostDTOs.Auth.RegisterRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Auth.RegisterRequest, DTOs.Auth.RegisterInput>(request);

            var authentication = await authService.RegisterAsync(requestDto, cancellationToken);

            return CreateSuccessResponse(mapper.Map<DTOs.Auth.Authentication, ResponseDTOs.Get.Auth.AuthResponse>(authentication));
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

    /// <summary>Authenticates a customer and returns a JWT access token.</summary>
    /// <param name="request">The email address and password to verify.</param>
    /// <param name="cancellationToken">Cancels the login request.</param>
    /// <response code="200">The credentials are valid and a token was issued.</response>
    /// <response code="400">The request fields failed validation.</response>
    /// <response code="401">The email or password is invalid.</response>
    /// <response code="500">The server could not complete login.</response>
    /// <returns>The operation result.</returns>
    [AllowAnonymous]
    [HttpPost(ApiRoutes.AuthLogin)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Auth.AuthResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Login([FromBody] PostDTOs.Auth.LoginRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Auth.LoginRequest, DTOs.Auth.LoginInput>(request);

            var authentication = await authService.LoginAsync(requestDto, cancellationToken);

            return CreateSuccessResponse(mapper.Map<DTOs.Auth.Authentication, ResponseDTOs.Get.Auth.AuthResponse>(authentication));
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

    /// <summary>Rotates a valid refresh token and returns a new access and refresh token pair.</summary>
    /// <param name="request">The refresh token returned by registration or login.</param>
    /// <param name="cancellationToken">Cancels the refresh request.</param>
    /// <response code="200">A new token pair was issued and the supplied refresh token was revoked.</response>
    /// <response code="400">The refresh token request is invalid.</response>
    /// <response code="401">The refresh token is expired, revoked, or invalid.</response>
    /// <response code="500">The server could not rotate the token.</response>
    /// <returns>The operation result.</returns>
    [AllowAnonymous]
    [HttpPost(ApiRoutes.AuthRefresh)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Auth.AuthResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Refresh([FromBody] PostDTOs.Auth.RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Auth.RefreshTokenRequest, DTOs.Auth.RefreshTokenInput>(request);

            var authentication = await authService.RefreshAsync(requestDto, cancellationToken);

            return CreateSuccessResponse(mapper.Map<DTOs.Auth.Authentication, ResponseDTOs.Get.Auth.AuthResponse>(authentication));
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
