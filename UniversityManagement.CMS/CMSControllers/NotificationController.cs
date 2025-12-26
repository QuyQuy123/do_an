using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.UOW;
using UniversityManagement.Services.Services;
using static Org.BouncyCastle.Math.EC.ECCurve;
using static UniversityManagement.Common.Constants;

namespace UniversityManagement.CMSControllers
{
    [Microsoft.AspNetCore.Mvc.Route("Admin/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;
        private readonly INotificationService _notificationService;
        private readonly ILogger<NotificationController> _log;
        private readonly IWebHostEnvironment _env;
        private readonly IUserService _userService;
        public NotificationController(IWebHostEnvironment env, ILogger<NotificationController> log, IConfiguration config, IUnitOfWork unitOfWork, INotificationService notificationService, IUserService userService)
        {
            _env = env;
            _log = log;
            _config = config;
            _unitOfWork = unitOfWork;
            _notificationService = notificationService;
            _userService = userService;
        }

        [HttpGet("index")]
        [Authorize]
        public async Task<IActionResult> GetNotifications(int pageIndex = 1, int pageSize = PageList.Default)
        {
            var userData = await _userService.GetCurrentUser();
            var resp = await _notificationService.SearchNotificationAsync(userData.Id, pageIndex, pageSize);
            return Ok(resp);
        }
        [HttpGet("UpdateReadNotifications/{notiId}")]
        [Authorize]
        public async Task<IActionResult> UpdateReadNotifications(Guid notiId)
        {
            var userData = await _userService.GetCurrentUser();
            var resp = await _notificationService.UpdateReadNotifications(notiId);
            return Ok(resp);
        }
        [HttpGet("UpdateReadNotificationsByGroup/{groupId}")]
        [Authorize]
        public async Task<IActionResult> UpdateReadNotificationsByGroup(Guid groupId)
        {
            var userData = await _userService.GetCurrentUser();
            var resp = await _notificationService.UpdateReadNotificationsByGroup(groupId);
            return Ok(resp);
        }
    }
}
