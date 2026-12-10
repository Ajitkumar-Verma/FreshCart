using Responses = FreshCart.Common.Responses;
using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Auth;

namespace FreshCart.IService.Auth;
public interface IAuthService
{
    /// <summary>Registers a customer, attempts welcome/verification emails after commit, and returns its signed access token.</summary>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Responses.Get.Auth.AuthResponse> RegisterAsync(DTOs.Auth.RegisterInput request, CancellationToken cancellationToken = default);

    /// <summary>Verifies credentials and returns a signed access token for an active account.</summary>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Responses.Get.Auth.AuthResponse> LoginAsync(DTOs.Auth.LoginInput request, CancellationToken cancellationToken = default);

    /// <summary>Rotates a valid refresh token and returns a new access and refresh token pair.</summary>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Responses.Get.Auth.AuthResponse> RefreshAsync(DTOs.Auth.RefreshTokenInput request, CancellationToken cancellationToken = default);

    /// <summary>Creates a platform administrator for an existing administrator and attempts account emails after commit.</summary>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Responses.Get.Auth.AuthResponse> CreatePlatformAdminAsync(DTOs.Auth.CreateSuperUserInput request, CancellationToken cancellationToken = default);

    /// <summary>Creates the first administrator once with the matching bootstrap secret and attempts account emails after commit.</summary>
    /// <param name="request">Request.</param>
    /// <param name="suppliedKey">Supplied Key.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Responses.Get.Auth.AuthResponse> BootstrapPlatformAdminAsync(DTOs.Auth.CreateSuperUserInput request, string? suppliedKey, CancellationToken cancellationToken = default);
}
