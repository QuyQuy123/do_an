using System.Runtime.Serialization;

namespace SmsService.Service.Dtos
{
    public class SmsModel
    {
        public string Code { get; set; }
        public string Content { get; set; }
        public string Description { get; set; }
    }
    public class PushSMSRequest
    {
        public string PhoneNumber { get; set; }
        public string BrandName { get; set; }
        public string MessageCode { get; set; }
        public string[] Params { get; set; }
        public bool IsUnsigned { get; set; }

    }
}
