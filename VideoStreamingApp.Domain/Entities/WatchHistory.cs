namespace VideoStreamingApp.Domain.Entities
{
    public class WatchHistory
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string VideoId { get; set; }
        public DateTime WatchedAt { get; set; }
    }
}
