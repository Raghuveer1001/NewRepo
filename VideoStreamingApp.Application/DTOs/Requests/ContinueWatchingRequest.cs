namespace VideoStreamingApp.Application.DTOs.Requests
{
    public class ContinueWatchingRequest
    {
        public string UserId { get; set; }
        public string VideoId { get; set; }
        public TimeSpan Position { get; set; }
    }
}
