using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

using FluentAssertions;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

using ShoppingTrackAPI;
using ShoppingTrackAPI.Configuration;
using ShoppingTrackAPI.Features.Users;
using ShoppingTrackAPI.LocalMode;
using ShoppingTrackAPI.Models;

using Xunit;

namespace ShoppingTrackAPIUnitTest.LocalMode
{
    public class LocalModeHostTests
    {
        private const string SigningKey = "local-host-test-signing-key-at-least-32-bytes";

        [Fact]
        public void OnCreateHostBuilder_WithLocalEnvironment_ShouldSkipSystemsManagerAndUseLocalServices()
        {
            using var host = Program.CreateHostBuilder(Array.Empty<string>())
                .UseEnvironment("Local")
                .Build();

            var configuration = host.Services.GetRequiredService<IConfiguration>();
            configuration.GetValue<bool>(LocalModeSettings.EnabledKey).Should().BeTrue();

            var sources = GetConfigurationSources(configuration);
            sources.Should().NotContain(x => x.GetType().Name.Contains("SystemsManager", StringComparison.OrdinalIgnoreCase));

            host.Services.GetRequiredService<ICognitoUserManagement>()
                .Should().BeOfType<LocalCognitoUserManagement>();
            var jwtOptions = host.Services.GetRequiredService<IOptionsMonitor<JwtBearerOptions>>()
                .Get(JwtBearerDefaults.AuthenticationScheme);
            jwtOptions.TokenValidationParameters.IssuerSigningKey.Should().BeOfType<SymmetricSecurityKey>();
            jwtOptions.TokenValidationParameters.IssuerSigningKeyResolver.Should().BeNull();
        }

        [Fact]
        public void OnCreateHostBuilder_WithExplicitLocalFlagInProductionEnvironment_ShouldSkipSystemsManager()
        {
            using var host = Program.CreateHostBuilder(new[] { "--LocalMode:Enabled=true" })
                .UseEnvironment("Production")
                .Build();

            var configuration = host.Services.GetRequiredService<IConfiguration>();
            configuration.GetValue<bool>(LocalModeSettings.EnabledKey).Should().BeTrue();

            var sources = GetConfigurationSources(configuration);
            sources.Should().NotContain(x => x.GetType().Name.Contains("SystemsManager", StringComparison.OrdinalIgnoreCase));

            host.Services.GetRequiredService<ICognitoUserManagement>()
                .Should().BeOfType<LocalCognitoUserManagement>();
        }

        [Fact]
        public async Task OnLocalModeEndToEnd_RegisterLoginAndAuthorize_ShouldWorkWithoutAws()
        {
            using var host = new HostBuilder()
                .ConfigureWebHost(webBuilder => webBuilder
                    .UseTestServer()
                    .UseSetting(WebHostDefaults.ApplicationKey, typeof(Startup).Assembly.GetName().Name)
                    .UseEnvironment("Local")
                    .ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(CreateSettings()))
                    .ConfigureServices((ctx, services) =>
                        new Startup(ctx.Configuration, ctx.HostingEnvironment).ConfigureServices(services))
                    .ConfigureTestServices(services =>
                    {
                        services.AddControllers().AddApplicationPart(typeof(Startup).Assembly);
                        ReplaceDatabaseWithInMemory(services);
                    })
                    .Configure(app =>
                    {
                        app.UseAuthentication();
                        app.UseRouting();
                        app.UseAuthorization();
                        app.UseEndpoints(endpoints => endpoints.MapControllers());
                    }))
                .Build();

            await host.StartAsync();
            var client = host.GetTestClient();

            var anonymousResponse = await client.GetAsync("/api/Items");
            anonymousResponse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

            var registerRequest = new UserRequest(
                Id: null,
                Username: "localuser",
                Email: "local@example.com",
                Password: "P@ssw0rd!",
                Admin: false,
                Validated: false,
                CreatedDate: default,
                ModifiedDate: null,
                IsDeleted: false);
            var registerResponse = await client.PostAsJsonAsync(
                "/api/User/Register", registerRequest, JsonOptions);
            registerResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var loginRequest = registerRequest with { Password = "P@ssw0rd!" };
            var loginResponse = await client.PostAsJsonAsync(
                "/api/User/Login", loginRequest, JsonOptions);
            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            using var loginJson = JsonDocument.Parse(await loginResponse.Content.ReadAsStringAsync());
            var accessToken = loginJson.RootElement.GetProperty("accessToken").GetString();
            accessToken.Should().NotBeNullOrWhiteSpace();

            var authorizedRequest = new HttpRequestMessage(HttpMethod.Get, "/api/Items");
            authorizedRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            var authorizedResponse = await client.SendAsync(authorizedRequest);
            authorizedResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var userId = loginJson.RootElement.GetProperty("userId").GetString();
            var storesRequest = new HttpRequestMessage(
                HttpMethod.Get, $"/api/Stores/GetStoresWithItemsByUser?userId={userId}");
            storesRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            var storesResponse = await client.SendAsync(storesRequest);
            storesResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        private static Dictionary<string, string> CreateSettings() => new Dictionary<string, string>
        {
            { LocalModeSettings.EnabledKey, "true" },
            { LocalModeSettings.SigningKeyKey, SigningKey },
            { "AWS:AppClientId", "local-app-client" },
            { "AWS:UserPoolId", "local-user-pool" }
        };

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        private static void ReplaceDatabaseWithInMemory(IServiceCollection services)
        {
            var toRemove = services
                .Where(d =>
                    d.ServiceType == typeof(ShoppingTrackContext) ||
                    d.ServiceType == typeof(DbContextOptions<ShoppingTrackContext>) ||
                    d.ServiceType == typeof(DbContextOptions) ||
                    d.ServiceType.FullName != null &&
                        (d.ServiceType.FullName.Contains("DbContextPool", StringComparison.Ordinal) ||
                         d.ServiceType.FullName.Contains("IDbContextOptionsConfiguration", StringComparison.Ordinal)) ||
                    (d.ImplementationType != null &&
                     d.ImplementationType.Name.StartsWith("DbContextPool", StringComparison.Ordinal)))
                .ToList();

            foreach (var descriptor in toRemove)
            {
                services.Remove(descriptor);
            }

            var databaseName = $"LocalModeTest-{Guid.NewGuid()}";
            services.AddDbContext<ShoppingTrackContext>(options =>
                options.UseInMemoryDatabase(databaseName));
        }

        private static IEnumerable<IConfigurationSource> GetConfigurationSources(IConfiguration configuration)
        {
            return ((IConfigurationRoot)configuration).Providers
                .Select(provider =>
                {
                    var field = provider.GetType()
                        .GetField("_source", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                    return field?.GetValue(provider) as IConfigurationSource;
                })
                .Where(source => source != null);
        }
    }
}
