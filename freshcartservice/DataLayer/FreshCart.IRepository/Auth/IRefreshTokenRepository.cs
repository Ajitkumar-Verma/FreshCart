using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Auth;

namespace FreshCart.IRepository.Auth;
public interface IRefreshTokenRepository
{
    /// <summary>Revokes every outstanding refresh token for an account after its password changes.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task RevokeAllAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Finds an unexpired, unrevoked refresh token by its hash.</summary>
    /// <param name="tokenHash">Token Hash.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Auth.RefreshTokenRecord?> GetActiveByHashAsync(string tokenHash, CancellationToken cancellationToken = default);

    /// <summary>Persists one hashed refresh token in the current transaction.</summary>
    /// <param name="token">Token.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreateAsync(Entities.Auth.RefreshTokenRecord token, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Revokes a refresh token only if it has not already been revoked.</summary>
    /// <param name="tokenId">Token Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> RevokeAsync(Guid tokenId, Guid actorUserId, CancellationToken cancellationToken = default);
}
