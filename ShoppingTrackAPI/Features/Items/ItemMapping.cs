using System;
using ShoppingTrackAPI.Models;

namespace ShoppingTrackAPI.Features.Items
{
    /// <summary>
    /// Mapping between the Item entity (persistence) and the Items feature
    /// request/response records (API contract).
    /// </summary>
    public static class ItemMapping
    {
        public static ItemResponse ToResponse(this Item item)
        {
            if (item is null) return null;

            return new ItemResponse(
                item.Id,
                item.UserId,
                item.Name,
                item.PreviousPrice,
                item.LastStoreId,
                item.CurrentStoreId,
                item.Purchased,
                item.CreatedDate,
                item.ModifiedDate,
                item.IsDeleted);
        }

        public static Item ToEntity(this ItemRequest request)
        {
            if (request is null) return null;

            // The entity constructor seeds Id/CreatedDate the same way entity
            // model binding did before records were introduced.
            var item = new Item
            {
                UserId = request.UserId,
                Name = request.Name,
                PreviousPrice = request.PreviousPrice,
                LastStoreId = request.LastStoreId,
                CurrentStoreId = request.CurrentStoreId,
                Purchased = request.Purchased,
                IsDeleted = request.IsDeleted
            };

            if (request.Id.HasValue && request.Id.Value != default)
            {
                item.Id = request.Id.Value;
            }

            item.CreatedDate = request.CreatedDate == default
                ? DateTime.UtcNow
                : request.CreatedDate;
            item.ModifiedDate = request.ModifiedDate;

            return item;
        }
    }
}
