using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using System;

namespace UniversityManagement.Core.Extensions
{
    public static class HostExtensions
    {
       
    }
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
                .WriteTo.Async(c => c.File($"Logs/{DateTime.Now.ToString("dd-MM-yyyy")}/{DateTime.Now.ToString("dd-MM-yyyy")}.txt", 
                outputTemplate: "[{Timestamp:dd-MM-yyyy HH:mm:ss.fff} {Level}] {SourceContext}{NewLine}{Message:lj}{NewLine}{Exception}{NewLine}", 
                //fileSizeLimitBytes: 4194304,
                rollingInterval: RollingInterval.Hour,
                shared: true
                ))
                .WriteTo.Async(c => c.Console())
                .CreateLogger();

		}
    }
}
