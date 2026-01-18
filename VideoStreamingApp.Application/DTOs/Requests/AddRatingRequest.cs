namespace VideoStreamingApp.Application.DTOs.Requests
{
    public class AddRatingRequest
    {
        public string UserId { get; set; }
        public string VideoId { get; set; }
        public int Rating { get; set; }
    }
}
