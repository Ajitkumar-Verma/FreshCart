using Responses = FreshCart.Common.Responses;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Auth;
using FreshCart.Common.Configuration;
using FreshCart.Common.Constants;
using FreshCart.IService.Auth;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Security.Cryptography;

namespace FreshCart.Service.Auth;
public sealed class JwtTokenService(IOptions<JwtOptions> options) : IJwtTokenService
{
    public Responses.Get.Auth.AuthResponse CreateToken(Entities.Auth.UserAccount user, IReadOnlyList<string> roles, Guid sessionId)
    {
        var settings = options.Value;
        var signingKey = Encoding.UTF8.GetBytes(settings.SigningKey);
        var expires = DateTime.UtcNow.AddMinutes(settings.ExpirationMinutes);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(TokenClaimNames.Name, user.DisplayName),
            new(TokenClaimNames.SessionId, sessionId.ToString()),
            new(TokenClaimNames.SecurityStamp, user.SecurityStamp ?? string.Empty)
        };
        claims.AddRange(roles.Select(role => new Claim(TokenClaimNames.Role, role)));
        var token = new JwtSecurityToken(settings.Issuer, settings.Audience, claims, expires: expires, signingCredentials: new SigningCredentials(new SymmetricSecurityKey(signingKey), SecurityAlgorithms.HmacSha256));

        return new Responses.Get.Auth.AuthResponse
        {
            UserId = user.Id,
            Email = user.Email,
            DisplayName = user.DisplayName,
            Roles = roles,
            AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAtUtc = expires
        };
    }

    public string CreateRefreshToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(RefreshTokenOptions.Bytes));
    }

    public string HashRefreshToken(string refreshToken)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));
    }
}
