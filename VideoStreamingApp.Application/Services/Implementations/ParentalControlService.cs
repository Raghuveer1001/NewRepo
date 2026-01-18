using System.Collections.Concurrent;
using VideoStreamingApp.Application.DTOs.Requests;
using VideoStreamingApp.Application.Services.Interfaces;

namespace VideoStreamingApp.Application.Services.Implementations
{
    public class ParentalControlService : IParentalControlService
    {
        // In-memory storage: key = userId, value = enabled
        private static readonly ConcurrentDictionary<string, bool> _parentalControls = new();

        public void SetParentalControl(ParentalControlRequest request)
        {
            _parentalControls[request.UserId] = request.Enable;
        }

        public bool IsParentalControlEnabled(string userId)
        {
            return _parentalControls.TryGetValue(userId, out var enabled) && enabled;
        }
    }
}
