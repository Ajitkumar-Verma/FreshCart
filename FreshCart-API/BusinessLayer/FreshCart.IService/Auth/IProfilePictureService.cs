using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Auth;

namespace FreshCart.IService.Auth;
/// <summary>Reads and changes the profile picture of a user.</summary>
public interface IProfilePictureService
{
    /// <summary>Returns the active account's private picture or fails when none is available.</summary>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Auth.ProfilePicture> GetAsync(Guid userId);

    /// <summary>Replaces the active account's picture with a validated JPEG or PNG of at most two megabytes.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="content">Content.</param>
    /// <param name="contentType">Content Type.</param>
    /// <returns>The operation result.</returns>
    Task SetAsync(Guid userId, Stream content, string contentType);

    /// <summary>Removes the active account's picture without changing other profile fields.</summary>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task RemoveAsync(Guid userId);
}
