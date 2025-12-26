using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Common.Helpers;
using UniversityManagement.Models;
using UniversityManagement.Models.DTOs.Admin;
using UniversityManagement.Models.QueryModel.Client.Account;
using UniversityManagement.Services.Services;
using static UniversityManagement.Common.Constants;

namespace UniversityManagement.Api.CMSControllers
{
    [Route("admin/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthenticationController(IUserService userService)
        {
            _userService = userService;
        }

        [AllowAnonymous]
        [HttpPost("Authenticate")]
        [ProducesResponseType(typeof(BaseResponseNew<AuthenticationResponse>), 200)]
        public async Task<IActionResult> Authenticate([FromBody] ApiLoginModel rq)
        {
            var ipAddress = "";
            var response = await _userService.AuthenticateAsync(rq, ipAddress, HttpContext);
            return Ok(response);
        }

        [HttpPost("Logout")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> RevokeToken([FromBody] RefreshTokenRequest rq)
        {
            // accept token from request body or cookie
            var token = rq.RefreshToken ?? Request.Cookies["refreshToken"];

            if (string.IsNullOrEmpty(token))
                return Ok(BaseResponse.Ok());

            var ipAddress = "";
            var response = _userService.RevokeToken(token, ipAddress, HttpContext);
            return Ok(BaseResponse.Ok());
        }
    }
}
