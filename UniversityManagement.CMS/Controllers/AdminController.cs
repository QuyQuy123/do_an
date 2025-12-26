using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Viettin.CBH.Common;
using Viettin.CBH.Common.Helpers;
using Viettin.CBH.Data.Models;
using Viettin.CBH.Infrastructure.Services;
using Viettin.CBH.Models;
using Viettin.CBH.Models.Common;
using Viettin.CBH.Models.Resources;
using Viettin.CBH.Services.Services;
using static Viettin.CBH.Common.Constants;
using Viettin.CBH.Core.Attribute;
using Serilog;
using Viettin.CBH.Models.DTOs.Admin;
using Viettin.CBH.Infrastructure.Services.MB;
using Viettin.CBH.Data.UOW;
using AutoMapper;

namespace Viettin.CBH.Controllers
{
    [Route("admin")]
    public class AdminController : Controller
    {
        private readonly IUserService _userService;
        private readonly IIpBlackListService _ipBlackListService;
        private readonly IConfiguration _configuration;
        private readonly ICachingService _cachingService;
        private readonly IProductService _productService;
        private readonly IMBReportService _mbReport;
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;

        private bool _isBehindProxy => _configuration.GetValue<bool>("Program:IsBehindProxy");
		private const string RecoveryCodesKey = nameof(RecoveryCodesKey);
		public AdminController(IUserService userService, IIpBlackListService ipBlackListService, IConfiguration configuration, ICachingService cachingService,
            IProductService productService, IMBReportService mbReport, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _userService = userService;
            _ipBlackListService = ipBlackListService;
            _configuration = configuration;
            _cachingService = cachingService;
            _productService = productService;
            _mbReport = mbReport;
			_unitOfWork = unitOfWork;
			_mapper = mapper;
        }

        #region Dashboard
        [HttpGet("index")]
        public IActionResult Index()
        {
            try
            {
                if (!User.Identity.IsAuthenticated) return RedirectToAction("Login", "Admin");

                return View();
            }
            catch (Exception ex)
            {
                Log.Error("Index Failed: {@ex}", ex);
                return View();
            }
        }
        #endregion

        #region Login
        [HttpGet]
        [AllowAnonymous]
        [Route("login")]
        public async Task<IActionResult> Login(string returnUrl = "/admin")
        {
            try
            {
                if (!Url.IsLocalUrl(returnUrl))
                {
                    return Redirect("/admin");
                }

                if (_userService.IsSignedIn(User)) return RedirectToAction(nameof(Index), "Admin");

                // Clear the existing external cookie to ensure a clean login process
                await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

                ViewData["ReturnUrl"] = returnUrl;

                return View(new AdminLoginViewModel());
            }
            catch (Exception ex)
            {
				Log.Error(Messages.UserLoginFail + "{@ex}", ex);
                return View(new AdminLoginViewModel());
            }
        }

        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [HttpPost("login")]
        public async Task<IActionResult> Login(AdminLoginViewModel model, string returnUrl = "/admin")
        {
            try
            {
				var _eventId = Guid.NewGuid();
				ViewData["ReturnUrl"] = returnUrl;
                var ipString = string.Empty;
                //if server behind proxy
                if (_isBehindProxy)
                {
                    ipString = Request.Headers["X-Forwarded-For"].FirstOrDefault();
                }
                else
                {
                    var ip = HttpContext.Connection.RemoteIpAddress;
                    ipString = ip.IsIPv4MappedToIPv6 ? ip.MapToIPv4().ToString() : ip.ToString();
                }
                if ((await _ipBlackListService.IsBlockedIp(ipString)).Success)
                {
                    ViewData["Message"] = Messages.BlockIP;
                    return View(model);
                }
                if (!ModelState.IsValid)
                    return View(model);
				var user = _mapper.Map<UserModel>(await _unitOfWork.UserRepository.Get(x => x.UserName == model.UserName));

                //Check user is Partner or Admin
                if (!_userService.IsUserInRoleAsync(user, model.UserType).Result)
                {
                    ViewData["Message"] = ValidationMessages.LoginFailed;
                    return View(model);
                }

                if ((_userService.IsUserInRoleAsync(user, RoleName.Admin).Result || _userService.IsUserInRoleAsync(user, RoleName.Partner).Result) && !user.IsDeleted && user.Active) // Check role , active and deleted user
                {
                    // This doesn't count login failures towards account lockout
                    // To enable password failures to trigger account lockout, set lockoutOnFailure: true
                    var result = await _userService.LoginAsync(model.UserName, model.Password, model.RememberMe, true);

                    if (result == LoginStatus.Succeeded)
                    {
						await _ipBlackListService.CreateOrUpdateIpBlackListAsync(string.IsNullOrEmpty(ipString) ? string.Empty : ipString, true);
						Log.Error("{@eventId} | Login with {@username} succeed", _eventId, model.UserName);
						if (user.TwoFactorEnabled)
							return Redirect(returnUrl);
						if (!user.TwoFactorEnabled)
							return Redirect("/admin/EnableAuthenticator");
					}
					else if (result == LoginStatus.RequiresTwoFactor)
					{
						ViewData["RememberMe"] = model.RememberMe;
						return Redirect("LoginWith2fa");
					}
					else
                    {
                        await _ipBlackListService.CreateOrUpdateIpBlackListAsync(string.IsNullOrEmpty(ipString) ? string.Empty : ipString, false);
                    }
                }
                ViewData["Message"] = ValidationMessages.LoginFailed;
                return View(model);
            }
            catch (Exception ex)
            {
                ViewData["Message"] = ex.Message;
				Log.Error(Messages.UserLoginFail + "{@ex}", ex);
                return View(model);
            }
        }
        #endregion

