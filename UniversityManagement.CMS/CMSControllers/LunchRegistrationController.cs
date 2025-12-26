using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Models.LunchNote;
using UniversityManagement.Models.Note;
using UniversityManagement.Services.Services;
using static UniversityManagement.Common.Constants;

namespace UniversityManagement.CMSControllers
{
    [Route("Admin/[controller]")]
    [Authorize]
    public class LunchRegistrationController : Controller
    {
        private readonly ILunchRegistrationService _lunchRegistrationService;
        private readonly IUserService _userService;

        public LunchRegistrationController(ILunchRegistrationService lunchRegistrationService, IUserService userService)
        {
            _lunchRegistrationService = lunchRegistrationService;
            _userService = userService;
        }
        [HttpPost("regis")]
        public async Task<ActionResult> LunchRegistration(string studentId, int preiod)
        {
            return Ok(await _lunchRegistrationService.LunchRegistration(studentId, preiod));
        }

        [HttpGet("search")]
        public async Task<ActionResult> SearchLunchRegistration(int pageIndex = 1, int pageSize = PageList.Default)
        {
            var userData = await _userService.GetCurrentUser();
            return Ok(await _lunchRegistrationService.SearchLunchRegistration(userData.Id, userData.Roles, pageIndex, pageSize));
        }
        [HttpGet("GetLunchRegistrationForTakeAttendance")]
        public async Task<ActionResult> GetLunchRegistrationForTakeAttendance(string takeAttendanceDateString)
        {
            var userData = await _userService.GetCurrentUser();
            return Ok(await _lunchRegistrationService.GetLunchRegistrationForTakeAttendance(userData.Id, userData.Roles, takeAttendanceDateString));
        }
        [HttpPost("TakeAttendance")]
        public async Task<ActionResult> TakeAttendance([FromBody] LunchNoteRequestModel model)
        {
            var userData = await _userService.GetCurrentUser();

            return Ok(await _lunchRegistrationService.TakeAttendance(userData.Id, model));
        }
    }
}
