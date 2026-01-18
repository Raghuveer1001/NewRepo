using Microsoft.AspNetCore.Mvc;
using VideoStreamingApp.Application.DTOs.Requests;
using VideoStreamingApp.Application.Services.Interfaces;

namespace VideoStreamingApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ParentalControlController : ControllerBase
    {
        private readonly IParentalControlService _parentalControlService;

        public ParentalControlController(IParentalControlService parentalControlService)
        {
            _parentalControlService = parentalControlService;
        }

        [HttpPost]
        public IActionResult SetParentalControl([FromBody] ParentalControlRequest request)
        {
            _parentalControlService.SetParentalControl(request);
            return NoContent();
        }

        [HttpGet]
        public IActionResult IsParentalControlEnabled([FromQuery] string userId)
        {
            var enabled = _parentalControlService.IsParentalControlEnabled(userId);
            return Ok(new { Enabled = enabled });
        }
    }
}
