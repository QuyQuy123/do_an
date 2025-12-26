using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Services.Services;
using static UniversityManagement.Common.Constants;

namespace UniversityManagement.CMSControllers
{
    [Route("Admin/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class GradeController : Controller
    {
        private readonly IGradeService _gradeService;

        public GradeController(IGradeService gradeService)
        {
            _gradeService = gradeService;
        }
        [HttpGet("Index")]
        //[Authorization(PermissionClaims.NewsClaims.List)]
        public async Task<ActionResult> Index(int pageIndex = 1, int pageSize = PageList.Default)
        {
            var result = await _gradeService.SearchGradeAsync(pageIndex, pageSize);
            if (result != null)
                return Ok(result);
            return BadRequest();
        }
    }
}
