using ByteWatch.Shared.Enums;
using ByteWatch.Shared.DTOs.Media.Movie;
using ByteWatch.Shared.DTOs.Media.Series;
using ByteWatch.Shared.DTOs.Media.Book;

namespace ByteWatch.Shared.DTOs.Media;

public class MediaDto
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public MediaType Type { get; set; }
    public MediaSubType? SubType { get; set; }
    public string? Year { get; set; }
    public string? PosterUrl { get; set; }
    public double OverallRating { get; set; }
    public string? Creator { get; set; }
    public string? Tags { get; set; }

    // Details depending on type
    public MovieDetailsDto? MovieDetails { get; set; }
    public SeriesDetailDto? SeriesDetails { get; set; }
    public BookDetailsDto? BookDetails { get; set; }
}