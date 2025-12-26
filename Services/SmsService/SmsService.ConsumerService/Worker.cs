using RabbitMQ.Client.Events;
using RabbitMQ.Client;
using Serilog;
using SmsService.Service.Services;

namespace SmsService.ConsumerService
{
    public class Worker : BackgroundService
    {
        public Worker(IServiceScopeFactory factory)
        {
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(60000, stoppingToken);
            }
        }
    }
}