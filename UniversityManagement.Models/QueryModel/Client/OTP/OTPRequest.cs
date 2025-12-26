using System;
using UniversityManagement.Common.Extensions;

[FilterValidate]
public class CheckOTPRequest
    {
        public string OtpCode { get; set; }
        public string PhoneNumber { get; set; }
        public string UserName { get; set; }
        public string OTPType { get; set; }
    }