using System;
using UniversityManagement.Common;
using UniversityManagement.Common.Helpers;
using UniversityManagement.Data.Models;
using static UniversityManagement.Common.Constants;

namespace UniversityManagement.Models
{
    public class OTPTransactionModel : OTPTransaction
    {
        public OTPTransactionModel()
        {
        }
        public OTPTransactionModel(ErrorMessage errorMessage, int otpCode, string phoneNumber, string clientTrace, OTPType oTPType)
        {
            OTPCheckCount = 0;
            OTPCode = otpCode.ToString();
            IsUsed = false;
            ErrorCode = errorMessage.ToString();
            ErrorDesc = errorMessage.GetDisplayName();
            ResMessages = errorMessage.GetDisplayName();
            ExpiredDate = DateTime.Now.AddSeconds(OTP.ExpSeconds);
            EffectiveDate = DateTime.Now.AddSeconds(OTP.CooldownTest);
            PhoneNumber = phoneNumber;
            Id = Guid.NewGuid();
            Type = oTPType;
            ClientTrace = clientTrace;
        }

        public OTPTransactionModel(int otpCode, string phoneNumber, OTPType type)
        {
            OTPCheckCount = 0;
            OTPCode = otpCode.ToString();
            IsUsed = false;
            ExpiredDate = DateTime.Now.AddSeconds(OTP.ExpSeconds);
            PhoneNumber = phoneNumber.ToVNPhoneNumberDisplay();
            Id = Guid.NewGuid();
            Type = type;
        }
        public OTPTransactionModel(int otpCode, string phoneNumber, OTPType type, int optCheckCount)
        {
            OTPCheckCount = optCheckCount;
            OTPCode = otpCode.ToString();
            IsUsed = false;
            ExpiredDate = DateTime.Now.AddSeconds(OTP.ExpSeconds);
            PhoneNumber = phoneNumber;
            Id = Guid.NewGuid();
            Type = type;
        }
    }
}
