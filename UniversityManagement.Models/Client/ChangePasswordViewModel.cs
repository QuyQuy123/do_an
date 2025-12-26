using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using UniversityManagement.Common.Extensions;
using UniversityManagement.Models.Resources;
using static UniversityManagement.Common.Helpers.AttributeHelper;

namespace UniversityManagement.Models.Client
{
    [ValidateSQLInjectionValue]
    [FilterValidate]
    public class ChangePasswordViewModel
    {
		//[Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
		////[RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{6,256}$", ErrorMessageResourceName = "PasswordInvalid", ErrorMessageResourceType = typeof(ValidationMessages))]

		[Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
		[DataType(DataType.Password)]
		[MinLength(8, ErrorMessageResourceName = "MinLengthPassword", ErrorMessageResourceType = typeof(ValidationMessages))]
		[JsonProperty("oldPassword")]
        public string OldPassword { get; set; }

        [Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessageResourceName = "MinLengthPassword", ErrorMessageResourceType = typeof(ValidationMessages))]
        [JsonProperty("newPassword")]
        public string NewPassword { get; set; }

        [Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessageResourceName = "ConfirmPasswordInvalid", ErrorMessageResourceType = typeof(ValidationMessages))]
        [MinLength(8, ErrorMessageResourceName = "MinLengthPassword", ErrorMessageResourceType = typeof(ValidationMessages))]
        [JsonProperty("confirmPassword")]
        public string ConfirmPassword { get; set; }

		[Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
		public string PhoneNumber { get; set; }
		[Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
		public string UserName { get; set; }
    }

    [ValidateSQLInjectionValue]
    public class CheckPasswordRegisterModel
    {
        [Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
        [RegularExpression(@"^[0-9]{6}$", ErrorMessageResourceName = "PasswordInvalid", ErrorMessageResourceType = typeof(ValidationMessages))]
        [DataType(DataType.Password)]
        [Display(Name = "NewPassword", ResourceType = typeof(UniversityManagement.Models.Resources.Common))]
        [MaxLength(256, ErrorMessageResourceName = "MaxLengthPassword", ErrorMessageResourceType = typeof(ValidationMessages))]
        [MinLength(8, ErrorMessageResourceName = "MinLengthPassword", ErrorMessageResourceType = typeof(ValidationMessages))]
        [JsonProperty("newPassword")]
        public string Password { get; set; }
    }


    [ValidateSQLInjectionValue]
    public class ChangePasswordAdminViewModel
    {
        [Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
        //[RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{6,256}$", ErrorMessageResourceName = "PasswordInvalid", ErrorMessageResourceType = typeof(ValidationMessages))]
        [DataType(DataType.Password)]
        [Display(Name = "CurrentPassword", ResourceType = typeof(UniversityManagement.Models.Resources.Common))]
        [MaxLength(256, ErrorMessageResourceName = "MaxLengthPassword", ErrorMessageResourceType = typeof(ValidationMessages))]
        [MinLength(8, ErrorMessageResourceName = "MinLengthPassword", ErrorMessageResourceType = typeof(ValidationMessages))]
        [JsonProperty("oldPassword")]
        public string OldPassword { get; set; }

        [Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z])(?=.*[#?!@$%^&*-]).{6,}$", ErrorMessageResourceName = "PasswordInvalid", ErrorMessageResourceType = typeof(ValidationMessages))]
        [DataType(DataType.Password)]
        [Display(Name = "NewPassword", ResourceType = typeof(UniversityManagement.Models.Resources.Common))]
        [MaxLength(256, ErrorMessageResourceName = "MaxLengthPassword", ErrorMessageResourceType = typeof(ValidationMessages))]
        [MinLength(8, ErrorMessageResourceName = "MinLengthPassword", ErrorMessageResourceType = typeof(ValidationMessages))]
        [JsonProperty("newPassword")]
        public string NewPassword { get; set; }

        [Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
        [DataType(DataType.Password)]
        [Display(Name = "ConfirmPassword", ResourceType = typeof(UniversityManagement.Models.Resources.Common))]
        [Compare("NewPassword", ErrorMessageResourceName = "ConfirmPasswordInvalid", ErrorMessageResourceType = typeof(ValidationMessages))]
        [MaxLength(256, ErrorMessageResourceName = "MaxLengthPassword", ErrorMessageResourceType = typeof(ValidationMessages))]
        [MinLength(8, ErrorMessageResourceName = "MinLengthPassword", ErrorMessageResourceType = typeof(ValidationMessages))]
        [JsonProperty("confirmPassword")]
        public string ConfirmPassword { get; set; }
    }
}
