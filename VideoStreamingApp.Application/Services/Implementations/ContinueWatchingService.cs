using System.Collections.Concurrent;
using VideoStreamingApp.Application.DTOs.Requests;
using VideoStreamingApp.Application.DTOs.Responses;
using VideoStreamingApp.Application.Services.Interfaces;

namespace VideoStreamingApp.Application.Services.Implementations
{
    public class ContinueWatchingService : IContinueWatchingService
    {
        // In-memory storage: key = userId:videoId, value = position
        private static readonly ConcurrentDictionary<string, TimeSpan> _positions = new();

        public void SavePosition(ContinueWatchingRequest request)
        {
            var key = GetKey(request.UserId, request.VideoId);
            _positions[key] = request.Position;
        }

        public ContinueWatchingResponse GetPosition(string userId, string videoId)
        {
            var key = GetKey(userId, videoId);
            _positions.TryGetValue(key, out var position);
            return new ContinueWatchingResponse
            {
                VideoId = videoId,
                Position = position
            };
        }

        private string GetKey(string userId, string videoId) => $"{userId}:{videoId}";
    }
}
