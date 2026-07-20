namespace ByteWatch.Api.Entities.Series;

public class SeriesDetailsEntity
{
    public string Id { get; set; } = "";

    public MediaEntity Media { get; set; } = null!;
    public List<SeasonEntity> Seasons { get; set; } = new();
}