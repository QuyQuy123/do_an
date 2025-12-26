namespace UniversityManagement.Models
{
    public class SendOTPModel
    {
        public string PhoneNumber { get; set; }
        public string IdNumber { get; set; }
        public string ProductCode { get; set; }
        public string ProductPackCode { get; set; }
        public string Signature { get; set; }
        public string ClientTrace { get; set; }
        public string OTPType { get; set; }
        public string PolicyCode { get; set; }
    }
}
