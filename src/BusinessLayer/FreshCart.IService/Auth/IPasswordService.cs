using FreshCart.Common.Auth;

namespace FreshCart.IService.Auth;
public interface IPasswordService
{
    /// <summary>Sends a short-lived reset link when the account exists without disclosing account existence.</summary>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task ForgotAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default);

    /// <summary>Consumes a reset token, changes the password, revokes sessions, and attempts a confirmation email after commit.</summary>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task ResetAsync(ResetPasswordRequest request, CancellationToken cancellationToken = default);

    /// <summary>Verifies and changes the password, revokes sessions, and attempts a confirmation email after commit.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task ChangeAsync(Guid userId, ChangePasswordRequest request, CancellationToken cancellationToken = default);

    /// <summary>Checks whether an active account still has the credential version carried by its access token.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="securityStamp">Security Stamp.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<bool> IsSessionValidAsync(Guid userId, string? securityStamp, CancellationToken cancellationToken = default);
}
