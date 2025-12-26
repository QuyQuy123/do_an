using System;
using UniversityManagement.Common;
using UniversityManagement.Common.Extensions;
using static UniversityManagement.Common.Helpers.AttributeHelper;

namespace UniversityManagement.Models.QueryModel.Client.Account
{
	[ValidateSQLInjectionValue]
	[FilterValidate]
    public class ForgotPasswordModel
	{
        public string UserName { get; set; }
        public string PhoneNumber { get; set; }
    }
}
