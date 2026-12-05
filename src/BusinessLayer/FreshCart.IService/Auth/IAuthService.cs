using FreshCart.Common.Auth;

namespace FreshCart.IService.Auth;

public interface IAuthService
{
    /// <summary>Registers a customer, attempts welcome/verification emails after commit, and returns its signed access token.</summary>
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);

    /// <summary>Verifies credentials and returns a signed access token for an active account.</summary>
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    /// <summary>Rotates a valid refresh token and returns a new access and refresh token pair.</summary>
    Task<AuthResponse> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default);

    /// <summary>Creates a platform administrator for an existing administrator and attempts account emails after commit.</summary>
    Task<AuthResponse> CreatePlatformAdminAsync(CreateSuperUserRequest request, CancellationToken cancellationToken = default);

    /// <summary>Creates the first administrator once with the matching bootstrap secret and attempts account emails after commit.</summary>
    Task<AuthResponse> BootstrapPlatformAdminAsync(CreateSuperUserRequest request, string? suppliedKey, CancellationToken cancellationToken = default);
}
