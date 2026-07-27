using ByteWatch.Shared.Enums;

namespace ByteWatch.Shared.DTOs.Media;

public class ExternalMediaDto
{
    // External source
    public string ExternalProvider { get; set; } = "";
    public string ExternalId { get; set; } = "";

    // General media data
    public string Title { get; set; } = "";
    public string? Description { get; set; }

    public MediaType Type { get; set; }
    public MediaSubType? SubType { get; set; }

    // Additional information
    public string? Year { get; set; }
    public string? PosterUrl { get; set; }

    public string? Creator { get; set; }
}