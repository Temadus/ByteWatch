using ByteWatch.Shared.Enums;

namespace ByteWatch.Api.Entities.Series;

public class UserMediaEpisodeEntity
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string? EpisodeId { get; set; }
    public EpisodeEntity Episode { get; set; } = null!;

    public string ProgressId { get; set; } = "";
    public UserMediaProgressEntity Progress { get; set; } = null!;

    public WatchStatus Status { get; set; }
}