using Microsoft.Extensions.DependencyInjection;

namespace ShoppingTrackAPI.Features.Stores
{
    /// <summary>
    /// Registers the Stores feature handlers. Replaces MediatR's assembly
    /// scanning for this feature.
    /// </summary>
    public static class FeatureRegistration
    {
        public static IServiceCollection AddStoresFeature(this IServiceCollection services)
        {
            services.AddScoped<GetStoresHandler>();
            services.AddScoped<GetStoreHandler>();
            services.AddScoped<AddStoreHandler>();
            services.AddScoped<DeleteStoreHandler>();

            return services;
        }
    }
}
