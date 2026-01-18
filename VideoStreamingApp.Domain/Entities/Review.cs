namespace VideoStreamingApp.Domain.Entities
{
    public class Review
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string VideoId { get; set; }
        public string ReviewText { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
