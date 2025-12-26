using System;

namespace UniversityManagement.Models.Menu
{
    // Request DTOs
    public class DishRequestModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Recipe { get; set; }
        public string ImageUrl { get; set; }
        public string Category { get; set; } // Main, Side, Dessert, Soup
    }

    // Response DTOs
    public class DishResponseModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Recipe { get; set; }
        public string ImageUrl { get; set; }
        public string Category { get; set; }
        public DateTime CreatedDate { get; set; }
        public double AverageRating { get; set; }
        public int TotalRatings { get; set; }
    }
}
