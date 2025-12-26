namespace Services.CDNApi.Extensions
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

			app.UseAuthentication();
			app.UseAuthorization();
		}
	}
}
