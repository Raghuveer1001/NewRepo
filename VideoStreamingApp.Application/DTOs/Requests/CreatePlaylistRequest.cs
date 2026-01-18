namespace VideoStreamingApp.Application.DTOs.Requests
{
    public class CreatePlaylistRequest
    {
        public string UserId { get; set; }
        public string Name { get; set; }
        public List<string> VideoIds { get; set; } = new();
    }
}
