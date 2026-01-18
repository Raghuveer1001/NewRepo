using VideoStreamingApp.Domain.Entities;

namespace VideoStreamingApp.Infrastructure.Repositories
{
    public class SubscriptionRepository
    {
        public void Save(Subscription subscription)
        {
            // TODO: Save subscription to database/storage
        }

        public Subscription GetByUserId(string userId)
        {
            // TODO: Retrieve subscription from database/storage
            return new Subscription();
        }

        public void Cancel(string subscriptionId)
        {
            // TODO: Cancel subscription in database/storage
        }
    }
}
