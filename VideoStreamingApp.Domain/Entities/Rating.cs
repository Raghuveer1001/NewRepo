namespace VideoStreamingApp.Domain.Entities
{
    public class Rating
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string VideoId { get; set; }
        public int Value { get; set; }
    }
}
