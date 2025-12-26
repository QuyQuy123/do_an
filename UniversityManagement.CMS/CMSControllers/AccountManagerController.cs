using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Common;
using UniversityManagement.Common.Helpers;
using UniversityManagement.Core.Attribute;
using UniversityManagement.Data.Models;
using UniversityManagement.Models;
using UniversityManagement.Models.Client;
using UniversityManagement.Models.Resources;
using UniversityManagement.Services.Services;
using static UniversityManagement.Common.Constants;

namespace UniversityManagement.CMSController
{

    [Route("Admin/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class AccountManagerController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        public AccountManagerController(IRoleService roleService, IUserService userService)
        {
            _userService = userService;
            _roleService = roleService;
        }
        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            var userData = await _userService.GetCurrentUser();
            if (userData == null) return Ok(BaseResponse.Ok(ErrorMessage.US26.GetDisplayName(), false));
            userData.Roles = await _userService.GetCurentUserRoleName();
            if (userData == null) return Ok(BaseResponse.Ok("Không tìm thấy role user", false));

            userData.Role = string.Join(", ", userData.Roles.Where(x => x != RoleName.Admin && x != RoleName.Parent));
            return Ok(BaseResponse.Ok(userData));
        }

        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordAdminViewModel model)
        {
            var curentUser = await _userService.GetCurrentUser();
            if (model.OldPassword == model.NewPassword) return Ok(BaseResponse.Ok(ValidationMessages.NewPasswordError, false));
            if (model.ConfirmPassword != model.NewPassword) return Ok(BaseResponse.Ok(ValidationMessages.ConfirmPasswordInvalid, false));
            var result = await _userService.ChangePassword(new ChangePasswordViewModel
            {
                UserName = curentUser.UserName,
                PhoneNumber = curentUser.PhoneNumber,
                ConfirmPassword = model.ConfirmPassword,
                NewPassword = model.NewPassword,
                OldPassword = model.OldPassword
            });
            if (result != null)
                return Ok(result);
            return BadRequest(BaseResponse.Ok(ErrorMessage.SYS01.GetDisplayName(), false));
        }
    }
}
