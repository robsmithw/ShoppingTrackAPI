using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;

using Amazon.CognitoIdentityProvider.Model;

using FluentAssertions;

using Microsoft.Extensions.Configuration;

using ShoppingTrackAPI.Configuration;
using ShoppingTrackAPI.LocalMode;

using Xunit;

namespace ShoppingTrackAPIUnitTest.LocalMode
{
    public class LocalCognitoUserManagementTests
    {
        private const string SigningKey = "local-user-management-test-signing-key-32bytes";
        private const string UserPoolId = "local-user-pool";
        private const string AppClientId = "local-app-client";

        [Fact]
        public async System.Threading.Tasks.Task OnCreateAndAuthenticate_ShouldReturnSignedAccessToken()
        {
            var (cognito, tokenService) = CreateServices();
            await CreateUserAsync(cognito, "alice", "P@ssw0rd!");

            var response = await cognito.AdminAuthenticateUserAsync(
                "alice", "P@ssw0rd!", UserPoolId, AppClientId);

            response.AuthenticationResult.Should().NotBeNull();
            response.AuthenticationResult.TokenType.Should().Be("Bearer");
            response.AuthenticationResult.ExpiresIn.Should().Be(LocalModeSettings.AccessTokenExpiryMinutes * 60);

            var principal = new JwtSecurityTokenHandler().ValidateToken(
                response.AuthenticationResult.AccessToken,
                tokenService.CreateTokenValidationParameters(),
                out _);
            principal.Identity.Name.Should().Be("alice");
        }

        [Fact]
        public async System.Threading.Tasks.Task OnAuthenticate_WithWrongPassword_ShouldReturnNoAuthenticationResult()
        {
            var (cognito, _) = CreateServices();
            await CreateUserAsync(cognito, "alice", "P@ssw0rd!");

            var response = await cognito.AdminAuthenticateUserAsync(
                "alice", "wrong-password", UserPoolId, AppClientId);

            response.AuthenticationResult.Should().BeNull();
        }

        [Fact]
        public async System.Threading.Tasks.Task OnAuthenticate_WithUnknownUser_ShouldReturnNoAuthenticationResult()
        {
            var (cognito, _) = CreateServices();

            var response = await cognito.AdminAuthenticateUserAsync(
                "ghost", "P@ssw0rd!", UserPoolId, AppClientId);

            response.AuthenticationResult.Should().BeNull();
        }

        [Fact]
        public async System.Threading.Tasks.Task OnAuthenticate_AfterDisable_ShouldReturnNoAuthenticationResult()
        {
            var (cognito, _) = CreateServices();
            await CreateUserAsync(cognito, "alice", "P@ssw0rd!");

            await cognito.AdminDisableUserAsync("alice", UserPoolId);
            var disabledResponse = await cognito.AdminAuthenticateUserAsync(
                "alice", "P@ssw0rd!", UserPoolId, AppClientId);
            disabledResponse.AuthenticationResult.Should().BeNull();
        }

        [Fact]
        public async System.Threading.Tasks.Task OnAuthenticate_AfterDelete_ShouldReturnNoAuthenticationResult()
        {
            var (cognito, _) = CreateServices();
            await CreateUserAsync(cognito, "alice", "P@ssw0rd!");

            await cognito.AdminDeleteUserAsync("alice", UserPoolId);

            var response = await cognito.AdminAuthenticateUserAsync(
                "alice", "P@ssw0rd!", UserPoolId, AppClientId);
            response.AuthenticationResult.Should().BeNull();
        }

        [Fact]
        public async System.Threading.Tasks.Task OnCreateUser_WithDuplicateUsername_ShouldThrow()
        {
            var (cognito, _) = CreateServices();
            await CreateUserAsync(cognito, "alice", "P@ssw0rd!");

            Func<System.Threading.Tasks.Task> act = () => CreateUserAsync(cognito, "alice", "P@ssw0rd!");

            await act.Should().ThrowAsync<InvalidOperationException>();
        }

        [Fact]
        public async System.Threading.Tasks.Task OnGroupOperations_ShouldKeepUserAuthenticatable()
        {
            var (cognito, _) = CreateServices();
            await CreateUserAsync(cognito, "alice", "P@ssw0rd!");

            await cognito.AdminAddUserToGroupAsync("alice", UserPoolId, "shoppers");
            await cognito.AdminRemoveUserFromGroupAsync("alice", UserPoolId, "shoppers");

            var response = await cognito.AdminAuthenticateUserAsync(
                "alice", "P@ssw0rd!", UserPoolId, AppClientId);
            response.AuthenticationResult.Should().NotBeNull();
        }

        private static (LocalCognitoUserManagement Cognito, LocalTokenService TokenService) CreateServices()
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    { LocalModeSettings.SigningKeyKey, SigningKey }
                })
                .Build();
            var tokenService = new LocalTokenService(configuration);
            return (new LocalCognitoUserManagement(tokenService), tokenService);
        }

        private static System.Threading.Tasks.Task CreateUserAsync(
            LocalCognitoUserManagement cognito, string username, string password)
        {
            return cognito.AdminCreateUserAsync(
                username,
                password,
                UserPoolId,
                AppClientId,
                new List<AttributeType> { new AttributeType { Name = "email", Value = $"{username}@example.com" } });
        }
    }
}
