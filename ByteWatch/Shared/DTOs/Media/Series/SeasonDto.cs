namespace ByteWatch.Shared.DTOs.Media.Series;

public class SeasonDto
{
    public int SeasonNumber { get; set; }
    public List<EpisodeDto> Episodes { get; set; } = new();
}