        #region Logout
        [HttpGet("logout")]
        public async Task<IActionResult> Logout()
        {
            try
            {
                await _userService.LogoutUser();
                return RedirectToAction(nameof(Login), "Admin");
            }
            catch (Exception ex)
            {
				Log.Error(Messages.UserLogoutFail + "{@ex}", ex);
                return RedirectToAction(nameof(Login), "Admin");
            }
        }

        [HttpGet("404")]
        public IActionResult Error404()
        {
            return View();
        }

		#endregion

		#region AuthenTwoFactor
		[HttpGet("TwoFactorAuthentication")]
		public async Task<IActionResult> TwoFactorAuthentication()
		{
			try
			{
				var user = await _userService.GetCurrentUser();
				if (user == null)
				{
					ViewData["Message"] = ErrorMessage.US29.GetDisplayName();
					return View();
				}
				var model = await _userService.GetTwoFactorAuthentication(user);
				return View(model);
			}
			catch (Exception ex)
			{
				Log.Error("Authen 2 factor fail: {@ex}", ex);
				return BadRequest();
			}

		}

		//bat xac thuc 2 lop
		[HttpGet]
		[Route("EnableAuthenticator")]
		public async Task<IActionResult> EnableAuthenticator()
		{
			try
			{
				var user = await _userService.GetCurrentUser();
				if (user == null)
				{
					ViewData["Message"] = ErrorMessage.US29.GetDisplayName();
					return View();
				}
				var model = await _userService.LoadSharedKeyAndQrCodeUriAsync(user.UserName);
				return View(model);
			}
			catch (Exception ex)
			{
				Log.Error("Enable authen fail: {@ex}", ex);
				return BadRequest();
			}
		}

		[HttpPost("EnableAuthenticator")]
		public async Task<IActionResult> EnableAuthenticator(EnableAuthenticatorModel model)
		{
			try
			{
				var user = await _userService.GetCurrentUser();
				if (user == null)
				{
					ViewData["Message"] = ErrorMessage.US29.GetDisplayName();
					return View();
				}

				if (!ModelState.IsValid)
				{
					await _userService.LoadSharedKeyAndQrCodeUriAsync(user.UserName);
					ViewData["Message"] = "Thông tin không hợp lệ"; ;
					return View();
				}

				var verificationCode = model.Code.Replace(" ", string.Empty).Replace("-", string.Empty);

				var is2faTokenValid = await _userService.VerifyTwoFactorTokenAsync(user, verificationCode);

				if (!is2faTokenValid)
				{
					await _userService.LoadSharedKeyAndQrCodeUriAsync(user.UserName);
					//return View(model);
					ViewData["Message"] = "Mã xác minh không hợp lệ.";
					return View(model);
				}
				await _userService.SetTwoFactorEnabledAsync(user.UserName, true);

				var recoveryCodes = await _userService.GenerateNewTwoFactorRecoveryCodesAsync(user.UserName, 10);
				TempData[RecoveryCodesKey] = recoveryCodes.Data;

				return Redirect("/Admin/ShowRecoveryCodes");
			}
			catch (Exception ex)
			{
				Log.Error("Enable authen fail: {@ex}", ex);
				return BadRequest();
			}
		}

