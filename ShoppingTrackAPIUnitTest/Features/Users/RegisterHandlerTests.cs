using System;
using System.Linq;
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
    public class RegisterHandlerTests : UnitTestBase<RegisterHandler>
    {
        [Fact]
        public async Task OnRegister_WithNewUser_ShouldCreateUserAndClearPassword()
        {
            // Arrange
            var mocker = GetDefaultMocker();
            await using var context = GetDataContext();
            mocker.Use(typeof(ShoppingTrackContext), context);
            mocker.Use(typeof(IConfiguration), BuildConfiguration(withAwsSettings: true));

            var cognito = new Mock<ICognitoUserManagement>();
            cognito
                .Setup(x => x.AdminCreateUserAsync(
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<System.Collections.Generic.List<AttributeType>>()))
                .Returns(Task.CompletedTask);
            mocker.Use(typeof(ICognitoUserManagement), cognito.Object);

            var handler = mocker.CreateInstance<RegisterHandler>();
            var request = GetDefaultUserRequest();

            // Act
            var result = await handler.HandleAsync(request, CancellationToken.None);

            // Assert
            result.Successful.Should().BeTrue();
            result.Error.Should().BeEmpty();
            result.User.Should().NotBeNull();
            result.User.Username.Should().Be(request.Username);
            result.User.Email.Should().Be(request.Email);
            result.User.Id.Should().NotBe(Guid.Empty);

            var storedUser = context.User.FirstOrDefault(x => x.Email == request.Email);
            storedUser.Should().NotBeNull();
            storedUser.Password.Should().BeEmpty();
        }

        [Fact]
        public async Task OnRegister_WithExistingEmail_ShouldFailWithDuplicateEmailError()
        {
            // Arrange
            var mocker = GetDefaultMocker();
            await using var context = GetDataContext();
            context.User.Add(new User
            {
                Username = "existingUser",
                Email = "already@used.com",
                Password = "stored-hash-not-plain"
            });
            await context.SaveChangesAsync(CancellationToken.None);
            mocker.Use(typeof(ShoppingTrackContext), context);
            mocker.Use(typeof(IConfiguration), BuildConfiguration(withAwsSettings: true));

            var cognito = new Mock<ICognitoUserManagement>();
            mocker.Use(typeof(ICognitoUserManagement), cognito.Object);

            var handler = mocker.CreateInstance<RegisterHandler>();
            var request = GetDefaultUserRequest(email: "already@used.com");

            // Act
            var result = await handler.HandleAsync(request, CancellationToken.None);

            // Assert
            result.Successful.Should().BeFalse();
            result.Error.Should().Be("Email already in use.");
            result.User.Should().BeNull();
            cognito.Verify(x => x.AdminCreateUserAsync(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<System.Collections.Generic.List<AttributeType>>()), Times.Never);
        }

        [Fact]
        public async Task OnRegister_WithoutEmail_ShouldFailWithEmailRequiredError()
        {
            // Arrange
            var mocker = GetDefaultMocker();
            await using var context = GetDataContext();
            mocker.Use(typeof(ShoppingTrackContext), context);
            mocker.Use(typeof(IConfiguration), BuildConfiguration(withAwsSettings: true));

            var handler = mocker.CreateInstance<RegisterHandler>();
            var request = GetDefaultUserRequest(email: null);

            // Act
            var result = await handler.HandleAsync(request, CancellationToken.None);

            // Assert
            result.Successful.Should().BeFalse();
            result.Error.Should().Be("Email is required.");
            result.User.Should().BeNull();
        }

        [Fact]
        public async Task OnRegister_WithoutAwsConfiguration_ShouldFailWithConfigurationError()
        {
            // Arrange
            var mocker = GetDefaultMocker();
            await using var context = GetDataContext();
            mocker.Use(typeof(ShoppingTrackContext), context);
            mocker.Use(typeof(IConfiguration), BuildConfiguration(withAwsSettings: false));

            var handler = mocker.CreateInstance<RegisterHandler>();
            var request = GetDefaultUserRequest();

            // Act
            var result = await handler.HandleAsync(request, CancellationToken.None);

            // Assert
            result.Successful.Should().BeFalse();
            result.Error.Should().Be("Configuration is missing, please report this issue as a bug.");
            result.User.Should().BeNull();
        }

        private static UserRequest GetDefaultUserRequest(
            string username = "newUser",
            string email = "new@user.com",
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

        private static IConfiguration BuildConfiguration(bool withAwsSettings)
        {
            var settings = new System.Collections.Generic.Dictionary<string, string>();
            if (withAwsSettings)
            {
                settings["AWS:AppClientId"] = "test-app-client-id";
                settings["AWS:UserPoolId"] = "test-user-pool-id";
            }

            return new ConfigurationBuilder()
                .AddInMemoryCollection(settings)
                .Build();
        }
    }
}
