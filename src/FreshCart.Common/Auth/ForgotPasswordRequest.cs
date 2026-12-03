using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Auth;

public sealed record ForgotPasswordRequest([Required, EmailAddress, MaxLength(256)] string Email);
