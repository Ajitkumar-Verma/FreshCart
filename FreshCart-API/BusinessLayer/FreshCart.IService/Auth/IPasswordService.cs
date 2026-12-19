using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Auth;

namespace FreshCart.IService.Auth;
/// <summary>Password recovery, reset and change.</summary>
public interface IPasswordService
{
    /// <summary>Sends a short-lived reset link when the account exists without disclosing account existence.</summary>
    /// <param name="request">Request.</param>
    /// <returns>The operation result.</returns>
    Task ForgotAsync(DTOs.Auth.ForgotPasswordInput request);

    /// <summary>Consumes a reset token, changes the password, revokes sessions, and attempts a confirmation email after commit.</summary>
    /// <param name="request">Request.</param>
    /// <returns>The operation result.</returns>
    Task ResetAsync(DTOs.Auth.ResetPasswordInput request);

    /// <summary>Verifies and changes the password, revokes sessions, and attempts a confirmation email after commit.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="request">Request.</param>
    /// <returns>The operation result.</returns>
    Task ChangeAsync(Guid userId, DTOs.Auth.ChangePasswordInput request);

    /// <summary>Checks whether an active account still has the credential version carried by its access token.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="securityStamp">Security Stamp.</param>
    /// <returns>The operation result.</returns>
    Task<bool> IsSessionValidAsync(Guid userId, string? securityStamp);
}
