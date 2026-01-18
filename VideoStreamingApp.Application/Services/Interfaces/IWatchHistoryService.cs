using VideoStreamingApp.Application.DTOs.Requests;
using VideoStreamingApp.Application.DTOs.Responses;

namespace VideoStreamingApp.Application.Services.Interfaces
{
    public interface IWatchHistoryService
    {
        WatchHistoryResponse GetUserWatchHistory(string userId);
        void AddToWatchHistory(AddWatchHistoryRequest request);
    }
}
