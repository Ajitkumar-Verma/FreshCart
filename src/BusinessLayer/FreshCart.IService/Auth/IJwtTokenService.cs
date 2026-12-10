using Responses = FreshCart.Common.Responses;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Auth;

namespace FreshCart.IService.Auth;
public interface IJwtTokenService
{
    /// <summary>Issues a signed, expiring access token containing the account ID, persisted session family and role claims.</summary>
    /// <param name="user">User.</param>
    /// <param name="roles">Roles.</param>
    /// <param name="sessionId">Session Id.</param>
    /// <returns>The operation result.</returns>
    Responses.Get.Auth.AuthResponse CreateToken(Entities.Auth.UserAccount user, IReadOnlyList<string> roles, Guid sessionId);

    /// <summary>Generates a cryptographically random refresh token.</summary>
    /// <returns>The operation result.</returns>
    string CreateRefreshToken();

    /// <summary>Returns the SHA-256 hash used to store and find a refresh token.</summary>
    /// <param name="refreshToken">Refresh Token.</param>
    /// <returns>The operation result.</returns>
    string HashRefreshToken(string refreshToken);
}
