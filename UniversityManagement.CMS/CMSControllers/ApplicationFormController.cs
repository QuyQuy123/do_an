using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static UniversityManagement.Common.Constants;
using UniversityManagement.Common;
using UniversityManagement.Models.Feedback;
using UniversityManagement.Data.UOW;
using UniversityManagement.Services.Services;
using UniversityManagement.Models.ApplicationForm;

namespace UniversityManagement.CMSControllers
{
    [Microsoft.AspNetCore.Mvc.Route("Admin/[controller]")]
    [Authorize]
    public class ApplicationFormController : Controller
    {
        private readonly IUserService _userService;
        private readonly IApplicationFormService _applicationFormService;
        public ApplicationFormController(IConfiguration config, IUserService userService, IApplicationFormService applicationFormService)
        {
            _userService = userService;
            _applicationFormService = applicationFormService;
        }
        [HttpGet("index")]
        public async Task<IActionResult> GetApplicationForms(string? searchString, ApplicationFormType applicationFormType, int pageIndex = 1, int pageSize = PageList.Default)
        {
            var userData = await _userService.GetCurrentUser();
            var resp = await _applicationFormService.SearchApplicationForms(searchString, applicationFormType, userData.Id, userData.Roles, pageIndex, pageSize);
            return Ok(resp);
        }

        [HttpPost("Create")]
        //[Authorization(PermissionClaims.NewsClaims.Create)]
        public async Task<ActionResult> Create([FromBody] ApplicationFormModel model)
        {
            var userData = await _userService.GetCurrentUser();
            var result = await _applicationFormService.CreateApplicationForm(userData.Id, model);
            if (result != null)
                return Ok(result);
            return BadRequest();
        }
        [HttpPost("Update")]
        //[Authorization(PermissionClaims.NewsClaims.Create)]
        public async Task<ActionResult> Update([FromBody] ApplicationFormModel model)
        {
            var userData = await _userService.GetCurrentUser();
            var result = await _applicationFormService.EditApplicationForm(userData.Id, userData.Roles, model);
            if (result != null)
                return Ok(result);
            return BadRequest();
        }
    }
}
