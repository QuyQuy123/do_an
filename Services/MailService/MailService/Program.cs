using HostMailService;
using MailService.Services;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using System.Reflection;
using static MailService.Services.RabbitMQService;

var host = Host.CreateDefaultBuilder(args)
     .ConfigureAppConfiguration((hostingContext, config) =>
    {
        Console.WriteLine("Bắt đầu chạy ứng dụng");
        Console.WriteLine("Location 1: " + Path.GetDirectoryName(Assembly.GetEntryAssembly().Location));
        Console.WriteLine("Location 2: " + hostingContext.HostingEnvironment.ContentRootPath);
        config
           //.SetBasePath(hostingContext.HostingEnvironment.ContentRootPath)
           .SetBasePath(hostingContext.HostingEnvironment.ContentRootPath)
           .AddJsonFile("appsettings.json", true, true)
           .AddJsonFile($"appsettings.{hostingContext.HostingEnvironment.EnvironmentName}.json", true, true)
           .AddEnvironmentVariables();

        if (hostingContext.HostingEnvironment.EnvironmentName == "Development")
        {
            config.AddJsonFile("appsettings.Development.json", true, true);
        }
        else
        {
            config.AddJsonFile("appsettings.Production.json", true, true);
        }
    })
     .UseWindowsService(options =>
     {
         options.ServiceName = "BHV-EmailService";
     })
     .UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .MinimumLevel.ControlledBy(new LoggingLevelSwitch(LogEventLevel.Fatal))  // Tắt tất cả log
        .WriteTo.File($"{context.HostingEnvironment.ContentRootPath}/Logs/{DateTime.Now.ToString("dd-MM-yyyy")}/{DateTime.Now.ToString("dd-MM-yyyy")}.log", outputTemplate: "[{Timestamp:HH:mm:ss.fff} {Level}] {SourceContext}{NewLine}{Message:lj}{NewLine}{Exception}{NewLine}", fileSizeLimitBytes: 573741824, rollingInterval: RollingInterval.Day, shared: true))

    .ConfigureServices((hostContext, services) =>
    {
        services.Configure<RabbitMQSettings>(hostContext.Configuration.GetSection("RabbitMQ"));
        services.Configure<EmailSettings>(hostContext.Configuration.GetSection("EmailSettings"));
        services.AddSingleton<IRabbitMQService, RabbitMQService>();
        services.AddSingleton<IService, Service>();
        services.AddHostedService<Worker>();
    })
    .Build();

await host.RunAsync();
