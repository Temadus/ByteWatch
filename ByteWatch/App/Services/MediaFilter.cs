using ByteWatch.App.Models;

namespace ByteWatch.App.Services;

public class MediaFilter
{
    public MediaData.MediaType? Type { get; set; }
    // currently stored as string
    public double? MinRating { get; set; }
    public string? SearchText { get; set; }
    // currently stored as string
    public string? Year { get; set; }
}