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
    public class UserUpdateModel
	{
        public string FullName { get; set; }
        public DateTime DOB { get; set; }
        public Gender Gender { get; set; }
        public string PhoneNumber { get; set; }
		//[StringLength(12, MinimumLength = 8, ErrorMessage = "CCCD phải có độ dài từ 8-12 ký tự")]
		//[RegularExpression(@"^[0-9]+$", ErrorMessage = "CCCD không hợp lệ")]
		public string IdNumber { get; set; }
        public string Address { get; set; }
		[EmailAddress(ErrorMessage = "Email không hợp lệ")]
		public string Email { get; set; }
    }
}
