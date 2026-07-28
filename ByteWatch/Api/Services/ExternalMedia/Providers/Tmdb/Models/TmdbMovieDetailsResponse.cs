namespace ByteWatch.Api.Services.ExternalMedia.Providers.Tmdb.Models;

public class TmdbMovieDetailsResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Overview { get; set; }
    public string? ReleaseDate { get; set; }
    public string? PosterPath { get; set; }
    public int Runtime { get; set; }
    public List<TmdbGenre> Genres { get; set; } = new();
}