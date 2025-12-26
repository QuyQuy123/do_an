using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using ProtoBuf.Grpc.Server;
using Services.AuthApi.Data;
using SmsService.Service.Data;
using SmsService.Service.Services;
using Swashbuckle.Swagger;
using System.ComponentModel;

namespace SmsServices.SmsApi.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, ConfigurationManager configuration)
        {
            services.AddDbContext<SmsDbContext>(option =>
            {
                option.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });
            services.Configure<RouteOptions>(x => x.LowercaseUrls = true);
            services.AddControllers();
            services.AddScoped<IDataSeeder, DataSeeder>();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();
            services.AddCodeFirstGrpc();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { 
                    Title = "Sms service api.", 
                    Version = "v1",
                    Description = "Api cho dịch vụ gửi sms brandname", 
                    Contact = new OpenApiContact { Name = "Phạm Ngọc Đạt", Email = "datpn@congngheviettin.vn"}
                });

                // Đường dẫn đến file XML Comments
                var xmlFileController = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlFileService = $"SmsService.Service.xml";
                c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFileController));
                c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFileService));
            });

            return services;
        }
    }
}
