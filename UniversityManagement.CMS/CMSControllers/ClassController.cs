using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Models.Class;
using UniversityManagement.Services.Services;
using static UniversityManagement.Common.Constants;

namespace UniversityManagement.CMSControllers
{
    [Route("Admin/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ClassController : Controller
    {
        private readonly IClassService _classService;
        private readonly IUserService _userService;
        public ClassController(IClassService classService, IUserService userService)
        {
            _classService = classService;
            _userService = userService;
        }
        [HttpGet("GetClassByGrade")]
        public async Task<ActionResult> GetClassByGrade([FromQuery] int? gradeId, int pageIndex = 1, int pageSize = PageList.Default)
        {
            var userData = await _userService.GetCurrentUser();

            return Ok(await _classService.SearchClassAsync(string.Join(",", userData.Roles), userData.Id, gradeId, pageIndex, pageSize));
        }

        

        [HttpGet("GetSubjectByClass")]
        public async Task<ActionResult> GetSubjectByClass([FromQuery] int classId, int pageIndex = 1, int pageSize = PageList.Default)
        {
            var userData = await _userService.GetCurrentUser();

            return Ok(await _classService.GetSubjectByClass(string.Join(",", userData.Roles), userData.Id, classId, pageIndex, pageSize));
        }

        [HttpPost("Create")]
        public async Task<ActionResult> Create([FromBody] ClassModel model)
        {
            return Ok(await _classService.Create(model));
        }


        [HttpPost("Edit")]
        public async Task<ActionResult> Edit([FromBody] ClassModel model)
        {
            return Ok(await _classService.Edit(model));
        }

        [HttpGet("Detail")]
        public async Task<ActionResult> Detail([FromQuery] int classId)
        {
            return Ok(await _classService.Detail(classId));
        }
        [HttpPost("AddClassSubject")]
        [AllowAnonymous]
        public async Task<ActionResult> AddClassSubject([FromQuery] int classId,[FromQuery] List<int> subjectId)
        {
            return Ok(await _classService.AddClassSubject(classId,subjectId));
        }
    }
}
