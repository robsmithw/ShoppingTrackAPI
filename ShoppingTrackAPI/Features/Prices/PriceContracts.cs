using System;

namespace ShoppingTrackAPI.Features.Prices
{
    // API contract records for the Prices feature, co-located with the
    // handlers that use them. Property names mirror the serialized property
    // names of the Price entity so the JSON contract is unchanged.
    //
    // Trimming audit fields (createdDate, modifiedDate, isDeleted) from the
    // response payload is a deliberate possible follow-up; it is not part of
    // the MediatR-removal change because it would alter the frontend contract.

    /// <summary>Parameters for the get-prices queries.</summary>
    public sealed record GetPricesRequest(Guid? ItemId);

    /// <summary>Request shape for price bodies posted by the frontend.</summary>
    public sealed record PriceRequest(
        Guid? Id,
        Guid ItemId,
        Guid UserId,
        decimal CurrentPrice,
        Guid StoreId,
        DateTime DateOfPrice,
        DateTime CreatedDate,
        DateTime? ModifiedDate,
        bool IsDeleted);

    /// <summary>Serialized price payload; property set matches the Price entity.</summary>
    public sealed record PriceResponse(
        Guid Id,
        Guid ItemId,
        Guid UserId,
        decimal CurrentPrice,
        Guid StoreId,
        DateTime DateOfPrice,
        DateTime CreatedDate,
        DateTime? ModifiedDate,
        bool IsDeleted);
}
