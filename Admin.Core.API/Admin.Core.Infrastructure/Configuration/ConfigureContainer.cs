using Hangfire;
using Hangfire.SqlServer;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System;
using System.Collections.Generic;

namespace Admin.Core.Infrastructure.Configuration
{
    public static class ConfigureContainer
    {
        public static void ConfigureSwagger(this IApplicationBuilder app)
        {
            app.UseSwagger();

            app.UseSwaggerUI(setupAction =>
            {
                setupAction.SwaggerEndpoint("/swagger/AdminCoreOpenAPISpecification/swagger.json",
                                            "Admin Core Api V1");
                setupAction.RoutePrefix = "OpenAPI";

                setupAction.ConfigObject.AdditionalItems["syntaxHighlight"] =
                    new Dictionary<string, object>
                    {
                        ["activated"] = false
                    };
            });
        }

        public static void AddSwaggerOpenAPI(this IServiceCollection services)
        {
            services.AddSwaggerGen(setupAction =>
            {
                setupAction.SwaggerDoc("AdminCoreOpenAPISpecification",
                    new OpenApiInfo()
                    {
                        Title = "Admin Core API",
                        Version = "1.0",
                        Description = "This API provides access to Admin Core functionality.",
                        Contact = new OpenApiContact()
                        {
                            Email = "amit.karanjavkar@acplcargo.com"
                        }
                    });

                setupAction.AddSecurityDefinition("Bearer",
                    new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT",
                        Description = "Enter JWT token as: Bearer {token}"
                    });

                setupAction.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new List<string>()
                    }
                });
            });
        }

        public static void AddJwtBearer(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAuthentication(auth =>
            {
                auth.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                auth.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.RequireHttpsMetadata = false;

                var clientSecret = configuration["Authentication:clientSecret"];

                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    ValidIssuers = new List<string>() { configuration["Authentication:tokenIssuer"] },
                    ValidAudiences = new List<string>() { configuration["Authentication:clientId"] },

                    // FIXED LINE — using Base64Url decoder
                    IssuerSigningKey = new SymmetricSecurityKey(
                        WebEncoders.Base64UrlDecode(clientSecret)
                    )
                };
            });
        }

        public static void AddMediatR(this IServiceCollection services)
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (assembly?.GetName()?.Name == "Admin.Core.Application")
                {
                    services.AddMediatR(config =>
                    {
                        config.RegisterServicesFromAssemblies(assembly);
                    });
                }
            }
        }

        public static void AddSignalRServer(this IServiceCollection services)
        {
            services.AddSignalR().AddJsonProtocol(options =>
            {
                options.PayloadSerializerOptions.PropertyNameCaseInsensitive = true;
            });
        }

        public static void AddHangfireServer(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("Admin.Core.HangfireConnectionString");

            services.AddHangfire(x => x.SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
                                       .UseSimpleAssemblyNameTypeSerializer()
                                       .UseRecommendedSerializerSettings()
                                       .UseSqlServerStorage(connectionString));

            services.AddHangfireServer();

            JobStorage.Current = new SqlServerStorage(connectionString);
        }
    }
}
