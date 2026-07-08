namespace ByteWatch.App.Models;

public class MediaData
{
    public enum MediaType
    {
        Movie,
        Series,
        Book
    }
    public enum MediaSubType
    {
        None,
        Anime,
        Manga,
        Comic
    }

    // ====================
    //      General
    // ====================
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Subtitle { get; set; } = "";
    public MediaType Type { get; set; }
    public MediaSubType SubType { get; set; }
    public string? Year { get; set; }
    public string? PosterUrl { get; set; }
    public string RatingText { get; set; } = "";
    public double Progress { get; set; }
    public string ProgressText { get; set; } = "";
    public Color AccentColor { get; set; } = Colors.White;

    // ====================
    //      Detail
    // ====================
    public string? Description { get; set; }
}