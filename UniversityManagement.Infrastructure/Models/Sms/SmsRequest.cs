using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Infrastructure.Models.Sms
{
	public class SoapSmsRequest
	{
		public string SmsCode { get; set; }
		public string PhoneNumer { get; set; }
		public string OTPCode { get; set; }
		public string ProductName { get; set; }
		public string PolicyCode { get; set; }
		public string EffectiveDate { get; set; }
		public string ExpiredDate { get; set; }
		public string FeeAmount { get; set; }
		public string PaySource { get; set; }
		public string BaseUrlClient { get; set; }
		public string SearchCerLink { get; set; }
		public string Hotline { get; set; }
		public string AmountHotline { get; set; }
		public string Password { get; set; }
		public string ErrorMessage { get; set; }
		public bool IsUnsigned { get; set; }
	}
}
