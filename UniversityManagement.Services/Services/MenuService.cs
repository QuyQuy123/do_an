using Microsoft.EntityFrameworkCore;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UniversityManagement.Common;
using UniversityManagement.Data;
using UniversityManagement.Data.Models;
using UniversityManagement.Models.Menu;

namespace UniversityManagement.Services.Services
{
    public interface IMenuService
    {
        // Dish Management
        Task<BaseResponseNew<List<DishResponseModel>>> GetAllDishes();
        Task<BaseResponseNew<DishResponseModel>> GetDishById(Guid id);
        Task<BaseResponseNew<DishResponseModel>> CreateDish(DishRequestModel request);
        Task<BaseResponseNew<DishResponseModel>> UpdateDish(Guid id, DishRequestModel request);
        Task<BaseResponseNew<bool>> DeleteDish(Guid id);

        // Menu Management  
        Task<BaseResponseNew<MenuResponseModel>> GetMenuByWeek(int weekNumber, string academicYear);
        Task<BaseResponseNew<MenuResponseModel>> GetCurrentWeekMenu();
        Task<BaseResponseNew<List<MenuResponseModel>>> GetAllMenus();
        Task<BaseResponseNew<MenuResponseModel>> CreateMenu(MenuRequestModel request);
        Task<BaseResponseNew<MenuResponseModel>> UpdateMenu(Guid id, MenuRequestModel request);
        Task<BaseResponseNew<bool>> DeleteMenu(Guid id);

        // Rating Management
        Task<BaseResponseNew<List<RatingResponseModel>>> GetDishRatings(Guid dishId);
        Task<BaseResponseNew<DishRatingSummaryModel>> GetDishRatingSummary(Guid dishId);
        Task<BaseResponseNew<RatingResponseModel>> CreateRating(string userId, RatingRequestModel request);
        Task<BaseResponseNew<RatingResponseModel>> UpdateRating(Guid id, string userId, RatingRequestModel request);
        Task<BaseResponseNew<bool>> DeleteRating(Guid id, string userId);
    }

    public class MenuService : IMenuService
    {
        private readonly MainDbContext _context;

        public MenuService(MainDbContext context)
        {
            _context = context;
        }

        #region Dish Management

        public async Task<BaseResponseNew<List<DishResponseModel>>> GetAllDishes()
        {
            try
            {
                var dishes = await _context.Dishes
                    .Where(d => !d.IsDeleted)
                    .Include(d => d.Ratings)
                    .ToListAsync();

                var result = dishes.Select(d => new DishResponseModel
                {
                    Id = d.Id,
                    Name = d.Name,
                    Description = d.Description,
                    Recipe = d.Recipe,
                    ImageUrl = d.ImageUrl,
                    Category = d.Category,
                    CreatedDate = d.CreatedDate,
                    AverageRating = d.Ratings.Any(r => !r.IsDeleted) ? d.Ratings.Where(r => !r.IsDeleted).Average(r => r.Rating) : 0,
                    TotalRatings = d.Ratings.Count(r => !r.IsDeleted)
                }).ToList();

                return BaseResponseNew<List<DishResponseModel>>.Success(result);
            }
            catch (Exception ex)
            {
                Log.Error($"GetAllDishes Error: {ex.Message}");
                return BaseResponseNew<List<DishResponseModel>>.FailedMessage("Lỗi khi lấy danh sách món ăn");
            }
        }

        public async Task<BaseResponseNew<DishResponseModel>> GetDishById(Guid id)
        {
            try
            {
                var dish = await _context.Dishes
                    .Where(d => d.Id == id && !d.IsDeleted)
                    .Include(d => d.Ratings)
                    .FirstOrDefaultAsync();

                if (dish == null)
                    return BaseResponseNew<DishResponseModel>.FailedMessage("Không tìm thấy món ăn");

                var result = new DishResponseModel
                {
                    Id = dish.Id,
                    Name = dish.Name,
                    Description = dish.Description,
                    Recipe = dish.Recipe,
                    ImageUrl = dish.ImageUrl,
                    Category = dish.Category,
                    CreatedDate = dish.CreatedDate,
                    AverageRating = dish.Ratings.Any(r => !r.IsDeleted) ? dish.Ratings.Where(r => !r.IsDeleted).Average(r => r.Rating) : 0,
                    TotalRatings = dish.Ratings.Count(r => !r.IsDeleted)
                };

                return BaseResponseNew<DishResponseModel>.Success(result);
            }
            catch (Exception ex)
            {
                Log.Error($"GetDishById Error: {ex.Message}");
                return BaseResponseNew<DishResponseModel>.FailedMessage("Lỗi khi lấy thông tin món ăn");
            }
        }

