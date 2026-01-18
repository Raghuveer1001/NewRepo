using VideoStreamingApp.Application.DTOs.Requests;
using VideoStreamingApp.Application.DTOs.Responses;

namespace VideoStreamingApp.Application.Services.Interfaces
{
    public interface IVideoService
    {
        VideoResponse Upload(UploadVideoRequest request);
        VideoResponse Get(string id);
    }
}
