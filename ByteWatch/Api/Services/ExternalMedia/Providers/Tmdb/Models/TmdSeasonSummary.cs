using System.Text.Json.Serialization;

namespace ByteWatch.Api.Services.ExternalMedia.Providers.Tmdb.Models;

public class TmdbSeasonSummary
{
    [JsonPropertyName("season_number")]
    public int SeasonNumber { get; set; }
    public string? Name { get; set; }
    [JsonPropertyName("air_date")]
    public string? AirDate { get; set; }
    [JsonPropertyName("episode_count")]
    public int EpisodeCount { get; set; }
}