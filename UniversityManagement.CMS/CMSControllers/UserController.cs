﻿using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Common;
using UniversityManagement.Common.Helpers;
using UniversityManagement.Core.Attribute;
using UniversityManagement.Data.Models;
using UniversityManagement.Models;
using UniversityManagement.Services.Services;
using static UniversityManagement.Common.Constants;

namespace UniversityManagement.Api.CMSControllers
{
    [Route("Admin/[controller]")]

    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("Index")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = RoleName.Admin)]

        public async Task<IActionResult> Index(string role, int? classId, string searchString = "", int pageIndex = 1, int pageSize = PageList.Default)
        {
            var result = await _userService.GetAllUsers(role, classId, searchString, pageIndex, pageSize);
            if (result != null)
                return Ok(result);
            return BadRequest();
        }

        [HttpGet("Detail")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = RoleName.Admin)]

        public async Task<IActionResult> Detail(string userId)
        {
            var result = await _userService.GetDetailUser(userId);
            if (result != null)
                return Ok(result);
            return BadRequest();
        }

        [HttpGet("GetAllParent")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = RoleName.Admin)]

        public async Task<IActionResult> GetAllParent()
        {
            var result = await _userService.GetAllParent();
            if (result != null)
                return Ok(result);
            return BadRequest();
        }

        [HttpGet("GetParentByStudentClass")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

        public async Task<IActionResult> GetParentByStudentClass()
        {
            var userData = await _userService.GetCurrentUser();
            var result = await _userService.GetParentByStudentClass(userData.Id, userData.Roles);
            if (result != null)
                return Ok(result);
            return BadRequest();
        }
        [HttpGet("GetAllTeacher")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = RoleName.Admin)]

        public async Task<IActionResult> GetAllTeacher()
        {
            var result = await _userService.GetAllTeacher();
            if (result != null)
                return Ok(result);
            return BadRequest();
        }

        [HttpGet("GetStudentByClass")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = RoleName.Admin)]

        public async Task<IActionResult> GetStudentByClass(int classId)
        {
            var result = await _userService.GetStudentByClass(classId);
            if (result != null)
                return Ok(result);
            return BadRequest();
        }


        [HttpPost("ResetPassword")]
        //[Authorization(PermissionClaims.UserClaims.UserManager)]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordViewModel model)
        {
            var result = await _userService.ResetPassword(model);
            if (result != null)
                return Ok(result);
            return BadRequest(BaseResponse.Ok(ErrorMessage.SYS01.GetDisplayName(), false));
        }

        [HttpPost("ChangeStatus")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = RoleName.Admin)]

        public async Task<IActionResult> ChangeStatus([FromBody] ActiveStringModel model)
        {
            var result = await _userService.ChangeStatus(model);
            if (result != null)
                return Ok(result);
            return BadRequest(BaseResponse.Ok(ErrorMessage.SYS01.GetDisplayName(), false));
        }

        [HttpPost("Create")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = RoleName.Admin)]

        //[Authorization(PermissionClaims.UserClaims.UserManager)]
        public async Task<IActionResult> Create([FromBody] NewUserViewModel model)
        {
            var result = await _userService.RegisterAdminUser(model);
            if (result != null)
                return Ok(result);
            return BadRequest(BaseResponse.Ok(ErrorMessage.SYS01.GetDisplayName(), false));
        }

        [HttpPost("UpdateProfile")]
        //[Authorization(PermissionClaims.UserClaims.UserManager)]
        public async Task<IActionResult> UpdateProfile([FromBody] UserModelUpdate model)
        {
            var userData = await _userService.GetCurrentUser();
            var result = await _userService.UpdateProfile(userData?.Id, model);
            if (result != null)
                return Ok(result);
            return BadRequest(BaseResponse.Ok(ErrorMessage.SYS01.GetDisplayName(), false));
        }

        [HttpPost("UpdateUser")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = RoleName.Admin)]

        //[Authorization(PermissionClaims.UserClaims.UserManager)]
        public async Task<IActionResult> UpdateUser([FromBody] UserModelUpdate model)
        {
            var result = await _userService.UpdateUser(model);
            if (result != null)
                return Ok(result);
            return BadRequest(BaseResponse.Ok(ErrorMessage.SYS01.GetDisplayName(), false));
        }

        [HttpPost("ImportUsersExcel")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = RoleName.Admin)]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(20_000_000)]
        public async Task<IActionResult> ImportUsersExcel([FromForm] ImportUsersExcelRequest req)
        {
            if (req?.File == null || req.File.Length == 0)
                return BadRequest(BaseResponse.Ok("File rỗng.", false));

            var result = await _userService.ImportUsersFromExcel_EPPlus(req.File, req.DefaultPassword, req.DryRun);
            if (result != null) return Ok(result);

            return BadRequest(BaseResponse.Ok(ErrorMessage.SYS01.GetDisplayName(), false));
        }
    }
}
