using System.Collections.Generic;

namespace VideoStreamingApp.Application.DTOs.Responses
{
    public class RatingsReviewsResponse
    {
        public double AverageRating { get; set; }
        public List<ReviewItem> Reviews { get; set; } = new();
    }

    public class ReviewItem
    {
        public string UserId { get; set; }
        public string ReviewText { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
