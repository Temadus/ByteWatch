using ByteWatch.App.Models;

namespace ByteWatch.App.Data;

public class SampleMediaDataSource : IMediaDataSource
{
    private readonly List<MediaItem> _mediaItems = new()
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
        },
        new MediaItem
        {
            Title = "Breaking Bad",
            Type = MediaItem.MediaType.Series,
            Year = "2008",
            Subtitle = "AMC",
            Progress = 1.00,
            ProgressText = "100%",
            RatingText = "★ 9.5"
        },
        new MediaItem
        {
            Title = "The Dark Knight",
            Type = MediaItem.MediaType.Movie,
            Year = "2008",
            Subtitle = "Christopher Nolan",
            Progress = 0.90,
            ProgressText = "90%",
            RatingText = "★ 9.0"
        },
        new MediaItem
        {
            Title = "Inception",
            Type = MediaItem.MediaType.Movie,
            Year = "2010",
            Subtitle = "Christopher Nolan",
            Progress = 0.15,
            ProgressText = "15%",
            RatingText = "★ 8.8"
        },
        new MediaItem
        {
            Title = "Arcane",
            Type = MediaItem.MediaType.Series,
            Year = "2021",
            Subtitle = "Netflix",
            Progress = 0.55,
            ProgressText = "55%",
            RatingText = "★ 9.0"
        },
        new MediaItem
        {
            Title = "The Witcher",
            Type = MediaItem.MediaType.Series,
            Year = "2019",
            Subtitle = "Netflix",
            Progress = 0.10,
            ProgressText = "10%",
            RatingText = "★ 8.1"
        },
        new MediaItem
        {
            Title = "Oppenheimer",
            Type = MediaItem.MediaType.Movie,
            Year = "2023",
            Subtitle = "Christopher Nolan",
            Progress = 0.00,
            ProgressText = "0%",
            RatingText = "★ 8.5"
        },
        new MediaItem
        {
            Title = "Dune",
            Type = MediaItem.MediaType.Movie,
            Year = "2021",
            Subtitle = "Denis Villeneuve",
            Progress = 0.45,
            ProgressText = "45%",
            RatingText = "★ 8.3"
        },
        new MediaItem
        {
            Title = "Stranger Things",
            Type = MediaItem.MediaType.Series,
            Year = "2016",
            Subtitle = "Netflix",
            Progress = 0.80,
            ProgressText = "80%",
            RatingText = "★ 8.7"
        },
        new MediaItem
        {
            Title = "The Lord of the Rings",
            Type = MediaItem.MediaType.Movie,
            Year = "2001",
            Subtitle = "Peter Jackson",
            Progress = 1.00,
            ProgressText = "100%",
            RatingText = "★ 8.9"
        },
        new MediaItem
        {
            Title = "Sherlock",
            Type = MediaItem.MediaType.Series,
            Year = "2010",
            Subtitle = "BBC",
            Progress = 0.25,
            ProgressText = "25%",
            RatingText = "★ 9.1"
        },
    };

    public List<MediaItem> GetAllMedia()
    {
        return _mediaItems;
    }
}