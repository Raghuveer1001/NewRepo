using VideoStreamingApp.Application.DTOs.Responses;

namespace VideoStreamingApp.Application.Services.Interfaces
{
    public interface IRecommendationService
    {
        RecommendationResponse GetUserRecommendations(string userId);
    }
}
