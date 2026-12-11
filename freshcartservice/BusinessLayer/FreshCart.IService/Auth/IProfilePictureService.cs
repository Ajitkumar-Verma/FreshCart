using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Auth;

namespace FreshCart.IService.Auth;
public interface IProfilePictureService
{
    /// <summary>Returns the active account's private picture or fails when none is available.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Auth.ProfilePicture> GetAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Replaces the active account's picture with a validated JPEG or PNG of at most two megabytes.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="content">Content.</param>
    /// <param name="contentType">Content Type.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task SetAsync(Guid userId, Stream content, string contentType, CancellationToken cancellationToken = default);

    /// <summary>Removes the active account's picture without changing other profile fields.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task RemoveAsync(Guid userId, CancellationToken cancellationToken = default);
}
