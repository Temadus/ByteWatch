namespace ByteWatch.Api.Services.ExternalMedia.Providers.Tmdb.Models;

public class TmdbSeasonResponse
{
    public int SeasonNumber { get; set; }
    public string? Name { get; set; }
    public List<TmdbEpisodeResult> Episodes { get; set; } = new();
}