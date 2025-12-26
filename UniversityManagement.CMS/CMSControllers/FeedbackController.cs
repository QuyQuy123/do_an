using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UniversityManagement.Common;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.UOW;
using UniversityManagement.Models.Feedback;
using UniversityManagement.Models.News;
using UniversityManagement.Services.Services;
using static Org.BouncyCastle.Math.EC.ECCurve;
using static UniversityManagement.Common.Constants;

namespace UniversityManagement.CMSControllers
{
    [Microsoft.AspNetCore.Mvc.Route("Admin/[controller]")]
    public class FeedbackController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;
        private readonly IFeedbackService _feedbackService;
        private readonly ILogger<FeedbackController> _log;
        private readonly IWebHostEnvironment _env;
        private readonly IUserService _userService;
        public FeedbackController(IWebHostEnvironment env, ILogger<FeedbackController> log, IConfiguration config, IUnitOfWork unitOfWork, IFeedbackService feedbackService, IUserService userService)
        {
            _env = env;
            _log = log;
            _config = config;
            _unitOfWork = unitOfWork;
            _feedbackService = feedbackService;
            _userService = userService;
        }

        [HttpGet("index")]
        [Authorize]
        public async Task<IActionResult> GetFeedbacks(string? searchString, FeedbackType feedbackType, int pageIndex = 1, int pageSize = PageList.Default)
        {
            var userData = await _userService.GetCurrentUser();
            var resp = await _feedbackService.SearchFeedbacks(searchString, feedbackType, userData.Id, userData.Roles, pageIndex, pageSize);
            return Ok(resp);
        }

        [HttpPost("Create")]
        //[Authorization(PermissionClaims.NewsClaims.Create)]
        public async Task<ActionResult> Create([FromBody] FeedbackModel model)
        {
            var userData = await _userService.GetCurrentUser();
            var result = await _feedbackService.CreateFeedback(userData.Id, model);
            if (result != null)
                return Ok(result);
            return BadRequest();
        }
        [HttpPost("Update")]
        //[Authorization(PermissionClaims.NewsClaims.Create)]
        public async Task<ActionResult> Update([FromBody] FeedbackModel model)
        {
            var userData = await _userService.GetCurrentUser();
            var result = await _feedbackService.EditFeedback(userData.Id, userData.Roles, model);
            if (result != null)
                return Ok(result);
            return BadRequest();
        }
    }
}
