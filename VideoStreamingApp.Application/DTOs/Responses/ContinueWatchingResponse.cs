namespace VideoStreamingApp.Application.DTOs.Responses
{
    public class ContinueWatchingResponse
    {
        public string VideoId { get; set; }
        public TimeSpan Position { get; set; }
    }
}
