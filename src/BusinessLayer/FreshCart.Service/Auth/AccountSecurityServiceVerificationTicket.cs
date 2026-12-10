using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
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
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FreshCart.Service.Auth;
internal sealed class AccountSecurityServiceVerificationTicket
{
    public Guid UserId { get; set; }

    public string NormalizedEmail { get; set; } = string.Empty;

    public Guid EmailVersion { get; set; }

    public string? SecurityStamp { get; set; }
}
