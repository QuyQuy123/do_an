using System;
using System.ComponentModel.DataAnnotations;
using UniversityManagement.Common;
using UniversityManagement.Common.Extensions;
using UniversityManagement.Models.Resources;
using static UniversityManagement.Common.Helpers.AttributeHelper;

namespace UniversityManagement.Models.QueryModel.Client.Account
{
    [ValidateSQLInjectionValue]
    [FilterValidate]
    public class RegisterCustomerModel
    {

        [Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
        [Display(Name = "PhoneNumber", ResourceType = typeof(UniversityManagement.Models.Resources.Common))]
        public string PhoneNumber { get; set; }
		[Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
		[Display(Name = "UserName", ResourceType = typeof(UniversityManagement.Models.Resources.Common))]
		public string UserName { get; set; }

		[Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
        [Display(Name = "FullName", ResourceType = typeof(UniversityManagement.Models.Resources.Common))]
        public string FullName { get; set; }

        public DateTime DOB { get; set; }

        public Gender Gender { get; set; }

        [Display(Name = "EmailAddress", ResourceType = typeof(UniversityManagement.Models.Resources.Common))]
        [EmailAddress(ErrorMessageResourceName = "FieldFormat", ErrorMessageResourceType = typeof(ValidationMessages))]
        public string Email { get; set; }

        public string IdNumber { get; set; }

        public string Address { get; set; }

        [Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
        [DataType(DataType.Password)]
        [Display(Name = "Password", ResourceType = typeof(UniversityManagement.Models.Resources.Common))]
        public string Password { get; set; }
        public string OTP { get; set; }
    }
}
