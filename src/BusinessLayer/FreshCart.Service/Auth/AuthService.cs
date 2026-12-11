using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using FreshCart.Common.Persistence;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Auth;
using FreshCart.Common.Constants;
using FreshCart.Common.Configuration;
using FreshCart.Common.Exceptions;
using FreshCart.IRepository.Auth;
using FreshCart.IService.Auth;
using FreshCart.IService.Notifications;
using FreshCart.Common.Validation;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace FreshCart.Service.Auth;
public sealed class AuthService(
    IUserRepository users,
    IPasswordHasher<Entities.Auth.UserAccount> passwordHasher,
    IJwtTokenService tokenService,
    IRefreshTokenRepository refreshTokens,
    IOptions<BootstrapOptions> bootstrapOptions,
    IOptions<JwtOptions> jwtOptions,
    IAccountEmailService accountEmails,
    IUnitOfWork unitOfWork,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), IAuthService
{
    public async Task<DTOs.Auth.Authentication> RegisterAsync(DTOs.Auth.RegisterInput request, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var user = MakeUser(request.Email, request.DisplayName, request.PhoneNumber, request.Password);

        return await CreateAccountAsync(user, AppRoles.Customer, false, cancellationToken);
    }

    public async Task<DTOs.Auth.Authentication> LoginAsync(DTOs.Auth.LoginInput request, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            var user = await users.GetByNormalizedEmailAsync(NormalizeEmail(request.Email), cancellationToken);
            if (user is null || passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
                throw new UnauthorizedAppException(AppErrorCodes.InvalidCredentials);
            var roles = await users.GetRolesAsync(user.Id, cancellationToken);
            var response = await IssueTokenPairAsync(user, roles, cancellationToken);
            await UnitOfWork.Save(cancellationToken);

            return response;
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Auth.Authentication> RefreshAsync(DTOs.Auth.RefreshTokenInput request, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            throw new ValidationAppException();
        var tokenHash = tokenService.HashRefreshToken(request.RefreshToken.Trim());
        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            var current = await refreshTokens.GetActiveByHashAsync(tokenHash, cancellationToken) ?? throw new UnauthorizedAppException(AppErrorCodes.InvalidCredentials);

            var user = await users.GetByIdAsync(current.UserId, cancellationToken) ?? throw new UnauthorizedAppException(AppErrorCodes.InvalidCredentials);

            var roles = await users.GetRolesAsync(user.Id, cancellationToken);
            if (!await refreshTokens.RevokeAsync(current.Id, user.Id, cancellationToken))
                throw new UnauthorizedAppException(AppErrorCodes.InvalidCredentials);
            var response = await IssueTokenPairAsync(user, roles, cancellationToken, current.TokenFamilyId);
            await UnitOfWork.Save(cancellationToken);

            return response;
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Auth.Authentication> CreatePlatformAdminAsync(DTOs.Auth.CreateSuperUserInput request, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var user = MakeUser(request.Email, request.DisplayName, null, request.Password);

        return await CreateAccountAsync(user, AppRoles.PlatformAdmin, false, cancellationToken);
    }

    public async Task<DTOs.Auth.Authentication> BootstrapPlatformAdminAsync(DTOs.Auth.CreateSuperUserInput request, string? suppliedKey, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var expectedKey = bootstrapOptions.Value.SuperUserKey;
        if (string.IsNullOrWhiteSpace(expectedKey) || string.IsNullOrWhiteSpace(suppliedKey) || !CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expectedKey), Encoding.UTF8.GetBytes(suppliedKey)))
            throw new ForbiddenAppException(AppErrorCodes.BootstrapKeyInvalid);
        var user = MakeUser(request.Email, request.DisplayName, null, request.Password);

        return await CreateAccountAsync(user, AppRoles.PlatformAdmin, true, cancellationToken);
    }

    private async Task<DTOs.Auth.Authentication> CreateAccountAsync(Entities.Auth.UserAccount user, string roleName, bool requireFirstRoleAssignment, CancellationToken cancellationToken)
    {
        DTOs.Auth.Authentication response;
        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            if (await users.GetByNormalizedEmailAsync(user.NormalizedEmail, cancellationToken)is not null)
                throw new ConflictAppException(AppErrorCodes.AccountExists);
            var normalizedRoleName = roleName.ToUpperInvariant();
            var roleId = await users.GetRoleIdByNormalizedNameAsync(normalizedRoleName, cancellationToken);
            if (roleId is null)
                throw new ConfigurationAppException(AppErrorCodes.RoleNotConfigured);
            if (requireFirstRoleAssignment && await users.HasActiveUserInRoleAsync(roleId.Value, cancellationToken))
                throw new ConflictAppException(AppErrorCodes.BootstrapAlreadyUsed);
            await users.CreateAsync(user, cancellationToken);

            user = await users.GetByIdAsync(user.Id, cancellationToken) ?? throw new InvalidOperationException("The created account could not be loaded.");

            await EnsureRoleAssignedAsync(user.Id, roleId.Value, user.Id, cancellationToken);

            var roles = await users.GetRolesAsync(user.Id, cancellationToken);
            response = await IssueTokenPairAsync(user, roles, cancellationToken);
            await UnitOfWork.Save(cancellationToken);
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }

        await accountEmails.SendWelcomeAsync(user, cancellationToken);

        return response;
    }

    private Entities.Auth.UserAccount MakeUser(string email, string displayName, string? phoneNumber, string password)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ValidationAppException(AppErrorCodes.EmailRequired);
        if (string.IsNullOrWhiteSpace(displayName))
            throw new ValidationAppException(AppErrorCodes.DisplayNameRequired);
        if (password.Length < AuthPolicy.MinimumPasswordLength)
            throw new ValidationAppException(AppErrorCodes.PasswordTooShort);
        email = email.Trim();
        displayName = displayName.Trim();
        var normalized = NormalizeEmail(email);
        var account = new Entities.Auth.UserAccount
        {
            Id = UnitOfWork.GeneratePrimaryKey(),
            Email = email,
            NormalizedEmail = normalized,
            UserName = email,
            NormalizedUserName = normalized,
            DisplayName = displayName,
            PhoneNumber = Guard.OptionalTrimmed(phoneNumber)
        };
        account.PasswordHash = passwordHasher.HashPassword(account, password);

        return account;
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToUpperInvariant();
    }

    private async Task<DTOs.Auth.Authentication> IssueTokenPairAsync(Entities.Auth.UserAccount user, IReadOnlyList<string> roles, CancellationToken cancellationToken, Guid? tokenFamilyId = null)
    {
        var familyId = tokenFamilyId ?? UnitOfWork.GeneratePrimaryKey();
        var response = tokenService.CreateToken(user, roles, familyId);
        var refreshToken = tokenService.CreateRefreshToken();
        var refreshExpires = DateTime.UtcNow.AddDays(jwtOptions.Value.RefreshTokenExpirationDays);
        response.RefreshToken = refreshToken;
        response.RefreshTokenExpiresAtUtc = refreshExpires;
        await refreshTokens.CreateAsync(new Entities.Auth.RefreshTokenRecord
        {
            Id = UnitOfWork.GeneratePrimaryKey(),
            UserId = user.Id,
            TokenHash = tokenService.HashRefreshToken(refreshToken),
            TokenFamilyId = familyId,
            ExpiresAt = refreshExpires
        }, user.Id, cancellationToken);

        return response;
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
