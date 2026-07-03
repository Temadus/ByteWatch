using ByteWatch.App.Models;

namespace ByteWatch.App.Services;

public class MediaFilter
{
    public MediaItem.MediaType? Type { get; set; }
    public double? MinRating { get; set; }
    public string? SearchText { get; set; }
    public string? Year { get; set; }
}