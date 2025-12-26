using Microsoft.OpenApi.Models;
using ProtoBuf.Grpc.Server;

namespace Services.CDNApi.Extensions
{
    public static class ServiceExtensions
	{
		public static IServiceCollection AddInfrastructure(this IServiceCollection services, ConfigurationManager configuration)
		{
			services.Configure<RouteOptions>(x => x.LowercaseUrls = true);
			services.AddControllers();
			//services.AddScoped<ICDNService, CDNService>();
			// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
			services.AddEndpointsApiExplorer();
			services.AddSwaggerGen(c =>
			{
				c.SwaggerDoc("v1", new OpenApiInfo
				{
					Title = "G27_fall2025",
					Version = "v1",
					Description = "G27_fall2025",
					Contact = new OpenApiContact { Name = "G27_fall2025", Email = "G27_fall2025" }
				});
			});
			services.AddCodeFirstGrpc();


			return services;
		}
	}
}
