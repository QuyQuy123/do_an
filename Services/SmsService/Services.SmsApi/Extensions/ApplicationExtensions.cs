using Microsoft.EntityFrameworkCore;
using Services.AuthApi.Data;
using SmsService.Service.Data;
using SmsService.Service.Services;

namespace SmsServices.SmsApi.Extensions
{
    public static class ApplicationExtensions
    {
        public static void UseInfrastructure(this IApplicationBuilder app, IWebHostEnvironment environment, IServiceProvider serviceProvider)
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                if (!environment.IsDevelopment())
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Auth API");
                    c.RoutePrefix = string.Empty;
                }
            });

            app.UseRouting();

            //app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
			
			ApplyMigration();

            void ApplyMigration()
            {
                using (var scope = serviceProvider.CreateScope())
                {
                    var _db = scope.ServiceProvider.GetRequiredService<SmsDbContext>();

                    if (_db.Database.GetPendingMigrations().Count() > 0)
                    {
                        _db.Database.Migrate();
                    }
                }
            }
        }
        public static async Task SeedData(this WebApplication app)
        {
            using var serviceScope = app.Services.CreateScope();
            var seeders = serviceScope.ServiceProvider.GetService<IDataSeeder>();
            if (seeders != null)
                await seeders.SeedAllAsync();
        }
    }
}
