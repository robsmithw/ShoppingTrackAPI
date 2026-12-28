using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ShoppingTrackAPI.Configuration;
using ShoppingTrackAPI.LocalMode;
using ShoppingTrackAPI.Models;
using ShoppingTrackAPI.HelperFunctions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using Microsoft.IdentityModel.Tokens;
using System.Net.Http;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using ShoppingTrackAPI.Features.Items;
using ShoppingTrackAPI.Features.Stores;
using ShoppingTrackAPI.Features.Prices;
using ShoppingTrackAPI.Features.Users;

namespace ShoppingTrackAPI
{
    public class Startup
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment hostingEnvironment)
        {
            Configuration = configuration;
            HostingEnvironment = hostingEnvironment;
            IsLocalMode = LocalModeSettings.IsEnabled(configuration, hostingEnvironment);
        }

        private static readonly HttpClient JwksHttpClient = new HttpClient();

        public IConfiguration Configuration { get; }
        public IWebHostEnvironment HostingEnvironment { get; }
        public bool IsLocalMode { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            if (IsLocalMode || HostingEnvironment.IsDevelopment())
            {
                services.AddCors(options =>
                {
                    options.AddDefaultPolicy(
                        builder =>
                        {
                            builder.AllowAnyOrigin()
                            .AllowAnyMethod()
                            .AllowAnyHeader();
                        }
                    );
                });
            }
            services.AddMemoryCache();
            services.AddControllers();
            services.AddSingleton<IHelper, Helper>();

            ILocalTokenService localTokenService = null;
            if (IsLocalMode)
            {
                localTokenService = new LocalTokenService(Configuration);
                services.AddSingleton(localTokenService);
                services.AddSingleton<ICognitoUserManagement, LocalCognitoUserManagement>();
            }
            else
            {
                services.AddSingleton<ICognitoUserManagement, CognitoUserManagement>();
            }
            services.AddItemsFeature();
            services.AddStoresFeature();
            services.AddPricesFeature();
            services.AddUsersFeature();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "ShoppingTrackApi", Version = "v1" });
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = @"JWT Authorization header using the Bearer scheme. \r\n\r\n 
                                Enter 'Bearer' [space] and then your token in the text input below.
                                \r\n\r\nExample: 'Bearer 12345abcdef'",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });
            });
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = localTokenService != null
                        ? localTokenService.CreateTokenValidationParameters()
                        : GetCognitoTokenValidationParams();
                });

            services.AddDbContextPool<ShoppingTrackContext>((srv, builder) =>
            {
                if (HostingEnvironment.IsDevelopment())
                {
                    builder.EnableDetailedErrors();
                    builder.EnableSensitiveDataLogging();
                }
                var conn = Configuration.GetConnectionString("DefaultConnection");

                builder.UseMySql(conn, new MySqlServerVersion(new Version(8, 4, 6)));
            });

        }

        private TokenValidationParameters GetCognitoTokenValidationParams()
        {
            var cognitoIssuer = $"https://cognito-idp.{Configuration["AWS:Region"]}.amazonaws.com/{Configuration["AWS:UserPoolId"]}";
            var jwtKeySetUrl = $"{cognitoIssuer}/.well-known/jwks.json";
            var cognitoAudience = Configuration["AWS:AppClientId"];

            return new TokenValidationParameters
            {
                IssuerSigningKeyResolver = (s, securityToken, identifier, parameters) =>
                {
                    // get JsonWebKeySet from AWS
                    var json = JwksHttpClient.GetStringAsync(jwtKeySetUrl).GetAwaiter().GetResult();

                    // serialize the result
                    var keys = new JsonWebKeySet(json).Keys;

                    // cast the result to be the type expected by IssuerSigningKeyResolver
                    return (IEnumerable<SecurityKey>)keys;
                },
                ValidIssuer = cognitoIssuer,
                ValidateIssuerSigningKey = true,
                ValidateIssuer = true,
                ValidateLifetime = true,
                ValidAudience = cognitoAudience,
                ValidateAudience = false
            };
        }


        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILogger<Startup> logger)
        {
            if (IsLocalMode)
            {
                logger.LogInformation(
                    "Running in AWS-free local mode: SSM configuration, Cognito user management, and Cognito JWT validation are disabled.");
            }

            if (IsLocalMode || env.IsDevelopment())
            {
                app.UseCors();
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "ShoppingTrackApi v1"));
            }

            using (var serviceScope = app.ApplicationServices.GetService<IServiceScopeFactory>().CreateScope())
            {
                var context = serviceScope.ServiceProvider.GetRequiredService<ShoppingTrackContext>();
                context.Database.Migrate();
            }

            app.UseAuthentication();
            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
