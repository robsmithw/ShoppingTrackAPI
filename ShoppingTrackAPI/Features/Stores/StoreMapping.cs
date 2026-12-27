using System;
using ShoppingTrackAPI.Models;

namespace ShoppingTrackAPI.Features.Stores
{
    /// <summary>
    /// Mapping between the Store entity (persistence) and the Stores feature
    /// request/response records (API contract).
    /// </summary>
    public static class StoreMapping
    {
        public static StoreResponse ToResponse(this Store store)
        {
            if (store is null) return null;

            return new StoreResponse(
                store.Id,
                store.Name,
                store.CreatedDate,
                store.ModifiedDate,
                store.IsDeleted);
        }

        public static Store ToEntity(this StoreRequest request)
        {
            if (request is null) return null;

            var store = new Store
            {
                Name = request.Name,
                IsDeleted = request.IsDeleted
            };

            if (request.Id.HasValue && request.Id.Value != default)
            {
                store.Id = request.Id.Value;
            }

            store.CreatedDate = request.CreatedDate == default
                ? DateTime.UtcNow
                : request.CreatedDate;
            store.ModifiedDate = request.ModifiedDate;

            return store;
        }
    }
}
