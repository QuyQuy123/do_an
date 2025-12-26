using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Microsoft.Extensions.Options;
using System.Text;
using System.Data.Common;

namespace MailService.Services
{
	public interface IRabbitMQService
	{
		void StartListening(Action<string> handleMessage);
	}
	public class RabbitMQService : IRabbitMQService
	{

		private readonly RabbitMQSettings _rabbitMQSettings;
		private readonly IConnection _connection;
		private readonly IModel _channel;
		private readonly Serilog.ILogger _logger = Serilog.Log.ForContext<RabbitMQService>();
		public RabbitMQService(IOptions<RabbitMQSettings> rabbitMQSettings)
		{
			_rabbitMQSettings = rabbitMQSettings.Value;
			_logger.Information("RabbitMQSettings: {@RabbitMQSettings}", _rabbitMQSettings);
			var factory = new ConnectionFactory()
			{
				HostName = _rabbitMQSettings.HostName,
				Port = _rabbitMQSettings.Port,
				UserName = _rabbitMQSettings.UserName,
				Password = _rabbitMQSettings.Password,
				VirtualHost = _rabbitMQSettings.VirtualHost
			};
			_connection = factory.CreateConnection();
			_channel = _connection.CreateModel();
			_channel.QueueDeclare(queue: _rabbitMQSettings.QueueName, durable: true, exclusive: false, autoDelete: false, arguments: null);
		}

		public void StartListening(Action<string> handleMessage)
		{
			var consumer = new EventingBasicConsumer(_channel);
			consumer.Received += (model, ea) =>
			{
				var body = ea.Body.ToArray();
				var message = Encoding.UTF8.GetString(body);
				handleMessage(message);
			};
			_channel.BasicConsume(queue: _rabbitMQSettings.QueueName, autoAck: true, consumer: consumer);
		}

		public class RabbitMQSettings
		{
			public string HostName { get; set; }
			public int Port { get; set; }
			public string QueueName { get; set; }
			public string UserName { get; set; }
			public string Password { get; set; }
			public string VirtualHost { get; set; }
		}
	}



	
}
