using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace ShoppingTrackAPI.Configuration
{
    /// <summary>
    /// Central switch for the AWS-free local mode. When enabled, SSM configuration,
    /// Cognito user management, and Cognito JWT validation are all replaced by local
    /// implementations so the API can run without AWS credentials or network access.
    /// </summary>
    public static class LocalModeSettings
    {
        public const string EnabledKey = "LocalMode:Enabled";
        public const string SigningKeyKey = "LocalMode:SigningKey";
        public const string Issuer = "shopping-track-api-local";
        public const string Audience = "shopping-track-api-local-client";
        public const int AccessTokenExpiryMinutes = 60;

        public static bool IsEnabled(IConfiguration configuration, IHostEnvironment environment)
        {
            var configured = configuration.GetValue<bool?>(EnabledKey);
            if (configured.HasValue)
            {
                return configured.Value;
            }

            return environment.IsEnvironment("Local") || environment.IsEnvironment("UnitTesting");
        }
    }
}
