using System;
using ShoppingTrackAPI.Models;

namespace ShoppingTrackAPI.Features.Users
{
    // API contract records for the Users feature, co-located with the handlers
    // that use them. Property names mirror the serialized property names of
    // the User entity so the JSON contract is unchanged.
    //
    // Trimming sensitive/audit fields (password, admin, validated, createdDate,
    // modifiedDate, isDeleted) from the response payload is a deliberate
    // possible follow-up; it is not part of the MediatR-removal change because
    // it would alter the frontend contract.

    /// <summary>Request shape for user bodies posted by the frontend.</summary>
    public sealed record UserRequest(
        Guid? Id,
        string Username,
        string Email,
        string Password,
        bool Admin,
        bool Validated,
        DateTime CreatedDate,
        DateTime? ModifiedDate,
        bool IsDeleted);

    /// <summary>Serialized user payload; property set matches the User entity.</summary>
    public sealed record UserResponse(
        Guid Id,
        string Username,
        string Email,
        string Password,
        bool Admin,
        bool Validated,
        DateTime CreatedDate,
        DateTime? ModifiedDate,
        bool IsDeleted);

    /// <summary>Result of registering a user.</summary>
    public sealed record RegisterResult(bool Successful, string Error, UserResponse User);

    /// <summary>Result of logging in; carries the existing LoginResponse payload.</summary>
    public sealed record LoginResult(bool Successful, string Error, LoginResponse LoginResponse);
}
