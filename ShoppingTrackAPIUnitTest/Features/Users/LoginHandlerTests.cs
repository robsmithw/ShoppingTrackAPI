using System;
using System.Threading;
using System.Threading.Tasks;

using Amazon.CognitoIdentityProvider.Model;

using FluentAssertions;

using Microsoft.Extensions.Configuration;

using Moq;
using Moq.AutoMock;

using ShoppingTrackAPIUnitTest.Setup;
using ShoppingTrackAPI.Features.Users;
using ShoppingTrackAPI.Models;

using Xunit;

namespace ShoppingTrackAPIUnitTest.Features.Users
{
    public class LoginHandlerTests : UnitTestBase<LoginHandler>
    {
        [Fact]
        public async Task OnLogin_WithUnknownUser_ShouldFailWithUserNotFoundError()
        {
            // Arrange
            var mocker = GetDefaultMocker();
            await using var context = GetDataContext();
            mocker.Use(typeof(ShoppingTrackContext), context);
            mocker.Use(typeof(IConfiguration), BuildConfiguration());

            var cognito = new Mock<ICognitoUserManagement>();
            mocker.Use(typeof(ICognitoUserManagement), cognito.Object);

            var handler = mocker.CreateInstance<LoginHandler>();
            var request = GetDefaultUserRequest(username: "ghost");

            // Act
            var result = await handler.HandleAsync(request, CancellationToken.None);

            // Assert
            result.Successful.Should().BeFalse();
            result.Error.Should().Be("User not found.");
            result.LoginResponse.Should().BeNull();
            cognito.Verify(x => x.AdminAuthenticateUserAsync(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task OnLogin_WhenCognitoReturnsNoAuthenticationResult_ShouldFailWithNoAuthenticationResultError()
        {
            // Arrange
            var mocker = GetDefaultMocker();
            await using var context = GetDataContext();
            var storedUser = new User
            {
                Id = Guid.NewGuid(),
                Username = "knownUser",
                Email = "known@user.com"
            };
            context.User.Add(storedUser);
            await context.SaveChangesAsync(CancellationToken.None);
            mocker.Use(typeof(ShoppingTrackContext), context);
            mocker.Use(typeof(IConfiguration), BuildConfiguration());

            var cognito = new Mock<ICognitoUserManagement>();
            cognito
                .Setup(x => x.AdminAuthenticateUserAsync(
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new AdminInitiateAuthResponse());
            mocker.Use(typeof(ICognitoUserManagement), cognito.Object);

            var handler = mocker.CreateInstance<LoginHandler>();
            var request = GetDefaultUserRequest(username: storedUser.Username);

            // Act
            var result = await handler.HandleAsync(request, CancellationToken.None);

            // Assert
            result.Successful.Should().BeFalse();
            result.Error.Should().Be("No Authentication result.");
            result.LoginResponse.Should().BeNull();
        }

        [Fact]
        public async Task OnLogin_WithAuthenticatedCognitoUser_ShouldReturnLoginResponse()
        {
            // Arrange
            var mocker = GetDefaultMocker();
            await using var context = GetDataContext();
            var storedUser = new User
            {
                Id = Guid.NewGuid(),
                Username = "knownUser",
                Email = "known@user.com"
            };
            context.User.Add(storedUser);
            await context.SaveChangesAsync(CancellationToken.None);
            mocker.Use(typeof(ShoppingTrackContext), context);
            mocker.Use(typeof(IConfiguration), BuildConfiguration());

            var cognito = new Mock<ICognitoUserManagement>();
            cognito
                .Setup(x => x.AdminAuthenticateUserAsync(
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new AdminInitiateAuthResponse
                {
                    AuthenticationResult = new AuthenticationResultType
                    {
                        AccessToken = "test-access-token"
                    }
                });
            mocker.Use(typeof(ICognitoUserManagement), cognito.Object);

            var handler = mocker.CreateInstance<LoginHandler>();
            var request = GetDefaultUserRequest(username: storedUser.Username);

            // Act
            var result = await handler.HandleAsync(request, CancellationToken.None);

            // Assert
            result.Successful.Should().BeTrue();
            result.Error.Should().BeEmpty();
            result.LoginResponse.Should().NotBeNull();
            result.LoginResponse.UserId.Should().Be(storedUser.Id);
            result.LoginResponse.AccessToken.Should().Be("test-access-token");
        }

        private static UserRequest GetDefaultUserRequest(
            string username = "loginUser",
            string email = "login@user.com",
            string password = "P@ssw0rd!") =>
            new UserRequest(
                Id: null,
                Username: username,
                Email: email,
                Password: password,
                Admin: false,
                Validated: false,
                CreatedDate: default,
                ModifiedDate: null,
                IsDeleted: false);

        private static IConfiguration BuildConfiguration()
        {
            var settings = new System.Collections.Generic.Dictionary<string, string>
            {
                { "AWS:AppClientId", "test-app-client-id" },
                { "AWS:UserPoolId", "test-user-pool-id" }
            };

            return new ConfigurationBuilder()
                .AddInMemoryCollection(settings)
                .Build();
        }
    }
}
