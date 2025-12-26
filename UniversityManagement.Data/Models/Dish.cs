using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using UniversityManagement.Data.Models.Base;

namespace UniversityManagement.Data.Models
{
    public class Dish : BasePersistentTrackedEntity
    {
        [Key]
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Recipe { get; set; }
        public string ImageUrl { get; set; }
        public string Category { get; set; } // Main, Side, Dessert, Soup

        // Navigation properties
        public virtual ICollection<MenuDish> MenuDishes { get; set; }
        public virtual ICollection<DishRating> Ratings { get; set; }

        public Dish()
        {
            MenuDishes = new HashSet<MenuDish>();
            Ratings = new HashSet<DishRating>();
        }
    }
}
