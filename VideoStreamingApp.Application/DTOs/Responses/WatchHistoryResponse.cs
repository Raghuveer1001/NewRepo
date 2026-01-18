using System.Collections.Generic;

namespace VideoStreamingApp.Application.DTOs.Responses
{
    public class WatchHistoryResponse
    {
        public List<WatchHistoryItem> History { get; set; } = new();
    }

    public class WatchHistoryItem
    {
        public string VideoId { get; set; }
        public string Title { get; set; }
        public DateTime WatchedAt { get; set; }
    }
}
