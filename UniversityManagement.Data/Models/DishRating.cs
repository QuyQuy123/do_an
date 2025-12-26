using System;
using System.ComponentModel.DataAnnotations;
using UniversityManagement.Data.Models.Base;

namespace UniversityManagement.Data.Models
{
    public class DishRating : BasePersistentTrackedEntity
    {
        [Key]
        public Guid Id { get; set; }
        public Guid DishId { get; set; }
        public string UserId { get; set; }
        public int Rating { get; set; } // 1-5 stars
        public string Comment { get; set; }

        // Navigation properties
        public virtual Dish Dish { get; set; }
        public virtual User User { get; set; }
    }
}
