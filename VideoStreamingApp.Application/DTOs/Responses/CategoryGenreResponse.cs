using System.Collections.Generic;

namespace VideoStreamingApp.Application.DTOs.Responses
{
    public class CategoryGenreResponse
    {
        public List<string> Categories { get; set; } = new();
        public List<string> Genres { get; set; } = new();
    }
}
