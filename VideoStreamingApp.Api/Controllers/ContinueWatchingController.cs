using Microsoft.AspNetCore.Mvc;
using VideoStreamingApp.Application.DTOs.Requests;
using VideoStreamingApp.Application.Services.Interfaces;

namespace VideoStreamingApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContinueWatchingController : ControllerBase
    {
        private readonly IContinueWatchingService _continueWatchingService;

        public ContinueWatchingController(IContinueWatchingService continueWatchingService)
        {
            _continueWatchingService = continueWatchingService;
        }

        [HttpPost]
        public IActionResult SavePosition([FromBody] ContinueWatchingRequest request)
        {
            _continueWatchingService.SavePosition(request);
            return NoContent();
        }

        [HttpGet]
        public IActionResult GetPosition([FromQuery] string userId, [FromQuery] string videoId)
        {
            var result = _continueWatchingService.GetPosition(userId, videoId);
            return Ok(result);
        }
    }
}
