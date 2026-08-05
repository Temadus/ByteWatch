using ByteWatch.Api.Entities.Book;
using ByteWatch.Api.Entities.Series;

namespace ByteWatch.Api.Entities;

public class UserMediaProgressEntity
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string UserMediaId { get; set; } = "";
    public UserMediaEntity UserMedia { get; set; } = null!;

    // Movies
    public double? WatchedSeconds { get; set; }

    // Series
    public List<UserMediaEpisodeEntity> Episodes { get; set; } = new();

    // Books
    public List<UserMediaChapterEntity> Chapters { get; set; } = new();
}