		////show ma khoi phuc
		[HttpGet("ShowRecoveryCodes")]
		public IActionResult ShowRecoveryCodes()
		{
			try
			{
				var recoveryCodes = (string[])TempData[RecoveryCodesKey];
				if (recoveryCodes == null)
				{
					ViewData["Message"] = "Không tìm thấy mã";
					return View();
				}

				var model = new ShowRecoveryCodesViewModel { RecoveryCodes = recoveryCodes.ToArray() };
				return View(model);
			}
			catch (Exception ex)
			{
				Log.Error("Show Recovery Codes fail: {@ex}", ex);
				return BadRequest();
			}
		}

		////login voi ma xac thuc
		[HttpGet("LoginWith2fa")]
		public async Task<IActionResult> LoginWith2fa(string returnUrl = "/Admin/LoginWith2fa")
		{
			try
			{
				ViewData["ReturnUrl"] = returnUrl;
				return View();
			}
			catch (Exception ex)
			{
				Log.Error(Messages.UserLoginFail + "{@ex}", ex);
				return View("/admin");
			}
		}

		[AllowAnonymous]
		[HttpPost("LoginWith2fa")]
		public async Task<IActionResult> LoginWith2fa(LoginWith2faModel model)
		{
			try
			{
				if (!ModelState.IsValid)
				{
					ViewData["Message"] = "Thông tin không hợp lệ";
					return View();
				}
				var user = await _userService.GetTwoFactorAuthenticationUserAsync();
				if (user == null)
				{
					ViewData["Message"] = ErrorMessage.US29.GetDisplayName();
					return View();
				}
				var authenticatorCode = model.TwoFactorCode.Replace(" ", string.Empty).Replace("-", string.Empty);

				var result = await _userService.TwoFactorAuthenticatorSignInAsync(authenticatorCode, model.RememberMe, model.RememberMachine);
				var loginResult = await _userService.Login2FAMVC(user.UserName);
				if (result.Succeeded)
				{
					return Redirect("/Admin");
				}
				else
				{
					ViewData["Message"] = "Mã xác thực không hợp lệ";
					return View();
				}
			}
			catch (Exception ex)
			{
				Log.Error("Login with 2 factory fail: {@ex}", ex);
				return BadRequest();
			}
		}

		[HttpGet("ResetAuthenticator")]
		public async Task<IActionResult> ResetAuthenticator(string returnUrl = "/admin")
		{
			try
			{
				return View();
			}
			catch (Exception ex)
			{
				Log.Error(Messages.UserLoginFail + "{@ex}", ex);
				return View(returnUrl);
			}
		}

		////Dat lai khoa xac thuc
		[HttpPost("ResetAuthenticator")]
		public async Task<IActionResult> ResetAuthenticator()
		{
			try
			{
				// var user = await _userManager.GetUserAsync(User);
				var user = await _userService.GetCurrentUser();
				if (user == null)
				{
					ViewData["ErrorMessage"] = ErrorMessage.US29.GetDisplayName();
					return View();
				}
				await _userService.SetTwoFactorEnabledAsync(user.UserName, false);
				await _userService.ResetAuthenticatorKeyAsync(user.UserName);

				//return RedirectToAction(nameof(EnableAuthenticator));
				ViewData["Message"] = "Đặt lại khoá xác thực thành công";
				return Redirect("/Admin/EnableAuthenticator");
			}
			catch (Exception ex)
			{
				Log.Error("Show Recovery Codes fail: {@ex}", ex);
				return BadRequest();
			}
		}

