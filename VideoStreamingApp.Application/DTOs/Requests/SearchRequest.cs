namespace VideoStreamingApp.Application.DTOs.Requests
{
    public class SearchRequest
    {
        public string Query { get; set; }
        public string Category { get; set; }
        public string Genre { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
