using FreshCart.Common.Auth;

namespace FreshCart.IRepository.Auth;

public interface IRefreshTokenRepository
{
    /// <summary>Revokes every outstanding refresh token for an account after its password changes.</summary>
    Task RevokeAllAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Finds an unexpired, unrevoked refresh token by its hash.</summary>
    Task<RefreshTokenRecord?> GetActiveByHashAsync(string tokenHash, CancellationToken cancellationToken = default);

    /// <summary>Persists one hashed refresh token in the current transaction.</summary>
    Task CreateAsync(RefreshTokenRecord token, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Revokes a refresh token only if it has not already been revoked.</summary>
    Task<bool> RevokeAsync(Guid tokenId, Guid actorUserId, CancellationToken cancellationToken = default);
}
