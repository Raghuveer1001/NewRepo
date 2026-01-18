using System.Collections.Generic;

namespace VideoStreamingApp.Application.DTOs.Responses
{
    public class SearchResponse
    {
        public List<VideoResponse> Results { get; set; } = new();
        public int TotalCount { get; set; }
    }
}
