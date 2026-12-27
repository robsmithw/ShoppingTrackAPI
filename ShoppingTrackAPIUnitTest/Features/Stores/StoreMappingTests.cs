using System;

using FluentAssertions;

using ShoppingTrackAPI.Features.Stores;
using ShoppingTrackAPI.Models;

using Xunit;

namespace ShoppingTrackAPIUnitTest.Features.Stores
{
    public class StoreMappingTests
    {
        [Fact]
        public void ToResponse_MapsAllStoreFields()
        {
            var store = new Store
            {
                Id = Guid.NewGuid(),
                Name = "Kroger",
                ModifiedDate = DateTime.UtcNow
            };

            var response = store.ToResponse();

            response.Should().BeEquivalentTo(new StoreResponse(
                store.Id,
                store.Name,
                store.CreatedDate,
                store.ModifiedDate,
                store.IsDeleted));
        }

        [Fact]
        public void ToResponse_ReturnsNullForNullStore()
        {
            Store store = null;

            store.ToResponse().Should().BeNull();
        }

        [Fact]
        public void ToEntity_MapsRequestFieldsAndKeepsProvidedAuditValues()
        {
            var createdDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var id = Guid.NewGuid();
            var request = new StoreRequest(
                Id: id,
                Name: "Publix",
                CreatedDate: createdDate,
                ModifiedDate: null,
                IsDeleted: true);

            var entity = request.ToEntity();

            entity.Id.Should().Be(id);
            entity.Name.Should().Be("Publix");
            entity.CreatedDate.Should().Be(createdDate);
            entity.ModifiedDate.Should().BeNull();
            entity.IsDeleted.Should().BeTrue();
        }

        [Fact]
        public void ToEntity_SeedIdAndCreatedDateWhenNotProvided()
        {
            var request = new StoreRequest(
                Id: null,
                Name: "ALDI",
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
            var request = new StoreRequest(
                Id: Guid.NewGuid(),
                Name: "Walmart",
                CreatedDate: new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                ModifiedDate: null,
                IsDeleted: false);

            var response = request.ToEntity().ToResponse();

            response.Should().BeEquivalentTo(new StoreResponse(
                request.Id.Value,
                request.Name,
                request.CreatedDate,
                request.ModifiedDate,
                request.IsDeleted));
        }
    }
}
