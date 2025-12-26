using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static UniversityManagement.Common.Constants;
using UniversityManagement.Services.Services;

namespace UniversityManagement.CMSControllers
{
    [Route("Admin/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class SubjectController : Controller
    {
        private readonly ISubjectService _subjectService;
        private readonly IUserService _userService;

        public SubjectController(ISubjectService subjectService, IUserService userService)
        {
            _subjectService = subjectService;
            _userService = userService;
        }
        [HttpGet("Index")]
        public async Task<ActionResult> Index()
        {
            var result = await _subjectService.GetSubjectAsync();
            if (result != null)
                return Ok(result);
            return BadRequest();
        }
    }
}
