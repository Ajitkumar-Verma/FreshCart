using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Auth;

namespace FreshCart.IRepository.Auth;
public interface IUserRepository
{
    /// <summary>Returns the picture bytes of an active account or null when no picture is set.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Auth.ProfilePicture?> GetProfilePictureAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Replaces or clears the picture of an active account and reports whether it exists.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="content">Content.</param>
    /// <param name="contentType">Content Type.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<bool> SetProfilePictureAsync(Guid userId, byte[]? content, string? contentType, CancellationToken cancellationToken = default);

    /// <summary>Finds a non-deleted account by normalized email for credential verification.</summary>
    /// <param name="normalizedEmail">Normalized Email.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Auth.UserAccount?> GetByNormalizedEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default);

    /// <summary>Finds an active account by identifier for refresh-token rotation.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Auth.UserAccount?> GetByIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Returns role names assigned to an active account.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<string>> GetRolesAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Finds a configured role by its normalized name.</summary>
    /// <param name="normalizedRoleName">Normalized Role Name.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Guid?> GetRoleIdByNormalizedNameAsync(string normalizedRoleName, CancellationToken cancellationToken = default);

    /// <summary>Checks whether any active account currently has the supplied role.</summary>
    /// <param name="roleId">Role Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<bool> HasActiveUserInRoleAsync(Guid roleId, CancellationToken cancellationToken = default);

    /// <summary>Inserts one user record and propagates persistence failures.</summary>
    /// <param name="user">User.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreateAsync(Entities.Auth.UserAccount user, CancellationToken cancellationToken = default);

    /// <summary>Creates or restores one user-to-role assignment with actor audit information; an active assignment is unchanged.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="roleId">Role Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task AssignRoleAsync(Guid userId, Guid roleId, Guid? actorUserId = null, CancellationToken cancellationToken = default);

    /// <summary>Returns all active user accounts for platform administration.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Auth.ManagedUserRecord>> GetAllManagedUsersAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns one active user account by identifier.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Auth.ManagedUserRecord?> GetManagedUserByIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Returns role assignments for active user accounts.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Auth.UserRoleAssignment>> GetManagedUserRoleAssignmentsAsync(CancellationToken cancellationToken = default);

    /// <summary>Counts active users assigned to a role.</summary>
    /// <param name="roleId">Role Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<int> GetActiveUserCountInRoleAsync(Guid roleId, CancellationToken cancellationToken = default);

    /// <summary>Updates the editable profile fields for one active user account.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="email">Email.</param>
    /// <param name="normalizedEmail">Normalized Email.</param>
    /// <param name="displayName">Display Name.</param>
    /// <param name="phoneNumber">Phone Number.</param>
    /// <param name="updatedBy">Updated By.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task UpdateManagedUserAsync(Guid userId, string email, string normalizedEmail, string displayName, string? phoneNumber, Guid updatedBy, CancellationToken cancellationToken = default);

    /// <summary>Replaces the password hash and credential version of an active account.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="passwordHash">Password Hash.</param>
    /// <param name="securityStamp">Security Stamp.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task UpdatePasswordAsync(Guid userId, string passwordHash, string securityStamp, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes one active user account.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="deletedBy">Deleted By.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task SoftDeleteAsync(Guid userId, Guid deletedBy, CancellationToken cancellationToken = default);
}
