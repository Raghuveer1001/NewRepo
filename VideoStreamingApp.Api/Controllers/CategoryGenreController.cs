using Microsoft.AspNetCore.Mvc;
using VideoStreamingApp.Application.DTOs.Requests;
using VideoStreamingApp.Application.Services.Interfaces;

namespace VideoStreamingApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryGenreController : ControllerBase
    {
        private readonly ICategoryGenreService _categoryGenreService;

        public CategoryGenreController(ICategoryGenreService categoryGenreService)
        {
            _categoryGenreService = categoryGenreService;
        }

        [HttpGet]
        public IActionResult GetCategoriesGenres([FromQuery] CategoryGenreRequest request)
        {
            var result = _categoryGenreService.GetCategoriesGenres(request);
            return Ok(result);
        }
    }
}
