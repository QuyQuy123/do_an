using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UniversityManagement.Common.Options;
using UniversityManagement.Infrastructure.Services;

namespace UniversityManagement.Core
{
    public static class RegisterOption
    {
        public static void RegisterOptions(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<AppSettingsOptions>(configuration.GetSection("AppSettings"));
            services.Configure<ConnectionStringsOptions>(configuration.GetSection("ConnectionStrings"));
            services.Configure<JWTOptions>(configuration.GetSection("JWTSettings"));
        }
    }
}
