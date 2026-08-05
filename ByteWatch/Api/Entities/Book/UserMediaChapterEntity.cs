using ByteWatch.Shared.Enums;

namespace ByteWatch.Api.Entities.Book;

public class UserMediaChapterEntity
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string ChapterId { get; set; } = "";
    public ChapterEntity Chapter { get; set; } = null!;

    public string ProgressId { get; set; } = "";
    public UserMediaProgressEntity Progress { get; set; } = null!;
    
    public WatchStatus Status { get; set; }

    // if a Chapter was only partialy read
    public int? CurrentPage { get; set; }
}