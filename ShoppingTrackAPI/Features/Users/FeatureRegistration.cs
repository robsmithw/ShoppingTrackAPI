using Microsoft.Extensions.DependencyInjection;

namespace ShoppingTrackAPI.Features.Users
{
    /// <summary>
    /// Registers the Users feature handlers. Replaces MediatR's assembly
    /// scanning for this feature.
    /// </summary>
    public static class FeatureRegistration
    {
        public static IServiceCollection AddUsersFeature(this IServiceCollection services)
        {
            services.AddScoped<RegisterHandler>();
            services.AddScoped<LoginHandler>();

            return services;
        }
    }
}
