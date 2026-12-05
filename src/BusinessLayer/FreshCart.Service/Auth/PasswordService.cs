using FreshCart.Common.Auth;
using FreshCart.Common.Configuration;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.Common.Persistence;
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
    IUserRepository users,
    IRefreshTokenRepository refreshTokens,
    IUnitOfWork unitOfWork,
    IPasswordHasher<UserAccount> passwordHasher,
    IDataProtectionProvider protection,
    IEmailSender emailSender,
    IAccountEmailService accountEmails,
    IOptions<PasswordRecoveryOptions> recoveryOptions,
    IOptions<SmtpOptions> smtpOptions,
    IErrorLocalizer localizer,
    ILogger<PasswordService> logger) : IPasswordService
{
    private readonly ITimeLimitedDataProtector protector = protection
        .CreateProtector(PasswordPolicy.TokenPurpose).ToTimeLimitedDataProtector();

    public async Task ForgotAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default)
    {
        var settings = recoveryOptions.Value;
        if (string.IsNullOrWhiteSpace(settings.ResetUrl) || string.IsNullOrWhiteSpace(smtpOptions.Value.Host)
            || string.IsNullOrWhiteSpace(smtpOptions.Value.FromAddress))
            throw new ConfigurationAppException(PasswordPolicy.RecoveryNotConfigured);

        var user = await users.GetByNormalizedEmailAsync(request.Email.Trim().ToUpperInvariant(), cancellationToken);
        if (user is null) return;

        var token = protector.Protect(JsonSerializer.Serialize(new ResetTicket
        {
            UserId = user.Id,
            NormalizedEmail = user.NormalizedEmail,
            SecurityStamp = user.SecurityStamp
        }),
            TimeSpan.FromMinutes(PasswordPolicy.TokenLifetimeMinutes));
        var separator = settings.ResetUrl.Contains('?') ? "&" : "?";
        var link = settings.ResetUrl + separator + "email=" + Uri.EscapeDataString(user.Email) + "&token=" + Uri.EscapeDataString(token);
        var culture = CultureInfo.GetCultureInfo(settings.Language);
        var body = string.Format(culture, localizer.GetMessage(PasswordPolicy.ResetEmailBody, settings.Language),
            link, PasswordPolicy.TokenLifetimeMinutes);
        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(TimeSpan.FromSeconds(PasswordPolicy.EmailTimeoutSeconds));
            await emailSender.SendAsync(user.Email, localizer.GetMessage(PasswordPolicy.ResetEmailTitle, settings.Language), body, timeout.Token);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception exception)
        {
            // Keep transport failures from disclosing whether an account exists. Never log the reset link.
            logger.LogWarning("Password reset email delivery failed ({ExceptionType}).", exception.GetType().Name);
        }
    }

    public async Task ResetAsync(ResetPasswordRequest request, CancellationToken cancellationToken = default)
    {
        ValidatePassword(request.NewPassword);
        ResetTicket ticket;
        try
        {
            ticket = JsonSerializer.Deserialize<ResetTicket>(protector.Unprotect(request.Token))
                ?? throw new CryptographicException();
        }
        catch (Exception exception) when (exception is CryptographicException or JsonException or FormatException or ArgumentException)
        {
            throw new ValidationAppException(PasswordPolicy.InvalidResetToken);
        }

        UserAccount user;
        await unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            user = await users.GetByIdAsync(ticket.UserId, cancellationToken)
                ?? throw new ValidationAppException(PasswordPolicy.InvalidResetToken);
            if (user.NormalizedEmail != request.Email.Trim().ToUpperInvariant()
                || user.NormalizedEmail != ticket.NormalizedEmail || user.SecurityStamp != ticket.SecurityStamp)
                throw new ValidationAppException(PasswordPolicy.InvalidResetToken);
            await UpdatePasswordAsync(user, request.NewPassword, cancellationToken);
            await unitOfWork.CommitAsync(cancellationToken);
        }
        catch
        {
            await unitOfWork.RollbackAsync(CancellationToken.None);
            throw;
        }
        await accountEmails.SendPasswordChangedAsync(user, cancellationToken);
    }

    public async Task ChangeAsync(Guid userId, ChangePasswordRequest request, CancellationToken cancellationToken = default)
    {
        ValidatePassword(request.NewPassword);
        UserAccount user;
        await unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            user = await users.GetByIdAsync(userId, cancellationToken) ?? throw new UnauthorizedAppException();
            if (passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.CurrentPassword) == PasswordVerificationResult.Failed)
                throw new ValidationAppException(PasswordPolicy.CurrentPasswordInvalid);
            await UpdatePasswordAsync(user, request.NewPassword, cancellationToken);
            await unitOfWork.CommitAsync(cancellationToken);
        }
        catch
        {
            await unitOfWork.RollbackAsync(CancellationToken.None);
            throw;
        }
        await accountEmails.SendPasswordChangedAsync(user, cancellationToken);
    }

    public async Task<bool> IsSessionValidAsync(Guid userId, string? securityStamp, CancellationToken cancellationToken = default)
    {
        var user = await users.GetByIdAsync(userId, cancellationToken);
        return user is not null && (user.SecurityStamp ?? string.Empty) == (securityStamp ?? string.Empty);
    }

    private async Task UpdatePasswordAsync(UserAccount user, string password, CancellationToken cancellationToken)
    {
        if (passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password) != PasswordVerificationResult.Failed)
            throw new ValidationAppException(PasswordPolicy.PasswordUnchanged);
        await users.UpdatePasswordAsync(user.Id, passwordHasher.HashPassword(user, password), Guid.NewGuid().ToString("N"), cancellationToken);
        await refreshTokens.RevokeAllAsync(user.Id, cancellationToken);
    }

    private static void ValidatePassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < AuthPolicy.MinimumPasswordLength
            || password.Length > AuthPolicy.MaximumPasswordLength)
            throw new ValidationAppException(AppErrorCodes.PasswordTooShort);
    }

    private sealed class ResetTicket
    {
        public Guid UserId { get; set; }

        public string NormalizedEmail { get; set; } = string.Empty;

        public string? SecurityStamp { get; set; }
    }
}
