using UniversityManagement.Common.Extensions;
using static UniversityManagement.Common.Helpers.AttributeHelper;

namespace UniversityManagement.Models.QueryModel.Client.Account
{
	[FilterValidate]
    public class ApiLoginModel
    {

        public string UserName { get; set; }
        public string Password { get; set; }
        public string TwoFactorCode { get; set; }
        public string RecoveryCode { get; set; }
        public bool IsCaptcha { get; set; }
        public bool RememberMe { get; set; }
        public bool RememberMachine { get; set; }
        public string MerchantCode { get; set; }
        public string Time { get; set; }
        public string SessionId { get; set; }
        public string P { get; set; }
        public string LoginToken { get; set; }
        public string LoginMode { get; set; } 
    }
}
