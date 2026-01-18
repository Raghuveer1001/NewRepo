using Microsoft.AspNetCore.Mvc;
using VideoStreamingApp.Infrastructure.Downloads;

namespace VideoStreamingApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DownloadController : ControllerBase
    {
        private readonly DownloadService _downloadService;

        public DownloadController(DownloadService downloadService)
        {
            _downloadService = downloadService;
        }

        [HttpPost]
        public IActionResult DownloadForOffline([FromQuery] string videoId, [FromQuery] string userId)
        {
            _downloadService.DownloadForOffline(videoId, userId);
            return NoContent();
        }
    }
}
