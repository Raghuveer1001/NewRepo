using Microsoft.AspNetCore.Mvc;
using VideoStreamingApp.Infrastructure.LiveStreaming;

namespace VideoStreamingApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LiveStreamingController : ControllerBase
    {
        private readonly LiveStreamingService _liveStreamingService;

        public LiveStreamingController(LiveStreamingService liveStreamingService)
        {
            _liveStreamingService = liveStreamingService;
        }

        [HttpPost("start")]
        public IActionResult StartLiveStream([FromQuery] string channelId)
        {
            _liveStreamingService.StartLiveStream(channelId);
            return NoContent();
        }
    }
}
