using Hangfire;
using HangfireBasicAuthenticationFilter;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Net.Http.Headers;
using Serilog;
using System;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;
using UniversityManagement.Infrastructure.Services;
using static UniversityManagement.Common.Constants;

namespace UniversityManagement.Core.Extensions
{
    public static class ApplicationExtensions
    {
        public static void CommonService(this WebApplication app)
        {
            var cultureInfo = new CultureInfo("vi-VN");
            CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
            CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

            app.UseStaticFiles(new StaticFileOptions
            {
                OnPrepareResponse = ctx =>
                {

                    if (ctx.File.Name.EndsWith(".js.gz"))
                    {
                        ctx.Context.Response.Headers["Content-Type"] = "text/javascript";
                        ctx.Context.Response.Headers["Content-Encoding"] = "gzip";
                    }
                    if (ctx.File.Name.EndsWith(".css.gz"))
                    {
                        ctx.Context.Response.Headers["Content-Type"] = "text/css";
                        ctx.Context.Response.Headers["Content-Encoding"] = "gzip";
                    }
                    const int durationInSeconds = 60 * 60 * 24 * 365;
                    ctx.Context.Response.Headers[HeaderNames.CacheControl] =
                        "public,max-age=" + durationInSeconds;
                }
            });
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            //app.UseWebSockets();
            //      app.Use(async (context, next) =>
            //      {
            //          if (context.Request.Path == "/signal")
            //          {
            //              if (context.WebSockets.IsWebSocketRequest)
            //              {
            //                  var webSocket = await context.WebSockets.AcceptWebSocketAsync();
            ////await Echo(context, webSocket);
            //              }
            //              else
            //              {
            //                  context.Response.StatusCode = 400;
            //              }
            //          }
            //          else
            //          {
            //              await next();
            //          }
            //      });


            //app.UseEndpoints(endpoints =>
            //{
            //    endpoints.MapHub<SignalHub>("/signal");
            //});
            app.MapControllers();
            app.UseHttpsRedirection();

    //        app.Use(async (context, next) =>
    //        {
    //            try
    //            {
				//	var stopwatch = new Stopwatch();
				//	stopwatch.Start();

				//	await next();
				//	var process = Process.GetCurrentProcess();
				//	long memoryUsed = process.PrivateMemorySize64;
				//	stopwatch.Stop();
				//	Log.Information($"Path: {context.Request.Path}, Duration: {stopwatch.ElapsedMilliseconds} ms, Memory Used: {memoryUsed / 1024 / 1024} MB");
				//}
    //            catch(Exception ex)
    //            {
				//	Log.Error(ex, $"An error occurred while processing the request for {context.Request.Path}");

				//	context.Response.StatusCode = StatusCodes.Status500InternalServerError;
				//	await context.Response.WriteAsync("An unexpected error occurred. Please try again later.");
				//}

    //        });
        }
        private static async Task Echo(HttpContext context, WebSocket webSocket)
        {
            var buffer = new byte[1024 * 4];
            WebSocketReceiveResult result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
            while (!result.CloseStatus.HasValue)
            {
                await webSocket.SendAsync(new ArraySegment<byte>(buffer, 0, result.Count), result.MessageType, result.EndOfMessage, CancellationToken.None);
                result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
            }
            await webSocket.CloseAsync(result.CloseStatus.Value, result.CloseStatusDescription, CancellationToken.None);
        }
        public static void CmsService(this WebApplication app, IWebHostEnvironment env)
        {

           
            if (env.IsDevelopment())
            {
                app.UseSwagger(new Swashbuckle.AspNetCore.Swagger.SwaggerOptions());
                app.UseDeveloperExceptionPage();

                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Auth API");
                    c.RoutePrefix = string.Empty;
                });
            }
            else
            {
                app.Use(async (context, next) =>
                {
                    context.Features.Get<IHttpMaxRequestBodySizeFeature>().MaxRequestBodySize = 4294967295;
                    await next.Invoke();

                    if (context.Response.StatusCode == 404 && !context.Response.HasStarted)
                    {
                        context.Response.Redirect("/api/index");
                    }
                });
                app.UseExceptionHandler(new ExceptionHandlerOptions()
                {
                    AllowStatusCode404Response = true,
                    ExceptionHandlingPath = "/api/index"
                });
                app.UseHsts();
            }

            //app.UseMiddleware<TwoFactorAuthenticationMiddleware>();

            app.UseCors("CorsPolicy");

            //app.UseMiddleware<TwoFactorAuthenticationMiddleware>();

        }
        public static void ApiService(this WebApplication app, IConfiguration configuration, IWebHostEnvironment env)
        {

            app.UseCors("CorsPolicy");
            if (env.IsDevelopment())
            {
                app.UseSwagger(new Swashbuckle.AspNetCore.Swagger.SwaggerOptions());
                app.UseDeveloperExceptionPage();

                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Auth API");
                    c.RoutePrefix = string.Empty;
                });
				app.Use(async (context, next) =>
				{
					context.Response.Headers["Cache-Control"] = "no-store, no-cache";
					context.Response.Headers["Pragma"] = "no-cache";
					context.Response.Headers["Expires"] = "0";
					await next();
				});
			}
            else
            {
                app.Use(async (context, next) =>
                {
                    context.Features.Get<IHttpMaxRequestBodySizeFeature>().MaxRequestBodySize = 4294967295;
                    await next.Invoke();

                    if (context.Response.StatusCode == 404 && !context.Response.HasStarted)
                    {
                        context.Response.Redirect("/api/index");
                    }
                });
                app.UseExceptionHandler(new ExceptionHandlerOptions()
                {
                    AllowStatusCode404Response = true,
                    ExceptionHandlingPath = "/api/index"
                });
                app.UseHsts();
            }

        }

        //public static async void ClearCachePlatform(this IServiceProvider serviceProvider)
        //{
        //    var cacheService = serviceProvider.GetRequiredService<ICachingService>();
        //    var platforms = (await serviceProvider.GetRequiredService<IPurchasePlatformManager>().GetAllPlatform()).ToList();
        //    cacheService.ClearEntry(CachingEntityName.Platforms);
        //    cacheService.AddEntryWithToken(CachingEntityName.Platforms, platforms);
        //    cacheService.ClearCacheProduct();
        //    cacheService.ClearCacheParner();
        //}
        public static void AddAppConfigurations(this ConfigureHostBuilder host)
        {
            host.ConfigureAppConfiguration((context, config) =>
            {
                var env = context.HostingEnvironment;
                config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables();
            });
        }
        //public static async Task SeedData(this WebApplication app)
        //{
        //    using var serviceScope = app.Services.CreateScope();
        //    var seeders = serviceScope.ServiceProvider.GetService<IDataSeeder>();
        //    if (seeders != null)
        //    {
        //        seeders.SeedRoleAsync();
        //        seeders.SeedUserAdminAsync();
        //        seeders.SeedPaymentMethod();
        //        seeders.SeedProductProvider();
        //        seeders.SeedPlatform();
        //        seeders.SeedUserClientAsync();
        //        seeders.SeedProductCategories();
        //        seeders.SeedProduct();
        //        seeders.SeedProductCategoryIndex();
        //        seeders.SeedArticleCategory();
        //        seeders.SeedArticle();
        //        seeders.SeedBanner();
        //        seeders.SeedTags();
        //    }
        //    serviceScope.ServiceProvider.ClearCachePlatform();
        //}

    }


}
