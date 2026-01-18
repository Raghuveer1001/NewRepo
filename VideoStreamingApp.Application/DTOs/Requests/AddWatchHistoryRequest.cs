namespace VideoStreamingApp.Application.DTOs.Requests
{
    public class AddWatchHistoryRequest
    {
        public string UserId { get; set; }
        public string VideoId { get; set; }
        public DateTime WatchedAt { get; set; }
    }
}
