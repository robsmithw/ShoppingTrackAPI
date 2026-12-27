using System;

namespace ShoppingTrackAPI.Features.Items
{
    // API contract records for the Items feature, co-located with the handlers
    // that use them. Property names intentionally mirror the serialized
    // property names of the Item entity so the JSON contract is unchanged.
    // (camelCase output comes from ASP.NET Core's JSON naming policy.)
    //
    // Trimming audit fields (createdDate, modifiedDate, isDeleted) from the
    // response payload is a deliberate possible follow-up; it is not part of
    // the MediatR-removal change because it would alter the frontend contract.

    /// <summary>Parameters for the get-items queries.</summary>
    public sealed record GetItemsRequest(Guid? UserId, Guid? StoreId);

    /// <summary>Request shape for item bodies posted by the frontend.</summary>
    public sealed record ItemRequest(
        Guid? Id,
        Guid UserId,
        string Name,
        decimal? PreviousPrice,
        Guid LastStoreId,
        Guid CurrentStoreId,
        bool Purchased,
        DateTime CreatedDate,
        DateTime? ModifiedDate,
        bool IsDeleted);

    /// <summary>Serialized item payload; property set matches the Item entity.</summary>
    public sealed record ItemResponse(
        Guid Id,
        Guid UserId,
        string Name,
        decimal? PreviousPrice,
        Guid LastStoreId,
        Guid CurrentStoreId,
        bool Purchased,
        DateTime CreatedDate,
        DateTime? ModifiedDate,
        bool IsDeleted);

    /// <summary>Result of adding an item.</summary>
    public sealed record AddItemResult(bool Successful, string Error, ItemResponse Item);
}
