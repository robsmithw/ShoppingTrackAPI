using System;

using FluentAssertions;

using ShoppingTrackAPI.Features.Prices;
using ShoppingTrackAPI.Models;

using Xunit;

namespace ShoppingTrackAPIUnitTest.Features.Prices
{
    public class PriceMappingTests
    {
        [Fact]
        public void ToResponse_MapsAllPriceFields()
        {
            var price = new Price
            {
                Id = Guid.NewGuid(),
                ItemId = Guid.NewGuid(),
                UserId = Guid.NewGuid(),
                CurrentPrice = 2.18m,
                StoreId = Guid.NewGuid(),
                DateOfPrice = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                ModifiedDate = DateTime.UtcNow
            };

            var response = price.ToResponse();

            response.Should().BeEquivalentTo(new PriceResponse(
                price.Id,
                price.ItemId,
                price.UserId,
                price.CurrentPrice,
                price.StoreId,
                price.DateOfPrice,
                price.CreatedDate,
                price.ModifiedDate,
                price.IsDeleted));
        }

        [Fact]
        public void ToResponse_ReturnsNullForNullPrice()
        {
            Price price = null;

            price.ToResponse().Should().BeNull();
        }

        [Fact]
        public void ToEntity_MapsRequestFieldsAndKeepsProvidedAuditValues()
        {
            var createdDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var id = Guid.NewGuid();
            var request = new PriceRequest(
                Id: id,
                ItemId: Guid.NewGuid(),
                UserId: Guid.NewGuid(),
                CurrentPrice: 3.5m,
                StoreId: Guid.NewGuid(),
                DateOfPrice: new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc),
                CreatedDate: createdDate,
                ModifiedDate: null,
                IsDeleted: true);

            var entity = request.ToEntity();

            entity.Id.Should().Be(id);
            entity.ItemId.Should().Be(request.ItemId);
            entity.UserId.Should().Be(request.UserId);
            entity.CurrentPrice.Should().Be(3.5m);
            entity.StoreId.Should().Be(request.StoreId);
            entity.DateOfPrice.Should().Be(request.DateOfPrice);
            entity.CreatedDate.Should().Be(createdDate);
            entity.ModifiedDate.Should().BeNull();
            entity.IsDeleted.Should().BeTrue();
        }

        [Fact]
        public void ToEntity_SeedIdAndCreatedDateWhenNotProvided()
        {
            var request = new PriceRequest(
                Id: null,
                ItemId: Guid.NewGuid(),
                UserId: Guid.NewGuid(),
                CurrentPrice: 1m,
                StoreId: Guid.NewGuid(),
                DateOfPrice: new DateTime(2026, 1, 4, 0, 0, 0, DateTimeKind.Utc),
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
            var request = new PriceRequest(
                Id: Guid.NewGuid(),
                ItemId: Guid.NewGuid(),
                UserId: Guid.NewGuid(),
                CurrentPrice: 2.18m,
                StoreId: Guid.NewGuid(),
                DateOfPrice: new DateTime(2026, 1, 5, 0, 0, 0, DateTimeKind.Utc),
                CreatedDate: new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                ModifiedDate: null,
                IsDeleted: false);

            var response = request.ToEntity().ToResponse();

            response.Should().BeEquivalentTo(new PriceResponse(
                request.Id.Value,
                request.ItemId,
                request.UserId,
                request.CurrentPrice,
                request.StoreId,
                request.DateOfPrice,
                request.CreatedDate,
                request.ModifiedDate,
                request.IsDeleted));
        }
    }
}
