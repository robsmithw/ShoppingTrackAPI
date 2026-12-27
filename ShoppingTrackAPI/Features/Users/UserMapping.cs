using System;
using ShoppingTrackAPI.Models;

namespace ShoppingTrackAPI.Features.Users
{
    /// <summary>
    /// Mapping between the User entity (persistence) and the Users feature
    /// request/response records (API contract).
    /// </summary>
    public static class UserMapping
    {
        public static UserResponse ToResponse(this User user)
        {
            if (user is null) return null;

            return new UserResponse(
                user.Id,
                user.Username,
                user.Email,
                user.Password,
                user.Admin,
                user.Validated,
                user.CreatedDate,
                user.ModifiedDate,
                user.IsDeleted);
        }

        public static User ToEntity(this UserRequest request)
        {
            if (request is null) return null;

            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                Password = request.Password,
                Admin = request.Admin,
                Validated = request.Validated,
                IsDeleted = request.IsDeleted
            };

            if (request.Id.HasValue && request.Id.Value != default)
            {
                user.Id = request.Id.Value;
            }

            user.CreatedDate = request.CreatedDate == default
                ? DateTime.UtcNow
                : request.CreatedDate;
            user.ModifiedDate = request.ModifiedDate;

            return user;
        }
    }
}
