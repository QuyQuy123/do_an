using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using RabbitMQ.Client;
using Serilog;
using System;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Infrastructure.Models;
using UniversityManagement.Infrastructure.Models.Sms;

namespace UniversityManagement.Infrastructure.Services
{
    public interface IEmailSender
    {
        bool SendEmail(MailConfig mailConfig);
    }
    public class EmailSender : IEmailSender
    {
        // private readonly ILogger //_logger = Log.ForContext<EmailSender>();
        private static QueueConfig _queueConfig;

        public EmailSender(IConfiguration configuration)
        {
            _queueConfig = configuration.GetSection("QueueConfig").Get<QueueConfig>();
        }

        

        public bool SendEmail(MailConfig mailConfig)
        {
            if (mailConfig == null)
            {
                return false;
            }
            try
            {
                using (var smtpClient = new SmtpClient())
                {
                    smtpClient.Host = mailConfig.Host;
                    smtpClient.Port = mailConfig.Port;
                    smtpClient.EnableSsl = mailConfig.EnableSsl;

                    if (!string.IsNullOrWhiteSpace(mailConfig.Username) && !string.IsNullOrWhiteSpace(mailConfig.Password))
                    {
                        smtpClient.UseDefaultCredentials = false;
                        smtpClient.Credentials = new NetworkCredential(mailConfig.Username,
                                                                       mailConfig.Password);
                    }

                    smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;

                    using (var mailMessage = new MailMessage())
                    {
                        mailMessage.From = new MailAddress(mailConfig.EmailFrom, mailConfig.EmailSenderName);

                        foreach (var email in mailConfig.MailTo.Split(new char[] { ',', ';', '|' }))
                        {
                            mailMessage.To.Add(email.Trim());
                        }

                        if (!string.IsNullOrEmpty(mailConfig.Cc))
                        {
                            mailMessage.CC.Add(mailConfig.Cc);
                        }

                        if (!string.IsNullOrEmpty(mailConfig.Bcc))
                        {
                            mailMessage.Bcc.Add(mailConfig.Bcc);
                        }

                        if (!string.IsNullOrEmpty(mailConfig.Attachment))
                        {
                            mailMessage.Attachments.Add(new Attachment(mailConfig.Attachment));
                        }

                        mailMessage.Subject = mailConfig.EmailSubject;
                        mailMessage.Body = mailConfig.EmailBody;
                        mailMessage.IsBodyHtml = true;

                        smtpClient.Send(mailMessage);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                //_logger.Error("Send email error: {@ex}", ex);
                return false;
            }
        }
    }
}
