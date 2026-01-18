namespace VideoStreamingApp.Domain.Entities
{
    public class Video
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string Genre { get; set; }
        public string Url { get; set; }
        public string ThumbnailUrl { get; set; }
        public string UploadedBy { get; set; }
        public DateTime UploadedAt { get; set; }
    }
}
