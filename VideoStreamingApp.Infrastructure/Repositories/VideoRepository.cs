using VideoStreamingApp.Domain.Entities;

namespace VideoStreamingApp.Infrastructure.Repositories
{
    public class VideoRepository
    {
        public void Save(Video video)
        {
            // TODO: Save video to database/storage
        }

        public Video Get(string id)
        {
            // TODO: Retrieve video from database/storage
            return new Video();
        }
    }
}
