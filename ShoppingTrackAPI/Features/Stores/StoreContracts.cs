using System;

namespace ShoppingTrackAPI.Features.Stores
{
    // API contract records for the Stores feature, co-located with the
    // handlers that use them. Property names mirror the serialized property
    // names of the Store entity so the JSON contract is unchanged.
    //
    // Trimming audit fields (createdDate, modifiedDate, isDeleted) from the
    // response payload is a deliberate possible follow-up; it is not part of
    // the MediatR-removal change because it would alter the frontend contract.

    /// <summary>Parameters for the get-stores queries.</summary>
    public sealed record GetStoresRequest(Guid? UserId);

    /// <summary>Request shape for store bodies posted by the frontend.</summary>
    public sealed record StoreRequest(
        Guid? Id,
        string Name,
        DateTime CreatedDate,
        DateTime? ModifiedDate,
        bool IsDeleted);

    /// <summary>Serialized store payload; property set matches the Store entity.</summary>
    public sealed record StoreResponse(
        Guid Id,
        string Name,
        DateTime CreatedDate,
        DateTime? ModifiedDate,
        bool IsDeleted);
}
