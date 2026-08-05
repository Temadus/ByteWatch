using ByteWatch.Shared.Enums;

namespace ByteWatch.Shared.DTOs.Progress;

public class ProgressItemDto
{
    public string Id { get; set; } = "";
    public WatchStatus Status { get; set; }

    // optional for Episodes
    public int? SeasonNumber { get; set; }
    public int? EpisodeNumber { get; set; }

    // optional for Chapters
    public int? ChapterNumber { get; set; }

    // optional for Pages/Time
    public double? Progress { get; set; }
}