		////gen ma khoi phuc
		[HttpGet("GenerateRecoveryCodes")]
		public async Task<IActionResult> GenerateRecoveryCodes(string returnUrl = "/admin")
		{
			try
			{
				return View();
			}
			catch (Exception ex)
			{
				Log.Error(Messages.UserLoginFail + "{@ex}", ex);
				return View(returnUrl);
			}
		}

		[HttpPost("GenerateRecoveryCodes")]
		public async Task<IActionResult> GenerateRecoveryCodes()
		{
			try
			{
				var user = await _userService.GetCurrentUser();
				if (user == null)
				{
					ViewData["Message"] = ErrorMessage.US29.GetDisplayName();
					return View();
				}
				if (!user.TwoFactorEnabled)
				{
					ViewData["Message"] = "Không thể tạo mã khôi phục do chưa bật xác thực 2 lớp";
					return View();
				}
				var recoveryCodes = await _userService.GenerateNewTwoFactorRecoveryCodesAsync(user.UserName, 10);
				TempData[RecoveryCodesKey] = recoveryCodes.Data;

				return Redirect("/Admin/ShowRecoveryCodes");
			}
			catch (Exception ex)
			{
				Log.Error("Gen recovery code fail: {@ex}", ex);
				return BadRequest();
			}
		}

		[HttpGet("Disable2fa")]
		public async Task<IActionResult> Disable2fa(string returnUrl = "/admin")
		{
			try
			{
				return View();
			}
			catch (Exception ex)
			{
				Log.Error(Messages.UserLoginFail + "{@ex}", ex);
				return View(returnUrl);
			}
		}

		[HttpPost("Disable2fa")]
		public async Task<IActionResult> Disable2fa()
		{
			try
			{
				var user = await _userService.GetCurrentUser();
				if (user == null)
				{
					ViewData["ErrorMessage"] = ErrorMessage.US29.GetDisplayName();
					return View();
				}
				var disable2faResult = await _userService.SetTwoFactorEnabledAsync(user.UserName, false);
				if (!disable2faResult.Succeeded)
				{
					ViewData["ErrorMessage"] = "Tắt xác thực 2 lớp thất bại";
					return View();
				}
				ViewData["Message"] = "Tắt xác thực 2 lớp thành công";
				return View();
			}
			catch (Exception ex)
			{
				Log.Error("Sign with recovery code fail: {@ex}", ex);
				return BadRequest();
			}
		}


		//login voi ma khoi phuc
		[AllowAnonymous]
		[HttpGet("LoginWithRecoveryCode")]
		public async Task<IActionResult> LoginWithRecoveryCode()
		{
			try
			{
				return View();
			}
			catch (Exception ex)
			{
				Log.Error(Messages.UserLoginFail + "{@ex}", ex);
				return View("/admin");
			}
		}

		[AllowAnonymous]
		[HttpPost("LoginWithRecoveryCode")]
		public async Task<IActionResult> LoginWithRecoveryCode(LoginWithRecoveryCodeViewModel model)
		{
			try
			{
				if (!ModelState.IsValid)
				{
					ViewData["Message"] = "Thông tin không hợp lệ";
					return View();
				}
				var user = await _userService.GetTwoFactorAuthenticationUserAsync();
				if (user == null)
				{
					ViewData["Message"] = ErrorMessage.US29.GetDisplayName();
					return View();
				}
				var recoveryCode = model.RecoveryCode.Replace(" ", string.Empty);
				var result = await _userService.TwoFactorRecoveryCodeSignInAsyncMVC(recoveryCode);
				var loginResult = await _userService.Login2FAMVC(user.UserName);
				if (result.Succeeded)
					return Redirect("/Admin");
				{
					ViewData["Message"] = "Mã khôi phục không hợp lệ";
					return View();
				}
			}
			catch (Exception ex)
			{
				Log.Error("login with recovery code fail: {@ex}", ex);
				return BadRequest();
			}
		}
		#endregion


		[HttpGet("ReportMB")]
		public async Task<IActionResult> ReportMB(int addDayNum)
		{
			if (HttpContext.Request.Headers["Author"] != "0eb3b60b-4f57-4d0e-a7c0-7d7b567e578f")
				return BadRequest();
			await _mbReport.CreateReport(addDayNum);
			return Ok();
		}


	}
}