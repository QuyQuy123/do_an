using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Management;
using System.Security.Claims;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.UOW;
using UniversityManagement.Services.Services;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace UniversityManagement.CMSControllers
{
    [Microsoft.AspNetCore.Mvc.Route("Admin/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;
        private readonly ILogger<ChatController> _log;
        private readonly IWebHostEnvironment _env;
        private readonly IUserService _userService;
        private readonly IChatService _chatService;
        public ChatController(IWebHostEnvironment env, ILogger<ChatController> log, IConfiguration config, IUnitOfWork unitOfWork, IUserService userService, IChatService chatService)
        {
            _env = env;
            _log = log;
            _config = config;
            _unitOfWork = unitOfWork;
            _userService = userService;
            _chatService = chatService;
        }

        [HttpGet("groups")]
        public async Task<IActionResult> GetMyChatGroups()
        {
            var userData = await _userService.GetCurrentUser();
            if (userData == null)
            {
                return BadRequest();
            }
            var resp = await _chatService.GetMyChatGroup(userData.Id);

            return Ok(resp);
        }

        [HttpGet("groups/{groupId}")]
        public async Task<IActionResult> GetGroupDetail(
        Guid groupId,
        int skip = 0,
        int take = 30)
        {
            var userData = await _userService.GetCurrentUser();
            if (userData == null)
            {
                return BadRequest();
            }
            var resp = await _chatService.GetDetailGroup(userData.Id, groupId, skip, take);

            return Ok(resp);
        }

        [HttpGet("groups/{groupId}/messages")]
        public async Task<IActionResult> GetGroupMessages(
        Guid groupId,
        int skip = 0,
        int take = 30)
        {
            var userData = await _userService.GetCurrentUser();
            if (userData == null)
            {
                return BadRequest();
            }
            var resp = await _chatService.GetGroupMessages(userData.Id, groupId, skip, take);

            return Ok(resp);
        }
        public class EditMessageRequest
        {
            public string NewText { get; set; }
            public Guid? AttachmentId { get; set; }
        }
        [HttpPost("messages/edit/{messageId}")]
        [Authorize]
        public async Task<IActionResult> EditMessage(Guid messageId, [FromBody] EditMessageRequest req)
        {
            if(req == null ||  string.IsNullOrEmpty(req.NewText)) return BadRequest();
            var userData = await _userService.GetCurrentUser();
            if (userData == null)
            {
                return BadRequest();
            }
            var resp = await _chatService.EditMessage(userData.Id, messageId, req.NewText, req.AttachmentId);

            return Ok(resp);
        }
        [HttpPost("messages/delete/{messageId}")]
        [Authorize]
        public async Task<IActionResult> DeleteMessage(Guid messageId)
        {
            var userData = await _userService.GetCurrentUser();
            if (userData == null)
            {
                return BadRequest();
            }
            var resp = await _chatService.DeleteMessage(userData.Id, messageId);
            return Ok(resp);
        }
    }
}
