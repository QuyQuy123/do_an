using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using UniversityManagement.Models.Resources;

namespace UniversityManagement.Models
{
    public class SendOTPViewModel
    {
        [JsonProperty("phoneNumber")]
        [RegularExpression(@"^84[0-9]{9}$", ErrorMessageResourceName = "PhoneNumberInvalid", ErrorMessageResourceType = typeof(Messages))]
        [Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
        public string PhoneNumber { get; set; }

        [JsonProperty("idNumber")]
        [Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
        public string IdNumber { get; set; }

        [JsonProperty("productCode")]
        [Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
        public string ProductCode { get; set; }

        [JsonProperty("productPackCode")]
        [Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
        public string ProductPackCode { get; set; }

        [JsonProperty("signature")]
        [Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
        public string Signature { get; set; }

        [JsonProperty("clientTrace")]
        [Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
        public string ClientTrace { get; set; }

        [JsonProperty("otpType")]
        public string? OTPType { get; set; }
        [JsonProperty("policyCode")]
        public string? PolicyCode { get; set; }
        //ClientCh
    }
}
