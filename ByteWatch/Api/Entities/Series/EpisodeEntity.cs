namespace ByteWatch.Api.Entities.Series;

public class EpisodeEntity
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string SeasonId { get; set; } = "";
    public int EpisodeNumber { get; set; }

    public string? Title { get; set; }
    public string? Description { get; set; }

    public int? Minutes { get; set; }
    public int? Seconds { get; set; }
    public SeasonEntity Season { get; set; } = null!;
}