using FreshCart.Common.Auth;

namespace FreshCart.IRepository.Auth;

public interface IRefreshTokenRepository
{
    Task<RefreshTokenRecord?> GetActiveByHashAsync(string tokenHash, CancellationToken cancellationToken = default);

    Task CreateAsync(RefreshTokenRecord token, Guid actorUserId, CancellationToken cancellationToken = default);

    Task<bool> RevokeAsync(Guid tokenId, Guid actorUserId, CancellationToken cancellationToken = default);
}
