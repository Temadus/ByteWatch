namespace ByteWatch.Shared.DTOs.Media.Series;

public class EpisodeDto
{
    public string Id { get; set; } = "";
    
    public int EpisodeNumber { get; set; }

    public string? Title { get; set; }
    public string? Description { get; set; }

    public string? PosterUrl { get; set; }

    public int? Minutes { get; set; }
    public int? Seconds { get; set; }
}