using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

using ShoppingTrackAPI.Configuration;

namespace ShoppingTrackAPI.LocalMode
{
    public interface ILocalTokenService
    {
        string CreateAccessToken(string username);
        TokenValidationParameters CreateTokenValidationParameters();
    }

    /// <summary>
    /// Issues and validates HMAC-signed JWTs for local mode so that the login flow
    /// and the [Authorize] pipeline work end-to-end without Cognito.
    /// </summary>
    public sealed class LocalTokenService : ILocalTokenService
    {
        private readonly SymmetricSecurityKey _signingKey;

        public LocalTokenService(IConfiguration configuration)
        {
            var configuredKey = configuration[LocalModeSettings.SigningKeyKey];
            var keyBytes = string.IsNullOrEmpty(configuredKey)
                ? RandomNumberGenerator.GetBytes(32)
                : Encoding.UTF8.GetBytes(configuredKey);

            if (keyBytes.Length < 32)
            {
                throw new InvalidOperationException(
                    $"{LocalModeSettings.SigningKeyKey} must be at least 32 bytes long.");
            }

            _signingKey = new SymmetricSecurityKey(keyBytes);
        }

        public string CreateAccessToken(string username)
        {
            var now = DateTime.UtcNow;
            var token = new JwtSecurityToken(
                issuer: LocalModeSettings.Issuer,
                audience: LocalModeSettings.Audience,
                claims: new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, username),
                    new Claim(ClaimTypes.Name, username)
                },
                notBefore: now,
                expires: now.AddMinutes(LocalModeSettings.AccessTokenExpiryMinutes),
                signingCredentials: new SigningCredentials(_signingKey, SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public TokenValidationParameters CreateTokenValidationParameters()
        {
            return new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = _signingKey,
                ValidIssuer = LocalModeSettings.Issuer,
                ValidAudience = LocalModeSettings.Audience,
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };
        }
    }
}
