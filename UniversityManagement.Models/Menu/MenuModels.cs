using System;
using System.Collections.Generic;

namespace UniversityManagement.Models.Menu
{
    public class MenuDishItemRequest
    {
        public Guid DishId { get; set; }
        public int DayOfWeek { get; set; } // 2-6 (Mon-Fri)
        public string MealType { get; set; } // Breakfast, Lunch, Dinner
    }

    public class MenuRequestModel
    {
        public int WeekNumber { get; set; }
        public string AcademicYear { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Notes { get; set; }
        public List<MenuDishItemRequest> MenuDishes { get; set; }
    }

    public class MenuDishResponseModel  
    {
        public Guid Id { get; set; }
        public int DayOfWeek { get; set; }
        public string MealType { get; set; }
        public DishResponseModel Dish { get; set; }
    }

    public class MenuResponseModel
    {
        public Guid Id { get; set; }
        public int WeekNumber { get; set; }
        public string AcademicYear { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Notes { get; set; }
        public List<MenuDishResponseModel> MenuDishes { get; set; }
    }
}
