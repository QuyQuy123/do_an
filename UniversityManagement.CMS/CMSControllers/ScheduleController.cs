using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Services.Services;
using UniversityManagement.Models.Note;
using static UniversityManagement.Common.Constants;
using UniversityManagement.Models;
using UniversityManagement.Models.Schedule;

namespace UniversityManagement.Api.CMSControllers
{
    [Route("Admin/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ScheduleController : ControllerBase
    {
        private readonly IScheduleService _scheduleService;
        private readonly IUserService _userService;
        public ScheduleController(IScheduleService scheduleService, IUserService userService)
        {
            _scheduleService = scheduleService;
            _userService = userService;
        }

        [HttpGet("GetClass")]
        public async Task<ActionResult> GetClass([FromQuery] int year)
        {
            var userData = await _userService.GetCurrentUser();

            return Ok(await _scheduleService.GetClass());
        }

        [HttpGet("GetClassByGrade")]
        public async Task<ActionResult> GetClassByGrade([FromQuery] int classId)
        {
            var userData = await _userService.GetCurrentUser();

            return Ok(await _scheduleService.GetClass());
        }

        [HttpGet("GetStudentByParent")]
        public async Task<ActionResult> GetStudentByParent()
        {
            var userData = await _userService.GetCurrentUser();

            return Ok(await _scheduleService.GetStudentByParent(userData.Id));
        }

        [HttpGet("GetClassesByTeacher")]
        public async Task<ActionResult> GetClassesByTeacher([FromQuery] string academicYear)
        {
            var userData = await _userService.GetCurrentUser();
            return Ok(await _scheduleService.GetClassesByTeacher(userData.Id, academicYear));
        }

        [HttpGet("GetStudentByClass")]
        public async Task<ActionResult> GetStudentByClass(int classId)
        {
            var userData = await _userService.GetCurrentUser();

            return Ok(await _scheduleService.GetStudentByClass(userData.Id, classId));
        }
        [HttpGet("GetTeacherScheduleByWeekAsync")]
        public async Task<ActionResult> GetTeacherScheduleByWeekAsync(string className,
        string academicYear,
        string startDate,
        string endDate)
        {
            var userData = await _userService.GetCurrentUser();

            return Ok(await _scheduleService.GetTeacherScheduleByWeekAsync(userData.Id, userData.Roles, className, academicYear, startDate, endDate));
        }

        [HttpGet("GetStudentScheduleByWeekAsync")]
        public async Task<ActionResult> GetStudentScheduleByWeekAsync(string className,
        string academicYear,
        string startDate,
        string endDate,
        string studentId)
        {
            var userData = await _userService.GetCurrentUser();

            return Ok(await _scheduleService.GetStudentScheduleByWeekAsync(userData.Id, className, academicYear, startDate, endDate, studentId));
        }

        [HttpPost("TakeAttendance")]
        public async Task<ActionResult> TakeAttendance([FromBody] NoteRequestModel model)
        {
            var userData = await _userService.GetCurrentUser();

            return Ok(await _scheduleService.TakeAttendance(userData.Id, model));
        }

        [HttpPost("GetTakeAttendance")]
        public async Task<ActionResult> GetTakeAttendance(int classScheduleId)
        {
            var userData = await _userService.GetCurrentUser();

            return Ok(await _scheduleService.GetTakeAttendance(userData.Id, classScheduleId));
        }
        [HttpPost("ImportWeeklyScheduleExcel")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(20_000_000)]
        public async Task<BaseResponse> ImportWeeklyScheduleExcel([FromForm] ImportScheduleFormModel req)
        {
            return await _scheduleService.ImportWeeklyScheduleExcel(req);
        }
        [HttpGet("ExportWeeklyScheduleExcel")]
        public async Task<IActionResult> ExportWeeklyScheduleExcel(
            [FromQuery] string className,
            [FromQuery] string academicYear,
            [FromQuery] string startDate,
            [FromQuery] string endDate)
        {
            try
            {
                var bytes = await _scheduleService.ExportWeeklyScheduleExcelAsync(className, academicYear, startDate, endDate);
                if (bytes == null || bytes.Length == 0)
                    return BadRequest(BaseResponse.Ok("Không có dữ liệu để export.", false));

                var fileName = $"TKB_{className}_{academicYear}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                return File(bytes,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    fileName);
            }
            catch (Exception ex)
            {
                return BadRequest(BaseResponse.Ok(ex.Message, false));
            }
        }
    }
}
