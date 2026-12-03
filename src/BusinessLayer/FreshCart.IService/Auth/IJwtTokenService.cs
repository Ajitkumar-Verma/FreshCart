using FreshCart.Common.Auth;

namespace FreshCart.IService.Auth;

public interface IJwtTokenService
{
    /// <summary>Issues a signed, expiring access token containing the account ID and role claims.</summary>
    AuthResponse CreateToken(UserAccount user, IReadOnlyList<string> roles);

    /// <summary>Generates a cryptographically random refresh token.</summary>
    string CreateRefreshToken();

    /// <summary>Returns the SHA-256 hash used to store and find a refresh token.</summary>
    string HashRefreshToken(string refreshToken);
}
