using System.Text.Json.Serialization;

namespace ByteWatch.Api.Services.ExternalMedia.Providers.Tmdb.Models;

public class TmdbTvResult
{
    public int Id { get; set; }
    [JsonPropertyName("name")]
    public string Title { get; set; } = "";
    public string? Overview { get; set; }
    [JsonPropertyName("first_air_date")]
    public string? FirstAirDate { get; set; }
    [JsonPropertyName("poster_path")]
    public string? PosterPath { get; set; }
}