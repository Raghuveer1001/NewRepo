using VideoStreamingApp.Application.DTOs.Requests;
using VideoStreamingApp.Application.DTOs.Responses;
using VideoStreamingApp.Application.Services.Interfaces;

namespace VideoStreamingApp.Application.Services.Implementations
{
    public class SearchService : ISearchService
    {
        public SearchResponse Search(SearchRequest request)
        {
            // TODO: Implement search logic
            return new SearchResponse();
        }
    }
}
