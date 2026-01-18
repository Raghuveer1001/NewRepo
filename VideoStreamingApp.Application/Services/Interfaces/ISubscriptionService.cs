using VideoStreamingApp.Application.DTOs.Requests;
using VideoStreamingApp.Application.DTOs.Responses;

namespace VideoStreamingApp.Application.Services.Interfaces
{
    public interface ISubscriptionService
    {
        SubscriptionResponse Subscribe(SubscribeRequest request);
        SubscriptionResponse GetSubscription(string userId);
        void CancelSubscription(string subscriptionId);
    }
}
