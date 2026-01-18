using VideoStreamingApp.Application.DTOs.Requests;
using VideoStreamingApp.Application.DTOs.Responses;
using VideoStreamingApp.Application.Services.Interfaces;

namespace VideoStreamingApp.Application.Services.Implementations
{
    public class VideoService : IVideoService
    {
        public VideoResponse Upload(UploadVideoRequest request)
        {
            // TODO: Save video, return response
            return new VideoResponse();
        }

        public VideoResponse Get(string id)
        {
            // TODO: Get video details
            return new VideoResponse();
        }
    }
}
