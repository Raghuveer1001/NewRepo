using VideoStreamingApp.Application.DTOs.Requests;
using VideoStreamingApp.Application.DTOs.Responses;

namespace VideoStreamingApp.Application.Services.Interfaces
{
    public interface IRatingsReviewsService
    {
        void AddRating(AddRatingRequest request);
        void AddReview(AddReviewRequest request);
        RatingsReviewsResponse GetRatingsReviews(string videoId);
    }
}
