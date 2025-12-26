namespace UniversityManagement.Infrastructure.Models.Sms
{
    public class PushSMSRequest
    {
        public string PhoneNumber { get; set; }
        public string BrandName { get; set; }
        public string MessageCode { get; set; }
        public string[] Params { get; set; }
        public bool IsUnsigned { get; set; }
        public int ConvertVN { get; set; } = 0;
        public string Token { get; set; }

    }
}
