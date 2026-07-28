namespace ByteWatch.Api.Services.ExternalMedia.Providers.Tmdb.Models;

public class TmdbEpisodeResult
{
    public int EpisodeNumber { get; set; }
    public string Name { get; set; } = "";
    public string? Overview { get; set; }
    public string? StillPath { get; set; }
    public int? Runtime { get; set; }
    public string? AirDate { get; set; }
}