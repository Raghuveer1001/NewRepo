using System;

namespace VideoStreamingApp.Infrastructure.Analytics
{
    public class AnalyticsService
    {
        public void TrackEvent(string eventName, string userId)
        {
            // Simulate analytics event tracking
            Console.WriteLine($"Tracking event '{eventName}' for user {userId}...");
            // Actual analytics logic would go here (e.g., log to database, send to analytics provider)
        }
    }
}
