using FreshCart.Service.Common;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Auth;
using FreshCart.Common.Configuration;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.Common.Persistence;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Auth;
using FreshCart.IService.Auth;
using FreshCart.IService.Notifications;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;

namespace FreshCart.Service.Auth;
public sealed class PasswordService(
    ICoreServices coreServices,
    IUserRepository users,
    IRefreshTokenRepository refreshTokens,
    IPasswordHasher<Entities.Auth.UserAccount> passwordHasher,
    IDataProtectionProvider protection,
    IEmailSender emailSender,
    IAccountEmailService accountEmails,
    IOptions<PasswordRecoveryOptions> recoveryOptions,
    IOptions<SmtpOptions> smtpOptions,
    IErrorLocalizer localizer,
    ILogger<PasswordService> logger
)
    : ServiceBase(coreServices), IPasswordService
{
    private readonly ITimeLimitedDataProtector _protector = protection.CreateProtector(PasswordPolicy.TokenPurpose).ToTimeLimitedDataProtector();

    public async Task ForgotAsync(DTOs.Auth.ForgotPasswordInput request)
    {
        var settings = recoveryOptions.Value;
        Guard.ThrowIf<ConfigurationAppException>(string.IsNullOrWhiteSpace(settings.ResetUrl) || string.IsNullOrWhiteSpace(smtpOptions.Value.Host) || string.IsNullOrWhiteSpace(smtpOptions.Value.FromAddress), PasswordPolicy.RecoveryNotConfigured);

        Entities.Auth.UserAccount? user;
        await using (var unitOfWork = await InitialiseUnitOfWork())
        {
            user = await users.GetByNormalizedEmailAsync(unitOfWork, request.Email.Trim().ToUpperInvariant());
        }

        if (user is null)
        {
            return;
        }

        var token = _protector.Protect(JsonSerializer.Serialize(new PasswordServiceResetTicket
        {
            UserId = user.Id,
            NormalizedEmail = user.NormalizedEmail,
            SecurityStamp = user.SecurityStamp
        }), TimeSpan.FromMinutes(PasswordPolicy.TokenLifetimeMinutes));
        var separator = settings.ResetUrl!.Contains('?') ? "&" : "?";
        var link = settings.ResetUrl + separator + "email=" + Uri.EscapeDataString(user.Email) + "&token=" + Uri.EscapeDataString(token);
        var culture = CultureInfo.GetCultureInfo(settings.Language);
        var body = string.Format(culture, localizer.GetMessage(PasswordPolicy.ResetEmailBody, settings.Language), link, PasswordPolicy.TokenLifetimeMinutes);

        try
        {
            await emailSender.SendAsync(user.Email, localizer.GetMessage(PasswordPolicy.ResetEmailTitle, settings.Language), body).WaitAsync(TimeSpan.FromSeconds(PasswordPolicy.EmailTimeoutSeconds));
        }
        catch (Exception exception)
        {
            // Keep transport failures from disclosing whether an account exists. Never log the reset link.
            logger.LogWarning("Password reset email delivery failed ({ExceptionType}).", exception.GetType().Name);
        }
    }

    public async Task ResetAsync(DTOs.Auth.ResetPasswordInput request)
    {
        ValidatePassword(request.NewPassword);

        PasswordServiceResetTicket ticket;
        try
        {
            ticket = JsonSerializer.Deserialize<PasswordServiceResetTicket>(_protector.Unprotect(request.Token)) ?? throw new CryptographicException();
        }
        catch (Exception exception) when (exception is CryptographicException or JsonException or FormatException or ArgumentException)
        {
            throw new ValidationAppException(PasswordPolicy.InvalidResetToken);
        }

        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);

        Entities.Auth.UserAccount user;
        try
        {
            user = Guard.ThrowIfNull<ValidationAppException, Entities.Auth.UserAccount>(await users.GetByIdAsync(unitOfWork, ticket.UserId), PasswordPolicy.InvalidResetToken);
            Guard.ThrowIf<ValidationAppException>(user.NormalizedEmail != request.Email.Trim().ToUpperInvariant() || user.NormalizedEmail != ticket.NormalizedEmail || user.SecurityStamp != ticket.SecurityStamp, PasswordPolicy.InvalidResetToken);

            await UpdatePasswordAsync(unitOfWork, user, request.NewPassword);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }

        await accountEmails.SendPasswordChangedAsync(Mapper.Map<DTOs.Auth.AccountEmailRecipient>(user));
    }

    public async Task ChangeAsync(Guid userId, DTOs.Auth.ChangePasswordInput request)
    {
        ValidatePassword(request.NewPassword);

        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);

        Entities.Auth.UserAccount user;
        try
        {
            user = Guard.ThrowIfNull<UnauthorizedAppException, Entities.Auth.UserAccount>(await users.GetByIdAsync(unitOfWork, userId), AppErrorCodes.Unauthorized);
            Guard.ThrowIf<ValidationAppException>(passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.CurrentPassword) == PasswordVerificationResult.Failed, PasswordPolicy.CurrentPasswordInvalid);

            await UpdatePasswordAsync(unitOfWork, user, request.NewPassword);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }

        await accountEmails.SendPasswordChangedAsync(Mapper.Map<DTOs.Auth.AccountEmailRecipient>(user));
    }

    public async Task<bool> IsSessionValidAsync(Guid userId, string? securityStamp)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        var user = await users.GetByIdAsync(unitOfWork, userId);

        return user is not null && (user.SecurityStamp ?? string.Empty) == (securityStamp ?? string.Empty);
    }

    /// <summary>Replaces the user's password hash and revokes every refresh token in the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="user">The user whose password changes.</param>
    /// <param name="password">The new plain password.</param>
    private async Task UpdatePasswordAsync(IUnitOfWork unitOfWork, Entities.Auth.UserAccount user, string password)
    {
        Guard.ThrowIf<ValidationAppException>(passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password) != PasswordVerificationResult.Failed, PasswordPolicy.PasswordUnchanged);

        await users.UpdatePasswordAsync(unitOfWork, user.Id, passwordHasher.HashPassword(user, password), Guid.NewGuid().ToString("N"));

        await refreshTokens.RevokeAllAsync(unitOfWork, user.Id);
    }

    /// <summary>Checks the new password length rules.</summary>
    /// <param name="password">The new plain password.</param>
    private static void ValidatePassword(string password)
    {
        Guard.ThrowIf<ValidationAppException>(string.IsNullOrWhiteSpace(password) || password.Length < AuthPolicy.MinimumPasswordLength || password.Length > AuthPolicy.MaximumPasswordLength, AppErrorCodes.PasswordTooShort);
    }
}
