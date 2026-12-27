using System;
using System.Threading.Tasks;

using FluentAssertions;

using ShoppingTrackAPI.Features.Items;
using ShoppingTrackAPI.Models;

using Xunit;

namespace ShoppingTrackAPIUnitTest.Features.Items
{
    public class ItemMappingTests
    {
        [Fact]
        public void ToResponse_MapsAllItemFields()
        {
            var item = new Item
            {
                Id = Guid.NewGuid(),
                UserId = Guid.NewGuid(),
                Name = "Milk",
                PreviousPrice = 2.5m,
                LastStoreId = Guid.NewGuid(),
                CurrentStoreId = Guid.NewGuid(),
                Purchased = true,
                ModifiedDate = DateTime.UtcNow,
                IsDeleted = false
            };

            var response = item.ToResponse();

            response.Should().BeEquivalentTo(new ItemResponse(
                item.Id,
                item.UserId,
                item.Name,
                item.PreviousPrice,
                item.LastStoreId,
                item.CurrentStoreId,
                item.Purchased,
                item.CreatedDate,
                item.ModifiedDate,
                item.IsDeleted));
        }

        [Fact]
        public void ToResponse_PreservesNullOptionalFields()
        {
            var item = new Item
            {
                Id = Guid.NewGuid(),
                UserId = Guid.NewGuid(),
                Name = "Bread",
                PreviousPrice = null,
                ModifiedDate = null
            };

            var response = item.ToResponse();

            response.PreviousPrice.Should().BeNull();
            response.ModifiedDate.Should().BeNull();
        }

        [Fact]
        public void ToResponse_ReturnsNullForNullItem()
        {
            Item item = null;

            item.ToResponse().Should().BeNull();
        }

        [Fact]
        public void ToEntity_MapsAllRequestFieldsAndKeepsProvidedAuditValues()
        {
            var createdDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var id = Guid.NewGuid();
            var request = new ItemRequest(
                Id: id,
                UserId: Guid.NewGuid(),
                Name: "Cheese",
                PreviousPrice: 4.25m,
                LastStoreId: Guid.NewGuid(),
                CurrentStoreId: Guid.NewGuid(),
                Purchased: false,
                CreatedDate: createdDate,
                ModifiedDate: null,
                IsDeleted: true);

            var entity = request.ToEntity();

            entity.Id.Should().Be(id);
            entity.UserId.Should().Be(request.UserId);
            entity.Name.Should().Be("Cheese");
            entity.PreviousPrice.Should().Be(4.25m);
            entity.LastStoreId.Should().Be(request.LastStoreId);
            entity.CurrentStoreId.Should().Be(request.CurrentStoreId);
            entity.Purchased.Should().BeFalse();
            entity.CreatedDate.Should().Be(createdDate);
            entity.ModifiedDate.Should().BeNull();
            entity.IsDeleted.Should().BeTrue();
        }

        [Fact]
        public void ToEntity_SeedIdAndCreatedDateWhenNotProvided()
        {
            var request = new ItemRequest(
                Id: null,
                UserId: Guid.NewGuid(),
                Name: "Eggs",
                PreviousPrice: null,
                LastStoreId: Guid.NewGuid(),
                CurrentStoreId: Guid.NewGuid(),
                Purchased: false,
                CreatedDate: default,
                ModifiedDate: null,
                IsDeleted: false);

            var entity = request.ToEntity();

            entity.Id.Should().NotBe(Guid.Empty);
            entity.CreatedDate.Should().NotBe(default);
        }

        [Fact]
        public void ToEntity_ReturnsNullForNullRequest()
        {
            ItemRequest request = null;

            request.ToEntity().Should().BeNull();
        }

        [Fact]
        public void RequestToEntityToResponse_RoundTripKeepsContractFields()
        {
            var request = new ItemRequest(
                Id: Guid.NewGuid(),
                UserId: Guid.NewGuid(),
                Name: "Apples",
                PreviousPrice: 1.98m,
                LastStoreId: Guid.NewGuid(),
                CurrentStoreId: Guid.NewGuid(),
                Purchased: false,
                CreatedDate: new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                ModifiedDate: null,
                IsDeleted: false);

            var entity = request.ToEntity();
            var response = entity.ToResponse();

            response.Should().BeEquivalentTo(new ItemResponse(
                request.Id.Value,
                request.UserId,
                request.Name,
                request.PreviousPrice,
                request.LastStoreId,
                request.CurrentStoreId,
                request.Purchased,
                request.CreatedDate,
                request.ModifiedDate,
                request.IsDeleted));
        }
    }
}
