namespace VideoStreamingApp.Application.DTOs.Requests
{
    public class AddReviewRequest
    {
        public string UserId { get; set; }
        public string VideoId { get; set; }
        public string ReviewText { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
