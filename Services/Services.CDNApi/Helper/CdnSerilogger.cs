using Serilog.Filters;
using Serilog;

namespace Services.CDNApi.Helper
{
	public class CdnSerilogger
	{
		public static Action<HostBuilderContext, LoggerConfiguration> Configure =>
			(context, configuration) =>
			{
				var applicationName = context.HostingEnvironment.ApplicationName?.ToLower().Replace(".", "-");
				var environmentName = context.HostingEnvironment.EnvironmentName ?? "Development";

				configuration
					.WriteTo.Debug()
					.Filter.ByExcluding(Matching.WithProperty("Microsoft.EntityFrameworkCore.Database.Command"))
#if DEBUG
                    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level}] {SourceContext}{NewLine}{Message:lj}{NewLine}{Exception}{NewLine}")
#else
					.WriteTo.File($"Logs/{DateTime.Now.ToString("dd-MM-yyyy")}/{DateTime.Now.ToString("dd-MM-yyyy")}.log", outputTemplate: "[{Timestamp:HH:mm:ss} {Level}] {SourceContext}{NewLine}{Message:lj}{NewLine}{Exception}{NewLine}")
#endif
					.Enrich.FromLogContext()
					.Enrich.WithMachineName()
					.Enrich.WithProperty("Environment", environmentName)
					.Enrich.WithProperty("Application", applicationName)
					.ReadFrom.Configuration(context.Configuration);


			};

	}
}
