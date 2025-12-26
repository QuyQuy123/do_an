using Microsoft.AspNetCore.Builder;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Serilog;
using SmsService.ConsumerService;
using SmsService.Service.Data;
using SmsService.Service.Dtos;
using SmsService.Service.Helper;
using SmsService.Service.Services;

Console.WriteLine("Bắt đầu chạy ứng dụng");
var webApplicationOptions = new WebApplicationOptions
{
    ContentRootPath = AppContext.BaseDirectory,
    Args = args,
};
var builder = WebApplication.CreateBuilder(webApplicationOptions);
var pathLog = builder.Configuration.GetValue<string>("LogConfig:Folder");

builder.Host.UseSerilog(SmsConsumer.Configure(pathLog))
	.UseWindowsService(options =>
	{
		options.ServiceName = "Sms consumer service";
	})
	.ConfigureServices(services =>
	{
		services.AddHostedService<Worker>();
	});
Log.Error("Hàng đợi {@queueName} không tồn tại.");
builder.Services.AddTransient<ISendSMSService, SendSMSService>();
builder.Services.AddDbContext<SmsDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetValue<string>("ConnectionStrings:DefaultConnection")));

string connectionString = builder.Configuration.GetValue<string>("ConnectionStrings:DefaultConnection");

using (SqlConnection connectionSql = new SqlConnection(connectionString))
{
    try
    {
        connectionSql.Open();
        Console.WriteLine("Connection successful!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Connection failed. Error: {ex.Message}");
    }
}

var app = builder.Build();
var services = app.Services.CreateScope().ServiceProvider;
var smsService = services.GetService<ISendSMSService>();
var _queueConfig = builder.Configuration.GetSection("QueueConfig").Get<QueueConfig>();
var factory = new ConnectionFactory
{
    HostName = _queueConfig.Host,
    Port = _queueConfig.Port,
    UserName = _queueConfig.UserName,
    Password = _queueConfig.Password,
    VirtualHost = _queueConfig.VirtualHost
};

using var connection = factory.CreateConnection();
using var channel = connection.CreateModel();
string queueName = "sms_queue";
try
{
    channel.QueueDeclare(queue: queueName,
                                     durable: false,
                                     exclusive: false,
                                     autoDelete: false,
                                     arguments: null);

    bool queueExists = channel.QueueDeclarePassive(queueName).MessageCount >= 0;
    if (!queueExists)
    {
        channel.QueueDeclare(queue: queueName,
                                     durable: false,
                                     exclusive: false,
                                     autoDelete: false,
                                     arguments: null);
        Console.WriteLine("Hàng đợi không tồn tại");
        Log.Error("Hàng đợi {@queueName} không tồn tại.", queueName);
    }
}
catch (Exception ex)
{
    Console.WriteLine("Lỗi app: {@ex}", ex);
    channel.QueueDeclare(queue: queueName,
                                     durable: false,
                                     exclusive: false,
                                     autoDelete: false,
                                     arguments: null);
}

var consumer = new EventingBasicConsumer(channel);
consumer.Received += async (sender, ea) =>
{
    var body = ea.Body.ToArray();
    var message = System.Text.Encoding.UTF8.GetString(body);
    await smsService.SendSMS(message);
    // Xử lý tin nhắn ở đây
};
channel.BasicConsume(queue: queueName, autoAck: true, consumer: consumer);
app.Run();
