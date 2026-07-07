using System.Windows.Input;

namespace ByteWatch.App.Models;

public class MediaItem
{
    public enum MediaType
    {
        Movie,
        Series,
        Anime,
        Book
    }

    public string Title { get; set; } = "";
    public MediaType Type { get; set; }
    public string Year { get; set; } = "";
    public string Subtitle { get; set; } = "";
    public string RatingText { get; set; } = "";
    public double Progress { get; set; }
    public string ProgressText { get; set; } = "";
    public Color AccentColor { get; set; } = Colors.White;
    public string? PosterUrl { get; set; }
    public ICommand? Command { get; set; }
}