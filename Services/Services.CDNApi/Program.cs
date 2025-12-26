using Serilog;
using Services.CDNApi.Extensions;
using Services.CDNApi.Helper;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog(CdnSerilogger.Configure);
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();
//app.MapGrpcService<CDNService>();
app.UseInfrastructure(app.Environment, app.Services);
app.MapControllers();
app.Run();
