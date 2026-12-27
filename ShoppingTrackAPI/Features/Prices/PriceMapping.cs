using System;
using ShoppingTrackAPI.Models;

namespace ShoppingTrackAPI.Features.Prices
{
    /// <summary>
    /// Mapping between the Price entity (persistence) and the Prices feature
    /// request/response records (API contract).
    /// </summary>
    public static class PriceMapping
    {
        public static PriceResponse ToResponse(this Price price)
        {
            if (price is null) return null;

            return new PriceResponse(
                price.Id,
                price.ItemId,
                price.UserId,
                price.CurrentPrice,
                price.StoreId,
                price.DateOfPrice,
                price.CreatedDate,
                price.ModifiedDate,
                price.IsDeleted);
        }

        public static Price ToEntity(this PriceRequest request)
        {
            if (request is null) return null;

            var price = new Price
            {
                ItemId = request.ItemId,
                UserId = request.UserId,
                CurrentPrice = request.CurrentPrice,
                StoreId = request.StoreId,
                DateOfPrice = request.DateOfPrice,
                IsDeleted = request.IsDeleted
            };

            if (request.Id.HasValue && request.Id.Value != default)
            {
                price.Id = request.Id.Value;
            }

            price.CreatedDate = request.CreatedDate == default
                ? DateTime.UtcNow
                : request.CreatedDate;
            price.ModifiedDate = request.ModifiedDate;

            return price;
        }
    }
}
