using ByteWatch.App.Models;
using ByteWatch.App.Data;

namespace ByteWatch.App.Repositories;

public class MediaRepository : IMediaDataSource
{
    private List<MediaItem> _mediaItems;

    public MediaRepository()
    {
        _mediaItems = new List<MediaItem>
        {
            new MediaItem
            {
                Title = "Interstellar",
                Type = MediaItem.MediaType.Movie,
                Year = "2014",
                Subtitle = "Christopher Nolan",
                Progress = 0.65,
                ProgressText = "65%",
                RatingText = "★ 8.8"
            },
            new MediaItem
            {
                Title = "Dark",
                Type = MediaItem.MediaType.Series,
                Year = "2017",
                Subtitle = "Netflix",
                Progress = 0.30,
                ProgressText = "30%",
                RatingText = "★ 9.0"
            }
        };
    }

    public List<MediaItem> GetAllMedia()
    {
        return _mediaItems;
    }
}