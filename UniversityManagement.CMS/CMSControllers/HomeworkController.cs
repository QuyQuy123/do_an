using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Data.UOW;
using UniversityManagement.Models.Homework;
using UniversityManagement.Services.Services;
using static Org.BouncyCastle.Math.EC.ECCurve;
using static UniversityManagement.Common.Constants;

namespace UniversityManagement.CMSControllers
{
    [Microsoft.AspNetCore.Mvc.Route("Admin/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class HomeworkController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;
        private readonly IHomeworkService _homeworkService;
        private readonly ILogger<HomeworkController> _log;
        private readonly IWebHostEnvironment _env;
        private readonly IUserService _userService;
        public HomeworkController(IWebHostEnvironment env, ILogger<HomeworkController> log, IConfiguration config, IUnitOfWork unitOfWork, IHomeworkService homeworkService, IUserService userService)
        {
            _env = env;
            _log = log;
            _config = config;
            _unitOfWork = unitOfWork;
            _homeworkService = homeworkService;
            _userService = userService;
        }

        [HttpGet("index")]
        [Authorize]
        public async Task<IActionResult> SearchHomework(int classScheduleId, int pageIndex = 1, int pageSize = PageList.Default)
        {
            var userData = await _userService.GetCurrentUser();
            var resp = await _homeworkService.SearchHomework(classScheduleId, userData.Id, userData.Roles, pageIndex, pageSize);
            return Ok(resp);
        }

        [HttpPost("Create")]
        public async Task<ActionResult> Create([FromBody] HomeworkModel model)
        {
            var userData = await _userService.GetCurrentUser();
            var result = await _homeworkService.CreateHomework(userData.Id, model);
            if (result != null)
                return Ok(result);
            return BadRequest();
        }
        [HttpPost("Update")]
        public async Task<ActionResult> Update([FromBody] HomeworkModel model)
        {
            var userData = await _userService.GetCurrentUser();
            var result = await _homeworkService.EditHomework(userData.Id, userData.Roles, model);
            if (result != null)
                return Ok(result);
            return BadRequest();
        }
        [HttpPost("HomeworkSubmit")]
        public async Task<ActionResult> HomeworkSubmit([FromBody] HomeworkSubmitModel model)
        {
            var userData = await _userService.GetCurrentUser();
            var result = await _homeworkService.HomeworkSubmit(userData.Id, userData.Roles, model);
            if (result != null)
                return Ok(result);
            return BadRequest();
        }

        [HttpPost("HomeworkSubmitEdit")]
        public async Task<ActionResult> HomeworkSubmitEdit([FromBody] HomeworkSubmitModel model)
        {
            var userData = await _userService.GetCurrentUser();
            var result = await _homeworkService.HomeworkSubmitEdit(userData.Id, userData.Roles, model);
            if (result != null)
                return Ok(result);
            return BadRequest();
        }

        [HttpGet("SearchHomeworkSubmit")]
        public async Task<IActionResult> SearchHomeworkSubmit(Guid homeworkId, int pageIndex = 1, int pageSize = PageList.Default)
        {
            var userData = await _userService.GetCurrentUser();
            var resp = await _homeworkService.SearchHomeworkSubmit(userData.Id, homeworkId, userData.Roles, pageIndex, pageSize);
            return Ok(resp);
        }
    }
}
