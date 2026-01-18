using VideoStreamingApp.Application.DTOs.Requests;
using VideoStreamingApp.Application.DTOs.Responses;
using VideoStreamingApp.Application.Services.Interfaces;

namespace VideoStreamingApp.Application.Services.Implementations
{
    public class RatingsReviewsService : IRatingsReviewsService
    {
        public void AddRating(AddRatingRequest request)
        {
            // TODO: Implement add rating logic
        }

        public void AddReview(AddReviewRequest request)
        {
            // TODO: Implement add review logic
        }

        public RatingsReviewsResponse GetRatingsReviews(string videoId)
        {
            // TODO: Implement retrieval logic
            return new RatingsReviewsResponse();
        }
    }
}
