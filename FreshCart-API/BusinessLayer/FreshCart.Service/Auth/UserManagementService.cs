using System.Data;
using FreshCart.Service.Common;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Auth;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Auth;
using FreshCart.IService.Auth;
using FreshCart.IService.Notifications;
using FreshCart.Common.Validation;
using Microsoft.AspNetCore.Identity;

namespace FreshCart.Service.Auth;
public sealed class UserManagementService(
    ICoreServices coreServices,
    IUserRepository users,
    IPasswordHasher<Entities.Auth.UserAccount> passwordHasher,
    IAccountEmailService accountEmails
)
    : ServiceBase(coreServices), IUserManagementService
{
    private static readonly string[] AssignableRoles = [AppRoles.Customer, AppRoles.ShopOwner, AppRoles.ShopStaff];
    private static readonly string[] AppRoleNames = [AppRoles.Customer, AppRoles.ShopOwner, AppRoles.ShopStaff, AppRoles.PlatformAdmin];

    public async Task<IReadOnlyList<DTOs.Auth.ManagedUser>> GetAllAsync()
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        var records = await users.GetAllManagedUsersAsync(unitOfWork);

        var assignments = await users.GetManagedUserRoleAssignmentsAsync(unitOfWork);
        var rolesByUser = assignments.GroupBy(assignment => assignment.UserId).ToDictionary(group => group.Key, group => (IReadOnlyList<string>)group.Select(item => item.RoleName).Distinct().Order().ToArray());

        return records.Select(record => BuildManagedUser(record, rolesByUser.GetValueOrDefault(record.Id, Array.Empty<string>()))).ToArray();
    }

    public async Task<PageResult<DTOs.Auth.ManagedUser>> GetPageAsync(DTOs.Auth.UserPageInput request)
    {
        var page = PageArguments.From(request, ListSortKeys.Users);
        var roleName = Guard.OptionalTrimmed(request.Role);
        if (roleName is not null)
        {
            roleName = AppRoleNames.FirstOrDefault(role => role.Equals(roleName, StringComparison.OrdinalIgnoreCase));
            Guard.ThrowIf<ValidationAppException>(roleName is null, AppErrorCodes.Validation);
        }

        await using var unitOfWork = await InitialiseUnitOfWork();

        var rows = await users.GetManagedUserPageAsync(unitOfWork, page, roleName);

        return rows.Map(BuildManagedUser);
    }

    public async Task<DTOs.Auth.ManagedUser> GetByIdAsync(Guid userId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return await GetByIdAsync(unitOfWork, userId);
    }

    public async Task<DTOs.Auth.ManagedUser> CreateAsync(DTOs.Auth.CreateManagedUserInput request)
    {
        var email = NormalizeEmailInput(request.Email);
        var displayName = NormalizeDisplayName(request.DisplayName);
        Guard.ThrowIf<ValidationAppException>(string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < AuthPolicy.MinimumPasswordLength, AppErrorCodes.PasswordTooShort);

        var roleName = ResolveAssignableRole(request.RoleName);
        var normalizedEmail = NormalizeEmail(email);

        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);

        var account = new Entities.Auth.UserAccount
        {
            Id = unitOfWork.GeneratePrimaryKey(),
            Email = email,
            NormalizedEmail = normalizedEmail,
            UserName = email,
            NormalizedUserName = normalizedEmail,
            DisplayName = displayName,
            PhoneNumber = Guard.OptionalTrimmed(request.PhoneNumber)
        };
        account.PasswordHash = passwordHasher.HashPassword(account, request.Password);

        DTOs.Auth.ManagedUser response;
        try
        {
            Guard.ThrowIf<ConflictAppException>(await users.GetByNormalizedEmailAsync(unitOfWork, normalizedEmail) is not null, AppErrorCodes.AccountExists);

            var roleId = await users.GetRoleIdByNormalizedNameAsync(unitOfWork, roleName.ToUpperInvariant());
            Guard.ThrowIf<ConfigurationAppException>(roleId is null, AppErrorCodes.RoleNotConfigured);

            await users.CreateAsync(unitOfWork, account);

            await EnsureRoleAssignedAsync(unitOfWork, account.Id, roleId!.Value);

            response = await GetByIdAsync(unitOfWork, account.Id);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }

        await accountEmails.SendWelcomeAsync(Mapper.Map<DTOs.Auth.AccountEmailRecipient>(account));

        return response;
    }

    public async Task<DTOs.Auth.ManagedUser> UpdateAsync(Guid userId, DTOs.Auth.UpdateManagedUserInput request, Guid updatedBy)
    {
        var email = NormalizeEmailInput(request.Email);
        var normalizedEmail = NormalizeEmail(email);
        var displayName = NormalizeDisplayName(request.DisplayName);

        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);

        try
        {
            var existing = Guard.Found(await users.GetManagedUserByIdAsync(unitOfWork, userId));

            var emailOwner = await users.GetByNormalizedEmailAsync(unitOfWork, normalizedEmail);
            Guard.ThrowIf<ConflictAppException>(emailOwner is not null && emailOwner.Id != userId, AppErrorCodes.AccountExists);

            await users.UpdateManagedUserAsync(unitOfWork, userId, email, normalizedEmail, displayName, Guard.OptionalTrimmed(request.PhoneNumber), updatedBy);

            var updated = Guard.Found(await users.GetManagedUserByIdAsync(unitOfWork, existing.Id));

            var response = BuildManagedUser(updated, await users.GetRolesAsync(unitOfWork, userId));

            await unitOfWork.Save();

            return response;
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Auth.ManagedUser> EnableShopDeskAsync(Guid userId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);

        try
        {
            Guard.ThrowIfNot<ForbiddenAppException>((await users.GetRolesAsync(unitOfWork, actorUserId)).Contains(AppRoles.PlatformAdmin), AppErrorCodes.Forbidden);

            Guard.Found(await users.GetManagedUserByIdAsync(unitOfWork, userId));

            var roles = await users.GetRolesAsync(unitOfWork, userId);
            if (!roles.Any(role => role is AppRoles.ShopOwner or AppRoles.ShopStaff or AppRoles.PlatformAdmin))
            {
                var roleId = await users.GetRoleIdByNormalizedNameAsync(unitOfWork, AppRoles.ShopStaff.ToUpperInvariant());
                Guard.ThrowIf<ConfigurationAppException>(roleId is null, AppErrorCodes.RoleNotConfigured);

                await EnsureRoleAssignedAsync(unitOfWork, userId, roleId!.Value, actorUserId);
            }

            var response = await GetByIdAsync(unitOfWork, userId);

            await unitOfWork.Save();

            return response;
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task DeleteAsync(Guid userId, Guid deletedBy)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);

        try
        {
            Guard.Found(await users.GetManagedUserByIdAsync(unitOfWork, userId));
            Guard.ThrowIf<ConflictAppException>(userId == deletedBy, AppErrorCodes.CannotDeleteCurrentUser);

            var roles = await users.GetRolesAsync(unitOfWork, userId);
            if (roles.Contains(AppRoles.PlatformAdmin, StringComparer.OrdinalIgnoreCase))
            {
                var platformAdminRoleId = await users.GetRoleIdByNormalizedNameAsync(unitOfWork, AppRoles.PlatformAdmin.ToUpperInvariant());
                Guard.ThrowIf<ConfigurationAppException>(platformAdminRoleId is null, AppErrorCodes.RoleNotConfigured);

                Guard.ThrowIf<ConflictAppException>(await users.GetActiveUserCountInRoleAsync(unitOfWork, platformAdminRoleId!.Value) <= 1, AppErrorCodes.LastPlatformAdmin);
            }

            await users.SoftDeleteAsync(unitOfWork, userId, deletedBy);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    /// <summary>Loads a managed user with roles inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="userId">The user to load.</param>
    /// <returns>The managed user.</returns>
    private async Task<DTOs.Auth.ManagedUser> GetByIdAsync(IUnitOfWork unitOfWork, Guid userId)
    {
        var record = Guard.Found(await users.GetManagedUserByIdAsync(unitOfWork, userId));

        return BuildManagedUser(record, await users.GetRolesAsync(unitOfWork, userId));
    }

    /// <summary>Resolves the requested role against the roles that may be assigned.</summary>
    /// <param name="requestedRole">The requested role name, or empty for the default customer role.</param>
    /// <returns>The canonical role name.</returns>
    private static string ResolveAssignableRole(string? requestedRole)
    {
        if (string.IsNullOrWhiteSpace(requestedRole))
        {
            return AppRoles.Customer;
        }

        var roleName = AssignableRoles.FirstOrDefault(role => role.Equals(requestedRole.Trim(), StringComparison.OrdinalIgnoreCase));

        return Guard.ThrowIfNull<ValidationAppException, string>(roleName, AppErrorCodes.RoleAssignmentNotAllowed);
    }

    /// <summary>Maps a listed account and splits its comma-separated role names.</summary>
    /// <param name="user">The listed account.</param>
    /// <returns>The account with its roles in name order.</returns>
    private DTOs.Auth.ManagedUser BuildManagedUser(Entities.Auth.ManagedUserPageRecord user)
    {
        var dto = Mapper.Map<DTOs.Auth.ManagedUser>(user);
        dto.Roles = user.RoleNames.Split(',', StringSplitOptions.RemoveEmptyEntries);

        return dto;
    }

    /// <summary>Maps a managed user record and attaches its roles.</summary>
    /// <param name="user">The managed user record.</param>
    /// <param name="roles">The user's role names.</param>
    /// <returns>The managed user DTO.</returns>
    private DTOs.Auth.ManagedUser BuildManagedUser(Entities.Auth.ManagedUserRecord user, IReadOnlyList<string> roles)
    {
        var dto = Mapper.Map<DTOs.Auth.ManagedUser>(user);
        dto.Roles = roles;

        return dto;
    }

    /// <summary>Requires and trims the email input.</summary>
    /// <param name="email">The submitted email.</param>
    /// <returns>The trimmed email.</returns>
    private static string NormalizeEmailInput(string email)
    {
        Guard.ThrowIf<ValidationAppException>(string.IsNullOrWhiteSpace(email), AppErrorCodes.EmailRequired);

        return email.Trim();
    }

    /// <summary>Requires and trims the display name input.</summary>
    /// <param name="displayName">The submitted display name.</param>
    /// <returns>The trimmed display name.</returns>
    private static string NormalizeDisplayName(string displayName)
    {
        Guard.ThrowIf<ValidationAppException>(string.IsNullOrWhiteSpace(displayName), AppErrorCodes.DisplayNameRequired);

        return displayName.Trim();
    }

    /// <summary>Normalizes an email for lookups.</summary>
    /// <param name="email">The email address.</param>
    /// <returns>The upper-case email.</returns>
    private static string NormalizeEmail(string email)
    {
        return email.ToUpperInvariant();
    }

    /// <summary>Assigns the role to the user, restoring a deleted assignment when one exists.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="userId">The user receiving the role.</param>
    /// <param name="roleId">The role to assign.</param>
    /// <param name="actorUserId">The actor recorded on the change.</param>
    private async Task EnsureRoleAssignedAsync(IUnitOfWork unitOfWork, Guid userId, Guid roleId, Guid? actorUserId = null)
    {
        var assignment = await users.GetRoleAssignmentAsync(unitOfWork, userId, roleId);
        if (assignment is null)
        {
            var id = unitOfWork.GeneratePrimaryKey();
            Guard.ThrowIfNot<ConflictAppException>(await users.CreateRoleAssignmentAsync(unitOfWork, id, userId, roleId, actorUserId), AppErrorCodes.Conflict);
        }
        else if (assignment.IsDeleted)
        {
            Guard.ThrowIfNot<ConflictAppException>(await users.RestoreRoleAssignmentAsync(unitOfWork, assignment.Id, actorUserId), AppErrorCodes.Conflict);
        }
    }
}
