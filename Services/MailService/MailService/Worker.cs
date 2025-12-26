using MailService.Services;
using Newtonsoft.Json;

namespace HostMailService
{
	public class Worker : BackgroundService
	{
		private readonly Serilog.ILogger _logger = Serilog.Log.ForContext<Worker>();
		private readonly IRabbitMQService _rabbitMQService;
		private readonly IService _emailService;
		public Worker( IRabbitMQService rabbitMQService, IService emailService)
		{
			_rabbitMQService = rabbitMQService;
			_emailService = emailService;
		}

		protected override async Task ExecuteAsync(CancellationToken stoppingToken)
		{
			while (!stoppingToken.IsCancellationRequested)
			{
				_rabbitMQService.StartListening(async (message) =>
					{
						_logger.Information("Received message: {message}", message);
						try
						{
							// Deserialize message
							var mailInfo = JsonConvert.DeserializeObject<EmailMessage>(message);

							// Xử lý message và gửi email
							await _emailService.SendEmailAsync(mailInfo.ToEmail, mailInfo.Subject, mailInfo.Body);
						}
						catch (Exception ex)
						{
							_logger.Error(ex, "Error when processing message: {message}", message);
						}
					});
			}
		}

		public class EmailMessage
		{
			public string ToEmail { get; set; }
			public string Subject { get; set; }
			public string Body { get; set; }
		}
	}
}
