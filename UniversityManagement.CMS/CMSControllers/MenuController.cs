using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using UniversityManagement.Models.Menu;
using UniversityManagement.Services.Services;

namespace UniversityManagement.CMS.CMSControllers
{
    [Route("Admin/[controller]")]
    [ApiController]
    public class MenuController : ControllerBase
    {
        private readonly IMenuService _menuService;
        private readonly IUserService _userService;

        public MenuController(IMenuService menuService, IUserService userService)
        {
            _menuService = menuService;
            _userService = userService;
        }

        #region Dish Management

        [HttpGet("Dish/GetAll")]
        [Authorize]
        public async Task<ActionResult> GetAllDishes()
        {
            var result = await _menuService.GetAllDishes();
            return Ok(result);
        }

        [HttpGet("Dish/GetById/{id}")]
        [Authorize]
        public async Task<ActionResult> GetDishById(Guid id)
        {
            var result = await _menuService.GetDishById(id);
            return Ok(result);
        }

        [HttpPost("Dish/Create")]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult> CreateDish([FromBody] DishRequestModel request)
        {
            var result = await _menuService.CreateDish(request);
            return Ok(result);
        }

        [HttpPut("Dish/Update/{id}")]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult> UpdateDish(Guid id, [FromBody] DishRequestModel request)
        {
            var result = await _menuService.UpdateDish(id, request);
            return Ok(result);
        }

        [HttpDelete("Dish/Delete/{id}")]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult> DeleteDish(Guid id)
        {
            var result = await _menuService.DeleteDish(id);
            return Ok(result);
        }

        #endregion

        #region Weekly Menu Management

        [HttpGet("GetByWeek")]
        [Authorize]
        public async Task<ActionResult> GetMenuByWeek([FromQuery] int weekNumber, [FromQuery] string academicYear)
        {
            var result = await _menuService.GetMenuByWeek(weekNumber, academicYear);
            return Ok(result);
        }

        [HttpGet("GetCurrentWeek")]
        [Authorize]
        public async Task<ActionResult> GetCurrentWeekMenu()
        {
            var result = await _menuService.GetCurrentWeekMenu();
            return Ok(result);
        }

        [HttpGet("GetAll")]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult> GetAllMenus()
        {
            var result = await _menuService.GetAllMenus();
            return Ok(result);
        }

        [HttpPost("Create")]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult> CreateMenu([FromBody] MenuRequestModel request)
        {
            var result = await _menuService.CreateMenu(request);
            return Ok(result);
        }

        [HttpPut("Update/{id}")]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult> UpdateMenu(Guid id, [FromBody] MenuRequestModel request)
        {
            var result = await _menuService.UpdateMenu(id, request);
            return Ok(result);
        }

        [HttpDelete("Delete/{id}")]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult> DeleteMenu(Guid id)
        {
            var result = await _menuService.DeleteMenu(id);
            return Ok(result);
        }

        #endregion

        #region Rating Management

        [HttpGet("Rating/GetByDish/{dishId}")]
        [Authorize]
        public async Task<ActionResult> GetDishRatings(Guid dishId)
        {
            var result = await _menuService.GetDishRatings(dishId);
            return Ok(result);
        }

        [HttpGet("Rating/GetSummary/{dishId}")]
        [Authorize]
        public async Task<ActionResult> GetDishRatingSummary(Guid dishId)
        {
            var result = await _menuService.GetDishRatingSummary(dishId);
            return Ok(result);
        }

        [HttpPost("Rating/Create")]
        [Authorize(Roles = "parent")]
        public async Task<ActionResult> CreateRating([FromBody] RatingRequestModel request)
        {
            var userData = await _userService.GetCurrentUser();
            var result = await _menuService.CreateRating(userData.Id, request);
            return Ok(result);
        }

        [HttpPut("Rating/Update/{id}")]
        [Authorize(Roles = "parent")]
        public async Task<ActionResult> UpdateRating(Guid id, [FromBody] RatingRequestModel request)
        {
            var userData = await _userService.GetCurrentUser();
            var result = await _menuService.UpdateRating(id, userData.Id, request);
            return Ok(result);
        }

        [HttpDelete("Rating/Delete/{id}")]
        [Authorize(Roles = "parent")]
        public async Task<ActionResult> DeleteRating(Guid id)
        {
            var userData = await _userService.GetCurrentUser();
            var result = await _menuService.DeleteRating(id, userData.Id);
            return Ok(result);
        }

        #endregion
    }
}
