using System;

using FluentAssertions;

using ShoppingTrackAPI.Features.Users;
using ShoppingTrackAPI.Models;

using Xunit;

namespace ShoppingTrackAPIUnitTest.Features.Users
{
    public class UserMappingTests
    {
        [Fact]
        public void ToResponse_MapsAllUserFields()
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = "mapped",
                Email = "mapped@user.com",
                Password = string.Empty,
                Admin = true,
                Validated = true,
                ModifiedDate = DateTime.UtcNow
            };

            var response = user.ToResponse();

            response.Should().BeEquivalentTo(new UserResponse(
                user.Id,
                user.Username,
                user.Email,
                user.Password,
                user.Admin,
                user.Validated,
                user.CreatedDate,
                user.ModifiedDate,
                user.IsDeleted));
        }

        [Fact]
        public void ToResponse_ReturnsNullForNullUser()
        {
            User user = null;

            user.ToResponse().Should().BeNull();
        }

        [Fact]
        public void ToEntity_MapsRequestFieldsAndKeepsProvidedAuditValues()
        {
            var createdDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var id = Guid.NewGuid();
            var request = new UserRequest(
                Id: id,
                Username: "requestUser",
                Email: "request@user.com",
                Password: "P@ssw0rd!",
                Admin: false,
                Validated: false,
                CreatedDate: createdDate,
                ModifiedDate: null,
                IsDeleted: true);

            var entity = request.ToEntity();

            entity.Id.Should().Be(id);
            entity.Username.Should().Be("requestUser");
            entity.Email.Should().Be(request.Email);
            entity.Password.Should().Be(request.Password);
            entity.Admin.Should().BeFalse();
            entity.Validated.Should().BeFalse();
            entity.CreatedDate.Should().Be(createdDate);
            entity.ModifiedDate.Should().BeNull();
            entity.IsDeleted.Should().BeTrue();
        }

        [Fact]
        public void ToEntity_SeedIdAndCreatedDateWhenNotProvided()
        {
            var request = new UserRequest(
                Id: null,
                Username: "seeded",
                Email: "seeded@user.com",
                Password: "P@ssw0rd!",
                Admin: false,
                Validated: false,
                CreatedDate: default,
                ModifiedDate: null,
                IsDeleted: false);

            var entity = request.ToEntity();

            entity.Id.Should().NotBe(Guid.Empty);
            entity.CreatedDate.Should().NotBe(default);
        }

        [Fact]
        public void RequestToEntityToResponse_RoundTripKeepsContractFields()
        {
            var request = new UserRequest(
                Id: Guid.NewGuid(),
                Username: "roundTrip",
                Email: "round@user.com",
                Password: string.Empty,
                Admin: false,
                Validated: true,
                CreatedDate: new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                ModifiedDate: null,
                IsDeleted: false);

            var response = request.ToEntity().ToResponse();

            response.Should().BeEquivalentTo(new UserResponse(
                request.Id.Value,
                request.Username,
                request.Email,
                request.Password,
                request.Admin,
                request.Validated,
                request.CreatedDate,
                request.ModifiedDate,
                request.IsDeleted));
        }
    }
}
