using System.Collections.Generic;

namespace VideoStreamingApp.Application.DTOs.Responses
{
    public class RecommendationResponse
    {
        public List<VideoResponse> RecommendedVideos { get; set; } = new();
    }
}
