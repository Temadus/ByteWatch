namespace ByteWatch.Shared.DTOs.Media.Series;

public class ExternalSeasonDto
{
    public int SeasonNumber { get; set; }
    public List<ExternalEpisodeDto> Episodes { get; set; } = new();
}