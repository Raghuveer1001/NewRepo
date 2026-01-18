using VideoStreamingApp.Application.DTOs.Responses;
using VideoStreamingApp.Application.Services.Interfaces;

namespace VideoStreamingApp.Application.Services.Implementations
{
    public class RecommendationService : IRecommendationService
    {
        public RecommendationResponse GetUserRecommendations(string userId)
        {
            // TODO: Implement recommendation logic
            return new RecommendationResponse();
        }
    }
}
