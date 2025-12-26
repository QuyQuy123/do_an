using Microsoft.AspNetCore.Http.Features;
using System.Net;
using UniversityManagement.Core.Extensions;
using UniversityManagement.Services;
using UniversityManagement.Services.Services;

var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddSignalR();

SerilogConfigurationHelper.Configure(typeof(Program).Assembly.GetName().Name);
Console.WriteLine($"Environment: {System.Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")}");
builder.Configuration
        .AddJsonFile("appsettings.json", true, true)
        .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", true, true)
        .AddEnvironmentVariables();

var endpointRedis = $"{builder.Configuration.GetValue<string>("InsuranceRedis:Endpoint")}:{builder.Configuration.GetValue<string>("InsuranceRedis:Port")}";
builder.Services.CommonConfigure(builder.Configuration, endpointRedis);

builder.Services.CmsConfigure(builder.Configuration, endpointRedis);
builder.Services.AddSignalR().AddJsonProtocol(options =>
{
    options.PayloadSerializerOptions.PropertyNamingPolicy = null;
});
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 50 * 1024 * 1024; // 50MB for example
});
var app = builder.Build();
app.MapHub<ChatHub>("/hubs/chat").RequireAuthorization();


using (var serviceScope = app.Services.CreateScope())
{
    var services = serviceScope.ServiceProvider;
    services.UpdateDatabase();
    //services.ClearCachePlatform();
}
app.CmsService(builder.Environment);
app.CommonService();
HangfireJobScheduler.ScheduleRecurringJobs();

await app.RunAsync();
ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

