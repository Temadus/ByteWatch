using ByteWatch.Shared.Enums;

namespace ByteWatch.Shared.DTOs.Media;

public class ExternalMediaPreviewDto
{
    // Source
    public ExternalProvider ExternalProvider { get; set; }
    public string ExternalId { get; set; } = "";

    // Basic information
    public string Title { get; set; } = "";
    public MediaType Type { get; set; }
    public MediaSubType? SubType { get; set; }
    public string? Year { get; set; }
    public string? PosterUrl { get; set; }

    // Quick information for display
    public string? MetadataText { get; set; }
}