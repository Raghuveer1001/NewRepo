using VideoStreamingApp.Application.DTOs.Requests;
using VideoStreamingApp.Application.DTOs.Responses;

namespace VideoStreamingApp.Application.Services.Interfaces
{
    public interface IPlaylistService
    {
        PlaylistResponse CreatePlaylist(CreatePlaylistRequest request);
        PlaylistResponse GetPlaylist(string id);
        void AddVideoToPlaylist(string playlistId, string videoId);
        void RemoveVideoFromPlaylist(string playlistId, string videoId);
    }
}
