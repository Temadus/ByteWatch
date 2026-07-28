using ByteWatch.Shared.Enums;
using ByteWatch.Api.Entities.Movie;
using ByteWatch.Api.Entities.Series;
using ByteWatch.Api.Entities.Book;
using ByteWatch.Api.Identity;

namespace ByteWatch.Api.Entities;

public class MediaEntity
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // general data
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public MediaType Type { get; set; }
    public MediaSubType? SubType { get; set; }

    public string? Year { get; set; }
    public string? PosterUrl { get; set; }
    public double OverallRating { get; set; }

    public string? Creator { get; set; }
    public string? Tags { get; set; }

    // external data
    public string? ExternalProvider { get; set; }
    public string? ExternalId { get; set; }

    // Navigation Properties
    public MovieDetailsEntity? MovieDetails { get; set; }
    public SeriesDetailsEntity? SeriesDetails { get; set; }
    public BookDetailsEntity? BookDetails { get; set; }

    public ICollection<UserMediaEntity> UserMedias { get; set; } = new List<UserMediaEntity>();
}