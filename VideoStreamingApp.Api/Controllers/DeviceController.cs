using Microsoft.AspNetCore.Mvc;

namespace VideoStreamingApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DeviceController : ControllerBase
    {
        [HttpGet("supported")]
        public IActionResult GetSupportedDevices()
        {
            // TODO: Return supported devices
            return Ok(new { Devices = new[] { "Web", "iOS", "Android", "SmartTV" } });
        }
    }
}
