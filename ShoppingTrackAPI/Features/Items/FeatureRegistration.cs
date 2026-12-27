using Microsoft.Extensions.DependencyInjection;

namespace ShoppingTrackAPI.Features.Items
{
    /// <summary>
    /// Registers the Items feature handlers. Replaces MediatR's assembly
    /// scanning for this feature.
    /// </summary>
    public static class FeatureRegistration
    {
        public static IServiceCollection AddItemsFeature(this IServiceCollection services)
        {
            services.AddScoped<GetItemsHandler>();
            services.AddScoped<GetItemHandler>();
            services.AddScoped<AddItemHandler>();
            services.AddScoped<UpdateItemHandler>();
            services.AddScoped<DeleteItemHandler>();

            return services;
        }
    }
}
