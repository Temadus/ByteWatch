using ByteWatch.Shared.Enums;

namespace ByteWatch.Shared.DTOs;

public class MediaDto
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Subtitle { get; set; } = "";
    public MediaType Type { get; set; } = MediaType.Movie;
    public string? Year { get; set; }
    public string? PosterUrl { get; set; }
    public string RatingText { get; set; } = "";
    public double Progress { get; set; }
    public string ProgressText { get; set; } = "";
    public string? Description { get; set; }
}