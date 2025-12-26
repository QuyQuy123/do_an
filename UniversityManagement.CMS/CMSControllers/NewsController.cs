using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Common;
using UniversityManagement.Core.Attribute;
using UniversityManagement.Models;
using UniversityManagement.Models.News;
using UniversityManagement.Services.Services;
using static UniversityManagement.Common.Constants;

namespace UniversityManagement.Api.CMSControllers
{
    [Route("Admin/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class NewsController : ControllerBase
    {
        private readonly INewsService _newsService;

        public NewsController(INewsService newsService)
        {
            _newsService = newsService;
        }

        [HttpGet("Index")]
        //[Authorization(PermissionClaims.NewsClaims.List)]
        public async Task<ActionResult> Index(int? platformId, DateTime? startDate, DateTime? endDate, string searchString = "", int pageIndex = 1, int pageSize = PageList.Default)
        {
            var result = await _newsService.SearchNewsAsync(searchString, startDate, endDate, platformId, pageIndex, pageSize);
            if (result != null)
                return Ok(result);
            return BadRequest();
        }

        [HttpGet("Detail")]
        //[Authorization(PermissionClaims.NewsClaims.Detail)]
        public async Task<ActionResult> Details(Guid id)
        {
            var result = await _newsService.GetNewsByIdAsync(id);
            if (result != null)
                return Ok(result);
            return BadRequest();
        }

        [HttpPost("Create")]
        //[Authorization(PermissionClaims.NewsClaims.Create)]
        public async Task<ActionResult> Create([FromBody] NewsModel model)
        {
            var result = await _newsService.CreateNewsAsync(model);
            if (result != null)
                return Ok(result);
            return BadRequest();
        }

        [HttpPost("Edit")]
        //[Authorization(PermissionClaims.NewsClaims.Edit)]
        public async Task<ActionResult> Edit([FromBody] NewsModel model)
        {
            var result = await _newsService.UpdateNewsAsync(model);
            if (result != null)
                return Ok(result);
            return BadRequest();
        }

        [HttpPost("ChangeStatus")]
        //[Authorization(PermissionClaims.NewsClaims.Status)]
        public async Task<ActionResult> ChangeStatus([FromBody] ActiveIntModel model)
        {
            var result = await _newsService.UpdateStatus(model);
            if (result != null)
                return Ok(result);
            return BadRequest();
        }
    }
}
