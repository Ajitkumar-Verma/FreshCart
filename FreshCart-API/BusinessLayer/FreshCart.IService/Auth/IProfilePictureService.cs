using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Auth;

namespace FreshCart.IService.Auth;
/// <summary>Reads and changes the profile picture of a user.</summary>
public interface IProfilePictureService
{
    /// <summary>Returns the active account's private picture or fails when none is available.</summary>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Files.FileContent> GetAsync(Guid userId);

    /// <summary>Replaces the active account's picture with a validated JPEG or PNG of at most two megabytes.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="file">The decoded image: its media type and bytes.</param>
    /// <returns>The operation result.</returns>
    Task SetAsync(Guid userId, DTOs.Files.FileContent file);

    /// <summary>Removes the active account's picture without changing other profile fields.</summary>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task RemoveAsync(Guid userId);
}
