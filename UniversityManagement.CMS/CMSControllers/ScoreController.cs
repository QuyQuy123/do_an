using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Models.Score;
using UniversityManagement.Services.Services;
using static UniversityManagement.Common.Constants;

namespace UniversityManagement.CMSControllers
{
    [Route("Admin/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ScoreController : Controller
    {
        private readonly IScoreService _scoreService;
        private readonly IUserService _userService;

        public ScoreController(IScoreService scoreService, IUserService userService)
        {
            _scoreService = scoreService;
            _userService = userService;
        }
        [HttpGet("Index")]
        //[Authorization(PermissionClaims.NewsClaims.List)]
        public async Task<ActionResult> Index(int classId, string year, int? subjectId, int pageIndex = 1, int pageSize = PageList.Default)
        {
            var userData = await _userService.GetCurrentUser();
            var result = await _scoreService.SearchScoreAsync(string.Join(",", userData.Roles), userData.Id, classId, year, subjectId, pageIndex, pageSize);
            if (result != null)
                return Ok(result);
            return BadRequest();
        }

        [HttpPost("ImportExcel")]
        [Consumes("multipart/form-data")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = RoleName.Teacher)]
        public async Task<BaseResponse> ImportExcel([FromForm] ImportScoreExcelRequest req)
        {
            req.ActorUserId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                              ?? User?.Identity?.Name
                              ?? "IMPORT_EXCEL";
            return await _scoreService.ImportScoreFromExcel(req);
        }

        [HttpGet("ExportExcel")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
         Roles = $"{RoleName.Admin},{RoleName.Teacher},{RoleName.Parent}")]
        public async Task<IActionResult> ExportExcel(int classId, string year)
        {
            var userData = await _userService.GetCurrentUser();
            var bytes = await _scoreService.ExportScoreExcelAsync(
                string.Join(",", userData.Roles),
                userData.Id,
                classId,
                year
            );

            var fileName = $"Scores_Class{classId}_{year}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";
            return File(bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }


        [HttpPost("ValidateExcel")]
        [AllowAnonymous]
        [Consumes("multipart/form-data")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = RoleName.Teacher)]
        public async Task<BaseResponse> ValidateExcel([FromForm] ImportScoreExcelRequest req)
        {
            req.DryRun = true; // optional
            return await _scoreService.ValidateScoreExcel(req);
        }

        [HttpGet("ExportImportTemplate")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = $"{RoleName.Admin},{RoleName.Teacher}")]
        public async Task<IActionResult> ExportImportTemplate(int classId, string year)
        {
            var userData = await _userService.GetCurrentUser();

            var bytes = await _scoreService.ExportScoreImportTemplateAsync(
                string.Join(",", userData.Roles),
                userData.Id,
                classId,
                year
            );

            if (bytes == null || bytes.Length == 0)
                return BadRequest(BaseResponse.Ok("Không tạo được file template.", false));

            var fileName = $"ScoreImportTemplate_Class{classId}_{year}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";
            return File(bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }


        [HttpGet("ExportStudentPdf")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
    Roles = $"{RoleName.Admin},{RoleName.Teacher},{RoleName.Parent}")]
        public async Task<IActionResult> ExportStudentPdf(int classId, string year, string? studentId)
        {
            var userData = await _userService.GetCurrentUser();

            var bytes = await _scoreService.ExportStudentYearEndPdfAsync(
                string.Join(",", userData.Roles),
                userData.Id,
                classId,
                year,
                studentId // Parent vẫn truyền được, nhưng service phải check quan hệ parent-student
            );

            if (bytes == null || bytes.Length == 0)
                return BadRequest(BaseResponse.Ok("Không tạo được file PDF.", false));

            var safeStudent = string.IsNullOrWhiteSpace(studentId) ? "me" : studentId;
            var fileName = $"BangDiem_{safeStudent}_Class{classId}_{year}_{DateTime.Now:yyyyMMdd_HHmm}.pdf";

            return File(bytes, "application/pdf", fileName);
        }

    }
}