        public async Task<BaseResponseNew<DishResponseModel>> CreateDish(DishRequestModel request)
        {
            try
            {
                var dish = new Dish
                {
                    Id = Guid.NewGuid(),
                    Name = request.Name,
                    Description = request.Description,
                    Recipe = request.Recipe,
                    ImageUrl = request.ImageUrl,
                    Category = request.Category,
                    CreatedDate = DateTime.Now,
                    LastUpdatedDate = DateTime.Now,
                    IsDeleted = false
                };

                _context.Dishes.Add(dish);
                await _context.SaveChangesAsync();

                var result = new DishResponseModel
                {
                    Id = dish.Id,
                    Name = dish.Name,
                    Description = dish.Description,
                    Recipe = dish.Recipe,
                    ImageUrl = dish.ImageUrl,
                    Category = dish.Category,
                    CreatedDate = dish.CreatedDate,
                    AverageRating = 0,
                    TotalRatings = 0
                };

                return BaseResponseNew<DishResponseModel>.Success(result);
            }
            catch (Exception ex)
            {
                Log.Error($"CreateDish Error: {ex.Message}");
                return BaseResponseNew<DishResponseModel>.FailedMessage("Lỗi khi tạo món ăn");
            }
        }

        public async Task<BaseResponseNew<DishResponseModel>> UpdateDish(Guid id, DishRequestModel request)
        {
            try
            {
                var dish = await _context.Dishes
                    .FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted);

                if (dish == null)
                    return BaseResponseNew<DishResponseModel>.FailedMessage("Không tìm thấy món ăn");

                dish.Name = request.Name;
                dish.Description = request.Description;
                dish.Recipe = request.Recipe;
                dish.ImageUrl = request.ImageUrl;
                dish.Category = request.Category;
                dish.LastUpdatedDate = DateTime.Now;

                await _context.SaveChangesAsync();

                var result = new DishResponseModel
                {
                    Id = dish.Id,
                    Name = dish.Name,
                    Description = dish.Description,
                    Recipe = dish.Recipe,
                    ImageUrl = dish.ImageUrl,
                    Category = dish.Category,
                    CreatedDate = dish.CreatedDate
                };

                return BaseResponseNew<DishResponseModel>.Success(result);
            }
            catch (Exception ex)
            {
                Log.Error($"UpdateDish Error: {ex.Message}");
                return BaseResponseNew<DishResponseModel>.FailedMessage("Lỗi khi cập nhật món ăn");
            }
        }

