using Microsoft.Extensions.Options;
using MimeKit;
using MailKit.Net.Smtp;
using Polly.Retry;
using Polly;

namespace MailService.Services
{
	public interface IService
	{
		Task SendEmailAsync(string toEmail, string subject, string body);
	}

	public class Service : IService
	{
		private readonly EmailSettings _emailSettings;
		private readonly Serilog.ILogger _logger = Serilog.Log.ForContext<Service>();
		private readonly AsyncRetryPolicy _retryPolicy;
		public Service(IOptions<EmailSettings> emailSettings)
		{
			_emailSettings = emailSettings.Value;
			_retryPolicy = Policy
					.Handle<Exception>()
					.WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)), (exception, timeSpan, retryCount, context) =>
					{
						_logger.Warning(exception, "Attempt {retryCount} to send email failed. Waiting {timeSpan} before next retry.", retryCount, timeSpan);
					});
		}
		public async Task SendEmailAsync(string toEmail, string subject, string body)
		{
			await _retryPolicy.ExecuteAsync(async () =>
			{
				try
				{
					var message = new MimeMessage();
					message.From.Add(new MailboxAddress("CSKH", _emailSettings.SenderEmail));
					message.To.Add(new MailboxAddress("", toEmail));
					message.Cc.Add(new MailboxAddress("", _emailSettings.Cc));
					message.Subject = subject;

					var bodyBuilder = new BodyBuilder { HtmlBody = body };
					message.Body = bodyBuilder.ToMessageBody();

					using (var client = new SmtpClient())
					{
						await client.ConnectAsync(_emailSettings.SmtpServer, _emailSettings.SmtpPort, false);
						await client.AuthenticateAsync(_emailSettings.SenderEmail, _emailSettings.SenderPassword);
						await client.SendAsync(message);
						await client.DisconnectAsync(true);
					}
					_logger.Information("Email sent successfully to {toEmail}", toEmail);
				}
				catch (Exception ex)
				{
					_logger.Information(ex, "Error sending email to {toEmail}", toEmail);
					throw;
				}
			});
				
		}
	}

	public class EmailSettings
	{
		public string SmtpServer { get; set; }
		public int SmtpPort { get; set; }
		public string SenderEmail { get; set; }
		public string Cc { get; set; }
		public string SenderPassword { get; set; }
	}
}
