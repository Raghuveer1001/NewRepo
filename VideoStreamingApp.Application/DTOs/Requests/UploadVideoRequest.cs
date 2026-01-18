namespace VideoStreamingApp.Application.DTOs.Requests
{
    public class UploadVideoRequest
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string Genre { get; set; }
        public string FileName { get; set; }
        public byte[] FileContent { get; set; }
    }
}
