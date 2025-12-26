using System;

namespace UniversityManagement.Models.Menu
{
    public class RatingRequestModel
    {
        public Guid DishId { get; set; }
        public int Rating { get; set; } // 1-5
        public string Comment { get; set; }
    }

    public class RatingResponseModel
    {
        public Guid Id { get; set; }
        public Guid DishId { get; set; }
        public string DishName { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public int Rating { get;set; }
        public string Comment { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class DishRatingSummaryModel
    {
        public Guid DishId { get; set; }
        public double AverageRating { get; set; }
        public int TotalRatings { get; set; }
        public int FiveStarCount { get; set; }
        public int FourStarCount { get; set; }
        public int ThreeStarCount { get; set; }
        public int TwoStarCount { get; set; }
        public int OneStarCount { get; set; }
    }
}
