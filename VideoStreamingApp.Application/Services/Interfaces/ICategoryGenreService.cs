using VideoStreamingApp.Application.DTOs.Requests;
using VideoStreamingApp.Application.DTOs.Responses;

namespace VideoStreamingApp.Application.Services.Interfaces
{
    public interface ICategoryGenreService
    {
        CategoryGenreResponse GetCategoriesGenres(CategoryGenreRequest request);
    }
}
