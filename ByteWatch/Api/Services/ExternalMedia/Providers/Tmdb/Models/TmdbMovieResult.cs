using System.Text.Json.Serialization;

namespace ByteWatch.Api.Services.ExternalMedia.Providers.Tmdb.Models;

public class TmdbMovieResult
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Overview { get; set; }
    [JsonPropertyName("release_date")]
    public string? ReleaseDate { get; set; }
    [JsonPropertyName("poster_path")]
    public string? PosterPath { get; set; }
}