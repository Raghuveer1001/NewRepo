using Microsoft.AspNetCore.Mvc;
using VideoStreamingApp.Application.DTOs.Requests;
using VideoStreamingApp.Application.Services.Interfaces;

namespace VideoStreamingApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubscriptionsController : ControllerBase
    {
        private readonly ISubscriptionService _subscriptionService;

        public SubscriptionsController(ISubscriptionService subscriptionService)
        {
            _subscriptionService = subscriptionService;
        }

        [HttpPost]
        public IActionResult Subscribe([FromBody] SubscribeRequest request)
        {
            var result = _subscriptionService.Subscribe(request);
            return Ok(result);
        }

        [HttpGet("{userId}")]
        public IActionResult GetSubscription(string userId)
        {
            var result = _subscriptionService.GetSubscription(userId);
            return Ok(result);
        }

        [HttpDelete("{subscriptionId}")]
        public IActionResult CancelSubscription(string subscriptionId)
        {
            _subscriptionService.CancelSubscription(subscriptionId);
            return NoContent();
        }
    }
}