        public async Task<BaseResponseNew<bool>> DeleteDish(Guid id)
        {
            try
            {
                var dish = await _context.Dishes
                    .FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted);

                if (dish == null)
                    return BaseResponseNew<bool>.FailedMessage("Không tìm thấy món ăn");

                dish.IsDeleted = true;
                dish.DeletedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                return BaseResponseNew<bool>.Success(true);
            }
            catch (Exception ex)
            {
                Log.Error($"DeleteDish Error: {ex.Message}");
                return BaseResponseNew<bool>.FailedMessage("Lỗi khi xóa món ăn");
            }
        }

        #endregion

        #region Menu Management

        public async Task<BaseResponseNew<MenuResponseModel>> GetMenuByWeek(int weekNumber, string academicYear)
        {
            try
            {
                var menu = await _context.WeeklyMenus
                    .Where(m => m.WeekNumber == weekNumber && m.AcademicYear == academicYear && !m.IsDeleted)
                    .Include(m => m.MenuDishes)
                        .ThenInclude(md => md.Dish)
                    .FirstOrDefaultAsync();

                if (menu == null)
                    return BaseResponseNew<MenuResponseModel>.FailedMessage("Không tìm thấy menu");

                var result = new MenuResponseModel
                {
                    Id = menu.Id,
                    WeekNumber = menu.WeekNumber,
                    AcademicYear = menu.AcademicYear,
                    StartDate = menu.StartDate,
                    EndDate = menu.EndDate,
                    Notes = menu.Notes,
                    MenuDishes = menu.MenuDishes.Where(md => !md.IsDeleted).Select(md => new MenuDishResponseModel
                    {
                        Id = md.Id,
                        DayOfWeek = md.DayOfWeek,
                        MealType = md.MealType,
                        Dish = new DishResponseModel
                        {
                            Id = md.Dish.Id,
                            Name = md.Dish.Name,
                            Description = md.Dish.Description,
                            ImageUrl = md.Dish.ImageUrl,
                            Category = md.Dish.Category
                        }
                    }).ToList()
                };

                return BaseResponseNew<MenuResponseModel>.Success(result);
            }
            catch (Exception ex)
            {
                Log.Error($"GetMenuByWeek Error: {ex.Message}");
                return BaseResponseNew<MenuResponseModel>.FailedMessage("Lỗi khi lấy menu");
            }
        }

        public async Task<BaseResponseNew<MenuResponseModel>> GetCurrentWeekMenu()
        {
            try
            {
                var today = DateTime.Now.Date;
                var menu = await _context.WeeklyMenus
                    .Where(m => m.StartDate <= today && m.EndDate >= today && !m.IsDeleted)
                    .Include(m => m.MenuDishes)
                        .ThenInclude(md => md.Dish)
                    .FirstOrDefaultAsync();

                if (menu == null)
                    return BaseResponseNew<MenuResponseModel>.FailedMessage("Không có menu cho tuần hiện tại");

                var result = new MenuResponseModel
                {
                    Id = menu.Id,
                    WeekNumber = menu.WeekNumber,
                    AcademicYear = menu.AcademicYear,
                    StartDate = menu.StartDate,
                    EndDate = menu.EndDate,
                    Notes = menu.Notes,
                    MenuDishes = menu.MenuDishes.Where(md => !md.IsDeleted).Select(md => new MenuDishResponseModel
                    {
                        Id = md.Id,
                        DayOfWeek = md.DayOfWeek,
                        MealType = md.MealType,
                        Dish = new DishResponseModel
                        {
                            Id = md.Dish.Id,
                            Name = md.Dish.Name,
                            Description = md.Dish.Description,
                            ImageUrl = md.Dish.ImageUrl,
                            Category = md.Dish.Category
                        }
                    }).ToList()
                };

                return BaseResponseNew<MenuResponseModel>.Success(result);
            }
            catch (Exception ex)
            {
                Log.Error($"GetCurrentWeekMenu Error: {ex.Message}");
                return BaseResponseNew<MenuResponseModel>.FailedMessage("Lỗi khi lấy menu tuần hiện tại");
            }
        }

        public async Task<BaseResponseNew<List<MenuResponseModel>>> GetAllMenus()
        {
            try
            {
                var menus = await _context.WeeklyMenus
                    .Where(m => !m.IsDeleted)
                    .OrderByDescending(m => m.StartDate)
                    .ToListAsync();

                var result = menus.Select(m => new MenuResponseModel
                {
                    Id = m.Id,
                    WeekNumber = m.WeekNumber,
                    AcademicYear = m.AcademicYear,
                    StartDate = m.StartDate,
                    EndDate = m.EndDate,
                    Notes = m.Notes
                }).ToList();

                return BaseResponseNew<List<MenuResponseModel>>.Success(result);
            }
            catch (Exception ex)
            {
                Log.Error($"GetAllMenus Error: {ex.Message}");
                return BaseResponseNew<List<MenuResponseModel>>.FailedMessage("Lỗi khi lấy danh sách menu");
            }
        }

        public async Task<BaseResponseNew<MenuResponseModel>> CreateMenu(MenuRequestModel request)
        {
            try
            {
                var menu = new WeeklyMenu
                {
                    Id = Guid.NewGuid(),
                    WeekNumber = request.WeekNumber,
                    AcademicYear = request.AcademicYear,
                    StartDate = request.StartDate,
                    EndDate = request.EndDate,
                    Notes = request.Notes,
                    CreatedDate = DateTime.Now,
                    LastUpdatedDate = DateTime.Now,
                    IsDeleted = false
                };

                _context.WeeklyMenus.Add(menu);

                        // Add menu dishes
                if (request.MenuDishes != null && request.MenuDishes.Any())
                {
                    foreach (var md in request.MenuDishes)
                    {
                        var menuDish = new MenuDish
                        {
                            Id = Guid.NewGuid(),
                            MenuId = menu.Id,
                            DishId = md.DishId,
                            DayOfWeek = md.DayOfWeek,
                            MealType = md.MealType,
                            CreatedDate = DateTime.Now,
                            LastUpdatedDate = DateTime.Now,
                            IsDeleted = false
                        };
                        _context.MenuDishes.Add(menuDish);
                    }
                }

                await _context.SaveChangesAsync();

                var result = new MenuResponseModel
                {
                    Id = menu.Id,
                    WeekNumber = menu.WeekNumber,
                    AcademicYear = menu.AcademicYear,
                    StartDate = menu.StartDate,
                    EndDate = menu.EndDate,
                    Notes = menu.Notes
                };

                return BaseResponseNew<MenuResponseModel>.Success(result);
            }
            catch (Exception ex)
            {
                Log.Error($"CreateMenu Error: {ex.Message}");
                return BaseResponseNew<MenuResponseModel>.FailedMessage("Lỗi khi tạo menu");
            }
        }

        public async Task<BaseResponseNew<MenuResponseModel>> UpdateMenu(Guid id, MenuRequestModel request)
        {
            try
            {
                var menu = await _context.WeeklyMenus
                    .Include(m => m.MenuDishes)
                    .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);

                if (menu == null)
                    return BaseResponseNew<MenuResponseModel>.FailedMessage("Không tìm thấy menu");

                menu.WeekNumber = request.WeekNumber;
                menu.AcademicYear = request.AcademicYear;
                menu.StartDate = request.StartDate;
                menu.EndDate = request.EndDate;
                menu.Notes = request.Notes;
                menu.LastUpdatedDate = DateTime.Now;

                // Delete old menu dishes
                foreach (var md in menu.MenuDishes)
                {
                    md.IsDeleted = true;
                }

                // Add new menu dishes
                if (request.MenuDishes != null && request.MenuDishes.Any())
                {
                    foreach (var md in request.MenuDishes)
                    {
                        var menuDish = new MenuDish
                        {
                            Id = Guid.NewGuid(),
                            MenuId = menu.Id,
                            DishId = md.DishId,
                            DayOfWeek = md.DayOfWeek,
                            MealType = md.MealType,
                            CreatedDate = DateTime.Now,
                            LastUpdatedDate = DateTime.Now,
                            IsDeleted = false
                        };
                        _context.MenuDishes.Add(menuDish);
                    }
                }

                await _context.SaveChangesAsync();

                var result = new MenuResponseModel
                {
                    Id = menu.Id,
                    WeekNumber = menu.WeekNumber,
                    AcademicYear = menu.AcademicYear,
                    StartDate = menu.StartDate,
                    EndDate = menu.EndDate,
                    Notes = menu.Notes
                };

                return BaseResponseNew<MenuResponseModel>.Success(result);
            }
            catch (Exception ex)
            {
                Log.Error($"UpdateMenu Error: {ex.Message}");
                return BaseResponseNew<MenuResponseModel>.FailedMessage("Lỗi khi cập nhật menu");
            }
        }

        public async Task<BaseResponseNew<bool>> DeleteMenu(Guid id)
        {
            try
            {
                var menu = await _context.WeeklyMenus
                    .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);

                if (menu == null)
                    return BaseResponseNew<bool>.FailedMessage("Không tìm thấy menu");

                menu.IsDeleted = true;
                menu.DeletedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                return BaseResponseNew<bool>.Success(true);
            }
            catch (Exception ex)
            {
                Log.Error($"DeleteMenu Error: {ex.Message}");
                return BaseResponseNew<bool>.FailedMessage("Lỗi khi xóa menu");
            }
        }

        #endregion

        #region Rating Management

        public async Task<BaseResponseNew<List<RatingResponseModel>>> GetDishRatings(Guid dishId)
        {
            try
            {
                var ratings = await _context.DishRatings
                    .Where(r => r.DishId == dishId && !r.IsDeleted)
                    .Include(r => r.User)
                    .Include(r => r.Dish)
                    .OrderByDescending(r => r.CreatedDate)
                    .ToListAsync();

                var result = ratings.Select(r => new RatingResponseModel
                {
                    Id = r.Id,
                    DishId = r.DishId,
                    DishName = r.Dish.Name,
                    UserId = r.UserId,
                    UserName = r.User.FullName,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedDate = r.CreatedDate
                }).ToList();

                return BaseResponseNew<List<RatingResponseModel>>.Success(result);
            }
            catch (Exception ex)
            {
                Log.Error($"GetDishRatings Error: {ex.Message}");
                return BaseResponseNew<List<RatingResponseModel>>.FailedMessage("Lỗi khi lấy danh sách đánh giá");
            }
        }

        public async Task<BaseResponseNew<DishRatingSummaryModel>> GetDishRatingSummary(Guid dishId)
        {
            try
            {
                var ratings = await _context.DishRatings
                    .Where(r => r.DishId == dishId && !r.IsDeleted)
                    .ToListAsync();

                var result = new DishRatingSummaryModel
                {
                    DishId = dishId,
                    TotalRatings = ratings.Count,
                    AverageRating = ratings.Any() ? ratings.Average(r => r.Rating) : 0,
                    FiveStarCount = ratings.Count(r => r.Rating == 5),
                    FourStarCount = ratings.Count(r => r.Rating == 4),
                    ThreeStarCount = ratings.Count(r => r.Rating == 3),
                    TwoStarCount = ratings.Count(r => r.Rating == 2),
                    OneStarCount = ratings.Count(r => r.Rating == 1)
                };

                return BaseResponseNew<DishRatingSummaryModel>.Success(result);
            }
            catch (Exception ex)
            {
                Log.Error($"GetDishRatingSummary Error: {ex.Message}");
                return BaseResponseNew<DishRatingSummaryModel>.FailedMessage("Lỗi khi lấy thống kê đánh giá");
            }
        }

        public async Task<BaseResponseNew<RatingResponseModel>> CreateRating(string userId, RatingRequestModel request)
        {
            try
            {
                // Check if user already rated this dish
                var existingRating = await _context.DishRatings
                    .FirstOrDefaultAsync(r => r.DishId == request.DishId && r.UserId == userId && !r.IsDeleted);

                if (existingRating != null)
                    return BaseResponseNew<RatingResponseModel>.FailedMessage("Bạn đã đánh giá món ăn này rồi");

                var rating = new DishRating
                {
                    Id = Guid.NewGuid(),
                    DishId = request.DishId,
                    UserId = userId,
                    Rating = request.Rating,
                    Comment = request.Comment,
                    CreatedDate = DateTime.Now,
                    LastUpdatedDate = DateTime.Now,
                    IsDeleted = false
                };

                _context.DishRatings.Add(rating);
                await _context.SaveChangesAsync();

                var dish = await _context.Dishes.FindAsync(request.DishId);
                var user = await _context.Users.FindAsync(userId);

                var result = new RatingResponseModel
                {
                    Id = rating.Id,
                    DishId = rating.DishId,
                    DishName = dish?.Name,
                    UserId = rating.UserId,
                    UserName = user?.FullName,
                    Rating = rating.Rating,
                    Comment = rating.Comment,
                    CreatedDate = rating.CreatedDate
                };

                return BaseResponseNew<RatingResponseModel>.Success(result);
            }
            catch (Exception ex)
            {
                Log.Error($"CreateRating Error: {ex.Message}");
                return BaseResponseNew<RatingResponseModel>.FailedMessage("Lỗi khi tạo đánh giá");
            }
        }

        public async Task<BaseResponseNew<RatingResponseModel>> UpdateRating(Guid id, string userId, RatingRequestModel request)
        {
            try
            {
                var rating = await _context.DishRatings
                    .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId && !r.IsDeleted);

                if (rating == null)
                    return BaseResponseNew<RatingResponseModel>.FailedMessage("Không tìm thấy đánh giá");

                rating.Rating = request.Rating;
                rating.Comment = request.Comment;
                rating.LastUpdatedDate = DateTime.Now;

                await _context.SaveChangesAsync();

                var result = new RatingResponseModel
                {
                    Id = rating.Id,
                    DishId = rating.DishId,
                    UserId = rating.UserId,
                    Rating = rating.Rating,
                    Comment = rating.Comment,
                    CreatedDate = rating.CreatedDate
                };

                return BaseResponseNew<RatingResponseModel>.Success(result);
            }
            catch (Exception ex)
            {
                Log.Error($"UpdateRating Error: {ex.Message}");
                return BaseResponseNew<RatingResponseModel>.FailedMessage("Lỗi khi cập nhật đánh giá");
            }
        }

        public async Task<BaseResponseNew<bool>> DeleteRating(Guid id, string userId)
        {
            try
            {
                var rating = await _context.DishRatings
                    .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId && !r.IsDeleted);

                if (rating == null)
                    return BaseResponseNew<bool>.FailedMessage("Không tìm thấy đánh giá");

                rating.IsDeleted = true;
                rating.DeletedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                return BaseResponseNew<bool>.Success(true);
            }
            catch (Exception ex)
            {
                Log.Error($"DeleteRating Error: {ex.Message}");
                return BaseResponseNew<bool>.FailedMessage("Lỗi khi xóa đánh giá");
            }
        }

        #endregion
    }
}
