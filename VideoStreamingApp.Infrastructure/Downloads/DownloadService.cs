using System;

namespace VideoStreamingApp.Infrastructure.Downloads
{
    public class DownloadService
    {
        public void DownloadForOffline(string videoId, string userId)
        {
            // Simulate offline download
            Console.WriteLine($"User {userId} is downloading video {videoId} for offline viewing...");
            // Actual logic would go here (e.g., copy video to user-specific offline storage)
        }
    }
}
