using Admin.Core.API.Logging;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Admin.Core.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)

                // Load all appsettings files
                .ConfigureAppConfiguration((hostingContext, config) =>
                {
                    config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                    config.AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true);
                    config.AddJsonFile("appsettings.Staging.json", optional: true, reloadOnChange: true);
                    config.AddJsonFile("appsettings.Production.json", optional: true, reloadOnChange: true);
                })

                // Add Custom IST Logger
                .ConfigureLogging(logging =>
                {
                    logging.ClearProviders();

                    // Register custom formatter
                    logging.AddConsoleFormatter<ISTConsoleFormatter, ISTConsoleFormatterOptions>();

                    // Use formatter
                    logging.AddConsole(options =>
                    {
                        options.FormatterName = "istFormatter";
                    });
                })

                // ASP.NET Hosting
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}
