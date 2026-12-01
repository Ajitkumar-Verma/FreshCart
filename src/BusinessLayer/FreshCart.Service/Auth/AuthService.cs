using FreshCart.Common.Auth;
using FreshCart.Common.Constants;
using FreshCart.Common.Configuration;
using FreshCart.Common.Exceptions;
using FreshCart.IRepository.Auth;
using FreshCart.IService.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace FreshCart.Service.Auth;

public sealed class AuthService(
    IUserRepository users,
    IPasswordHasher<UserAccount> passwordHasher,
    IJwtTokenService tokenService,
    IRefreshTokenRepository refreshTokens,
    IOptions<BootstrapOptions> bootstrapOptions,
    IOptions<JwtOptions> jwtOptions,
    FreshCart.Common.Persistence.IIdGenerator idGenerator,
    FreshCart.Common.Persistence.IUnitOfWork unitOfWork,
    FreshCart.Common.Persistence.ITenantContext tenantContext) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var user = MakeUser(request.Email, request.DisplayName, request.PhoneNumber, request.Password);
        user = WithTenant(user);
        return await CreateAccountAsync(user, AppRoles.Customer, false, cancellationToken);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await users.GetByNormalizedEmailAsync(NormalizeEmail(request.Email), cancellationToken);
        if (user is null || passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
            throw new UnauthorizedAppException(AppErrorCodes.InvalidCredentials);
        if (tenantContext.TenantId.HasValue && user.TenantId != tenantContext.TenantId)
            throw new UnauthorizedAppException(AppErrorCodes.InvalidCredentials);
        var roles = await users.GetRolesAsync(user.Id, cancellationToken);
        return await IssueTokenPairAsync(user, roles, cancellationToken);
    }

    public async Task<AuthResponse> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            throw new ValidationAppException();
        var tokenHash = tokenService.HashRefreshToken(request.RefreshToken.Trim());
        var current = await refreshTokens.GetActiveByHashAsync(tokenHash, cancellationToken)
            ?? throw new UnauthorizedAppException(AppErrorCodes.InvalidCredentials);
        var user = await users.GetByIdAsync(current.UserId, cancellationToken)
            ?? throw new UnauthorizedAppException(AppErrorCodes.InvalidCredentials);
        var roles = await users.GetRolesAsync(user.Id, cancellationToken);
        await unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            if (!await refreshTokens.RevokeAsync(current.Id, user.Id, cancellationToken))
                throw new UnauthorizedAppException(AppErrorCodes.InvalidCredentials);
            var response = await IssueTokenPairAsync(user, roles, cancellationToken, current.TokenFamilyId);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return response;
        }
        catch
        {
            await unitOfWork.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task<AuthResponse> CreatePlatformAdminAsync(CreateSuperUserRequest request, CancellationToken cancellationToken = default)
    {
        var user = MakeUser(request.Email, request.DisplayName, null, request.Password);
        user = WithTenant(user);
        return await CreateAccountAsync(user, AppRoles.PlatformAdmin, false, cancellationToken);
    }

    public async Task<AuthResponse> BootstrapPlatformAdminAsync(CreateSuperUserRequest request, string? suppliedKey, CancellationToken cancellationToken = default)
    {
        var expectedKey = bootstrapOptions.Value.SuperUserKey;
        if (string.IsNullOrWhiteSpace(expectedKey) || string.IsNullOrWhiteSpace(suppliedKey) ||
            !CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expectedKey), Encoding.UTF8.GetBytes(suppliedKey)))
            throw new ForbiddenAppException(AppErrorCodes.BootstrapKeyInvalid);

        var user = MakeUser(request.Email, request.DisplayName, null, request.Password);
        user = WithTenant(user);
        return await CreateAccountAsync(user, AppRoles.PlatformAdmin, true, cancellationToken);
    }

    private async Task<AuthResponse> CreateAccountAsync(UserAccount user, string roleName, bool requireFirstRoleAssignment, CancellationToken cancellationToken)
    {
        await unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            if (await users.GetByNormalizedEmailAsync(user.NormalizedEmail, cancellationToken) is not null)
                throw new ConflictAppException(AppErrorCodes.AccountExists);

            var normalizedRoleName = roleName.ToUpperInvariant();
            var roleId = await users.GetRoleIdByNormalizedNameAsync(normalizedRoleName, cancellationToken);
            if (roleId is null)
                throw new ConfigurationAppException(AppErrorCodes.RoleNotConfigured);

            if (requireFirstRoleAssignment && await users.HasActiveUserInRoleAsync(roleId.Value, cancellationToken))
                throw new ConflictAppException(AppErrorCodes.BootstrapAlreadyUsed);

            await users.CreateAsync(user, cancellationToken);

            await users.AssignRoleAsync(user.Id, roleId.Value, cancellationToken);

            var roles = await users.GetRolesAsync(user.Id, cancellationToken);
            var response = await IssueTokenPairAsync(user, roles, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return response;
        }
        catch
        {
            await unitOfWork.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    private UserAccount MakeUser(string email, string displayName, string? phoneNumber, string password)
    {
        if (string.IsNullOrWhiteSpace(email)) throw new ValidationAppException(AppErrorCodes.EmailRequired);
        if (string.IsNullOrWhiteSpace(displayName)) throw new ValidationAppException(AppErrorCodes.DisplayNameRequired);
        if (password.Length < AuthPolicy.MinimumPasswordLength) throw new ValidationAppException(AppErrorCodes.PasswordTooShort);
        email = email.Trim();
        displayName = displayName.Trim();
        var normalized = NormalizeEmail(email);
        var account = new UserAccount
        {
            Id = idGenerator.NewId(), Email = email, NormalizedEmail = normalized,
            UserName = email, NormalizedUserName = normalized, DisplayName = displayName,
            PhoneNumber = phoneNumber?.Trim()
        };
        return new UserAccount
        {
            Id = account.Id, Email = account.Email, NormalizedEmail = account.NormalizedEmail,
            UserName = account.UserName, NormalizedUserName = account.NormalizedUserName,
            DisplayName = account.DisplayName, PhoneNumber = account.PhoneNumber,
            PasswordHash = passwordHasher.HashPassword(account, password)
        };
    }

    private UserAccount WithTenant(UserAccount user)
    {
        return new UserAccount
        {
            Id = user.Id,
            TenantId = tenantContext.TenantId,
            Email = user.Email,
            NormalizedEmail = user.NormalizedEmail,
            UserName = user.UserName,
            NormalizedUserName = user.NormalizedUserName,
            DisplayName = user.DisplayName,
            PhoneNumber = user.PhoneNumber,
            PasswordHash = user.PasswordHash
        };
    }

    private static string NormalizeEmail(string email) => email.Trim().ToUpperInvariant();

    private async Task<AuthResponse> IssueTokenPairAsync(UserAccount user, IReadOnlyList<string> roles, CancellationToken cancellationToken, Guid? tokenFamilyId = null)
    {
        var response = tokenService.CreateToken(user, roles);
        var refreshToken = tokenService.CreateRefreshToken();
        var refreshExpires = DateTime.UtcNow.AddDays(jwtOptions.Value.RefreshTokenExpirationDays);
        response.RefreshToken = refreshToken;
        response.RefreshTokenExpiresAtUtc = refreshExpires;
        await refreshTokens.CreateAsync(new RefreshTokenRecord
        {
            Id = idGenerator.NewId(),
            UserId = user.Id,
            TokenHash = tokenService.HashRefreshToken(refreshToken),
            TokenFamilyId = tokenFamilyId ?? idGenerator.NewId(),
            ExpiresAt = refreshExpires
        }, user.Id, cancellationToken);
        return response;
    }
}


