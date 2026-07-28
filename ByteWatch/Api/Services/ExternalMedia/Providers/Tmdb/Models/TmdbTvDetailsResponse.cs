using System.Text.Json.Serialization;

namespace ByteWatch.Api.Services.ExternalMedia.Providers.Tmdb.Models;

public class TmdbTvDetailsResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Overview { get; set; }
    public string? FirstAirDate { get; set; }
    public string? PosterPath { get; set; }
    [JsonPropertyName("number_of_seasons")]
    public int NumberOfSeasons { get; set; }
    public List<TmdbSeasonSummary> Seasons { get; set; } = new();
    public List<TmdbGenre> Genres { get; set; } = new();
}