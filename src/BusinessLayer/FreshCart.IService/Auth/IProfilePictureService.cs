using FreshCart.Common.Auth;

namespace FreshCart.IService.Auth;

public interface IProfilePictureService
{
    /// <summary>Returns the active account's private picture or fails when none is available.</summary>
    Task<ProfilePicture> GetAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Replaces the active account's picture with a validated JPEG or PNG of at most two megabytes.</summary>
    Task SetAsync(Guid userId, Stream content, string contentType, CancellationToken cancellationToken = default);

    /// <summary>Removes the active account's picture without changing other profile fields.</summary>
    Task RemoveAsync(Guid userId, CancellationToken cancellationToken = default);
}
