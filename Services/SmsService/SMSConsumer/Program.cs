// See https://aka.ms/new-console-template for more information
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Serilog;
using SmsService.Service.Data;
using SmsService.Service.Helper;
using SmsService.Service.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog(Serilogger.Configure);
builder.Services.AddScoped<ISendSMSService, SendSMSService>();
builder.Services.AddDbContext<SmsDbContext>(options =>
options.UseSqlServer("Data Source=192.168.1.50,1433;Initial Catalog=Viettin.Sms;User ID=sa;Password=abc@123;Max Pool Size=100;Pooling=true;TrustServerCertificate=True;"));
var app = builder.Build();
var services = app.Services.CreateScope().ServiceProvider;
var smsService = services.GetService<ISendSMSService>();
var factory = new ConnectionFactory
{
    HostName = "192.168.1.50",
    Port = 5672,
    UserName = "cbhviettin",
    Password = "Viettin@123",
    VirtualHost = "viettin-sms"
};

using var connection = factory.CreateConnection();
using var channel = connection.CreateModel();

string queueName = "sms_queue"; 
var consumer = new EventingBasicConsumer(channel);
consumer.Received += async (sender, ea) =>
{
    var body = ea.Body.ToArray();
    var message = System.Text.Encoding.UTF8.GetString(body);
    await smsService.SendSMS(message);
    Console.WriteLine("Received message: " + message);

    // Xử lý tin nhắn ở đây
};
channel.BasicConsume(queue: queueName, autoAck: true, consumer: consumer);
 
Console.WriteLine("Consumer started. Press [enter] to exit.");
Console.ReadLine();