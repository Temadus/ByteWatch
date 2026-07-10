using ByteWatch.Api.Entities;

namespace ByteWatch.Api.Database;

public static class DbInitializer
{
    public static void Initialize(ByteWatchDbContext context)
    {
        if (context.Media.Any())
        {
            return;
        }

        var media = new List<MediaEntity>
        {
            new()
            {
                Title = "Interstellar",
                Subtitle = "Movie",
                Description = "A space exploration movie.",
                Year = "2014",
                RatingText = "8.7",
                Progress = 0.5,
                ProgressText = "50%",
                PosterUrl = "https://..."
            },

            new()
            {
                Title = "Dark",
                Subtitle = "Series",
                Description = "A german time travel series.",
                Year = "2017",
                RatingText = "8.8",
                Progress = 0.2,
                ProgressText = "20%",
                PosterUrl = "https://..."
            }
        };

        context.Media.AddRange(media);
        context.SaveChanges();
    }
}