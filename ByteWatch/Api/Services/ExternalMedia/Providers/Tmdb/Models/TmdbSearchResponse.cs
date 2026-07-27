namespace ByteWatch.Api.Services.ExternalMedia.Providers.Tmdb.Models;

public class TmdbSearchResponse<T>
{
    public int Page { get; set; }
    public List<T> Results { get; set; } = new();
    public int TotalPages { get; set; }
    public int TotalResults { get; set; }
}