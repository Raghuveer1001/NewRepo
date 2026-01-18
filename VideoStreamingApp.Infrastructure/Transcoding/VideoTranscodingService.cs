using System;
using System.Collections.Generic;

namespace VideoStreamingApp.Infrastructure.Transcoding
{
    public class VideoTranscodingService
    {
        public void TranscodeToMultipleQualities(string videoId)
        {
            var qualities = new List<string> { "1080p", "720p", "480p" };
            foreach (var quality in qualities)
            {
                Transcode(videoId, quality);
            }
        }

        private void Transcode(string videoId, string quality)
        {
            // Simulate transcoding process
            Console.WriteLine($"Transcoding video {videoId} to {quality}...");
            // Actual transcoding logic would go here (e.g., using FFmpeg)
        }
    }
}
