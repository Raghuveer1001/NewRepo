using VideoStreamingApp.Application.DTOs.Requests;
using VideoStreamingApp.Application.DTOs.Responses;
using VideoStreamingApp.Application.Services.Interfaces;

namespace VideoStreamingApp.Application.Services.Implementations
{
    public class PlaylistService : IPlaylistService
    {
        public PlaylistResponse CreatePlaylist(CreatePlaylistRequest request)
        {
            // TODO: Implement create logic
            return new PlaylistResponse();
        }

        public PlaylistResponse GetPlaylist(string id)
        {
            // TODO: Implement get logic
            return new PlaylistResponse();
        }

        public void AddVideoToPlaylist(string playlistId, string videoId)
        {
            // TODO: Implement add logic
        }

        public void RemoveVideoFromPlaylist(string playlistId, string videoId)
        {
            // TODO: Implement remove logic
        }
    }
}
