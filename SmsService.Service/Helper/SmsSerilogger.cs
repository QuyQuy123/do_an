using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;
using Serilog.Filters;

namespace SmsService.Service.Helper
{
    public static class SmsSerilogger
    {
        public static Action<HostBuilderContext, LoggerConfiguration> Configure() =>
            (context, configuration) =>
            {
                var applicationName = context.HostingEnvironment.ApplicationName?.ToLower().Replace(".", "-");
                var environmentName = context.HostingEnvironment.EnvironmentName ?? "Development";

                configuration
                    .WriteTo.Debug()
                    .Filter.ByExcluding(Matching.WithProperty("Microsoft.EntityFrameworkCore.Database.Command"))
#if DEBUG           
                    .MinimumLevel.Debug()
                    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level}] {SourceContext}{NewLine}{Message:lj}{NewLine}{Exception}{NewLine}")
#else
                    .MinimumLevel.Information()
                    .WriteTo.File($"/Logs/{DateTime.Now.ToString("dd-MM-yyyy")}/{DateTime.Now.ToString("dd-MM-yyyy")}.log", outputTemplate: "[{Timestamp:HH:mm:ss} {Level}] {SourceContext}{NewLine}{Message:lj}{NewLine}{Exception}{NewLine}")
#endif
                    .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
                    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
                    .Enrich.FromLogContext()
                    .Enrich.WithMachineName()
                    .Enrich.WithProperty("Environment", environmentName)
                    .Enrich.WithProperty("Application", applicationName)
                    .ReadFrom.Configuration(context.Configuration);

               

            };

        public static class SerilogConfigurationHelper
        {
            public static void Configure(string applicationName)
            {
                Log.Logger = new LoggerConfiguration()
#if DEBUG
            .MinimumLevel.Debug()
#else
                        .MinimumLevel.Information()
#endif
                    .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
                    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
                    .Enrich.FromLogContext()
                    .Enrich.WithProperty("Application", $"{applicationName}")
                    .WriteTo.Async(c => c.File($"Logs/{DateTime.Now.ToString("dd-MM-yyyy")}/{DateTime.Now.ToString("dd-MM-yyyy")}.txt"))
                    .WriteTo.Async(c => c.Console())
                    .CreateLogger();
            }
            public static void config()
            {
                Log.Logger = new LoggerConfiguration()
                    .MinimumLevel.Debug()
                    .WriteTo.File(
                    path: "Logs/log-.txt",
                    rollingInterval: RollingInterval.Day,
                    fileSizeLimitBytes: 10485760, // Ví dụ: 10MB
                    rollOnFileSizeLimit: true,
                    shared: true,
                    flushToDiskInterval: TimeSpan.FromSeconds(1))
                    .CreateLogger();
            }
        }
    }
}
