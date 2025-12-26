using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using UniversityManagement.Middleware;

namespace UniversityManagement.Start
{
    public static class JwtAuthenticationExtension
    {
        public static Microsoft.AspNetCore.Authentication.AuthenticationBuilder UseJwtAuthentication(this IServiceCollection builder, DigitalAppsAudience digitalApp)
        {
            return builder.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    ValidAudience = "",
                    ValidIssuer = "",
                    ClockSkew = TimeSpan.Zero,
                    IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes("A-VERY-STRONG-KEY-HERE"))
                };
            });
        }
    }
}
