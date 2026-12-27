using Microsoft.Extensions.DependencyInjection;

namespace ShoppingTrackAPI.Features.Prices
{
    /// <summary>
    /// Registers the Prices feature handlers. Replaces MediatR's assembly
    /// scanning for this feature.
    /// </summary>
    public static class FeatureRegistration
    {
        public static IServiceCollection AddPricesFeature(this IServiceCollection services)
        {
            services.AddScoped<GetPricesHandler>();
            services.AddScoped<GetEstimateHandler>();
            services.AddScoped<AddPriceHandler>();
            services.AddScoped<DeletePriceHandler>();

            return services;
        }
    }
}
