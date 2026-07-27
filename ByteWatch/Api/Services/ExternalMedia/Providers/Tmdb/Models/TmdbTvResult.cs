namespace ByteWatch.Api.Services.ExternalMedia.Providers.Tmdb.Models;

public class TmdbTvResult
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Overview { get; set; }
    public string? FirstAirDate { get; set; }
    public string? PosterPath { get; set; }
}