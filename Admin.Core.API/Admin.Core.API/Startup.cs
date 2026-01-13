using Admin.Core.API.Core;
using Admin.Core.Application.Features.Admin.Branch;
using Admin.Core.Infrastructure.Configuration;
using AutoMapper;
using Hangfire;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System;
using System.IO.Compression;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace Admin.Core.API
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // ===============================================
        // Configure Services
        // ===============================================
        public void ConfigureServices(IServiceCollection services)
        {
            // JSON serialization
            services.AddControllers().AddNewtonsoftJson(options =>
            {
                options.UseCamelCasing(true);
            });

            // ----------------------------
            // CORS
            // ----------------------------
            services.AddCors(o => o.AddPolicy("AdminApiCors", options =>
            {
                options.WithOrigins(
                    "http://localhost:4800", "http://localhost:4900", "http://192.168.1.243:2067",
                    "http://103.159.152.168:2067", "http://103.162.161.139:2067", "http://192.168.1.241:2080",
                    "http://103.159.152.169:2080", "http://192.168.1.241:2057", "http://192.168.1.241:2056",
                    "http://192.168.1.241:2055", "http://103.159.152.171:2060", "https://admin.acplcargo.com",
                    "http://localhost:4200", "http://192.168.1.241:2058", "https://hrapi.acplcargo.com",
                    "http://192.168.1.241:2063", "http://192.168.1.243:2030", "https://hrms.acplcargo.com",
                    "http://192.168.1.243:2022", "http://192.168.1.241:2022"
                );
                options.AllowAnyHeader();
                options.AllowAnyMethod();
                options.AllowCredentials();
            }));

            // ----------------------------
            // Compression
            // ----------------------------
            services.Configure<GzipCompressionProviderOptions>(options =>
            {
                options.Level = CompressionLevel.Optimal;
            });

            services.AddResponseCompression(options =>
            {
                options.EnableForHttps = true;
                options.Providers.Add<GzipCompressionProvider>();
                options.Providers.Add<BrotliCompressionProvider>();
            });

            // ----------------------------
            // Application DI
            // ----------------------------
            services.AddAutoMapper();
            services.AddMediatR();
            services.AddSignalRServer();
            services.AddTransientServices();
            ServiceDependencies.Register(services);

            // ----------------------------
            // Swagger
            // ----------------------------
            services.AddSwaggerOpenAPI();

            // ----------------------------
            // JWT Auth
            // ----------------------------
            services.AddJwtBearer(Configuration);

            // ----------------------------
            // Kubernetes health checks
            // ----------------------------
            services.AddHealthChecks()
                .AddCheck("self", () => HealthCheckResult.Healthy());
        }

        // ===============================================
        // Configure Middleware Pipeline
        // ===============================================
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            // -----------------------------------------
            // Response Compression MUST COME FIRST
            // -----------------------------------------
            app.UseResponseCompression();

            // -----------------------------------------
            // Routing
            // -----------------------------------------
            app.UseRouting();

            // -----------------------------------------
            // Custom Request Logging Middleware
            // -----------------------------------------
            app.UseMiddleware<RequestLoggingMiddleware>();

            // -----------------------------------------
            // CORS → Auth → Swagger
            // -----------------------------------------
            app.UseCors("AdminApiCors");

            app.UseAuthentication();
            app.UseAuthorization();

            app.ConfigureSwagger();

            // -----------------------------------------
            // Endpoints
            // -----------------------------------------
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();

                // Kubernetes liveness & readiness endpoints
                endpoints.MapHealthChecks("/health/live");
                endpoints.MapHealthChecks("/health/ready");

                // Root endpoint for testing via Ingress
                endpoints.MapGet("/", async context =>
                {
                    context.Response.Redirect("/swagger/index.html");
                    //context.Response.ContentType = "text/plain";
                    //await context.Response.WriteAsync("Admin Core API is running");
                });
            });
        }
    }

    // ===============================================
    // AutoMapper loader
    // ===============================================
    public static class ConfigureAutoMapper
    {
        public static void AddAutoMapper(this IServiceCollection services)
        {
            var profiles = typeof(MappingProfile).Assembly.GetTypes()
                .Where(x => typeof(Profile).IsAssignableFrom(x));

            var mapperConfig = new MapperConfiguration(cfg =>
            {
                foreach (var profile in profiles)
                {
                    cfg.AddProfile((Profile)Activator.CreateInstance(profile));
                }
            });

            services.AddSingleton(mapperConfig.CreateMapper());
        }
    }
}
