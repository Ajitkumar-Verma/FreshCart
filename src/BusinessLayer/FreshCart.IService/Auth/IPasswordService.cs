using FreshCart.Common.Auth;

namespace FreshCart.IService.Auth;

public interface IPasswordService
{
    /// <summary>Sends a short-lived reset link when the account exists without disclosing account existence.</summary>
    Task ForgotAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default);

    /// <summary>Consumes a reset token, changes the password, revokes sessions, and attempts a confirmation email after commit.</summary>
    Task ResetAsync(ResetPasswordRequest request, CancellationToken cancellationToken = default);

    /// <summary>Verifies and changes the password, revokes sessions, and attempts a confirmation email after commit.</summary>
    Task ChangeAsync(Guid userId, ChangePasswordRequest request, CancellationToken cancellationToken = default);

    /// <summary>Checks whether an active account still has the credential version carried by its access token.</summary>
    Task<bool> IsSessionValidAsync(Guid userId, string? securityStamp, CancellationToken cancellationToken = default);
}
