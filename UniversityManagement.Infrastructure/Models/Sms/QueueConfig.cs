namespace UniversityManagement.Infrastructure.Models.Sms
{
    public class QueueConfig
    {
        public string Host { get; set; }
        public int Port { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string VirtualHost { get; set; }
        public string BrandName { get; set; }
        public string DomainSms { get; set; }
        public string ApiSms { get; set; }
        public bool IsProduction { get; set; }
        public string SMSVersion { get; set; }
    }

    public class SMSConfig
    {
        public string Url { get; set; }
        public string ApiGetToken { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
