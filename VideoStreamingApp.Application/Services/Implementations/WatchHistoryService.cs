using VideoStreamingApp.Application.DTOs.Requests;
using VideoStreamingApp.Application.DTOs.Responses;
using VideoStreamingApp.Application.Services.Interfaces;

namespace VideoStreamingApp.Application.Services.Implementations
{
    public class WatchHistoryService : IWatchHistoryService
    {
        public WatchHistoryResponse GetUserWatchHistory(string userId)
        {
            // TODO: Implement retrieval logic
            return new WatchHistoryResponse();
        }

        public void AddToWatchHistory(AddWatchHistoryRequest request)
        {
            // TODO: Implement add logic
        }
    }
}
