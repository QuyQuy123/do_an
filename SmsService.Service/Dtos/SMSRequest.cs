namespace SmsService.Service.Dtos
{
    public class SmsRequest
    {
        public string Msisdn { get; set; }
        public string BrandName { get; set; }
        public string Content { get; set; }
        public bool IsUnsigned { get; set; }
        
    }

    public class SmsRequestV2
    {
        public string AliasName { get; set; }
        public string[] Msisdn { get; set; }
        public string Content { get; set; }
        public int ConvertVN { get; set; } = 0;
        public string Token { get; set; }
    }
}
