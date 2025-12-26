using System;
using System.ComponentModel.DataAnnotations;
using UniversityManagement.Data.Models.Base;

namespace UniversityManagement.Data.Models
{
    public class MenuDish : BasePersistentTrackedEntity
    {
        [Key]
        public Guid Id { get; set; }
        public Guid MenuId { get; set; }
        public Guid DishId { get; set; }
        public int DayOfWeek { get; set; } // 2-6 (Mon-Fri)
        public string MealType { get; set; } // Breakfast, Lunch, Dinner

        // Navigation properties
        public virtual WeeklyMenu Menu { get; set; }
        public virtual Dish Dish { get; set; }
    }
}
