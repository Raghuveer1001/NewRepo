using VideoStreamingApp.Application.DTOs.Requests;
using VideoStreamingApp.Application.DTOs.Responses;

namespace VideoStreamingApp.Application.Services.Interfaces
{
    public interface IContinueWatchingService
    {
        void SavePosition(ContinueWatchingRequest request);
        ContinueWatchingResponse GetPosition(string userId, string videoId);
    }
}
