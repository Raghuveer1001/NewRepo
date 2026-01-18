using VideoStreamingApp.Application.DTOs.Requests;
using VideoStreamingApp.Application.DTOs.Responses;
using VideoStreamingApp.Application.Services.Interfaces;

namespace VideoStreamingApp.Application.Services.Implementations
{
    public class SubscriptionService : ISubscriptionService
    {
        public SubscriptionResponse Subscribe(SubscribeRequest request)
        {
            // TODO: Implement subscribe logic
            return new SubscriptionResponse();
        }

        public SubscriptionResponse GetSubscription(string userId)
        {
            // TODO: Implement get logic
            return new SubscriptionResponse();
        }

        public void CancelSubscription(string subscriptionId)
        {
            // TODO: Implement cancel logic
        }
    }
}
