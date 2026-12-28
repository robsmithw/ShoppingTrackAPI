using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using FluentAssertions;

using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

using ShoppingTrackAPI.Configuration;
using ShoppingTrackAPI.LocalMode;

using Xunit;

namespace ShoppingTrackAPIUnitTest.LocalMode
{
    public class LocalTokenServiceTests
    {
        private const string SigningKey = "local-test-signing-key-at-least-32-bytes-long";

        [Fact]
        public void OnCreateAccessToken_ShouldBeValidatedByLocalValidationParameters()
        {
            var service = CreateService(SigningKey);

            var token = service.CreateAccessToken("test-user");

            var handler = new JwtSecurityTokenHandler();
            var principal = handler.ValidateToken(
                token, service.CreateTokenValidationParameters(), out var validatedToken);

            validatedToken.Should().BeOfType<JwtSecurityToken>();
            principal.Identity.Name.Should().Be("test-user");
            principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value.Should().Be("test-user");
            ((JwtSecurityToken)validatedToken).Issuer.Should().Be(LocalModeSettings.Issuer);
            ((JwtSecurityToken)validatedToken).Audiences.Should().Contain(LocalModeSettings.Audience);
        }

        [Fact]
        public void OnCreateTokenValidationParameters_ShouldRejectTokenSignedWithDifferentKey()
        {
            var service = CreateService(SigningKey);
            var otherService = CreateService("a-different-local-signing-key-at-least-32-bytes");

            var token = otherService.CreateAccessToken("test-user");

            Action act = () => new JwtSecurityTokenHandler().ValidateToken(
                token, service.CreateTokenValidationParameters(), out _);

            act.Should().Throw<SecurityTokenInvalidSignatureException>();
        }

        [Fact]
        public void OnCreateTokenValidationParameters_ShouldRejectExpiredToken()
        {
            var service = CreateService(SigningKey);
            var expiredToken = CreateExpiredToken(SigningKey);

            Action act = () => new JwtSecurityTokenHandler().ValidateToken(
                expiredToken, service.CreateTokenValidationParameters(), out _);

            act.Should().Throw<SecurityTokenExpiredException>();
        }

        [Fact]
        public void OnConstructor_WithShortSigningKey_ShouldThrow()
        {
            Action act = () => CreateService("too-short");

            act.Should().Throw<InvalidOperationException>()
                .WithMessage($"*{LocalModeSettings.SigningKeyKey}*");
        }

        [Fact]
        public void OnConstructor_WithoutSigningKey_ShouldGenerateUsableKey()
        {
            var service = CreateService(null);

            var token = service.CreateAccessToken("test-user");

            Action act = () => new JwtSecurityTokenHandler().ValidateToken(
                token, service.CreateTokenValidationParameters(), out _);
            act.Should().NotThrow();
        }

        private static LocalTokenService CreateService(string signingKey)
        {
            var values = new Dictionary<string, string>();
            if (signingKey != null)
            {
                values[LocalModeSettings.SigningKeyKey] = signingKey;
            }

            var configuration = new ConfigurationBuilder().AddInMemoryCollection(values).Build();
            return new LocalTokenService(configuration);
        }

        private static string CreateExpiredToken(string signingKey)
        {
            var now = DateTime.UtcNow;
            var token = new JwtSecurityToken(
                issuer: LocalModeSettings.Issuer,
                audience: LocalModeSettings.Audience,
                claims: new[] { new Claim(ClaimTypes.Name, "test-user") },
                notBefore: now.AddMinutes(-10),
                expires: now.AddMinutes(-1),
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
                    SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
