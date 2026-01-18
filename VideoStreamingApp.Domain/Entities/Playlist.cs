using System.Collections.Generic;

namespace VideoStreamingApp.Domain.Entities
{
    public class Playlist
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string Name { get; set; }
        public List<string> VideoIds { get; set; } = new();
    }
}
