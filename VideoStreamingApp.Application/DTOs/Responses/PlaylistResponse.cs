using System.Collections.Generic;

namespace VideoStreamingApp.Application.DTOs.Responses
{
    public class PlaylistResponse
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<VideoResponse> Videos { get; set; } = new();
    }
}
