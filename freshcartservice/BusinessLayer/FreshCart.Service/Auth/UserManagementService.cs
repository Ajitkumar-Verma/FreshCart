using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using AutoMapper;
using FreshCart.Common.Auth;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Auth;
using FreshCart.IService.Auth;
using FreshCart.IService.Notifications;
using FreshCart.Common.Validation;
using Microsoft.AspNetCore.Identity;
using System.Data;

namespace FreshCart.Service.Auth;
public sealed class UserManagementService(
    IUserRepository users,
    IPasswordHasher<Entities.Auth.UserAccount> passwordHasher,
    IAccountEmailService accountEmails,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), IUserManagementService
{
    private static readonly string[] AssignableRoles = [AppRoles.Customer, AppRoles.ShopOwner, AppRoles.ShopStaff];
    public async Task<IReadOnlyList<DTOs.Auth.ManagedUser>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var records = await users.GetAllManagedUsersAsync(cancellationToken);

        var assignments = await users.GetManagedUserRoleAssignmentsAsync(cancellationToken);
        var rolesByUser = assignments.GroupBy(assignment => assignment.UserId).ToDictionary(group => group.Key, group => (IReadOnlyList<string>)group.Select(item => item.RoleName).Distinct().Order().ToArray());

        return records.Select(record => BuildManagedUser(record, rolesByUser.GetValueOrDefault(record.Id, Array.Empty<string>()))).ToArray();
    }

    public async Task<DTOs.Auth.ManagedUser> GetByIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var record = await users.GetManagedUserByIdAsync(userId, cancellationToken) ?? throw new NotFoundAppException();

        return BuildManagedUser(record, await users.GetRolesAsync(userId, cancellationToken));
    }

    public async Task<DTOs.Auth.ManagedUser> CreateAsync(DTOs.Auth.CreateManagedUserInput request, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var email = NormalizeEmailInput(request.Email);
        var displayName = NormalizeDisplayName(request.DisplayName);
        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < AuthPolicy.MinimumPasswordLength)
            throw new ValidationAppException(AppErrorCodes.PasswordTooShort);
        var roleName = ResolveAssignableRole(request.RoleName);
        var normalizedEmail = NormalizeEmail(email);
        var account = new Entities.Auth.UserAccount
        {
            Id = UnitOfWork.GeneratePrimaryKey(),
            Email = email,
            NormalizedEmail = normalizedEmail,
            UserName = email,
            NormalizedUserName = normalizedEmail,
            DisplayName = displayName,
            PhoneNumber = Guard.OptionalTrimmed(request.PhoneNumber)
        };
        account.PasswordHash = passwordHasher.HashPassword(account, request.Password);
        DTOs.Auth.ManagedUser response;
        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            if (await users.GetByNormalizedEmailAsync(normalizedEmail, cancellationToken)is not null)
                throw new ConflictAppException(AppErrorCodes.AccountExists);
            var roleId = await users.GetRoleIdByNormalizedNameAsync(roleName.ToUpperInvariant(), cancellationToken) ?? throw new ConfigurationAppException(AppErrorCodes.RoleNotConfigured);

            await users.CreateAsync(account, cancellationToken);

            await EnsureRoleAssignedAsync(account.Id, roleId, cancellationToken: cancellationToken);
            response = await GetByIdAsync(account.Id, cancellationToken);
            await UnitOfWork.Save(cancellationToken);
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }

        await accountEmails.SendWelcomeAsync(account, cancellationToken);

        return response;
    }

    public async Task<DTOs.Auth.ManagedUser> UpdateAsync(Guid userId, DTOs.Auth.UpdateManagedUserInput request, Guid updatedBy, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var email = NormalizeEmailInput(request.Email);
        var normalizedEmail = NormalizeEmail(email);
        var displayName = NormalizeDisplayName(request.DisplayName);
        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            var existing = await users.GetManagedUserByIdAsync(userId, cancellationToken) ?? throw new NotFoundAppException();

            var emailOwner = await users.GetByNormalizedEmailAsync(normalizedEmail, cancellationToken);
            if (emailOwner is not null && emailOwner.Id != userId)
                throw new ConflictAppException(AppErrorCodes.AccountExists);
            await users.UpdateManagedUserAsync(userId, email, normalizedEmail, displayName, Guard.OptionalTrimmed(request.PhoneNumber), updatedBy, cancellationToken);

            var updated = await users.GetManagedUserByIdAsync(existing.Id, cancellationToken) ?? throw new NotFoundAppException();

            var response = BuildManagedUser(updated, await users.GetRolesAsync(userId, cancellationToken));
            await UnitOfWork.Save(cancellationToken);

            return response;
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Auth.ManagedUser> EnableShopDeskAsync(Guid userId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (!(await users.GetRolesAsync(actorUserId, cancellationToken)).Contains(AppRoles.PlatformAdmin))
            throw new ForbiddenAppException();
        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            _ = await users.GetManagedUserByIdAsync(userId, cancellationToken) ?? throw new NotFoundAppException();

            var roles = await users.GetRolesAsync(userId, cancellationToken);
            if (!roles.Any(role => role is AppRoles.ShopOwner or AppRoles.ShopStaff or AppRoles.PlatformAdmin))
            {
                var roleId = await users.GetRoleIdByNormalizedNameAsync(AppRoles.ShopStaff.ToUpperInvariant(), cancellationToken) ?? throw new ConfigurationAppException(AppErrorCodes.RoleNotConfigured);

                await EnsureRoleAssignedAsync(userId, roleId, actorUserId, cancellationToken);
            }

            var response = await GetByIdAsync(userId, cancellationToken);
            await UnitOfWork.Save(cancellationToken);

            return response;
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    public async Task DeleteAsync(Guid userId, Guid deletedBy, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            _ = await users.GetManagedUserByIdAsync(userId, cancellationToken) ?? throw new NotFoundAppException();
            if (userId == deletedBy)
                throw new ConflictAppException(AppErrorCodes.CannotDeleteCurrentUser);
            var roles = await users.GetRolesAsync(userId, cancellationToken);
            if (roles.Contains(AppRoles.PlatformAdmin, StringComparer.OrdinalIgnoreCase))
            {
                var platformAdminRoleId = await users.GetRoleIdByNormalizedNameAsync(AppRoles.PlatformAdmin.ToUpperInvariant(), cancellationToken) ?? throw new ConfigurationAppException(AppErrorCodes.RoleNotConfigured);
                if (await users.GetActiveUserCountInRoleAsync(platformAdminRoleId, cancellationToken) <= 1)
                    throw new ConflictAppException(AppErrorCodes.LastPlatformAdmin);
            }

            await users.SoftDeleteAsync(userId, deletedBy, cancellationToken);
            await UnitOfWork.Save(cancellationToken);
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    private static string ResolveAssignableRole(string? requestedRole)
    {
        if (string.IsNullOrWhiteSpace(requestedRole))
            return AppRoles.Customer;
        var roleName = AssignableRoles.FirstOrDefault(role => role.Equals(requestedRole.Trim(), StringComparison.OrdinalIgnoreCase));

        return roleName ?? throw new ValidationAppException(AppErrorCodes.RoleAssignmentNotAllowed);
    }

    private DTOs.Auth.ManagedUser BuildManagedUser(Entities.Auth.ManagedUserRecord user, IReadOnlyList<string> roles)
    {
        var dto = mapper.Map<DTOs.Auth.ManagedUser>(user);
        dto.Roles = roles;

        return dto;
    }

    private static string NormalizeEmailInput(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ValidationAppException(AppErrorCodes.EmailRequired);

        return email.Trim();
    }

    private static string NormalizeDisplayName(string displayName)
    {
        if (string.IsNullOrWhiteSpace(displayName))
            throw new ValidationAppException(AppErrorCodes.DisplayNameRequired);

        return displayName.Trim();
    }

    private static string NormalizeEmail(string email)
    {
        return email.ToUpperInvariant();
    }

    private async Task EnsureRoleAssignedAsync(Guid userId, Guid roleId, Guid? actorUserId = null, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            var assignment = await users.GetRoleAssignmentAsync(userId, roleId, cancellationToken);
            if (assignment is null)
            {
                var id = UnitOfWork.GeneratePrimaryKey();
                if (!await users.CreateRoleAssignmentAsync(id, userId, roleId, actorUserId, cancellationToken))
                {
                    throw new ConflictAppException();
                }
            }
            else if (assignment.IsDeleted)
            {
                if (!await users.RestoreRoleAssignmentAsync(assignment.Id, actorUserId, cancellationToken))
                {
                    throw new ConflictAppException();
                }
            }

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return;
        }
        catch
        {
            if (ownsTransaction)
            {
                await UnitOfWork.Rollback();
            }

            throw;
        }
    }
}
