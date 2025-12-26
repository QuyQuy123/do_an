using Serilog;
using SmsService.Service.Helper;
using SmsService.Service.Services;
using SmsServices.SmsApi.Extensions;
using static SmsService.Service.Helper.SmsSerilogger;

var builder = WebApplication.CreateBuilder(args);
SerilogConfigurationHelper.Configure(typeof(Program).Assembly.GetName().Name);

// gen message from class
//var getOrderRequestMessage = ProtoBuf.Serializer.GetProto<Shared.Proto.AuthProto.GetOrderRequest>(ProtoBuf.Meta.ProtoSyntax.Proto3);

Log.Information("Start auth api up");
try
{
    //builder.Host.AddAppConfigurations();
    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddScoped<ISendSMSService, SendSMSService>();
	var app = builder.Build();
	app.MapGrpcService<SendSMSService>();
	app.UseInfrastructure(app.Environment, app.Services);
    app.MapControllers();
    await app.SeedData();
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Unhandled exception");
}
finally
{
    Log.Information("Shut down auth api complete");
    Log.CloseAndFlush();
}