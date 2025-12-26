using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Common;

namespace UniversityManagement.Models.DTOs.Admin
{
	public class TwoFactorAuthenticationModel
	{
		public bool HasAuthenticator { get; set; }

		public int RecoveryCodesLeft { get; set; }

		public bool Is2faEnabled { get; set; }
	}

	public class EnableAuthenticatorModel
	{
		//[Required]
		//[StringLength(7, ErrorMessage = "{0} phải dài ít nhất {2} và tối đa {1} ký tự số.", MinimumLength = 6)]
		//[DataType(DataType.Text)]
		//[Display(Name = "Mã xác nhận")]
		public string Code { get; set; }

		[BindNever]
		public string SharedKey { get; set; }

		public string QRCode { get; set; }
	}

	public class LoginWith2faModel
	{
		[Required]
		[StringLength(7, ErrorMessage = "{0} phải dài ít nhất {2} và tối đa {1} ký tự số.", MinimumLength = 6)]
		[DataType(DataType.Text)]
		[Display(Name = "Mã xác thực")]
		public string TwoFactorCode { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }

        [Display(Name = "Nhớ đăng nhập máy này")]
		public bool RememberMachine { get; set; }

		public bool RememberMe { get; set; }
	}

	public class LoginWithRecoveryCodeViewModel
	{
		[Required]
		[DataType(DataType.Text)]
		[Display(Name = "Mã khôi phục")]
		public string RecoveryCode { get; set; }
	}
	public class ShowRecoveryCodesViewModel
	{
		public string[] RecoveryCodes { get; set; }
	}

	public class UserLoginResultModel
	{
		public string FullName { get; set; }
		public string Email { get; set; }
		public string RoleName { get; set; }
		public string Jwt { get; set; }
		public LoginStatus LoginStatus { get; set; }
		public string Cookie { get; set; }
	}
}
