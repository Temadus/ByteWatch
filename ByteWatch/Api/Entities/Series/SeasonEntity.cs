using ByteWatch.Api.Entities.Series;

namespace ByteWatch.Api.Entities;

public class SeasonEntity
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string SeriesMediaId { get; set; } = "";
    public int SeasonNumber { get; set; }
    public SeriesDetailsEntity Series { get; set; } = null!;
    public List<EpisodeEntity> Episodes { get; set; } = new();
}